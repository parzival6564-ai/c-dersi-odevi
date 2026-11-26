// [DOSYA: TicketManager.cs] [KATMAN: Business]
// [AÇIKLAMA: Servis fişleri için iş kuralları: otomatik teknisyen ataması, 4 adımlı durum akışı ve rol bazlı erişim]

using TeknikServisOtomasyonu.DataAccess;
using TeknikServisOtomasyonu.Entities;

namespace TeknikServisOtomasyonu.Business
{
    // [BÖLÜM: Business > TicketManager]
    // [AMAÇ: Servis fişinin açılışından teslimine kadar tüm yaşam döngüsünü kurallara göre yönetmek]
    // [İÇERİK: Durum akışı Received → InRepair → Completed → Delivered (yalnız bir adım ileri; Delivered son durum),
    //          teknisyen ataması otomatik (teknisyen → kendisi, Admin → rastgele teknisyen),
    //          teknisyen yalnız kendi fişlerini görür; silme yalnız Admin]
    public class TicketManager : ManagerBase
    {
        // [BÖLÜM: Business > TicketManager > Bağımlılıklar]
        // [AMAÇ: Fiş, cihaz ve kullanıcı verisine erişim]
        // [İÇERİK: UserRepository rastgele teknisyen seçimi için kullanılır]
        private readonly TicketRepository _ticketRepository;
        private readonly DeviceRepository _deviceRepository;
        private readonly UserRepository _userRepository;

        // [BÖLÜM: Business > TicketManager > Kurucu]
        // [AMAÇ: Varsayılan repository'lerle yöneticiyi oluşturur]
        // [İÇERİK: Formlar parametresiz kurucuyu kullanır]
        public TicketManager()
        {
            _ticketRepository = new TicketRepository();
            _deviceRepository = new DeviceRepository();
            _userRepository = new UserRepository();
        }

        // =====================================================================
        // Durum akışı (statik, arayüz ComboBox'ı için de kullanılır)
        // =====================================================================

        // [BÖLÜM: Business > TicketManager > CanTransition]
        // [AMAÇ: from → to geçişinin kurala uygun olup olmadığını söyler]
        // [İÇERİK: Kural: yalnız BİR ADIM İLERİ gidilebilir (enum sırası: 0 Received, 1 InRepair, 2 Completed, 3 Delivered);
        //          geri dönüş veya adım atlama yoktur]
        public static bool CanTransition(TicketStatus from, TicketStatus to)
        {
            return (int)to == (int)from + 1;
        }

        // [BÖLÜM: Business > TicketManager > GetSelectableStatuses]
        // [AMAÇ: Durum ComboBox'ında gösterilecek seçenekleri döndürür]
        // [İÇERİK: Mevcut durum + (varsa) bir sonraki durum; Delivered için yalnız kendisi]
        public static List<TicketStatus> GetSelectableStatuses(TicketStatus current)
        {
            var list = new List<TicketStatus> { current };
            if (!IsFinalStatus(current))
                list.Add((TicketStatus)((int)current + 1));
            return list;
        }

        // [BÖLÜM: Business > TicketManager > IsFinalStatus]
        // [AMAÇ: Teslim edilmiş (Delivered) fiş artık değiştirilemez]
        // [İÇERİK: Akışın son adımı Delivered'dır]
        public static bool IsFinalStatus(TicketStatus status)
        {
            return status == TicketStatus.Delivered;
        }

        // [BÖLÜM: Business > TicketManager > GetStatusDisplayName]
        // [AMAÇ: Enum adını okunabilir metne çevirir]
        // [İÇERİK: InRepair → "In Repair"; diğerleri aynen]
        public static string GetStatusDisplayName(TicketStatus status)
        {
            return status == TicketStatus.InRepair ? "In Repair" : status.ToString();
        }

        // =====================================================================
        // Okuma (rol bazlı filtreleme)
        // =====================================================================

        // [BÖLÜM: Business > TicketManager > GetTicketsForCurrentUser]
        // [AMAÇ: Admin tüm fişleri, teknisyen yalnız kendisine atanmış fişleri görür]
        // [İÇERİK: Oturum zorunludur (Session.RequireLogin)]
        public List<ServiceTicket> GetTicketsForCurrentUser()
        {
            User user = Session.RequireLogin();
            return Execute(() => user.IsAdmin
                ? _ticketRepository.GetAll()
                : _ticketRepository.GetByTechnician(user.Id));
        }

        // [BÖLÜM: Business > TicketManager > GetById]
        // [AMAÇ: Tek fişi getirir; teknisyen başkasının fişini açamaz]
        // [İÇERİK: Bulunamazsa BusinessException]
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

