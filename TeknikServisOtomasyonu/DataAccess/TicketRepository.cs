// [DOSYA: TicketRepository.cs] [KATMAN: DataAccess]
// [AÇIKLAMA: ServiceTickets (servis fişi) tablosu için CRUD, filtreleme ve durum güncelleme işlemleri]

using Microsoft.Data.Sqlite;
using TeknikServisOtomasyonu.Entities;

namespace TeknikServisOtomasyonu.DataAccess
{
    // [BÖLÜM: DataAccess > TicketRepository]
    // [AMAÇ: Servis fişlerinin veritabanı işlemleri (IRepository<ServiceTicket> uygulaması)]
    // [İÇERİK: CRUD + GetByTechnician, GetByStatus, GetByDateRange, GetCompletedBetween, GetRecent, Search, UpdateStatus;
    //          JOIN ile müşteri adı / cihaz bilgisi / teknisyen adı ve parça toplamı doldurulur]
    public class TicketRepository : IRepository<ServiceTicket>
    {
        // [BÖLÜM: TicketRepository > Bağımlılık]
        // [AMAÇ: GetById'de fişin kullanılan parçalarını yüklemek için]
        private readonly UsedPartRepository _usedPartRepository = new UsedPartRepository();

        // [BÖLÜM: TicketRepository > Ortak SELECT]
        // [AMAÇ: Fiş + müşteri + cihaz + teknisyen (LEFT JOIN, atanmamış olabilir) + parça toplamı (alt sorgu)]
        private const string SelectSql = @"SELECT t.Id, t.DeviceId, t.TechnicianId, t.ProblemDescription, t.Diagnosis,
                                                  t.Status, t.Priority, t.LaborCost, t.ReceivedDate, t.EstimatedDate,
                                                  t.CompletedDate, t.CreatedAt,
                                                  c.FullName AS CustomerName,
                                                  d.Brand || ' ' || d.Model AS DeviceInfo,
                                                  IFNULL(u.FullName, '') AS TechnicianName,
                                                  IFNULL((SELECT SUM(up.Quantity * up.UnitPrice) FROM UsedParts up
                                                          WHERE up.TicketId = t.Id), 0) AS PartsTotal
                                           FROM ServiceTickets t
                                           INNER JOIN Devices d   ON d.Id = t.DeviceId
                                           INNER JOIN Customers c ON c.Id = d.CustomerId
                                           LEFT JOIN Users u      ON u.Id = t.TechnicianId";

        // [BÖLÜM: TicketRepository > Sıralama]
        // [AMAÇ: Listeler en yeni fiş üstte olacak şekilde sıralanır]
        private const string OrderSql = " ORDER BY t.ReceivedDate DESC, t.Id DESC";

        // [BÖLÜM: TicketRepository > GetAll]
        // [AMAÇ: Tüm fişleri getirir (UsedParts listesi yüklenmez, PartsTotal SQL ile hesaplanır)]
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

        // [BÖLÜM: TicketRepository > GetById]
        // [AMAÇ: Id'ye göre tek fişi kullanılan parçalarıyla birlikte getirir; yoksa null]
        public ServiceTicket? GetById(int id)
        {
            try
            {
                var ticket = Query(SelectSql + " WHERE t.Id = @id;", cmd => cmd.AddParam("@id", id)).FirstOrDefault();
                if (ticket != null)
                    ticket.UsedParts = _usedPartRepository.GetByTicket(id);
                return ticket;
            }
            catch (Exception ex)
            {
                throw new DataAccessException($"Service ticket #{id} could not be loaded.", ex);
            }
        }

        // [BÖLÜM: TicketRepository > GetByTechnician]
        // [AMAÇ: Teknisyene atanmış fişleri getirir (Technician rolü yalnız kendi fişlerini görür)]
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

        // [BÖLÜM: TicketRepository > GetByStatus]
        // [AMAÇ: Belirli durumdaki fişleri getirir]
        public List<ServiceTicket> GetByStatus(TicketStatus status)
        {
            try
            {
                return Query(SelectSql + " WHERE t.Status = @status" + OrderSql + ";",
                    cmd => cmd.AddParam("@status", status.ToString()));
            }
            catch (Exception ex)
            {
                throw new DataAccessException("Tickets could not be loaded by status.", ex);
            }
        }

        // [BÖLÜM: TicketRepository > GetByDateRange]
        // [AMAÇ: Teslim alınma tarihi (ReceivedDate) verilen gün aralığında olan fişleri getirir]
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

