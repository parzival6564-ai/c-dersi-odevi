// [DOSYA: ReportModels.cs] [KATMAN: Entities]
// [AÇIKLAMA: Rapor ve dashboard sorgularının döndürdüğü salt-okunur veri taşıma (DTO) sınıfları]

namespace TeknikServisOtomasyonu.Entities
{
    // [BÖLÜM: Entities > StatusCount]
    // [AMAÇ: Durum özeti raporu için bir durum ve o durumdaki fiş sayısı]
    // [İÇERİK: ReportRepository.GetStatusCounts sonucu]
    public class StatusCount
    {
        // [BÖLÜM: Entities > StatusCount > Status]
        // [AMAÇ: Gruplanan fiş durumu]
        // [İÇERİK: Rapor tablosunda satır etiketi]
        public TicketStatus Status { get; set; }

        // [BÖLÜM: Entities > StatusCount > Count]
        // [AMAÇ: Bu durumdaki fiş sayısı]
        // [İÇERİK: SQL GROUP BY Status ile COUNT(*) sonucu]
        public int Count { get; set; }
    }

    // [BÖLÜM: Entities > MonthlyRevenue]
    // [AMAÇ: Aylık gelir raporu satırı: ay, tamamlanan fiş sayısı ve toplam ücret]
    // [İÇERİK: Gelir = Completed/Delivered fişlerin LaborCost toplamı]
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

        // [BÖLÜM: Entities > MonthlyRevenue > Total]
        // [AMAÇ: O ayın toplam geliri]
        // [İÇERİK: Σ ServiceTickets.LaborCost]
        public decimal Total { get; set; }

        // [BÖLÜM: Entities > MonthlyRevenue > Label]
        // [AMAÇ: Rapor tablosundaki ay etiketi, örn. "2026-05"]
        // [İÇERİK: Hesaplanan salt-okunur özellik]
        public string Label => $"{Year:0000}-{Month:00}";
    }

    // [BÖLÜM: Entities > DashboardStats]
    // [AMAÇ: Dashboard KPI kartları için özet sayılar]
    // [İÇERİK: ReportRepository.GetDashboardStats tek bağlantıda doldurur]
    public class DashboardStats
    {
        // [BÖLÜM: Entities > DashboardStats > OpenTickets]
        // [AMAÇ: Henüz tamamlanmamış (Received / InRepair) fiş sayısı]
        // [İÇERİK: Dashboard KPI kartı]
        public int OpenTickets { get; set; }

        // [BÖLÜM: Entities > DashboardStats > CompletedThisMonth]
        // [AMAÇ: Bu ay tamamlanan fiş sayısı]
        // [İÇERİK: Dashboard KPI kartı]
        public int CompletedThisMonth { get; set; }

        // [BÖLÜM: Entities > DashboardStats > RevenueThisMonth]
        // [AMAÇ: Bu ayki toplam gelir]
        // [İÇERİK: Dashboard KPI kartı (₺ biçiminde gösterilir)]
        public decimal RevenueThisMonth { get; set; }

        // [BÖLÜM: Entities > DashboardStats > TotalRevenue]
        // [AMAÇ: Tüm zamanların toplam geliri]
        // [İÇERİK: Dashboard KPI kartı (₺ biçiminde gösterilir)]
        public decimal TotalRevenue { get; set; }

        // [BÖLÜM: Entities > DashboardStats > TotalCustomers]
        // [AMAÇ: Kayıtlı müşteri sayısı]
        // [İÇERİK: Dashboard KPI kartı]
        public int TotalCustomers { get; set; }
    }
}
