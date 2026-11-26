// [DOSYA: ReportRepository.cs] [KATMAN: DataAccess]
// [AÇIKLAMA: Rapor ve dashboard için salt-okunur toplama (aggregate) sorgularını yapan sınıf]

using Microsoft.Data.Sqlite;
using TeknikServisOtomasyonu.Entities;

namespace TeknikServisOtomasyonu.DataAccess
{
    // [BÖLÜM: DataAccess > ReportRepository]
    // [AMAÇ: Durum dağılımı, aylık gelir, teknisyen performansı, tarih aralığı geliri ve KPI sorguları]
    // [İÇERİK: Gelir = Completed/Delivered fişlerin (İşçilik + Σ parça); tarih filtresi CompletedDate üzerinden.
    //          IRepository uygulamaz çünkü kayıt ekleme/silme yapmaz (yalnız okuma)]
    public class ReportRepository
    {
        // [BÖLÜM: ReportRepository > Parça toplamı alt sorgusu]
        // [AMAÇ: Bir fişin parça tutarını hesaplayan tekrar kullanılabilir SQL parçası]
        private const string PartsSubquery =
            "IFNULL((SELECT SUM(up.Quantity * up.UnitPrice) FROM UsedParts up WHERE up.TicketId = t.Id), 0)";

        // [BÖLÜM: ReportRepository > GetStatusCounts]
        // [AMAÇ: Her durum için fiş sayısını döndürür (pasta grafik); tarih verilirse ReceivedDate'e göre filtreler]
        // [İÇERİK: Hiç fişi olmayan durumlar da 0 ile listeye eklenir (grafik tutarlılığı)]
        public List<StatusCount> GetStatusCounts(DateTime? from = null, DateTime? to = null)
        {
            try
            {
                var counts = Enum.GetValues<TicketStatus>().ToDictionary(s => s, _ => 0);

                using var connection = DbConnectionHelper.CreateConnection();
                using var command = connection.CreateCommand();
                command.CommandText = @"SELECT Status, COUNT(*) AS Cnt FROM ServiceTickets t
                                        WHERE (@from IS NULL OR t.ReceivedDate >= @from)
                                          AND (@to IS NULL OR t.ReceivedDate < @to)
                                        GROUP BY Status;";
                command.AddParam("@from", from.HasValue ? DbConnectionHelper.ToDbDate(from.Value.Date) : null);
                command.AddParam("@to", to.HasValue ? DbConnectionHelper.ToDbDate(to.Value.Date.AddDays(1)) : null);
                using var reader = command.ExecuteReader();

                // [BÖLÜM: GetStatusCounts > Okuma döngüsü]
                // [AMAÇ: Metin durumları enum'a çevirip sayıları sözlüğe yazar]
                while (reader.Read())
                {
                    if (Enum.TryParse<TicketStatus>(reader.GetStringOrEmpty("Status"), out var status))
                        counts[status] = reader.GetInt("Cnt");
                }

                return counts.Select(kv => new StatusCount { Status = kv.Key, Count = kv.Value }).ToList();
            }
            catch (Exception ex)
            {
                throw new DataAccessException("Status summary could not be loaded.", ex);
            }
        }

