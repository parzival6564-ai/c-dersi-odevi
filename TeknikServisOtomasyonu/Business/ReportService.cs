// [DOSYA: ReportService.cs] [KATMAN: Business]
// [AÇIKLAMA: Gösterge paneli, grafik ve raporlar için istatistik servisi; PDF/Excel'e aktarılmaya hazır DataTable üretir]

using System.Data;
using System.Globalization;
using TeknikServisOtomasyonu.DataAccess;
using TeknikServisOtomasyonu.Entities;
using TeknikServisOtomasyonu.Utilities;

namespace TeknikServisOtomasyonu.Business
{
    // [BÖLÜM: Business > ReportService]
    // [AMAÇ: Rapor verisini repository'lerden alıp doğrulanmış ve biçimlendirilmiş halde arayüze sunmak]
    // [İÇERİK: Dashboard, durum dağılımı, aylık gelir, teknisyen performansı, tarih aralığı raporları;
    //          Build...Table metotları Utilities (PdfReceiptGenerator / ExcelExportHelper) ile ortak sözleşmedir]
    public class ReportService : ManagerBase
    {
        // [BÖLÜM: ReportService > Sabitler]
        // [AMAÇ: Rapor tablolarında tutarlı tarih/para biçimi ve izin verilen ay aralığı]
        public const string DateFormat = "dd.MM.yyyy";
        public const string DateTimeFormat = "dd.MM.yyyy HH:mm";
        public const string TitleProperty = "Title";
        public const int MaxMonths = 60;
        private static readonly CultureInfo ReportCulture = CultureInfo.InvariantCulture;

        // [BÖLÜM: ReportService > Bağımlılıklar]
        // [AMAÇ: Toplu istatistik sorguları ve fiş listeleri için repository'ler]
        private readonly ReportRepository _reportRepository;
        private readonly TicketRepository _ticketRepository;

        // [BÖLÜM: ReportService > Kurucu]
        // [AMAÇ: Varsayılan repository'lerle veya dışarıdan verilenlerle oluşturma]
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

        // =====================================================================
        // Ham rapor verisi (grafikler ve dashboard kartları için)
        // =====================================================================

        // [BÖLÜM: ReportService > GetDashboardStats]
        // [AMAÇ: Ana ekran kartları: müşteri, cihaz, açık fiş, bu ay tamamlanan, bu ay gelir, düşük stok]
        public DashboardStats GetDashboardStats()
        {
            return Execute(() => _reportRepository.GetDashboardStats());
        }

        // [BÖLÜM: ReportService > GetStatusDistribution]
        // [AMAÇ: Durumlara göre fiş sayısı (pasta grafik); tarih verilmezse tüm zamanlar]
        public List<StatusCount> GetStatusDistribution(DateTime? from = null, DateTime? to = null)
        {
            if (from.HasValue && to.HasValue)
                ValidateRange(from.Value, to.Value);
            return Execute(() => _reportRepository.GetStatusCounts(from, to));
        }

        // [BÖLÜM: ReportService > GetMonthlyRevenue]
        // [AMAÇ: Son N ayın işçilik + parça geliri (çubuk grafik); N 1..60 arasında olmalı]
        public List<MonthlyRevenue> GetMonthlyRevenue(int months)
        {
            if (months < 1 || months > MaxMonths)
                throw new BusinessException($"Number of months must be between 1 and {MaxMonths}.");
            return Execute(() => _reportRepository.GetMonthlyRevenue(months));
        }

        // [BÖLÜM: ReportService > GetTechnicianPerformance]
        // [AMAÇ: Teknisyen bazında atanan/tamamlanan/açık fiş, gelir ve ortalama onarım süresi]
        public List<TechnicianPerformance> GetTechnicianPerformance(DateTime from, DateTime to)
        {
            ValidateRange(from, to);
            return Execute(() => _reportRepository.GetTechnicianPerformance(from, to));
        }

        // [BÖLÜM: ReportService > GetRevenueBetween]
        // [AMAÇ: İki tarih arasında tamamlanan fişlerin toplam geliri]
        public decimal GetRevenueBetween(DateTime from, DateTime to)
        {
            ValidateRange(from, to);
            return Execute(() => _reportRepository.GetRevenueBetween(from, to));
        }

