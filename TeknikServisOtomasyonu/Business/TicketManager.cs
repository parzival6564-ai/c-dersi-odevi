// [DOSYA: TicketManager.cs] [KATMAN: Business]
// [AÇIKLAMA: Servis fişleri için iş kuralları, durum geçişleri, rol bazlı erişim, parça kullanımı ve maliyet hesabı]

using TeknikServisOtomasyonu.DataAccess;
using TeknikServisOtomasyonu.Entities;

namespace TeknikServisOtomasyonu.Business
{
    // [BÖLÜM: Business > TicketManager]
    // [AMAÇ: Servis fişinin açılışından teslimine kadar tüm yaşam döngüsünü kurallara göre yönetmek]
    // [İÇERİK: Durum akışı (Received → Diagnosing → WaitingForParts ↔ InRepair → Completed → Delivered, + Cancelled),
    //          teknisyen yalnız kendi fişleri, Admin tüm fişler; silme/atama yalnız Admin; stok kontrollü parça ekleme]
    public class TicketManager : ManagerBase
    {
        // [BÖLÜM: TicketManager > Durum geçiş tablosu]
        // [AMAÇ: Her durumdan hangi durumlara geçilebileceğini tek yerde tanımlar (durum makinesi)]
        // [İÇERİK: Delivered ve Cancelled son durumdur (boş liste); Cancelled tüm son-olmayan durumlardan erişilebilir]
        private static readonly IReadOnlyDictionary<TicketStatus, TicketStatus[]> AllowedTransitions =
            new Dictionary<TicketStatus, TicketStatus[]>
            {
                [TicketStatus.Received] = new[] { TicketStatus.Diagnosing, TicketStatus.Cancelled },
                [TicketStatus.Diagnosing] = new[] { TicketStatus.WaitingForParts, TicketStatus.InRepair, TicketStatus.Cancelled },
                [TicketStatus.WaitingForParts] = new[] { TicketStatus.InRepair, TicketStatus.Cancelled },
                [TicketStatus.InRepair] = new[] { TicketStatus.WaitingForParts, TicketStatus.Completed, TicketStatus.Cancelled },
                [TicketStatus.Completed] = new[] { TicketStatus.Delivered, TicketStatus.Cancelled },
                [TicketStatus.Delivered] = Array.Empty<TicketStatus>(),
                [TicketStatus.Cancelled] = Array.Empty<TicketStatus>()
            };

        // [BÖLÜM: TicketManager > Bağımlılıklar]
        // [AMAÇ: Fiş, kullanılan parça, parça, cihaz ve kullanıcı verisine erişim]
        private readonly TicketRepository _ticketRepository;
        private readonly UsedPartRepository _usedPartRepository;
        private readonly PartRepository _partRepository;
        private readonly DeviceRepository _deviceRepository;
        private readonly UserRepository _userRepository;

        // [BÖLÜM: TicketManager > Kurucu]
        // [AMAÇ: Varsayılan repository'lerle oluşturma]
        public TicketManager()
        {
            _ticketRepository = new TicketRepository();
            _usedPartRepository = new UsedPartRepository();
            _partRepository = new PartRepository();
            _deviceRepository = new DeviceRepository();
            _userRepository = new UserRepository();
        }

        // =====================================================================
        // Durum akışı (statik, arayüz ComboBox'ları için de kullanılır)
        // =====================================================================

        // [BÖLÜM: TicketManager > GetAllowedNextStatuses]
        // [AMAÇ: Mevcut durumdan geçilebilecek durumları döndürür (durum ComboBox'ını doldurmak için)]
        public static IReadOnlyList<TicketStatus> GetAllowedNextStatuses(TicketStatus current)
        {
            return AllowedTransitions.TryGetValue(current, out var next) ? next : Array.Empty<TicketStatus>();
        }

        // [BÖLÜM: TicketManager > CanTransition]
        // [AMAÇ: from → to geçişinin iş akışına uygun olup olmadığını söyler]
        public static bool CanTransition(TicketStatus from, TicketStatus to)
        {
            return GetAllowedNextStatuses(from).Contains(to);
        }

