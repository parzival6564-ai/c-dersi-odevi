// [DOSYA: ServiceTicket.cs] [KATMAN: Entities]
// [AÇIKLAMA: Servis / arıza fişini temsil eden varlık sınıfı]

namespace TeknikServisOtomasyonu.Entities
{
    // [BÖLÜM: Entities > ServiceTicket]
    // [AMAÇ: ServiceTickets tablosunun nesne karşılığı]
    // [İÇERİK: Cihaz, teknisyen, arıza açıklaması, teşhis, durum, öncelik, işçilik ücreti, tarihler,
    //          kullanılan parçalar listesi ve hesaplanan toplam maliyet]
    public class ServiceTicket : BaseEntity
    {
        // [BÖLÜM: ServiceTicket > Kapsüllenmiş alanlar]
        // [AMAÇ: Arıza açıklaması boş, işçilik ücreti negatif olamaz]
        private string _problemDescription = string.Empty;
        private decimal _laborCost;

        // [BÖLÜM: ServiceTicket > İlişki alanları]
        // [AMAÇ: Bağlı cihaz ve atanmış teknisyen (atanmamışsa null)]
        public int DeviceId { get; set; }

        // [BÖLÜM: Entities > ServiceTicket > TechnicianId]
        // [AMAÇ: Fişe atanmış teknisyen (atanmamışsa null)]
        // [İÇERİK: FK -> Users.Id, ON DELETE SET NULL]
        public int? TechnicianId { get; set; }

        // [BÖLÜM: ServiceTicket > ProblemDescription]
        // [AMAÇ: Müşterinin bildirdiği arıza; boş olamaz]
        public string ProblemDescription
        {
            get => _problemDescription;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Problem description cannot be empty.", nameof(ProblemDescription));
                _problemDescription = value.Trim();
            }
        }

        // [BÖLÜM: ServiceTicket > LaborCost]
        // [AMAÇ: İşçilik ücreti (decimal); negatif olamaz]
        public decimal LaborCost
        {
            get => _laborCost;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Labor cost cannot be negative.", nameof(LaborCost));
                _laborCost = value;
            }
        }

        // [BÖLÜM: ServiceTicket > Durum ve tarih alanları]
        // [AMAÇ: Teşhis, durum, öncelik ve fişin tarih bilgileri]
        public string? Diagnosis { get; set; }

        // [BÖLÜM: Entities > ServiceTicket > Status]
        // [AMAÇ: Fişin iş akışındaki durumu]
        // [İÇERİK: Varsayılan Received; geçişler TicketManager durum makinesiyle denetlenir]
        public TicketStatus Status { get; set; } = TicketStatus.Received;

        // [BÖLÜM: Entities > ServiceTicket > Priority]
        // [AMAÇ: Fişin öncelik seviyesi]
        // [İÇERİK: Varsayılan Normal; listede renk/sıralama için kullanılır]
        public TicketPriority Priority { get; set; } = TicketPriority.Normal;

        // [BÖLÜM: Entities > ServiceTicket > ReceivedDate]
        // [AMAÇ: Cihazın servise kabul tarihi]
        // [İÇERİK: Varsayılan DateTime.Now; tarih aralığı raporlarının filtresi]
        public DateTime ReceivedDate { get; set; } = DateTime.Now;

        // [BÖLÜM: Entities > ServiceTicket > EstimatedDate]
        // [AMAÇ: Tahmini teslim tarihi (isteğe bağlı)]
        // [İÇERİK: Müşteriye verilen servis fişinde (PDF) gösterilir]
        public DateTime? EstimatedDate { get; set; }

        // [BÖLÜM: Entities > ServiceTicket > CompletedDate]
        // [AMAÇ: Onarımın tamamlandığı tarih]
        // [İÇERİK: Durum tamamlandığında atanır; ortalama onarım süresi hesabında kullanılır]
        public DateTime? CompletedDate { get; set; }

        // [BÖLÜM: ServiceTicket > Görüntüleme alanları]
        // [AMAÇ: Listelemede müşteri adı, cihaz bilgisi, teknisyen adı; Repository JOIN ile doldurur]
        public string CustomerName { get; set; } = string.Empty;

        // [BÖLÜM: Entities > ServiceTicket > DeviceInfo]
        // [AMAÇ: Listede gösterilen 'Marka Model' bilgisi]
        // [İÇERİK: Veritabanı sütunu değil; TicketRepository JOIN ile doldurur]
        public string DeviceInfo { get; set; } = string.Empty;

        // [BÖLÜM: Entities > ServiceTicket > TechnicianName]
        // [AMAÇ: Atanmış teknisyenin adı]
        // [İÇERİK: Veritabanı sütunu değil; LEFT JOIN Users ile doldurulur]
        public string TechnicianName { get; set; } = string.Empty;

        // [BÖLÜM: ServiceTicket > UsedParts]
        // [AMAÇ: Fişte kullanılan parçalar (TicketRepository.GetById ile doldurulur)]
        public List<UsedPart> UsedParts { get; set; } = new List<UsedPart>();

        // [BÖLÜM: ServiceTicket > Parça toplamı (dahili)]
        // [AMAÇ: Liste sorgularında UsedParts yüklenmeden SQL ile hesaplanan parça toplamını taşır]
        // [İÇERİK: UsedParts listesi doluysa liste kullanılır, değilse bu değer kullanılır]
        public decimal PartsTotalFromDb { get; set; }

        // [BÖLÜM: ServiceTicket > PartsTotal]
        // [AMAÇ: Kullanılan parçaların toplam tutarı = Σ(Adet x Birim Fiyat)]
        public decimal PartsTotal => UsedParts.Count > 0 ? UsedParts.Sum(p => p.LineTotal) : PartsTotalFromDb;

        // [BÖLÜM: ServiceTicket > TotalCost]
        // [AMAÇ: Fiş toplam tutarı = İşçilik + Parça toplamı]
        public decimal TotalCost => LaborCost + PartsTotal;

        // [BÖLÜM: ServiceTicket > ToString]
        // [AMAÇ: Liste/ComboBox gösterimi]
        public override string ToString() => $"#{Id} - {DeviceInfo} ({Status})";
    }
}
