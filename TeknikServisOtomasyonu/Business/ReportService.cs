// [DOSYA: ReportService.cs] [KATMAN: Business]
// [AÇIKLAMA: Dashboard ve raporlar için istatistik servisi; PDF/Excel'e aktarılmaya hazır DataTable üretir]

using System.Data;
using System.Globalization;
using TeknikServisOtomasyonu.DataAccess;
using TeknikServisOtomasyonu.Entities;
using TeknikServisOtomasyonu.Utilities;

namespace TeknikServisOtomasyonu.Business
{
    // [BÖLÜM: Business > ReportService]
    // [AMAÇ: Rapor verisini repository'lerden alıp doğrulanmış ve biçimlendirilmiş halde arayüze sunmak]
    // [İÇERİK: Dashboard KPI'ları + 3 rapor (Ticket List, Revenue by Month, Status Summary);
    //          Build...Table metotları başlığı (Title) ve kısa özet metnini (Summary) tablonun ExtendedProperties'inde taşır]
    public class ReportService : ManagerBase
    {
        // [BÖLÜM: Business > ReportService > Sabitler]
        // [AMAÇ: DataTable ExtendedProperties anahtarları]
        // [İÇERİK: Title → rapor başlığı (PDF/Excel), Summary → form altındaki özet metni]
        public const string TitleProperty = "Title";
        public const string SummaryProperty = "Summary";
        private static readonly CultureInfo ReportCulture = CultureInfo.InvariantCulture;

        // [BÖLÜM: Business > ReportService > Bağımlılıklar]
        // [AMAÇ: Toplu istatistik sorguları ve fiş listeleri için repository'ler]
        // [İÇERİK: Kurucu ile verilir]
        private readonly ReportRepository _reportRepository;
        private readonly TicketRepository _ticketRepository;

        // [BÖLÜM: Business > ReportService > Kurucu]
        // [AMAÇ: Varsayılan repository'lerle oluşturma]
        // [İÇERİK: Bağımlılık enjeksiyonlu kurucuya yönlendirir]
        public ReportService() : this(new ReportRepository(), new TicketRepository())
        {
        }

        // [BÖLÜM: Business > ReportService > Kurucu (bağımlılık enjeksiyonu)]
        // [AMAÇ: Rapor ve fiş repository'leri dışarıdan verilerek rapor servisini oluşturur]
        // [İÇERİK: ReportRepository toplu (GROUP BY) sorgular, TicketRepository detaylı fiş listeleri için kullanılır]
        public ReportService(ReportRepository reportRepository, TicketRepository ticketRepository)
        {
            _reportRepository = reportRepository;
            _ticketRepository = ticketRepository;
        }

        // [BÖLÜM: Business > ReportService > GetDashboardStats]
        // [AMAÇ: Ana ekran kartları için özet sayılar]
        // [İÇERİK: Açık fiş, bu ay tamamlanan, bu ay gelir, toplam gelir, müşteri sayısı]
        public DashboardStats GetDashboardStats()
        {
            return Execute(() => _reportRepository.GetDashboardStats());
        }

        // [BÖLÜM: Business > ReportService > GetStatusDistribution]
        // [AMAÇ: Durumlara göre fiş sayısı]
        // [İÇERİK: Tarih verilmezse tüm zamanlar]
        public List<StatusCount> GetStatusDistribution(DateTime? from = null, DateTime? to = null)
        {
            if (from.HasValue && to.HasValue)
                ValidateRange(from.Value, to.Value);
            return Execute(() => _reportRepository.GetStatusCounts(from, to));
        }

        // [BÖLÜM: Business > ReportService > GetMonthlyRevenue]
        // [AMAÇ: Tarih aralığındaki her ayın geliri]
        // [İÇERİK: Aralık doğrulanır, sonra repository sorgusu]
        public List<MonthlyRevenue> GetMonthlyRevenue(DateTime from, DateTime to)
        {
            ValidateRange(from, to);
            return Execute(() => _reportRepository.GetMonthlyRevenue(from, to));
        }

        // [BÖLÜM: Business > ReportService > GetRevenueBetween]
        // [AMAÇ: İki tarih arasında tamamlanan fişlerin toplam geliri]
        // [İÇERİK: Gelir = Completed/Delivered fişlerin ücret toplamı]
        public decimal GetRevenueBetween(DateTime from, DateTime to)
        {
            ValidateRange(from, to);
            return Execute(() => _reportRepository.GetRevenueBetween(from, to));
        }

        // [BÖLÜM: Business > ReportService > GetTicketsInRange]
        // [AMAÇ: Kabul tarihi aralıktaki fişler]
        // [İÇERİK: Admin tümünü, teknisyen yalnız kendi fişlerini görür]
        public List<ServiceTicket> GetTicketsInRange(DateTime from, DateTime to)
        {
            ValidateRange(from, to);
            User user = Session.RequireLogin();
            return Execute(() =>
            {
                List<ServiceTicket> tickets = _ticketRepository.GetByDateRange(from, to);
                return user.IsAdmin ? tickets : tickets.Where(t => t.TechnicianId == user.Id).ToList();
            });
        }

