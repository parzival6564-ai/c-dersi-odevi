// [DOSYA: TicketRepository.cs] [KATMAN: DataAccess]
// [AÇIKLAMA: ServiceTickets (servis fişi) tablosu için CRUD, arama ve filtreleme işlemleri]

using Microsoft.Data.Sqlite;
using TeknikServisOtomasyonu.Entities;

namespace TeknikServisOtomasyonu.DataAccess
{
    // [BÖLÜM: DataAccess > TicketRepository]
    // [AMAÇ: Servis fişlerinin veritabanı işlemleri (IRepository<ServiceTicket> uygulaması)]
    // [İÇERİK: CRUD + GetByTechnician, GetByDateRange, GetRecent, Search;
    //          JOIN ile müşteri adı / cihaz bilgisi / teknisyen adı doldurulur]
    public class TicketRepository : IRepository<ServiceTicket>
    {
        // [BÖLÜM: DataAccess > TicketRepository > Ortak SELECT]
        // [AMAÇ: Fiş + müşteri + cihaz + teknisyen (LEFT JOIN, atanmamış olabilir) sütunları]
        // [İÇERİK: Tüm SELECT metotları bu metne WHERE/ORDER ekleyerek kullanır]
        private const string SelectSql = @"SELECT t.Id, t.DeviceId, t.TechnicianId, t.ProblemDescription,
                                                  t.Status, t.LaborCost, t.ReceivedDate, t.CompletedDate, t.CreatedAt,
                                                  c.FullName AS CustomerName,
                                                  d.Brand || ' ' || d.Model AS DeviceInfo,
                                                  IFNULL(u.FullName, '') AS TechnicianName
                                           FROM ServiceTickets t
                                           INNER JOIN Devices d   ON d.Id = t.DeviceId
                                           INNER JOIN Customers c ON c.Id = d.CustomerId
                                           LEFT JOIN Users u      ON u.Id = t.TechnicianId";

        // [BÖLÜM: DataAccess > TicketRepository > Sıralama]
        // [AMAÇ: Listeler en yeni fiş üstte olacak şekilde sıralanır]
        // [İÇERİK: Aynı gün açılan fişler Id'ye göre azalan sırada]
        private const string OrderSql = " ORDER BY t.ReceivedDate DESC, t.Id DESC";

        // [BÖLÜM: DataAccess > TicketRepository > GetAll]
        // [AMAÇ: Tüm fişleri en yeni üstte olacak şekilde getirir]
        // [İÇERİK: Admin fiş listesinin veri kaynağı]
        public List<ServiceTicket> GetAll()
        {
            try
            {
                return Query(SelectSql + OrderSql + ";");
            }
            catch (Exception ex)
            {
                throw new DataAccessException("Service tickets could not be loaded.", ex);
            }
        }

        // [BÖLÜM: DataAccess > TicketRepository > GetById]
        // [AMAÇ: Id'ye göre tek fişi getirir; yoksa null]
        // [İÇERİK: Parametreli WHERE t.Id = @id sorgusu]
        public ServiceTicket? GetById(int id)
        {
            try
            {
                return Query(SelectSql + " WHERE t.Id = @id;", cmd => cmd.AddParam("@id", id)).FirstOrDefault();
            }
            catch (Exception ex)
            {
                throw new DataAccessException($"Service ticket #{id} could not be loaded.", ex);
            }
        }

        // [BÖLÜM: DataAccess > TicketRepository > GetByTechnician]
        // [AMAÇ: Teknisyene atanmış fişleri getirir]
        // [İÇERİK: Technician rolü yalnız kendi fişlerini görür]
        public List<ServiceTicket> GetByTechnician(int technicianId)
        {
            try
            {
                return Query(SelectSql + " WHERE t.TechnicianId = @techId" + OrderSql + ";",
                    cmd => cmd.AddParam("@techId", technicianId));
            }
            catch (Exception ex)
            {
                throw new DataAccessException("Technician tickets could not be loaded.", ex);
            }
        }

        // [BÖLÜM: DataAccess > TicketRepository > GetByDateRange]
        // [AMAÇ: Kabul tarihi (ReceivedDate) verilen gün aralığında olan fişleri getirir]
        // [İÇERİK: from gün başından, to gün sonuna kadar dahil (to + 1 gün, hariç)]
        public List<ServiceTicket> GetByDateRange(DateTime from, DateTime to)
        {
            try
            {
                return Query(SelectSql + " WHERE t.ReceivedDate >= @from AND t.ReceivedDate < @to" + OrderSql + ";",
                    cmd =>
                    {
                        cmd.AddParam("@from", DbConnectionHelper.ToDbDate(from.Date));
                        cmd.AddParam("@to", DbConnectionHelper.ToDbDate(to.Date.AddDays(1)));
                    });
            }
            catch (Exception ex)
            {
                throw new DataAccessException("Tickets could not be loaded by date range.", ex);
            }
        }