        // [BÖLÜM: TicketRepository > GetCompletedBetween]
        // [AMAÇ: Gelir raporu için: Completed/Delivered olup CompletedDate'i aralıkta olan fişler]
        public List<ServiceTicket> GetCompletedBetween(DateTime from, DateTime to)
        {
            try
            {
                return Query(SelectSql + @" WHERE t.Status IN ('Completed', 'Delivered')
                                              AND t.CompletedDate >= @from AND t.CompletedDate < @to
                                            ORDER BY t.CompletedDate DESC;",
                    cmd =>
                    {
                        cmd.AddParam("@from", DbConnectionHelper.ToDbDate(from.Date));
                        cmd.AddParam("@to", DbConnectionHelper.ToDbDate(to.Date.AddDays(1)));
                    });
            }
            catch (Exception ex)
            {
                throw new DataAccessException("Completed tickets could not be loaded.", ex);
            }
        }

        // [BÖLÜM: TicketRepository > GetRecent]
        // [AMAÇ: Dashboard ListView'i için en son açılan N fişi getirir]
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

        // [BÖLÜM: TicketRepository > Search]
        // [AMAÇ: Fiş no, arıza, müşteri, cihaz veya teknisyen adına göre arama; boş metin = tümü]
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

        // [BÖLÜM: TicketRepository > Add]
        // [AMAÇ: Yeni servis fişi açar (CREATE); parçalar ayrıca UsedPartRepository ile eklenir]
        public int Add(ServiceTicket entity)
        {
            try
            {
                using var connection = DbConnectionHelper.CreateConnection();
                using var command = connection.CreateCommand();
                command.CommandText = @"INSERT INTO ServiceTickets (DeviceId, TechnicianId, ProblemDescription, Diagnosis, Status,
                                                                    Priority, LaborCost, ReceivedDate, EstimatedDate, CompletedDate, CreatedAt)
                                        VALUES (@deviceId, @techId, @problem, @diagnosis, @status,
                                                @priority, @labor, @received, @estimated, @completed, @createdAt);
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

        // [BÖLÜM: TicketRepository > Update]
        // [AMAÇ: Fişin tüm alanlarını günceller (UPDATE); durum geçiş kuralları Business katmanında denetlenir]
        public bool Update(ServiceTicket entity)
        {
            try
            {
                using var connection = DbConnectionHelper.CreateConnection();
                using var command = connection.CreateCommand();
                command.CommandText = @"UPDATE ServiceTickets SET DeviceId = @deviceId, TechnicianId = @techId,
                                               ProblemDescription = @problem, Diagnosis = @diagnosis, Status = @status,
                                               Priority = @priority, LaborCost = @labor, ReceivedDate = @received,
                                               EstimatedDate = @estimated, CompletedDate = @completed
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

        // [BÖLÜM: TicketRepository > UpdateStatus]
        // [AMAÇ: Yalnız durum alanını günceller; Completed/Delivered'da CompletedDate otomatik doldurulur]
        // [İÇERİK: CompletedDate zaten doluysa korunur (COALESCE); diğer durumlarda NULL'lanır]
        public bool UpdateStatus(int ticketId, TicketStatus newStatus)
        {
            try
            {
                using var connection = DbConnectionHelper.CreateConnection();
                using var command = connection.CreateCommand();
                command.CommandText = @"UPDATE ServiceTickets
                                        SET Status = @status,
                                            CompletedDate = CASE WHEN @status IN ('Completed', 'Delivered')
                                                                 THEN COALESCE(CompletedDate, @now)
                                                                 ELSE NULL END
                                        WHERE Id = @id;";
                command.AddParam("@status", newStatus.ToString());
                command.AddParam("@now", DbConnectionHelper.ToDbDate(DateTime.Now));
                command.AddParam("@id", ticketId);
                return command.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                throw new DataAccessException($"Status of ticket #{ticketId} could not be updated.", ex);
            }
        }

        // [BÖLÜM: TicketRepository > Delete]
        // [AMAÇ: Fişi siler; kullanılan parçalar CASCADE ile silinmeden önce stoğa iade edilir (TEK TRANSACTION)]
        public bool Delete(int id)
        {
            using var connection = DbConnectionHelper.CreateConnection();
            using var transaction = connection.BeginTransaction();
            try
            {
                // [BÖLÜM: Delete > Stok iadesi]
                // [AMAÇ: Fişte kullanılan her parçanın adedi stoğa geri eklenir]
                using (var restore = connection.CreateCommand())
                {
                    restore.Transaction = transaction;
                    restore.CommandText = @"UPDATE Parts
                                            SET StockQuantity = StockQuantity +
                                                (SELECT SUM(up.Quantity) FROM UsedParts up WHERE up.PartId = Parts.Id AND up.TicketId = @id)
                                            WHERE Id IN (SELECT PartId FROM UsedParts WHERE TicketId = @id);";
                    restore.AddParam("@id", id);
                    restore.ExecuteNonQuery();
                }

                // [BÖLÜM: Delete > Fiş silme]
                // [AMAÇ: Fiş silinir; UsedParts satırları FK ON DELETE CASCADE ile otomatik silinir]
                int affected;
                using (var delete = connection.CreateCommand())
                {
                    delete.Transaction = transaction;
                    delete.CommandText = "DELETE FROM ServiceTickets WHERE Id = @id;";
                    delete.AddParam("@id", id);
                    affected = delete.ExecuteNonQuery();
                }

                transaction.Commit();
                return affected > 0;
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                throw new DataAccessException($"Ticket #{id} could not be deleted.", ex);
            }
        }

        // [BÖLÜM: TicketRepository > AddTicketParams (yardımcı)]
        // [AMAÇ: INSERT/UPDATE ortak parametreleri (enum -> metin, tarih -> ISO, decimal -> REAL, null -> DBNull)]
        private static void AddTicketParams(SqliteCommand command, ServiceTicket entity)
        {
            command.AddParam("@deviceId", entity.DeviceId);
            command.AddParam("@techId", entity.TechnicianId);
            command.AddParam("@problem", entity.ProblemDescription);
            command.AddParam("@diagnosis", DbConnectionHelper.ToDbText(entity.Diagnosis));
            command.AddParam("@status", entity.Status.ToString());
            command.AddParam("@priority", entity.Priority.ToString());
            command.AddParam("@labor", DbConnectionHelper.ToDbMoney(entity.LaborCost));
            command.AddParam("@received", DbConnectionHelper.ToDbDate(entity.ReceivedDate));
            command.AddParam("@estimated", DbConnectionHelper.ToDbDate(entity.EstimatedDate));
            command.AddParam("@completed", DbConnectionHelper.ToDbDate(entity.CompletedDate));
        }

        // [BÖLÜM: TicketRepository > Query (yardımcı)]
        // [AMAÇ: SELECT çalıştırıp satırları ServiceTicket nesnelerine dönüştürür]
        private static List<ServiceTicket> Query(string sql, Action<SqliteCommand>? addParams = null)
        {
            var list = new List<ServiceTicket>();
            using var connection = DbConnectionHelper.CreateConnection();
            using var command = connection.CreateCommand();
            command.CommandText = sql;
            addParams?.Invoke(command);
            using var reader = command.ExecuteReader();

            // [BÖLÜM: Query > Okuma döngüsü]
            // [AMAÇ: Her satırı Map ile nesneye çevirip listeye ekler]
            while (reader.Read())
                list.Add(Map(reader));
            return list;
        }

        // [BÖLÜM: TicketRepository > Map]
        // [AMAÇ: Veri satırını ServiceTicket nesnesine eşler; Status/Priority metinleri enum'a çevrilir]
        private static ServiceTicket Map(SqliteDataReader reader)
        {
            return new ServiceTicket
            {
                Id = reader.GetInt("Id"),
                DeviceId = reader.GetInt("DeviceId"),
                TechnicianId = reader.GetNullableInt("TechnicianId"),
                ProblemDescription = reader.GetStringOrEmpty("ProblemDescription"),
                Diagnosis = reader.GetNullableString("Diagnosis"),
                Status = Enum.TryParse<TicketStatus>(reader.GetStringOrEmpty("Status"), out var s) ? s : TicketStatus.Received,
                Priority = Enum.TryParse<TicketPriority>(reader.GetStringOrEmpty("Priority"), out var p) ? p : TicketPriority.Normal,
                LaborCost = reader.GetMoney("LaborCost"),
                ReceivedDate = reader.GetDate("ReceivedDate"),
                EstimatedDate = reader.GetNullableDate("EstimatedDate"),
                CompletedDate = reader.GetNullableDate("CompletedDate"),
                CreatedAt = reader.GetDate("CreatedAt"),
                CustomerName = reader.GetStringOrEmpty("CustomerName"),
                DeviceInfo = reader.GetStringOrEmpty("DeviceInfo"),
                TechnicianName = reader.GetStringOrEmpty("TechnicianName"),
                PartsTotalFromDb = reader.GetMoney("PartsTotal")
            };
        }
    }
}