        // [BÖLÜM: Business > ReportService > BuildTicketReportTable]
        // [AMAÇ: "Ticket List" raporu: tarih aralığındaki fişler + TOTAL satırı]
        // [İÇERİK: Sütunlar: No, Received, Customer, Device, Status, Total]
        public DataTable BuildTicketReportTable(DateTime from, DateTime to)
        {
            List<ServiceTicket> tickets = GetTicketsInRange(from, to);
            DataTable table = CreateTable("Tickets", $"Ticket List ({FormatRange(from, to)})",
                "No", "Received", "Customer", "Device", "Status", "Total");

            foreach (ServiceTicket t in tickets)
            {
                table.Rows.Add(Formatters.FormatTicketNo(t.Id), Formatters.FormatDate(t.ReceivedDate), t.CustomerName, t.DeviceInfo,
                    TicketManager.GetStatusDisplayName(t.Status), FormatMoney(t.TotalCost));
            }

            decimal total = tickets.Sum(t => t.TotalCost);
            table.Rows.Add("TOTAL", "", "", "", $"{tickets.Count} ticket(s)", FormatMoney(total));
            table.ExtendedProperties[SummaryProperty] = $"{tickets.Count} ticket(s)  ·  Total amount: {FormatMoney(total)}";
            return table;
        }

        // [BÖLÜM: Business > ReportService > BuildRevenueTable]
        // [AMAÇ: "Revenue by Month" raporu: aralıktaki her ay için tamamlanan fiş sayısı ve gelir + TOTAL satırı]
        // [İÇERİK: Sütunlar: Month, Completed Tickets, Revenue]
        public DataTable BuildRevenueTable(DateTime from, DateTime to)
        {
            List<MonthlyRevenue> revenues = GetMonthlyRevenue(from, to);
            DataTable table = CreateTable("Revenue", $"Revenue by Month ({FormatRange(from, to)})",
                "Month", "Completed Tickets", "Revenue");

            foreach (MonthlyRevenue r in revenues)
                table.Rows.Add(r.Label, r.TicketCount.ToString(ReportCulture), FormatMoney(r.Total));

            int count = revenues.Sum(r => r.TicketCount);
            decimal total = revenues.Sum(r => r.Total);
            table.Rows.Add("TOTAL", count.ToString(ReportCulture), FormatMoney(total));
            table.ExtendedProperties[SummaryProperty] = $"Total revenue: {FormatMoney(total)}  ·  {count} completed ticket(s)";
            return table;
        }

        // [BÖLÜM: Business > ReportService > BuildStatusSummaryTable]
        // [AMAÇ: "Status Summary" raporu: durum bazında fiş sayısı ve yüzde]
        // [İÇERİK: Sütunlar: Status, Count, Percentage; 4 durumun hepsi listelenir (0 olanlar dahil)]
        public DataTable BuildStatusSummaryTable(DateTime from, DateTime to)
        {
            List<StatusCount> counts = GetStatusDistribution(from, to);
            int total = counts.Sum(c => c.Count);
            DataTable table = CreateTable("Status Summary", $"Status Summary ({FormatRange(from, to)})",
                "Status", "Count", "Percentage");

            foreach (TicketStatus status in Enum.GetValues<TicketStatus>())
            {
                int count = counts.FirstOrDefault(c => c.Status == status)?.Count ?? 0;
                double share = total == 0 ? 0 : (double)count / total;
                table.Rows.Add(TicketManager.GetStatusDisplayName(status),
                    count.ToString(ReportCulture), share.ToString("P1", ReportCulture));
            }

            table.Rows.Add("TOTAL", total.ToString(ReportCulture), (total == 0 ? 0d : 1d).ToString("P1", ReportCulture));
            int open = counts.Where(c => c.Status == TicketStatus.Received || c.Status == TicketStatus.InRepair).Sum(c => c.Count);
            table.ExtendedProperties[SummaryProperty] = $"{total} ticket(s)  ·  {open} open  ·  {total - open} completed or delivered";
            return table;
        }

        // [BÖLÜM: Business > ReportService > FormatMoney]
        // [AMAÇ: Para değerlerini raporlarda tüm uygulamayla aynı biçimde gösterir (örn. "₺1.250,00")]
        // [İÇERİK: Biçimlendirme Utilities.Formatters.FormatCurrency'ye devredilir]
        public static string FormatMoney(decimal amount)
        {
            return Formatters.FormatCurrency(amount);
        }

        // [BÖLÜM: Business > ReportService > ValidateRange (yardımcı)]
        // [AMAÇ: Başlangıç tarihi bitişten sonra olamaz]
        // [İÇERİK: ValidationHelper.DateRange kuralı]
        private static void ValidateRange(DateTime from, DateTime to)
        {
            new ValidationResult().Add(ValidationHelper.DateRange(from, to)).ThrowIfInvalid();
        }

        // [BÖLÜM: Business > ReportService > FormatRange (yardımcı)]
        // [AMAÇ: Rapor başlığı için "01.01.2026 - 31.01.2026" biçiminde aralık metni]
        // [İÇERİK: Formatters.FormatDate kullanır]
        private static string FormatRange(DateTime from, DateTime to)
        {
            return $"{Formatters.FormatDate(from)} - {Formatters.FormatDate(to)}";
        }

        // [BÖLÜM: Business > ReportService > CreateTable (yardımcı)]
        // [AMAÇ: Tüm sütunları string olan, başlığı ExtendedProperties["Title"] içinde taşıyan tablo oluşturur]
        // [İÇERİK: TableName Excel sayfa adı olarak kullanılır]
        private static DataTable CreateTable(string name, string title, params string[] columns)
        {
            var table = new DataTable(name);
            table.ExtendedProperties[TitleProperty] = title;
            foreach (string column in columns)
                table.Columns.Add(column, typeof(string));
            return table;
        }
    }
}