        // [BÖLÜM: TicketManager > IsFinalStatus]
        // [AMAÇ: Teslim edilmiş veya iptal edilmiş fiş artık değiştirilemez]
        public static bool IsFinalStatus(TicketStatus status)
        {
            return status == TicketStatus.Delivered || status == TicketStatus.Cancelled;
        }

        // [BÖLÜM: TicketManager > GetStatusDisplayName]
        // [AMAÇ: Enum adını okunabilir metne çevirir (WaitingForParts → "Waiting For Parts")]
        public static string GetStatusDisplayName(TicketStatus status)
        {
            return status switch
            {
                TicketStatus.WaitingForParts => "Waiting For Parts",
                TicketStatus.InRepair => "In Repair",
                _ => status.ToString()
            };
        }

        // =====================================================================
        // Okuma (rol bazlı filtreleme)
        // =====================================================================

        // [BÖLÜM: TicketManager > GetTicketsForCurrentUser]
        // [AMAÇ: Admin tüm fişleri, teknisyen yalnız kendisine atanmış fişleri görür]
        public List<ServiceTicket> GetTicketsForCurrentUser()
        {
            User user = Session.RequireLogin();
            return Execute(() => user.IsAdmin
                ? _ticketRepository.GetAll()
                : _ticketRepository.GetByTechnician(user.Id));
        }

        // [BÖLÜM: TicketManager > GetById]
        // [AMAÇ: Tek fişi kullanılan parçalarıyla birlikte getirir; teknisyen başkasının fişini açamaz]
        public ServiceTicket GetById(int ticketId)
        {
            Session.RequireLogin();
            return Execute(() =>
            {
                ServiceTicket ticket = LoadTicket(ticketId);
                EnsureCanAccess(ticket);
                return ticket;
            });
        }

        // [BÖLÜM: TicketManager > Filtreli listeler]
        // [AMAÇ: Arama, duruma göre, tarih aralığına göre ve son N fiş; hepsi rol filtresinden geçer]
        public List<ServiceTicket> Search(string? term)
        {
            if (string.IsNullOrWhiteSpace(term))
                return GetTicketsForCurrentUser();
            Session.RequireLogin();
            return Execute(() => FilterForCurrentUser(_ticketRepository.Search(term.Trim())));
        }

        // [BÖLÜM: Business > TicketManager > GetByStatus]
        // [AMAÇ: Belirli durumdaki (Received, InRepair vb.) servis fişlerini listeler]
        // [İÇERİK: Oturum zorunlu; sonuç FilterForCurrentUser ile teknisyene göre süzülür]
        public List<ServiceTicket> GetByStatus(TicketStatus status)
        {
            Session.RequireLogin();
            return Execute(() => FilterForCurrentUser(_ticketRepository.GetByStatus(status)));
        }

        // [BÖLÜM: Business > TicketManager > GetByDateRange]
        // [AMAÇ: Kabul tarihi verilen aralıkta olan fişleri listeler]
        // [İÇERİK: Önce DateRange doğrulaması (başlangıç <= bitiş), sonra rol filtresi uygulanmış sorgu]
        public List<ServiceTicket> GetByDateRange(DateTime from, DateTime to)
        {
            Session.RequireLogin();
            new ValidationResult().Add(ValidationHelper.DateRange(from, to)).ThrowIfInvalid();
            return Execute(() => FilterForCurrentUser(_ticketRepository.GetByDateRange(from, to)));
        }

        // [BÖLÜM: Business > TicketManager > GetRecent]
        // [AMAÇ: En son açılan N fişi getirir (dashboard 'son fişler' listesi)]
        // [İÇERİK: count en az 1'e yükseltilir (Math.Max); sonuç rol filtresinden geçer]
        public List<ServiceTicket> GetRecent(int count)
        {
            Session.RequireLogin();
            return Execute(() => FilterForCurrentUser(_ticketRepository.GetRecent(Math.Max(1, count))));
        }