        // [BÖLÜM: ReportRepository > GetMonthlyRevenue]
        // [AMAÇ: Son N ayın (içinde bulunulan ay dahil) aylık gelirini döndürür (bar grafik)]
        // [İÇERİK: strftime('%Y-%m') ile gruplama; geliri olmayan aylar 0 ile doldurulur, eskiden yeniye sıralı]
        public List<MonthlyRevenue> GetMonthlyRevenue(int months)
        {
            if (months <= 0)
                months = 6;
            try
            {
                var firstMonth = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1).AddMonths(-(months - 1));

                // [BÖLÜM: GetMonthlyRevenue > Boş ay listesi]
                // [AMAÇ: Her ay için sıfır değerli satır hazırlar]
                var result = new List<MonthlyRevenue>();
                for (int i = 0; i < months; i++)
                {
                    var m = firstMonth.AddMonths(i);
                    result.Add(new MonthlyRevenue { Year = m.Year, Month = m.Month });
                }

                using var connection = DbConnectionHelper.CreateConnection();
                using var command = connection.CreateCommand();
                command.CommandText = $@"SELECT strftime('%Y', t.CompletedDate) AS Y, strftime('%m', t.CompletedDate) AS M,
                                                COUNT(*) AS Cnt, SUM(t.LaborCost) AS Labor, SUM({PartsSubquery}) AS Parts
                                         FROM ServiceTickets t
                                         WHERE t.Status IN ('Completed', 'Delivered') AND t.CompletedDate >= @from
                                         GROUP BY Y, M;";
                command.AddParam("@from", DbConnectionHelper.ToDbDate(firstMonth));
                using var reader = command.ExecuteReader();

                // [BÖLÜM: GetMonthlyRevenue > Okuma döngüsü]
                // [AMAÇ: Sorgu sonuçlarını hazırlanan ay satırlarına yerleştirir]
                while (reader.Read())
                {
                    int year = int.Parse(reader.GetStringOrEmpty("Y"));
                    int month = int.Parse(reader.GetStringOrEmpty("M"));
                    var row = result.FirstOrDefault(r => r.Year == year && r.Month == month);
                    if (row == null)
                        continue;
                    row.TicketCount = reader.GetInt("Cnt");
                    row.LaborTotal = reader.GetMoney("Labor");
                    row.PartsTotal = reader.GetMoney("Parts");
                }
                return result;
            }
            catch (Exception ex)
            {
                throw new DataAccessException("Monthly revenue could not be loaded.", ex);
            }
        }

        // [BÖLÜM: ReportRepository > GetTechnicianPerformance]
        // [AMAÇ: Her teknisyen için atanan/tamamlanan/açık fiş sayısı, gelir ve ortalama onarım süresi]
        // [İÇERİK: Tarih aralığı ReceivedDate'e göre; LEFT JOIN sayesinde fişi olmayan teknisyen de 0 ile listelenir]
        public List<TechnicianPerformance> GetTechnicianPerformance(DateTime from, DateTime to)
        {
            try
            {
                var list = new List<TechnicianPerformance>();
                using var connection = DbConnectionHelper.CreateConnection();
                using var command = connection.CreateCommand();
                command.CommandText = $@"SELECT u.Id, u.FullName,
                                                COUNT(t.Id) AS Assigned,
                                                SUM(CASE WHEN t.Status IN ('Completed', 'Delivered') THEN 1 ELSE 0 END) AS Completed,
                                                SUM(CASE WHEN t.Status IN ('Received', 'Diagnosing', 'WaitingForParts', 'InRepair') THEN 1 ELSE 0 END) AS OpenCnt,
                                                SUM(CASE WHEN t.Status IN ('Completed', 'Delivered') THEN t.LaborCost + {PartsSubquery} ELSE 0 END) AS Revenue,
                                                AVG(CASE WHEN t.CompletedDate IS NOT NULL
                                                         THEN julianday(t.CompletedDate) - julianday(t.ReceivedDate) END) AS AvgDays
                                         FROM Users u
                                         LEFT JOIN ServiceTickets t ON t.TechnicianId = u.Id
                                                                   AND t.ReceivedDate >= @from AND t.ReceivedDate < @to
                                         WHERE u.Role = 'Technician'
                                         GROUP BY u.Id, u.FullName
                                         ORDER BY Revenue DESC, u.FullName;";
                command.AddParam("@from", DbConnectionHelper.ToDbDate(from.Date));
                command.AddParam("@to", DbConnectionHelper.ToDbDate(to.Date.AddDays(1)));
                using var reader = command.ExecuteReader();

                // [BÖLÜM: GetTechnicianPerformance > Okuma döngüsü]
                // [AMAÇ: Her satırı TechnicianPerformance nesnesine çevirir]
                while (reader.Read())
                {
                    int avgOrdinal = reader.GetOrdinal("AvgDays");
                    list.Add(new TechnicianPerformance
                    {
                        TechnicianId = reader.GetInt("Id"),
                        TechnicianName = reader.GetStringOrEmpty("FullName"),
                        AssignedCount = reader.GetInt("Assigned"),
                        CompletedCount = reader.GetInt("Completed"),
                        OpenCount = reader.GetInt("OpenCnt"),
                        Revenue = reader.GetMoney("Revenue"),
                        AverageRepairDays = reader.IsDBNull(avgOrdinal) ? 0 : Math.Round(reader.GetDouble(avgOrdinal), 1)
                    });
                }
                return list;
            }
            catch (Exception ex)
            {
                throw new DataAccessException("Technician performance could not be loaded.", ex);
            }
        }