        // [BÖLÜM: ReportService > GetTicketsInRange]
        // [AMAÇ: Kabul tarihi aralıktaki fişler (Admin tümü, teknisyen yalnız kendi fişleri)]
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

        // [BÖLÜM: ReportService > GetCompletedTicketsBetween]
        // [AMAÇ: Tamamlanma tarihi aralıktaki (Completed/Delivered) fişler - gelir detayı için]
        public List<ServiceTicket> GetCompletedTicketsBetween(DateTime from, DateTime to)
        {
            ValidateRange(from, to);
            return Execute(() => _ticketRepository.GetCompletedBetween(from, to));
        }

        // =====================================================================
        // Dışa aktarmaya hazır tablolar (PDF / Excel / DataGridView)
        // =====================================================================

        // [BÖLÜM: ReportService > BuildTicketReportTable]
        // [AMAÇ: Tarih aralığındaki fişlerin biçimlendirilmiş tablosu + en altta TOTAL satırı]
        // [İÇERİK: Sütunlar: Ticket No, Received, Customer, Device, Technician, Status, Priority,
        //          Labor Cost, Parts Total, Total Cost]
        public DataTable BuildTicketReportTable(DateTime from, DateTime to)
        {
            List<ServiceTicket> tickets = GetTicketsInRange(from, to);
            DataTable table = CreateTable("Tickets", $"Service Ticket Report ({FormatRange(from, to)})",
                "Ticket No", "Received", "Customer", "Device", "Technician", "Status", "Priority",
                "Labor Cost", "Parts Total", "Total Cost");

            // [BÖLÜM: BuildTicketReportTable > Satır döngüsü]
            // [AMAÇ: Her fiş için bir satır ekler; atanmamış teknisyen "-" olarak gösterilir]
            foreach (ServiceTicket t in tickets)
            {
                table.Rows.Add(
                    $"#{t.Id}",
                    Formatters.FormatDate(t.ReceivedDate),
                    t.CustomerName,
                    t.DeviceInfo,
                    string.IsNullOrWhiteSpace(t.TechnicianName) ? "-" : t.TechnicianName,
                    TicketManager.GetStatusDisplayName(t.Status),
                    t.Priority.ToString(),
                    FormatMoney(t.LaborCost),
                    FormatMoney(t.PartsTotal),
                    FormatMoney(t.TotalCost));
            }

            table.Rows.Add("TOTAL", $"{tickets.Count} ticket(s)", "", "", "", "", "",
                FormatMoney(tickets.Sum(t => t.LaborCost)),
                FormatMoney(tickets.Sum(t => t.PartsTotal)),
                FormatMoney(tickets.Sum(t => t.TotalCost)));
            return table;
        }

        // [BÖLÜM: ReportService > BuildRevenueTable]
        // [AMAÇ: Son N ayın gelir tablosu + TOTAL satırı]
        // [İÇERİK: Sütunlar: Month, Tickets, Labor Revenue, Parts Revenue, Total Revenue]
        public DataTable BuildRevenueTable(int months)
        {
            List<MonthlyRevenue> revenues = GetMonthlyRevenue(months);
            DataTable table = CreateTable("Revenue", $"Monthly Revenue (last {months} month(s))",
                "Month", "Tickets", "Labor Revenue", "Parts Revenue", "Total Revenue");

            foreach (MonthlyRevenue r in revenues)
            {
                table.Rows.Add(r.Label, r.TicketCount.ToString(ReportCulture),
                    FormatMoney(r.LaborTotal), FormatMoney(r.PartsTotal), FormatMoney(r.Total));
            }

            table.Rows.Add("TOTAL", revenues.Sum(r => r.TicketCount).ToString(ReportCulture),
                FormatMoney(revenues.Sum(r => r.LaborTotal)),
                FormatMoney(revenues.Sum(r => r.PartsTotal)),
                FormatMoney(revenues.Sum(r => r.Total)));
            return table;
        }