        // [BÖLÜM: TicketManager > GetAssignableTechnicians]
        // [AMAÇ: Fiş atama ComboBox'ı için aktif teknisyen listesi]
        public List<User> GetAssignableTechnicians()
        {
            return Execute(() => _userRepository.GetTechnicians());
        }

        // [BÖLÜM: TicketManager > CanCurrentUserEdit]
        // [AMAÇ: Arayüzde düzenleme butonlarını açıp kapatmak için: erişim var mı ve fiş son durumda değil mi]
        public static bool CanCurrentUserEdit(ServiceTicket ticket)
        {
            User? user = Session.CurrentUser;
            if (user == null || IsFinalStatus(ticket.Status))
                return false;
            return user.IsAdmin || ticket.TechnicianId == user.Id;
        }

        // =====================================================================
        // Oluşturma / güncelleme / silme
        // =====================================================================

        // [BÖLÜM: TicketManager > CreateTicket]
        // [AMAÇ: Yeni servis fişi açar: durum Received, kabul tarihi şimdi]
        // [İÇERİK: Doğrulama (açıklama ≥ 5 karakter, işçilik ≥ 0, tahmini tarih ≥ kabul tarihi), cihaz varlık kontrolü,
        //          teknisyen kuralı: teknisyen fişi yalnız kendine açabilir, Admin herkese atayabilir]
        public ServiceTicket CreateTicket(int deviceId, string problemDescription, TicketPriority priority,
                                          decimal laborCost, DateTime? estimatedDate, int? technicianId)
        {
            User user = Session.RequireLogin();

            // [BÖLÜM: CreateTicket > Teknisyen atama kuralı]
            // [AMAÇ: Teknisyen kendi adına fiş açar; başkasına atama yalnız Admin'e açıktır]
            if (!user.IsAdmin)
            {
                if (technicianId.HasValue && technicianId.Value != user.Id)
                    throw new BusinessException("Only an administrator can assign tickets to other technicians.");
                technicianId = user.Id;
            }

            // [BÖLÜM: CreateTicket > Giriş doğrulama]
            // [AMAÇ: Tüm kurallar entity oluşturulmadan önce tek seferde kontrol edilir]
            DateTime receivedDate = DateTime.Now;
            new ValidationResult()
                .AddIf(deviceId <= 0, "Please select a device.")
                .Add(ValidationHelper.Required(problemDescription, "Problem description"))
                .Add(ValidationHelper.MinLength(problemDescription, ValidationHelper.MinProblemDescriptionLength, "Problem description"))
                .Add(ValidationHelper.MaxLength(problemDescription, ValidationHelper.MaxTextLength, "Problem description"))
                .Add(ValidationHelper.NonNegative(laborCost, "Labor cost"))
                .AddIf(estimatedDate.HasValue && estimatedDate.Value.Date < receivedDate.Date,
                    "Estimated date cannot be earlier than the received date.")
                .ThrowIfInvalid();

            return Execute(() =>
            {
                // [BÖLÜM: CreateTicket > Fiş nesnesi]
                // [AMAÇ: Varsayılan değerlerle (Received, kabul tarihi = şimdi) fiş oluşturulur]
                var ticket = new ServiceTicket
                {
                    DeviceId = deviceId,
                    ProblemDescription = problemDescription,
                    LaborCost = laborCost,
                    Priority = priority,
                    Status = TicketStatus.Received,
                    ReceivedDate = receivedDate,
                    EstimatedDate = estimatedDate,
                    TechnicianId = technicianId
                };

                // [BÖLÜM: CreateTicket > İlişki kontrolleri]
                // [AMAÇ: Cihaz ve (varsa) teknisyen gerçekten mevcut ve uygun olmalı]
                if (_deviceRepository.GetById(deviceId) == null)
                    throw new BusinessException("The selected device does not exist.");
                EnsureValidTechnician(technicianId);

                int id = _ticketRepository.Add(ticket);
                return LoadTicket(id);
            });
        }