        // [BÖLÜM: ReportRepository > GetRevenueBetween]
        // [AMAÇ: İki tarih arasında (gün bazında dahil) tamamlanan fişlerin toplam geliri]
        public decimal GetRevenueBetween(DateTime from, DateTime to)
        {
            try
            {
                using var connection = DbConnectionHelper.CreateConnection();
                return RevenueBetween(connection, from.Date, to.Date.AddDays(1));
            }
            catch (Exception ex)
            {
                throw new DataAccessException("Revenue could not be calculated.", ex);
            }
        }

        // [BÖLÜM: ReportRepository > GetDashboardStats]
        // [AMAÇ: Dashboard KPI kartları için tek bağlantıda özet sayıları toplar]
        // [İÇERİK: Müşteri/cihaz sayısı, açık fiş, bu ay tamamlanan, bu ay gelir, düşük stoklu parça sayısı]
        public DashboardStats GetDashboardStats()
        {
            try
            {
                var monthStart = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
                using var connection = DbConnectionHelper.CreateConnection();
                return new DashboardStats
                {
                    TotalCustomers = Scalar(connection, "SELECT COUNT(*) FROM Customers;"),
                    TotalDevices = Scalar(connection, "SELECT COUNT(*) FROM Devices;"),
                    OpenTickets = Scalar(connection,
                        "SELECT COUNT(*) FROM ServiceTickets WHERE Status IN ('Received', 'Diagnosing', 'WaitingForParts', 'InRepair');"),
                    CompletedThisMonth = Scalar(connection,
                        "SELECT COUNT(*) FROM ServiceTickets WHERE Status IN ('Completed', 'Delivered') AND CompletedDate >= @from;",
                        cmd => cmd.AddParam("@from", DbConnectionHelper.ToDbDate(monthStart))),
                    RevenueThisMonth = RevenueBetween(connection, monthStart, monthStart.AddMonths(1)),
                    LowStockParts = Scalar(connection, "SELECT COUNT(*) FROM Parts WHERE StockQuantity <= MinStock;")
                };
            }
            catch (Exception ex)
            {
                throw new DataAccessException("Dashboard statistics could not be loaded.", ex);
            }
        }

        // [BÖLÜM: ReportRepository > RevenueBetween (yardımcı)]
        // [AMAÇ: [fromInclusive, toExclusive) aralığında tamamlanan fişlerin gelirini hesaplar]
        private static decimal RevenueBetween(SqliteConnection connection, DateTime fromInclusive, DateTime toExclusive)
        {
            using var command = connection.CreateCommand();
            command.CommandText = $@"SELECT IFNULL(SUM(t.LaborCost + {PartsSubquery}), 0)
                                     FROM ServiceTickets t
                                     WHERE t.Status IN ('Completed', 'Delivered')
                                       AND t.CompletedDate >= @from AND t.CompletedDate < @to;";
            command.AddParam("@from", DbConnectionHelper.ToDbDate(fromInclusive));
            command.AddParam("@to", DbConnectionHelper.ToDbDate(toExclusive));
            return Math.Round(Convert.ToDecimal(command.ExecuteScalar()), 2);
        }

        // [BÖLÜM: ReportRepository > Scalar (yardımcı)]
        // [AMAÇ: Tek sayı döndüren COUNT sorgularını çalıştırır]
        private static int Scalar(SqliteConnection connection, string sql, Action<SqliteCommand>? addParams = null)
        {
            using var command = connection.CreateCommand();
            command.CommandText = sql;
            addParams?.Invoke(command);
            return Convert.ToInt32(command.ExecuteScalar());
        }
    }
}