        // [BÖLÜM: ReportService > BuildTechnicianPerformanceTable]
        // [AMAÇ: Teknisyen performans tablosu]
        // [İÇERİK: Sütunlar: Technician, Assigned, Completed, Open, Completion Rate, Revenue, Avg. Repair Days]
        public DataTable BuildTechnicianPerformanceTable(DateTime from, DateTime to)
        {
            List<TechnicianPerformance> rows = GetTechnicianPerformance(from, to);
            DataTable table = CreateTable("Technicians", $"Technician Performance ({FormatRange(from, to)})",
                "Technician", "Assigned", "Completed", "Open", "Completion Rate", "Revenue", "Avg. Repair Days");

            foreach (TechnicianPerformance p in rows)
            {
                double rate = p.AssignedCount == 0 ? 0 : (double)p.CompletedCount / p.AssignedCount;
                table.Rows.Add(p.TechnicianName,
                    p.AssignedCount.ToString(ReportCulture),
                    p.CompletedCount.ToString(ReportCulture),
                    p.OpenCount.ToString(ReportCulture),
                    rate.ToString("P0", ReportCulture),
                    FormatMoney(p.Revenue),
                    p.AverageRepairDays.ToString("0.0", ReportCulture));
            }
            return table;
        }

        // [BÖLÜM: ReportService > BuildStatusSummaryTable]
        // [AMAÇ: Durum bazında fiş sayısı ve yüzde tablosu (tüm durumlar, sayısı 0 olanlar dahil)]
        // [İÇERİK: Sütunlar: Status, Count, Percentage]
        public DataTable BuildStatusSummaryTable(DateTime from, DateTime to)
        {
            List<StatusCount> counts = GetStatusDistribution(from, to);
            int total = counts.Sum(c => c.Count);
            DataTable table = CreateTable("Status Summary", $"Ticket Status Summary ({FormatRange(from, to)})",
                "Status", "Count", "Percentage");

            // [BÖLÜM: BuildStatusSummaryTable > Enum döngüsü]
            // [AMAÇ: Her durum enum sırasıyla listelenir; veritabanında olmayan durum 0 gösterilir]
            foreach (TicketStatus status in Enum.GetValues<TicketStatus>())
            {
                int count = counts.FirstOrDefault(c => c.Status == status)?.Count ?? 0;
                double share = total == 0 ? 0 : (double)count / total;
                table.Rows.Add(TicketManager.GetStatusDisplayName(status),
                    count.ToString(ReportCulture), share.ToString("P1", ReportCulture));
            }

            table.Rows.Add("TOTAL", total.ToString(ReportCulture), (total == 0 ? 0d : 1d).ToString("P1", ReportCulture));
            return table;
        }

        // =====================================================================
        // Yardımcı metotlar
        // =====================================================================

        // [BÖLÜM: ReportService > FormatMoney]
        // [AMAÇ: Para değerlerini raporlarda tüm uygulamayla aynı biçimde gösterir (örn. "₺1.250,00")]
        // [İÇERİK: Tek kaynak ilkesi - biçimlendirme Utilities.Formatters.FormatCurrency'ye devredilir]
        public static string FormatMoney(decimal amount)
        {
            return Formatters.FormatCurrency(amount);
        }

        // [BÖLÜM: ReportService > ValidateRange (yardımcı)]
        // [AMAÇ: Başlangıç tarihi bitişten sonra olamaz]
        private static void ValidateRange(DateTime from, DateTime to)
        {
            new ValidationResult().Add(ValidationHelper.DateRange(from, to)).ThrowIfInvalid();
        }

        // [BÖLÜM: ReportService > FormatRange (yardımcı)]
        // [AMAÇ: Rapor başlığı için "01.01.2026 - 31.01.2026" biçiminde aralık metni]
        private static string FormatRange(DateTime from, DateTime to)
        {
            return $"{Formatters.FormatDate(from)} - {Formatters.FormatDate(to)}";
        }

        // [BÖLÜM: ReportService > CreateTable (yardımcı)]
        // [AMAÇ: Tüm sütunları string olan, başlığı ExtendedProperties["Title"] içinde taşıyan tablo oluşturur]
        // [İÇERİK: TableName Excel sayfa adı olarak kullanılabilecek kısa ve geçerli bir addır]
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