        // [BÖLÜM: TicketManager > UpdateTicket]
        // [AMAÇ: Fişin açıklama, teşhis, öncelik, işçilik, tahmini tarih ve (Admin ise) teknisyen bilgisini günceller]
        // [İÇERİK: Durum, cihaz, kabul ve tamamlanma tarihi bu metotla DEĞİŞMEZ (durum için ChangeStatus);
        //          son durumdaki fiş düzenlenemez; teknisyen değişikliği yalnız Admin]
        public void UpdateTicket(ServiceTicket ticket)
        {
            Session.RequireLogin();
            if (ticket == null)
                throw new BusinessException("Ticket information is missing.");

            Execute(() =>
            {
                ServiceTicket existing = LoadTicket(ticket.Id);
                EnsureCanModify(existing);

                // [BÖLÜM: UpdateTicket > Teknisyen değişikliği]
                // [AMAÇ: Atanan teknisyenin değiştirilmesi yalnız Admin yetkisiyle]
                if (existing.TechnicianId != ticket.TechnicianId)
                {
                    Session.RequireAdmin();
                    EnsureValidTechnician(ticket.TechnicianId);
                    existing.TechnicianId = ticket.TechnicianId;
                }

                // [BÖLÜM: UpdateTicket > Alanların aktarımı ve doğrulama]
                // [AMAÇ: Yalnız düzenlenebilir alanlar mevcut kayda aktarılır, sonra kurallar kontrol edilir]
                existing.ProblemDescription = ticket.ProblemDescription;
                existing.Diagnosis = string.IsNullOrWhiteSpace(ticket.Diagnosis) ? null : ticket.Diagnosis.Trim();
                existing.Priority = ticket.Priority;
                existing.LaborCost = ticket.LaborCost;
                existing.EstimatedDate = ticket.EstimatedDate;
                ValidationHelper.ValidateTicket(existing).ThrowIfInvalid();

                if (!_ticketRepository.Update(existing))
                    throw new BusinessException($"Ticket #{ticket.Id} was not found.");
            });
        }

        // [BÖLÜM: TicketManager > AssignTechnician]
        // [AMAÇ: Fişi bir teknisyene atar veya atamayı kaldırır (null) - yalnız Admin]
        public void AssignTechnician(int ticketId, int? technicianId)
        {
            Session.RequireAdmin();
            Execute(() =>
            {
                ServiceTicket ticket = LoadTicket(ticketId);
                if (IsFinalStatus(ticket.Status))
                    throw new BusinessException("Delivered or cancelled tickets cannot be reassigned.");
                EnsureValidTechnician(technicianId);
                ticket.TechnicianId = technicianId;
                _ticketRepository.Update(ticket);
            });
        }

        // [BÖLÜM: TicketManager > DeleteTicket]
        // [AMAÇ: Fişi siler (yalnız Admin); kullanılan parçalar repository'de tek transaction ile stoğa iade edilir]
        public void DeleteTicket(int ticketId)
        {
            Session.RequireAdmin();
            Execute(() =>
            {
                if (!_ticketRepository.Delete(ticketId))
                    throw new BusinessException($"Ticket #{ticketId} was not found.");
            });
        }

        // =====================================================================
        // Durum değişikliği
        // =====================================================================

