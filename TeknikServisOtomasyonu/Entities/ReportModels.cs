// [DOSYA: ReportModels.cs] [KATMAN: Entities]
// [AÇIKLAMA: Rapor ve dashboard sorgularının döndürdüğü salt-okunur veri taşıma (DTO) sınıfları]

namespace TeknikServisOtomasyonu.Entities
{
    // [BÖLÜM: Entities > StatusCount]
    // [AMAÇ: Durum dağılımı (pasta grafik) için bir durum ve o durumdaki fiş sayısı]
    public class StatusCount
    {
        // [BÖLÜM: Entities > StatusCount > Status]
        // [AMAÇ: Gruplanan fiş durumu]
        // [İÇERİK: Pasta grafikte dilim etiketi olarak kullanılır]
        public TicketStatus Status { get; set; }

        // [BÖLÜM: Entities > StatusCount > Count]
        // [AMAÇ: Bu durumdaki fiş sayısı]
        // [İÇERİK: SQL GROUP BY Status ile COUNT(*) sonucu]
        public int Count { get; set; }
    }

    // [BÖLÜM: Entities > MonthlyRevenue]
    // [AMAÇ: Aylık gelir (bar grafik) satırı: işçilik + parça = toplam, tamamlanan fiş sayısı]
    public class MonthlyRevenue
    {
        // [BÖLÜM: Entities > MonthlyRevenue > Year]
        // [AMAÇ: Gelir satırının yılı]
        // [İÇERİK: Label özelliğinde 'yyyy-MM' etiketini oluşturur]
        public int Year { get; set; }

        // [BÖLÜM: Entities > MonthlyRevenue > Month]
        // [AMAÇ: Gelir satırının ayı (1-12)]
        // [İÇERİK: Year ile birlikte gruplama anahtarıdır]
        public int Month { get; set; }

        // [BÖLÜM: Entities > MonthlyRevenue > TicketCount]
        // [AMAÇ: O ay tamamlanan fiş sayısı]
        // [İÇERİK: Rapor tablosunda bilgi sütunu]
        public int TicketCount { get; set; }

        // [BÖLÜM: Entities > MonthlyRevenue > LaborTotal]
        // [AMAÇ: O ayın toplam işçilik geliri]
        // [İÇERİK: Σ ServiceTickets.LaborCost]
        public decimal LaborTotal { get; set; }

        // [BÖLÜM: Entities > MonthlyRevenue > PartsTotal]
        // [AMAÇ: O ayın toplam parça geliri]
        // [İÇERİK: Σ UsedParts.Quantity x UnitPrice]
        public decimal PartsTotal { get; set; }

        // [BÖLÜM: Entities > MonthlyRevenue > Total]
        // [AMAÇ: Aylık toplam gelir]
        // [İÇERİK: Hesaplanan özellik: LaborTotal + PartsTotal (bar grafiğin değeri)]
        public decimal Total => LaborTotal + PartsTotal;

        // [BÖLÜM: MonthlyRevenue > Label]
        // [AMAÇ: Grafik ekseni etiketi, örn. "2026-05"]
        public string Label => $"{Year:0000}-{Month:00}";
    }

    // [BÖLÜM: Entities > TechnicianPerformance]
    // [AMAÇ: Teknisyen performans raporu satırı]
    // [İÇERİK: Atanan fiş, tamamlanan fiş, açık fiş, gelir ve ortalama onarım süresi (gün)]
    public class TechnicianPerformance
    {
        // [BÖLÜM: Entities > TechnicianPerformance > TechnicianId]
        // [AMAÇ: Raporlanan teknisyenin kullanıcı Id'si]
        // [İÇERİK: Users.Id ile eşleşir]
        public int TechnicianId { get; set; }

        // [BÖLÜM: Entities > TechnicianPerformance > TechnicianName]
        // [AMAÇ: Teknisyenin ad soyadı]
        // [İÇERİK: Rapor tablosu ve grafikte etiket]
        public string TechnicianName { get; set; } = string.Empty;

        // [BÖLÜM: Entities > TechnicianPerformance > AssignedCount]
        // [AMAÇ: Teknisyene atanmış toplam fiş sayısı]
        // [İÇERİK: COUNT(ServiceTickets.Id)]
        public int AssignedCount { get; set; }

        // [BÖLÜM: Entities > TechnicianPerformance > CompletedCount]
        // [AMAÇ: Tamamlanan / teslim edilen fiş sayısı]
        // [İÇERİK: Durumu tamamlanmış sayılan fişlerin toplamı]
        public int CompletedCount { get; set; }

        // [BÖLÜM: Entities > TechnicianPerformance > OpenCount]
        // [AMAÇ: Hâlâ açık olan fiş sayısı]
        // [İÇERİK: Teknisyenin mevcut iş yükünü gösterir]
        public int OpenCount { get; set; }

        // [BÖLÜM: Entities > TechnicianPerformance > Revenue]
        // [AMAÇ: Teknisyenin tamamladığı fişlerden elde edilen gelir]
        // [İÇERİK: İşçilik + parça toplamı]
        public decimal Revenue { get; set; }

        // [BÖLÜM: Entities > TechnicianPerformance > AverageRepairDays]
        // [AMAÇ: Kabulden tamamlanmaya kadar geçen ortalama gün]
        // [İÇERİK: SQLite julianday farkı ile hesaplanır]
        public double AverageRepairDays { get; set; }
    }

    // [BÖLÜM: Entities > DashboardStats]
    // [AMAÇ: Dashboard KPI kartları için özet sayılar]
    public class DashboardStats
    {
        // [BÖLÜM: Entities > DashboardStats > TotalCustomers]
        // [AMAÇ: Kayıtlı müşteri sayısı]
        // [İÇERİK: Dashboard KPI kartı]
        public int TotalCustomers { get; set; }

        // [BÖLÜM: Entities > DashboardStats > TotalDevices]
        // [AMAÇ: Kayıtlı cihaz sayısı]
        // [İÇERİK: Dashboard KPI kartı]
        public int TotalDevices { get; set; }

        // [BÖLÜM: Entities > DashboardStats > OpenTickets]
        // [AMAÇ: Henüz kapanmamış fiş sayısı]
        // [İÇERİK: Dashboard KPI kartı]
        public int OpenTickets { get; set; }

        // [BÖLÜM: Entities > DashboardStats > CompletedThisMonth]
        // [AMAÇ: Bu ay tamamlanan fiş sayısı]
        // [İÇERİK: Dashboard KPI kartı]
        public int CompletedThisMonth { get; set; }

        // [BÖLÜM: Entities > DashboardStats > RevenueThisMonth]
        // [AMAÇ: Bu ayki toplam gelir]
        // [İÇERİK: Dashboard KPI kartı (para biçiminde gösterilir)]
        public decimal RevenueThisMonth { get; set; }

        // [BÖLÜM: Entities > DashboardStats > LowStockParts]
        // [AMAÇ: Kritik stok seviyesinin altındaki parça sayısı]
        // [İÇERİK: Dashboard KPI kartı; sıfırdan büyükse uyarı rengi]
        public int LowStockParts { get; set; }
    }
}