        // [BÖLÜM: DataAccess > TicketRepository > GetRecent]
        // [AMAÇ: Dashboard "Recent Tickets" listesi için en son açılan N fişi getirir]
        // [İÇERİK: LIMIT parametresi ile satır sayısı sınırlanır]
        public List<ServiceTicket> GetRecent(int count)
        {
            try
            {
                return Query(SelectSql + OrderSql + " LIMIT @count;", cmd => cmd.AddParam("@count", count));
            }
            catch (Exception ex)
            {
                throw new DataAccessException("Recent tickets could not be loaded.", ex);
            }
        }

        // [BÖLÜM: DataAccess > TicketRepository > Search]
        // [AMAÇ: Fiş no, arıza, müşteri, cihaz veya teknisyen adına göre arama; boş metin = tümü]
        // [İÇERİK: LIKE '%terim%' parametreli sorgu; "#12" gibi fiş no da aranabilir]
        public List<ServiceTicket> Search(string term)
        {
            if (string.IsNullOrWhiteSpace(term))
                return GetAll();
            try
            {
                return Query(SelectSql + @" WHERE CAST(t.Id AS TEXT) = @exact OR t.ProblemDescription LIKE @term
                                               OR c.FullName LIKE @term OR (d.Brand || ' ' || d.Model) LIKE @term
                                               OR IFNULL(u.FullName, '') LIKE @term" + OrderSql + ";",
                    cmd =>
                    {
                        cmd.AddParam("@exact", term.Trim().TrimStart('#'));
                        cmd.AddParam("@term", $"%{term.Trim()}%");
                    });
            }
            catch (Exception ex)
            {
                throw new DataAccessException("Ticket search failed.", ex);
            }
        }

        // [BÖLÜM: DataAccess > TicketRepository > Add]
        // [AMAÇ: Yeni servis fişi açar (CREATE)]
        // [İÇERİK: Parametreli INSERT; oluşan Id last_insert_rowid() ile alınır]
        public int Add(ServiceTicket entity)
        {
            try
            {
                using var connection = DbConnectionHelper.CreateConnection();
                using var command = connection.CreateCommand();
                command.CommandText = @"INSERT INTO ServiceTickets (DeviceId, TechnicianId, ProblemDescription, Status,
                                                                    LaborCost, ReceivedDate, CompletedDate, CreatedAt)
                                        VALUES (@deviceId, @techId, @problem, @status,
                                                @labor, @received, @completed, @createdAt);
                                        SELECT last_insert_rowid();";
                AddTicketParams(command, entity);
                command.AddParam("@createdAt", DbConnectionHelper.ToDbDate(entity.CreatedAt));
                entity.Id = Convert.ToInt32(command.ExecuteScalar());
                return entity.Id;
            }
            catch (Exception ex) when (DbConnectionHelper.IsConstraintViolation(ex))
            {
                throw new DataAccessException("Ticket could not be created: device/technician does not exist or values are invalid.", ex);
            }
            catch (Exception ex)
            {
                throw new DataAccessException("Ticket could not be created.", ex);
            }
        }

        // [BÖLÜM: DataAccess > TicketRepository > Update]
        // [AMAÇ: Fişin alanlarını günceller (UPDATE)]
        // [İÇERİK: Durum geçiş kuralı ve CompletedDate ataması Business katmanında (TicketManager) yapılır]
        public bool Update(ServiceTicket entity)
        {
            try
            {
                using var connection = DbConnectionHelper.CreateConnection();
                using var command = connection.CreateCommand();
                command.CommandText = @"UPDATE ServiceTickets SET DeviceId = @deviceId, TechnicianId = @techId,
                                               ProblemDescription = @problem, Status = @status,
                                               LaborCost = @labor, ReceivedDate = @received, CompletedDate = @completed
                                        WHERE Id = @id;";
                AddTicketParams(command, entity);
                command.AddParam("@id", entity.Id);
                return command.ExecuteNonQuery() > 0;
            }
            catch (Exception ex) when (DbConnectionHelper.IsConstraintViolation(ex))
            {
                throw new DataAccessException("Ticket could not be updated: device/technician does not exist or values are invalid.", ex);
            }
            catch (Exception ex)
            {
                throw new DataAccessException($"Ticket #{entity.Id} could not be updated.", ex);
            }
        }

