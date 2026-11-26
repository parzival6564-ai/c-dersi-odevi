// [DOSYA: DeviceRepository.cs] [KATMAN: DataAccess]
// [AÇIKLAMA: Devices tablosu için CRUD, müşteriye göre listeleme ve arama işlemleri]

using Microsoft.Data.Sqlite;
using TeknikServisOtomasyonu.Entities;

namespace TeknikServisOtomasyonu.DataAccess
{
    // [BÖLÜM: DataAccess > DeviceRepository]
    // [AMAÇ: Cihaz kayıtlarının veritabanı işlemleri (IRepository<Device> uygulaması)]
    // [İÇERİK: CRUD + GetByCustomer + Search + HasTickets; DeviceType düz metin sütun olarak okunur/yazılır]
    public class DeviceRepository : IRepository<Device>
    {
        // [BÖLÜM: DataAccess > DeviceRepository > Ortak SELECT]
        // [AMAÇ: Cihaz + müşteri adı (JOIN) sütunları]
        // [İÇERİK: Tüm SELECT metotları bu metne WHERE/ORDER ekler]
        private const string SelectSql = @"SELECT d.Id, d.CustomerId, d.DeviceType, d.Brand, d.Model, d.SerialNumber,
                                                  d.UnderWarranty, d.CreatedAt, c.FullName AS CustomerName
                                           FROM Devices d
                                           INNER JOIN Customers c ON c.Id = d.CustomerId";

        // [BÖLÜM: DataAccess > DeviceRepository > GetAll]
        // [AMAÇ: Tüm cihazları müşteri adı ve markaya göre sıralı getirir]
        // [İÇERİK: Cihaz listesi ekranının veri kaynağı]
        public List<Device> GetAll()
        {
            try
            {
                return Query(SelectSql + " ORDER BY c.FullName, d.Brand, d.Model;");
            }
            catch (Exception ex)
            {
                throw new DataAccessException("Devices could not be loaded.", ex);
            }
        }

        // [BÖLÜM: DataAccess > DeviceRepository > GetById]
        // [AMAÇ: Id'ye göre tek cihaz getirir; yoksa null]
        // [İÇERİK: Parametreli WHERE d.Id = @id]
        public Device? GetById(int id)
        {
            try
            {
                return Query(SelectSql + " WHERE d.Id = @id;", cmd => cmd.AddParam("@id", id)).FirstOrDefault();
            }
            catch (Exception ex)
            {
                throw new DataAccessException($"Device #{id} could not be loaded.", ex);
            }
        }

        // [BÖLÜM: DataAccess > DeviceRepository > GetByCustomer]
        // [AMAÇ: Bir müşterinin cihazlarını getirir]
        // [İÇERİK: Fiş formundaki müşteri → cihaz ComboBox zinciri ve müşteri formundaki cihaz listesi kullanır]
        public List<Device> GetByCustomer(int customerId)
        {
            try
            {
                return Query(SelectSql + " WHERE d.CustomerId = @customerId ORDER BY d.Brand, d.Model;",
                    cmd => cmd.AddParam("@customerId", customerId));
            }
            catch (Exception ex)
            {
                throw new DataAccessException("Customer devices could not be loaded.", ex);
            }
        }

        // [BÖLÜM: DataAccess > DeviceRepository > Search]
        // [AMAÇ: Tür, marka, model, seri no veya müşteri adına göre arama; boş metin = tümü]
        // [İÇERİK: LIKE '%terim%' parametreli sorgu]
        public List<Device> Search(string term)
        {
            if (string.IsNullOrWhiteSpace(term))
                return GetAll();
            try
            {
                return Query(SelectSql + @" WHERE d.DeviceType LIKE @term OR d.Brand LIKE @term OR d.Model LIKE @term
                                               OR IFNULL(d.SerialNumber, '') LIKE @term OR c.FullName LIKE @term
                                            ORDER BY c.FullName, d.Brand;",
                    cmd => cmd.AddParam("@term", $"%{term.Trim()}%"));
            }
            catch (Exception ex)
            {
                throw new DataAccessException("Device search failed.", ex);
            }
        }

        // [BÖLÜM: DataAccess > DeviceRepository > HasTickets]
        // [AMAÇ: Cihazın servis fişi var mı?]
        // [İÇERİK: FK RESTRICT nedeniyle silme öncesi kullanıcıya anlamlı mesaj vermek için kontrol]
        public bool HasTickets(int deviceId)
        {
            try
            {
                using var connection = DbConnectionHelper.CreateConnection();
                using var command = connection.CreateCommand();
                command.CommandText = "SELECT COUNT(*) FROM ServiceTickets WHERE DeviceId = @id;";
                command.AddParam("@id", deviceId);
                return Convert.ToInt64(command.ExecuteScalar()) > 0;
            }
            catch (Exception ex)
            {
                throw new DataAccessException("Device ticket check failed.", ex);
            }
        }

