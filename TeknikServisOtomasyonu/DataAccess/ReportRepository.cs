// [DOSYA: ReportRepository.cs] [KATMAN: DataAccess]
// [AÇIKLAMA: Rapor ve dashboard için salt-okunur toplama (aggregate) sorgularını yapan sınıf]

using Microsoft.Data.Sqlite;
using TeknikServisOtomasyonu.Entities;

namespace TeknikServisOtomasyonu.DataAccess
{
    // [BÖLÜM: DataAccess > ReportRepository]
    // [AMAÇ: Durum özeti, aylık gelir ve dashboard KPI sorguları]
    // [İÇERİK: Gelir = Completed/Delivered fişlerin LaborCost toplamı; tarih filtresi CompletedDate üzerinden.
    //          IRepository uygulamaz çünkü kayıt ekleme/silme yapmaz (yalnız okuma)]
    public class ReportRepository
    {
        // [BÖLÜM: DataAccess > ReportRepository > GetStatusCounts]
        // [AMAÇ: Her durum için fiş sayısını döndürür; tarih verilirse ReceivedDate'e göre filtreler]
        // [İÇERİK: Hiç fişi olmayan durumlar da 0 ile listeye eklenir (rapor tutarlılığı)]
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

                // [BÖLÜM: DataAccess > ReportRepository > GetStatusCounts > Okuma döngüsü]
                // [AMAÇ: Metin durumları enum'a çevirip sayıları sözlüğe yazar]
                // [İÇERİK: Tanınmayan durum metni yok sayılır]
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

        // [BÖLÜM: DataAccess > ReportRepository > GetMonthlyRevenue]
        // [AMAÇ: Verilen tarih aralığındaki her ay için tamamlanan fiş sayısı ve gelir]
        // [İÇERİK: strftime('%Y'/'%m') ile gruplama; geliri olmayan aylar 0 ile doldurulur, eskiden yeniye sıralı]
        public List<MonthlyRevenue> GetMonthlyRevenue(DateTime from, DateTime to)
        {
            try
            {
                // [BÖLÜM: DataAccess > ReportRepository > GetMonthlyRevenue > Boş ay listesi]
                // [AMAÇ: Aralıktaki her ay için sıfır değerli satır hazırlar]
                // [İÇERİK: İlk ayın 1'inden son ayın 1'ine kadar ay ay ilerler]
                var result = new List<MonthlyRevenue>();
                var month = new DateTime(from.Year, from.Month, 1);
                var lastMonth = new DateTime(to.Year, to.Month, 1);
                while (month <= lastMonth)
                {
                    result.Add(new MonthlyRevenue { Year = month.Year, Month = month.Month });
                    month = month.AddMonths(1);
                }

                using var connection = DbConnectionHelper.CreateConnection();
                using var command = connection.CreateCommand();
                command.CommandText = @"SELECT strftime('%Y', t.CompletedDate) AS Y, strftime('%m', t.CompletedDate) AS M,
                                               COUNT(*) AS Cnt, SUM(t.LaborCost) AS Revenue
                                        FROM ServiceTickets t
                                        WHERE t.Status IN ('Completed', 'Delivered')
                                          AND t.CompletedDate >= @from AND t.CompletedDate < @to
                                        GROUP BY Y, M;";
                command.AddParam("@from", DbConnectionHelper.ToDbDate(from.Date));
                command.AddParam("@to", DbConnectionHelper.ToDbDate(to.Date.AddDays(1)));
                using var reader = command.ExecuteReader();

                // [BÖLÜM: DataAccess > ReportRepository > GetMonthlyRevenue > Okuma döngüsü]
                // [AMAÇ: Sorgu sonuçlarını hazırlanan ay satırlarına yerleştirir]
                // [İÇERİK: Yıl/ay eşleşmeyen satır atlanır]
                while (reader.Read())
                {
                    int year = int.Parse(reader.GetStringOrEmpty("Y"));
                    int monthNo = int.Parse(reader.GetStringOrEmpty("M"));
                    var row = result.FirstOrDefault(r => r.Year == year && r.Month == monthNo);
                    if (row == null)
                        continue;
                    row.TicketCount = reader.GetInt("Cnt");
                    row.Total = reader.GetMoney("Revenue");
                }
                return result;
            }
            catch (Exception ex)
            {
                throw new DataAccessException("Monthly revenue could not be loaded.", ex);
            }
        }