        // [BÖLÜM: Business > TicketManager > Search]
        // [AMAÇ: Arama kutusundaki metne göre fişleri listeler]
        // [İÇERİK: Boş metin = tüm (role göre süzülmüş) fişler]
        public List<ServiceTicket> Search(string? term)
        {
            if (string.IsNullOrWhiteSpace(term))
                return GetTicketsForCurrentUser();
            Session.RequireLogin();
            return Execute(() => FilterForCurrentUser(_ticketRepository.Search(term.Trim())));
        }

        // [BÖLÜM: Business > TicketManager > GetRecent]
        // [AMAÇ: En son açılan N fişi getirir (dashboard "Recent Tickets" listesi)]
        // [İÇERİK: Teknisyen için önce kendi fişleri süzülür, sonra ilk N alınır]
        public List<ServiceTicket> GetRecent(int count)
        {
            User user = Session.RequireLogin();
            count = Math.Max(1, count);
            return Execute(() => user.IsAdmin
                ? _ticketRepository.GetRecent(count)
                : _ticketRepository.GetByTechnician(user.Id).Take(count).ToList());
        }

        // =====================================================================
        // Oluşturma / güncelleme / silme
        // =====================================================================

        // [BÖLÜM: Business > TicketManager > CreateTicket]
        // [AMAÇ: Yeni servis fişi açar: durum Received, kabul tarihi şimdi, teknisyen otomatik atanır]
        // [İÇERİK: Doğrulama (açıklama ≥ 5 karakter, ücret ≥ 0), cihaz varlık kontrolü, ChooseTechnician ile atama]
        public ServiceTicket CreateTicket(int deviceId, string problemDescription, decimal price)
        {
            User user = Session.RequireLogin();

            // [BÖLÜM: Business > TicketManager > CreateTicket > Giriş doğrulama]
            // [AMAÇ: Tüm kurallar entity oluşturulmadan önce tek seferde kontrol edilir]
            // [İÇERİK: Hatalar ValidationResult'ta toplanıp tek BusinessException ile bildirilir]
            new ValidationResult()
                .AddIf(deviceId <= 0, "Please select a device.")
                .Add(ValidationHelper.Required(problemDescription, "Problem description"))
                .Add(ValidationHelper.MinLength(problemDescription, ValidationHelper.MinProblemDescriptionLength, "Problem description"))
                .Add(ValidationHelper.MaxLength(problemDescription, ValidationHelper.MaxTextLength, "Problem description"))
                .Add(ValidationHelper.NonNegative(price, "Price"))
                .ThrowIfInvalid();

            return Execute(() =>
            {
                if (_deviceRepository.GetById(deviceId) == null)
                    throw new BusinessException("The selected device does not exist.");

                var ticket = new ServiceTicket
                {
                    DeviceId = deviceId,
                    ProblemDescription = problemDescription,
                    LaborCost = price,
                    Status = TicketStatus.Received,
                    ReceivedDate = DateTime.Now,
                    TechnicianId = ChooseTechnician(user)
                };

                int id = _ticketRepository.Add(ticket);
                return LoadTicket(id);
            });
        }

        // [BÖLÜM: Business > TicketManager > ChooseTechnician]
        // [AMAÇ: Yeni fişe atanacak teknisyeni belirler (arayüzde teknisyen seçimi yoktur)]
        // [İÇERİK: Giriş yapan Technician ise kendisi; Admin ise teknisyen listesinden Random ile rastgele biri;
        //          hiç teknisyen yoksa null (atanmamış)]
        private int? ChooseTechnician(User currentUser)
        {
            if (!currentUser.IsAdmin)
                return currentUser.Id;

            List<User> technicians = _userRepository.GetTechnicians();
            if (technicians.Count == 0)
                return null;
            return technicians[Random.Shared.Next(technicians.Count)].Id;
        }

        // [BÖLÜM: Business > TicketManager > UpdateTicket]
        // [AMAÇ: Fişin cihaz, açıklama, ücret ve durum bilgisini günceller]
        // [İÇERİK: Teslim edilmiş fiş düzenlenemez; durum değiştiyse yalnız bir adım ileri gidebilir;
        //          Completed/Delivered'a geçişte CompletedDate atanır; teknisyen ve kabul tarihi korunur]
        public ServiceTicket UpdateTicket(ServiceTicket ticket)
        {
            Session.RequireLogin();
            if (ticket == null)
                throw new BusinessException("Ticket information is missing.");

            return Execute(() =>
            {
                ServiceTicket existing = LoadTicket(ticket.Id);
                EnsureCanModify(existing);

                // [BÖLÜM: Business > TicketManager > UpdateTicket > Durum kontrolü]
                // [AMAÇ: Durum değiştiyse geçiş kuralı uygulanır]
                // [İÇERİK: Kural dışı geçişte anlaşılır mesaj]
                if (ticket.Status != existing.Status)
                {
                    EnsureTransition(existing.Status, ticket.Status);
                    ApplyStatus(existing, ticket.Status);
                }

                if (ticket.DeviceId != existing.DeviceId && _deviceRepository.GetById(ticket.DeviceId) == null)
                    throw new BusinessException("The selected device does not exist.");

                existing.DeviceId = ticket.DeviceId;
                existing.ProblemDescription = ticket.ProblemDescription;
                existing.LaborCost = ticket.LaborCost;
                ValidationHelper.ValidateTicket(existing).ThrowIfInvalid();

                if (!_ticketRepository.Update(existing))
                    throw new BusinessException($"Ticket #{ticket.Id} was not found.");
                return LoadTicket(existing.Id);
            });
        }