        // [BÖLÜM: DataAccess > DeviceRepository > Add]
        // [AMAÇ: Yeni cihaz ekler (CREATE)]
        // [İÇERİK: Parametreli INSERT, yeni Id döndürür]
        public int Add(Device entity)
        {
            try
            {
                using var connection = DbConnectionHelper.CreateConnection();
                using var command = connection.CreateCommand();
                command.CommandText = @"INSERT INTO Devices (CustomerId, DeviceType, Brand, Model, SerialNumber, UnderWarranty, CreatedAt)
                                        VALUES (@customerId, @deviceType, @brand, @model, @serial, @warranty, @createdAt);
                                        SELECT last_insert_rowid();";
                AddDeviceParams(command, entity);
                command.AddParam("@createdAt", DbConnectionHelper.ToDbDate(entity.CreatedAt));
                entity.Id = Convert.ToInt32(command.ExecuteScalar());
                return entity.Id;
            }
            catch (Exception ex) when (DbConnectionHelper.IsConstraintViolation(ex))
            {
                throw new DataAccessException("Device could not be added: the selected customer does not exist or data is invalid.", ex);
            }
            catch (Exception ex)
            {
                throw new DataAccessException("Device could not be added.", ex);
            }
        }

        // [BÖLÜM: DataAccess > DeviceRepository > Update]
        // [AMAÇ: Cihaz bilgilerini günceller (UPDATE)]
        // [İÇERİK: Etkilenen satır varsa true döner]
        public bool Update(Device entity)
        {
            try
            {
                using var connection = DbConnectionHelper.CreateConnection();
                using var command = connection.CreateCommand();
                command.CommandText = @"UPDATE Devices SET CustomerId = @customerId, DeviceType = @deviceType, Brand = @brand,
                                               Model = @model, SerialNumber = @serial, UnderWarranty = @warranty
                                        WHERE Id = @id;";
                AddDeviceParams(command, entity);
                command.AddParam("@id", entity.Id);
                return command.ExecuteNonQuery() > 0;
            }
            catch (Exception ex) when (DbConnectionHelper.IsConstraintViolation(ex))
            {
                throw new DataAccessException("Device could not be updated: the selected customer does not exist or data is invalid.", ex);
            }
            catch (Exception ex)
            {
                throw new DataAccessException($"Device #{entity.Id} could not be updated.", ex);
            }
        }

        // [BÖLÜM: DataAccess > DeviceRepository > Delete]
        // [AMAÇ: Cihazı siler (DELETE)]
        // [İÇERİK: Servis fişi varsa FK RESTRICT nedeniyle anlamlı hata fırlatılır]
        public bool Delete(int id)
        {
            try
            {
                using var connection = DbConnectionHelper.CreateConnection();
                using var command = connection.CreateCommand();
                command.CommandText = "DELETE FROM Devices WHERE Id = @id;";
                command.AddParam("@id", id);
                return command.ExecuteNonQuery() > 0;
            }
            catch (Exception ex) when (DbConnectionHelper.IsConstraintViolation(ex))
            {
                throw new DataAccessException("This device has service tickets and cannot be deleted.", ex);
            }
            catch (Exception ex)
            {
                throw new DataAccessException($"Device #{id} could not be deleted.", ex);
            }
        }

        // [BÖLÜM: DataAccess > DeviceRepository > AddDeviceParams (yardımcı)]
        // [AMAÇ: INSERT/UPDATE ortak parametreleri]
        // [İÇERİK: bool → 0/1, boş seri no → NULL dönüşümü]
        private static void AddDeviceParams(SqliteCommand command, Device entity)
        {
            command.AddParam("@customerId", entity.CustomerId);
            command.AddParam("@deviceType", entity.DeviceType);
            command.AddParam("@brand", entity.Brand);
            command.AddParam("@model", entity.Model);
            command.AddParam("@serial", DbConnectionHelper.ToDbText(entity.SerialNumber));
            command.AddParam("@warranty", entity.UnderWarranty ? 1 : 0);
        }

        // [BÖLÜM: DataAccess > DeviceRepository > Query (yardımcı)]
        // [AMAÇ: SELECT çalıştırıp her satırı Map ile Device nesnesine dönüştürür]
        // [İÇERİK: İsteğe bağlı parametre temsilcisi alır]
        private static List<Device> Query(string sql, Action<SqliteCommand>? addParams = null)
        {
            var list = new List<Device>();
            using var connection = DbConnectionHelper.CreateConnection();
            using var command = connection.CreateCommand();
            command.CommandText = sql;
            addParams?.Invoke(command);
            using var reader = command.ExecuteReader();
            while (reader.Read())
                list.Add(Map(reader));
            return list;
        }

        // [BÖLÜM: DataAccess > DeviceRepository > Map]
        // [AMAÇ: Veri satırını Device nesnesine eşler]
        // [İÇERİK: DeviceType metin olarak aynen aktarılır]
        private static Device Map(SqliteDataReader reader)
        {
            return new Device
            {
                Id = reader.GetInt("Id"),
                CustomerId = reader.GetInt("CustomerId"),
                DeviceType = reader.GetStringOrEmpty("DeviceType"),
                Brand = reader.GetStringOrEmpty("Brand"),
                Model = reader.GetStringOrEmpty("Model"),
                SerialNumber = reader.GetNullableString("SerialNumber"),
                UnderWarranty = reader.GetBool("UnderWarranty"),
                CreatedAt = reader.GetDate("CreatedAt"),
                CustomerName = reader.GetStringOrEmpty("CustomerName")
            };
        }
    }
}
