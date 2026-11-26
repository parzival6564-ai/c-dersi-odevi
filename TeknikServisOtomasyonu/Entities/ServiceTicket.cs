// [DOSYA: ServiceTicket.cs] [KATMAN: Entities]
// [AÇIKLAMA: Servis / arıza fişini temsil eden varlık sınıfı]

namespace TeknikServisOtomasyonu.Entities
{
    // [BÖLÜM: Entities > ServiceTicket]
    // [AMAÇ: ServiceTickets tablosunun nesne karşılığı; BaseEntity'den kalıtımla Id ve CreatedAt alır]
    // [İÇERİK: Cihaz, atanan teknisyen, arıza açıklaması, ücret (LaborCost), durum ve tarihler]
    public class ServiceTicket : BaseEntity
    {
        // [BÖLÜM: Entities > ServiceTicket > Kapsüllenmiş alanlar]
        // [AMAÇ: Arıza açıklaması boş, ücret negatif olamaz]
        // [İÇERİK: Kontroller property set bloklarında yapılır]
        private string _problemDescription = string.Empty;
        private decimal _laborCost;

        // [BÖLÜM: Entities > ServiceTicket > DeviceId]
        // [AMAÇ: Fişin bağlı olduğu cihaz]
        // [İÇERİK: FK -> Devices.Id, ON DELETE RESTRICT]
        public int DeviceId { get; set; }

        // [BÖLÜM: Entities > ServiceTicket > TechnicianId]
        // [AMAÇ: Fişe atanmış teknisyen (atanmamışsa null)]
        // [İÇERİK: FK -> Users.Id, ON DELETE SET NULL; arayüzden seçilmez, TicketManager otomatik atar]
        public int? TechnicianId { get; set; }

        // [BÖLÜM: Entities > ServiceTicket > ProblemDescription]
        // [AMAÇ: Müşterinin bildirdiği arıza; boş olamaz]
        // [İÇERİK: Kenar boşlukları kırpılarak saklanır]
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

        // [BÖLÜM: Entities > ServiceTicket > LaborCost]
        // [AMAÇ: Servis ücreti (arayüzde "Price (₺)"); negatif olamaz]
        // [İÇERİK: decimal tutulur, veritabanında REAL saklanır]
        public decimal LaborCost
        {
            get => _laborCost;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Price cannot be negative.", nameof(LaborCost));
                _laborCost = value;
            }
        }

        // [BÖLÜM: Entities > ServiceTicket > Status]
        // [AMAÇ: Fişin iş akışındaki durumu]
        // [İÇERİK: Varsayılan Received; geçişler TicketManager'daki "yalnız ileri" kuralıyla denetlenir]
        public TicketStatus Status { get; set; } = TicketStatus.Received;

        // [BÖLÜM: Entities > ServiceTicket > ReceivedDate]
        // [AMAÇ: Cihazın servise kabul tarihi]
        // [İÇERİK: Varsayılan DateTime.Now; tarih aralığı raporlarının filtresi]
        public DateTime ReceivedDate { get; set; } = DateTime.Now;

        // [BÖLÜM: Entities > ServiceTicket > CompletedDate]
        // [AMAÇ: Onarımın tamamlandığı tarih]
        // [İÇERİK: Durum Completed/Delivered olunca atanır; gelir hesabı bu tarihe göre yapılır]
        public DateTime? CompletedDate { get; set; }

        // [BÖLÜM: Entities > ServiceTicket > CustomerName]
        // [AMAÇ: Listede müşteri adını göstermek]
        // [İÇERİK: Veritabanı sütunu değil; TicketRepository JOIN ile doldurur]
        public string CustomerName { get; set; } = string.Empty;

        // [BÖLÜM: Entities > ServiceTicket > DeviceInfo]
        // [AMAÇ: Listede gösterilen 'Marka Model' bilgisi]
        // [İÇERİK: Veritabanı sütunu değil; TicketRepository JOIN ile doldurur]
        public string DeviceInfo { get; set; } = string.Empty;

        // [BÖLÜM: Entities > ServiceTicket > TechnicianName]
        // [AMAÇ: Atanmış teknisyenin adı (salt okunur etiket ve PDF için)]
        // [İÇERİK: Veritabanı sütunu değil; LEFT JOIN Users ile doldurulur]
        public string TechnicianName { get; set; } = string.Empty;

        // [BÖLÜM: Entities > ServiceTicket > TotalCost]
        // [AMAÇ: Fiş toplam tutarı]
        // [İÇERİK: Sadeleştirilmiş modelde toplam = ücret (LaborCost); listede "Total" sütunu]
        public decimal TotalCost => LaborCost;

        // [BÖLÜM: Entities > ServiceTicket > ToString (override - polimorfizm)]
        // [AMAÇ: object.ToString() metodunu ezerek fişin kısa özetini döndürür]
        // [İÇERİK: Örn. "#7 - Dell Inspiron 15 (InRepair)"; log ve liste gösterimlerinde kullanılır]
        public override string ToString() => $"#{Id} - {DeviceInfo} ({Status})";
    }
}