        // [BÖLÜM: TicketManager > ChangeStatus]
        // [AMAÇ: Fişin durumunu iş akışı kurallarına göre değiştirir ve güncel fişi döndürür]
        // [İÇERİK: Erişim kontrolü, geçiş kontrolü, Completed için Diagnosis zorunluluğu,
        //          Delivered yalnız Completed'dan; isteğe bağlı teşhis metni aynı işlemde kaydedilir]
        public ServiceTicket ChangeStatus(int ticketId, TicketStatus newStatus, string? diagnosis = null)
        {
            Session.RequireLogin();
            return Execute(() =>
            {
                ServiceTicket ticket = LoadTicket(ticketId);
                EnsureCanAccess(ticket);

                // [BÖLÜM: ChangeStatus > Geçiş kontrolü]
                // [AMAÇ: Durum makinesinde tanımlı olmayan geçişler reddedilir]
                if (ticket.Status == newStatus)
                    throw new BusinessException($"The ticket is already '{GetStatusDisplayName(newStatus)}'.");
                if (IsFinalStatus(ticket.Status))
                    throw new BusinessException(
                        $"A {GetStatusDisplayName(ticket.Status).ToLowerInvariant()} ticket cannot be changed.");
                if (!CanTransition(ticket.Status, newStatus))
                    throw new BusinessException(
                        $"Status cannot be changed from '{GetStatusDisplayName(ticket.Status)}' to '{GetStatusDisplayName(newStatus)}'. " +
                        $"Allowed: {string.Join(", ", GetAllowedNextStatuses(ticket.Status).Select(GetStatusDisplayName))}.");

                // [BÖLÜM: ChangeStatus > Teşhis bilgisi]
                // [AMAÇ: Yeni teşhis verildiyse önce kaydedilir; Completed için teşhis zorunludur]
                if (!string.IsNullOrWhiteSpace(diagnosis))
                {
                    new ValidationResult()
                        .Add(ValidationHelper.MaxLength(diagnosis, ValidationHelper.MaxTextLength, "Diagnosis"))
                        .ThrowIfInvalid();
                    ticket.Diagnosis = diagnosis.Trim();
                    _ticketRepository.Update(ticket);
                }
                if (newStatus == TicketStatus.Completed && string.IsNullOrWhiteSpace(ticket.Diagnosis))
                    throw new BusinessException("Please enter the diagnosis before marking the ticket as completed.");

                // [BÖLÜM: ChangeStatus > Kayıt]
                // [AMAÇ: Repository Completed/Delivered'da CompletedDate'i otomatik doldurur]
                if (!_ticketRepository.UpdateStatus(ticketId, newStatus))
                    throw new BusinessException($"Ticket #{ticketId} was not found.");
                return LoadTicket(ticketId);
            });
        }

        // =====================================================================
        // Kullanılan parçalar ve maliyet
        // =====================================================================

        // [BÖLÜM: TicketManager > GetUsedParts]
        // [AMAÇ: Fişte kullanılan parça satırlarını getirir (erişim kontrollü)]
        public List<UsedPart> GetUsedParts(int ticketId)
        {
            Session.RequireLogin();
            return Execute(() =>
            {
                EnsureCanAccess(LoadTicket(ticketId));
                return _usedPartRepository.GetByTicket(ticketId);
            });
        }

        // [BÖLÜM: TicketManager > AddUsedPart]
        // [AMAÇ: Fişe parça ekler ve stoktan düşer (repository'de TEK TRANSACTION)]
        // [İÇERİK: Teslim/iptal fişe eklenemez, adet > 0, stok ön kontrolü ile anlaşılır mesaj,
        //          eşzamanlı stok tükenmesi repository'nin InvalidOperationException'ı ile yakalanır]
        public UsedPart AddUsedPart(int ticketId, int partId, int quantity)
        {
            Session.RequireLogin();
            new ValidationResult()
                .Add(ValidationHelper.Positive(quantity, "Quantity"))
                .ThrowIfInvalid();

            return Execute(() =>
            {
                ServiceTicket ticket = LoadTicket(ticketId);
                EnsureCanModify(ticket);

                // [BÖLÜM: AddUsedPart > Stok ön kontrolü]
                // [AMAÇ: Yetersiz stokta kullanıcıya mevcut adedi gösteren mesaj verilir]
                Part part = _partRepository.GetById(partId)
                            ?? throw new BusinessException("The selected part does not exist.");
                if (part.StockQuantity < quantity)
                    throw new BusinessException(
                        $"Insufficient stock for {part.Name} (available: {part.StockQuantity}).");

                var usedPart = new UsedPart
                {
                    TicketId = ticketId,
                    PartId = partId,
                    Quantity = quantity,
                    UnitPrice = part.UnitPrice,
                    PartName = part.Name,
                    PartCode = part.PartCode
                };
                _usedPartRepository.AddWithStockDecrease(usedPart);
                return usedPart;
            });
        }