        // [BÖLÜM: Business > TicketManager > ChangeStatus]
        // [AMAÇ: Yalnız durumu bir adım ileri taşır ve güncel fişi döndürür]
        // [İÇERİK: Erişim + geçiş kontrolü; CompletedDate ApplyStatus ile ayarlanır]
        public ServiceTicket ChangeStatus(int ticketId, TicketStatus newStatus)
        {
            Session.RequireLogin();
            return Execute(() =>
            {
                ServiceTicket ticket = LoadTicket(ticketId);
                EnsureCanModify(ticket);
                EnsureTransition(ticket.Status, newStatus);
                ApplyStatus(ticket, newStatus);
                _ticketRepository.Update(ticket);
                return LoadTicket(ticketId);
            });
        }

        // [BÖLÜM: Business > TicketManager > DeleteTicket]
        // [AMAÇ: Fişi siler (yalnız Admin)]
        // [İÇERİK: Repository silmeyi transaction içinde yapar]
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
        // Yardımcı metotlar
        // =====================================================================

        // [BÖLÜM: Business > TicketManager > EnsureTransition (yardımcı)]
        // [AMAÇ: Kural dışı durum geçişini reddeder]
        // [İÇERİK: Mesajda izin verilen tek sonraki durum gösterilir]
        private static void EnsureTransition(TicketStatus from, TicketStatus to)
        {
            if (!CanTransition(from, to))
                throw new BusinessException(
                    $"Status cannot be changed from '{GetStatusDisplayName(from)}' to '{GetStatusDisplayName(to)}'. " +
                    "A ticket can only move one step forward (Received → In Repair → Completed → Delivered).");
        }

        // [BÖLÜM: Business > TicketManager > ApplyStatus (yardımcı)]
        // [AMAÇ: Yeni durumu atar ve tamamlanma tarihini ayarlar]
        // [İÇERİK: Completed/Delivered'da CompletedDate boşsa şimdi atanır (gelir hesabı bu tarihe dayanır)]
        private static void ApplyStatus(ServiceTicket ticket, TicketStatus newStatus)
        {
            ticket.Status = newStatus;
            if (newStatus == TicketStatus.Completed || newStatus == TicketStatus.Delivered)
                ticket.CompletedDate ??= DateTime.Now;
        }

        // [BÖLÜM: Business > TicketManager > LoadTicket (yardımcı)]
        // [AMAÇ: Fişi yükler; yoksa anlaşılır mesaj fırlatır]
        // [İÇERİK: Repository null döndürürse BusinessException]
        private ServiceTicket LoadTicket(int ticketId)
        {
            return _ticketRepository.GetById(ticketId)
                   ?? throw new BusinessException($"Ticket #{ticketId} was not found.");
        }

        // [BÖLÜM: Business > TicketManager > EnsureCanAccess (rol kontrolü)]
        // [AMAÇ: Teknisyen yalnız kendisine atanmış fişe erişebilir; Admin her fişe erişir]
        // [İÇERİK: Yetkisiz erişimde BusinessException]
        private static void EnsureCanAccess(ServiceTicket ticket)
        {
            User user = Session.RequireLogin();
            if (!user.IsAdmin && ticket.TechnicianId != user.Id)
                throw new BusinessException("You can only access tickets assigned to you.");
        }

        // [BÖLÜM: Business > TicketManager > EnsureCanModify (rol + durum kontrolü)]
        // [AMAÇ: Erişim kontrolüne ek olarak teslim edilmiş fişte değişikliği engeller]
        // [İÇERİK: Delivered son durumdur]
        private static void EnsureCanModify(ServiceTicket ticket)
        {
            EnsureCanAccess(ticket);
            if (IsFinalStatus(ticket.Status))
                throw new BusinessException("Delivered tickets cannot be modified.");
        }

        // [BÖLÜM: Business > TicketManager > FilterForCurrentUser]
        // [AMAÇ: Liste sonuçlarını role göre süzer]
        // [İÇERİK: Teknisyen yalnız kendi fişlerini görür]
        private static List<ServiceTicket> FilterForCurrentUser(List<ServiceTicket> tickets)
        {
            User user = Session.RequireLogin();
            return user.IsAdmin ? tickets : tickets.Where(t => t.TechnicianId == user.Id).ToList();
        }
    }
}