        // [BÖLÜM: DataAccess > ReportRepository > GetRevenueBetween]
        // [AMAÇ: İki tarih arasında (gün bazında dahil) tamamlanan fişlerin toplam geliri]
        // [İÇERİK: RevenueBetween yardımcısını yeni bir bağlantıyla çağırır]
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

        // [BÖLÜM: DataAccess > ReportRepository > GetDashboardStats]
        // [AMAÇ: Dashboard KPI kartları için tek bağlantıda özet sayıları toplar]
        // [İÇERİK: Açık fiş, bu ay tamamlanan, bu ay gelir, toplam gelir, müşteri sayısı]
        public DashboardStats GetDashboardStats()
        {
            try
            {
                var monthStart = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
                using var connection = DbConnectionHelper.CreateConnection();
                return new DashboardStats
                {
                    OpenTickets = Scalar(connection,
                        "SELECT COUNT(*) FROM ServiceTickets WHERE Status IN ('Received', 'InRepair');"),
                    CompletedThisMonth = Scalar(connection,
                        "SELECT COUNT(*) FROM ServiceTickets WHERE Status IN ('Completed', 'Delivered') AND CompletedDate >= @from;",
                        cmd => cmd.AddParam("@from", DbConnectionHelper.ToDbDate(monthStart))),
                    RevenueThisMonth = RevenueBetween(connection, monthStart, monthStart.AddMonths(1)),
                    TotalRevenue = RevenueBetween(connection, new DateTime(2000, 1, 1), DateTime.Today.AddYears(100)),
                    TotalCustomers = Scalar(connection, "SELECT COUNT(*) FROM Customers;")
                };
            }
            catch (Exception ex)
            {
                throw new DataAccessException("Dashboard statistics could not be loaded.", ex);
            }
        }

        // [BÖLÜM: DataAccess > ReportRepository > RevenueBetween (yardımcı)]
        // [AMAÇ: [fromInclusive, toExclusive) aralığında tamamlanan fişlerin gelirini hesaplar]
        // [İÇERİK: Parametreli SUM(LaborCost) sorgusu; sonuç 2 haneye yuvarlanır]
        private static decimal RevenueBetween(SqliteConnection connection, DateTime fromInclusive, DateTime toExclusive)
        {
            using var command = connection.CreateCommand();
            command.CommandText = @"SELECT IFNULL(SUM(t.LaborCost), 0)
                                    FROM ServiceTickets t
                                    WHERE t.Status IN ('Completed', 'Delivered')
                                      AND t.CompletedDate >= @from AND t.CompletedDate < @to;";
            command.AddParam("@from", DbConnectionHelper.ToDbDate(fromInclusive));
            command.AddParam("@to", DbConnectionHelper.ToDbDate(toExclusive));
            return Math.Round(Convert.ToDecimal(command.ExecuteScalar()), 2);
        }

        // [BÖLÜM: DataAccess > ReportRepository > Scalar (yardımcı)]
        // [AMAÇ: Tek sayı döndüren COUNT sorgularını çalıştırır]
        // [İÇERİK: İsteğe bağlı parametre ekleme temsilcisi (Action) alır]
        private static int Scalar(SqliteConnection connection, string sql, Action<SqliteCommand>? addParams = null)
        {
            using var command = connection.CreateCommand();
            command.CommandText = sql;
            addParams?.Invoke(command);
            return Convert.ToInt32(command.ExecuteScalar());
        }
    }
}