        // [BÖLÜM: DataAccess > TicketRepository > Delete]
        // [AMAÇ: Fişi siler (DELETE) - transaction örneği]
        // [İÇERİK: Silme transaction içinde yapılır; tam 1 satır silinmezse veya hata olursa Rollback ile geri alınır
        //          ("ya hep ya hiç" / atomiklik ilkesi)]
        public bool Delete(int id)
        {
            using var connection = DbConnectionHelper.CreateConnection();
            using var transaction = connection.BeginTransaction();
            try
            {
                int affected;
                using (var delete = connection.CreateCommand())
                {
                    delete.Transaction = transaction;
                    delete.CommandText = "DELETE FROM ServiceTickets WHERE Id = @id;";
                    delete.AddParam("@id", id);
                    affected = delete.ExecuteNonQuery();
                }

                // [BÖLÜM: DataAccess > TicketRepository > Delete > Onay]
                // [AMAÇ: Tam olarak 1 satır silindiyse Commit, aksi halde Rollback]
                // [İÇERİK: Beklenmeyen sonuçta veritabanı değişmeden kalır]
                if (affected == 1)
                {
                    transaction.Commit();
                    return true;
                }
                transaction.Rollback();
                return false;
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                throw new DataAccessException($"Ticket #{id} could not be deleted.", ex);
            }
        }

        // [BÖLÜM: DataAccess > TicketRepository > AddTicketParams (yardımcı)]
        // [AMAÇ: INSERT/UPDATE ortak parametreleri (enum -> metin, tarih -> ISO, decimal -> REAL, null -> DBNull)]
        // [İÇERİK: Add ve Update aynı parametre adlarını kullanır]
        private static void AddTicketParams(SqliteCommand command, ServiceTicket entity)
        {
            command.AddParam("@deviceId", entity.DeviceId);
            command.AddParam("@techId", entity.TechnicianId);
            command.AddParam("@problem", entity.ProblemDescription);
            command.AddParam("@status", entity.Status.ToString());
            command.AddParam("@labor", DbConnectionHelper.ToDbMoney(entity.LaborCost));
            command.AddParam("@received", DbConnectionHelper.ToDbDate(entity.ReceivedDate));
            command.AddParam("@completed", DbConnectionHelper.ToDbDate(entity.CompletedDate));
        }

        // [BÖLÜM: DataAccess > TicketRepository > Query (yardımcı)]
        // [AMAÇ: SELECT çalıştırıp satırları ServiceTicket nesnelerine dönüştürür]
        // [İÇERİK: İsteğe bağlı parametre temsilcisi (Action<SqliteCommand>) alır]
        private static List<ServiceTicket> Query(string sql, Action<SqliteCommand>? addParams = null)
        {
            var list = new List<ServiceTicket>();
            using var connection = DbConnectionHelper.CreateConnection();
            using var command = connection.CreateCommand();
            command.CommandText = sql;
            addParams?.Invoke(command);
            using var reader = command.ExecuteReader();
            while (reader.Read())
                list.Add(Map(reader));
            return list;
        }

        // [BÖLÜM: DataAccess > TicketRepository > Map]
        // [AMAÇ: Veri satırını ServiceTicket nesnesine eşler]
        // [İÇERİK: Status metni enum'a çevrilir; tanınmazsa Received kabul edilir]
        private static ServiceTicket Map(SqliteDataReader reader)
        {
            return new ServiceTicket
            {
                Id = reader.GetInt("Id"),
                DeviceId = reader.GetInt("DeviceId"),
                TechnicianId = reader.GetNullableInt("TechnicianId"),
                ProblemDescription = reader.GetStringOrEmpty("ProblemDescription"),
                Status = Enum.TryParse<TicketStatus>(reader.GetStringOrEmpty("Status"), out var s) ? s : TicketStatus.Received,
                LaborCost = reader.GetMoney("LaborCost"),
                ReceivedDate = reader.GetDate("ReceivedDate"),
                CompletedDate = reader.GetNullableDate("CompletedDate"),
                CreatedAt = reader.GetDate("CreatedAt"),
                CustomerName = reader.GetStringOrEmpty("CustomerName"),
                DeviceInfo = reader.GetStringOrEmpty("DeviceInfo"),
                TechnicianName = reader.GetStringOrEmpty("TechnicianName")
            };
        }
    }
}