        // [BÖLÜM: TicketManager > RemoveUsedPart]
        // [AMAÇ: Fişten parça satırını çıkarır ve adedi stoğa geri ekler (TEK TRANSACTION)]
        public void RemoveUsedPart(int usedPartId)
        {
            Session.RequireLogin();
            Execute(() =>
            {
                UsedPart usedPart = _usedPartRepository.GetById(usedPartId)
                                    ?? throw new BusinessException("The selected part line was not found.");
                EnsureCanModify(LoadTicket(usedPart.TicketId));

                if (!_usedPartRepository.DeleteWithStockRestore(usedPartId))
                    throw new BusinessException("The selected part line was not found.");
            });
        }

        // [BÖLÜM: TicketManager > CalculateTotal]
        // [AMAÇ: Toplam = İşçilik + Σ(adet × birim fiyat)]
        // [İÇERİK: Parça satırları yüklenmemişse veritabanından okunur]
        public decimal CalculateTotal(ServiceTicket ticket)
        {
            if (ticket == null)
                throw new BusinessException("Ticket information is missing.");

            List<UsedPart> parts = ticket.UsedParts.Count > 0 || ticket.Id <= 0
                ? ticket.UsedParts
                : Execute(() => _usedPartRepository.GetByTicket(ticket.Id));
            return ticket.LaborCost + parts.Sum(p => p.LineTotal);
        }

        // =====================================================================
        // Yardımcı metotlar
        // =====================================================================

        // [BÖLÜM: TicketManager > LoadTicket (yardımcı)]
        // [AMAÇ: Fişi parçalarıyla yükler; yoksa anlaşılır mesaj fırlatır]
        private ServiceTicket LoadTicket(int ticketId)
        {
            return _ticketRepository.GetById(ticketId)
                   ?? throw new BusinessException($"Ticket #{ticketId} was not found.");
        }

        // [BÖLÜM: TicketManager > EnsureCanAccess (rol kontrolü)]
        // [AMAÇ: Teknisyen yalnız kendisine atanmış fişe erişebilir; Admin her fişe erişir]
        private static void EnsureCanAccess(ServiceTicket ticket)
        {
            User user = Session.RequireLogin();
            if (!user.IsAdmin && ticket.TechnicianId != user.Id)
                throw new BusinessException("You can only access tickets assigned to you.");
        }

        // [BÖLÜM: TicketManager > EnsureCanModify (rol + durum kontrolü)]
        // [AMAÇ: Erişim kontrolüne ek olarak teslim edilmiş/iptal edilmiş fişte değişikliği engeller]
        private static void EnsureCanModify(ServiceTicket ticket)
        {
            EnsureCanAccess(ticket);
            if (IsFinalStatus(ticket.Status))
                throw new BusinessException("Delivered or cancelled tickets cannot be modified.");
        }

        // [BÖLÜM: TicketManager > EnsureValidTechnician]
        // [AMAÇ: Atanacak kullanıcının mevcut ve aktif olduğunu kontrol eder (null = atanmamış, geçerli)]
        private void EnsureValidTechnician(int? technicianId)
        {
            if (!technicianId.HasValue)
                return;

            User? technician = _userRepository.GetById(technicianId.Value);
            if (technician == null || !technician.IsActive)
                throw new BusinessException("The selected technician does not exist or is inactive.");
        }

        // [BÖLÜM: TicketManager > FilterForCurrentUser]
        // [AMAÇ: Liste sonuçlarını role göre süzer (teknisyen yalnız kendi fişleri)]
        private static List<ServiceTicket> FilterForCurrentUser(List<ServiceTicket> tickets)
        {
            User user = Session.RequireLogin();
            return user.IsAdmin ? tickets : tickets.Where(t => t.TechnicianId == user.Id).ToList();
        }
    }
}
