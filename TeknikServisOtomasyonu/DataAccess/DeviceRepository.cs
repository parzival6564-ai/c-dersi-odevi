// [DOSYA: DeviceRepository.cs] [KATMAN: DataAccess]
// [AÇIKLAMA: Devices tablosu (Tek Tablo Kalıtımı - TPH) için CRUD; satırı Laptop veya Smartphone nesnesine dönüştürür]

using Microsoft.Data.Sqlite;
using TeknikServisOtomasyonu.Entities;

namespace TeknikServisOtomasyonu.DataAccess
{
    // [BÖLÜM: DataAccess > DeviceRepository]
    // [AMAÇ: Cihaz kayıtlarının veritabanı işlemleri (IRepository<Device> uygulaması)]
    // [İÇERİK: CRUD + GetByCustomer + Search + HasTickets; DeviceType sütununa göre polimorfik nesne üretimi]
    public class DeviceRepository : IRepository<Device>
    {
        // [BÖLÜM: DeviceRepository > Ortak SELECT]
        // [AMAÇ: Cihaz + müşteri adı (JOIN) sütunları]
        private const string SelectSql = @"SELECT d.Id, d.CustomerId, d.DeviceType, d.Brand, d.Model, d.SerialNumber,
                                                  d.UnderWarranty, d.Processor, d.RamGb, d.Imei, d.OsName, d.CreatedAt,
                                                  c.FullName AS CustomerName
                                           FROM Devices d
                                           INNER JOIN Customers c ON c.Id = d.CustomerId";

        // [BÖLÜM: DeviceRepository > GetAll]
        // [AMAÇ: Tüm cihazları müşteri adı ve markaya göre sıralı getirir]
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

        // [BÖLÜM: DeviceRepository > GetById]
        // [AMAÇ: Id'ye göre tek cihaz (Laptop veya Smartphone) getirir; yoksa null]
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

        // [BÖLÜM: DeviceRepository > GetByCustomer]
        // [AMAÇ: Bir müşterinin cihazlarını getirir (fiş formunda müşteri → cihaz ComboBox zinciri)]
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

        // [BÖLÜM: DeviceRepository > Search]
        // [AMAÇ: Marka, model, seri no, IMEI veya müşteri adına göre arama; boş metin = tümü]
        public List<Device> Search(string term)
        {
            if (string.IsNullOrWhiteSpace(term))
                return GetAll();
            try
            {
                return Query(SelectSql + @" WHERE d.Brand LIKE @term OR d.Model LIKE @term
                                               OR IFNULL(d.SerialNumber, '') LIKE @term OR IFNULL(d.Imei, '') LIKE @term
                                               OR c.FullName LIKE @term
                                            ORDER BY c.FullName, d.Brand;",
                    cmd => cmd.AddParam("@term", $"%{term.Trim()}%"));
            }
            catch (Exception ex)
            {
                throw new DataAccessException("Device search failed.", ex);
            }
        }

        // [BÖLÜM: DeviceRepository > HasTickets]
        // [AMAÇ: Cihazın servis fişi var mı? (FK RESTRICT nedeniyle silme öncesi kontrol)]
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

        // [BÖLÜM: DeviceRepository > Add]
        // [AMAÇ: Yeni cihaz ekler (CREATE); DeviceType polimorfik GetDeviceType() ile yazılır]
        // [İÇERİK: Parametreli INSERT, türe özel sütunlar (Processor/RamGb veya Imei), yeni Id döndürür]
        public int Add(Device entity)
        {
            try
            {
                using var connection = DbConnectionHelper.CreateConnection();
                using var command = connection.CreateCommand();
                command.CommandText = @"INSERT INTO Devices (CustomerId, DeviceType, Brand, Model, SerialNumber, UnderWarranty,
                                                             Processor, RamGb, Imei, OsName, CreatedAt)
                                        VALUES (@customerId, @deviceType, @brand, @model, @serial, @warranty,
                                                @processor, @ramGb, @imei, @osName, @createdAt);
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

        // [BÖLÜM: DeviceRepository > Update]
        // [AMAÇ: Cihaz bilgilerini günceller (UPDATE); tür değişirse diğer türün sütunları NULL'lanır]
        public bool Update(Device entity)
        {
            try
            {
                using var connection = DbConnectionHelper.CreateConnection();
                using var command = connection.CreateCommand();
                command.CommandText = @"UPDATE Devices SET CustomerId = @customerId, DeviceType = @deviceType, Brand = @brand,
                                               Model = @model, SerialNumber = @serial, UnderWarranty = @warranty,
                                               Processor = @processor, RamGb = @ramGb, Imei = @imei, OsName = @osName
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

        // [BÖLÜM: DeviceRepository > Delete]
        // [AMAÇ: Cihazı siler (DELETE); servis fişi varsa FK RESTRICT nedeniyle anlamlı hata fırlatılır]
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

        // [BÖLÜM: DeviceRepository > AddDeviceParams (yardımcı)]
        // [AMAÇ: INSERT/UPDATE ortak parametreleri; pattern matching ile türe özel alanları doldurur]
        private static void AddDeviceParams(SqliteCommand command, Device entity)
        {
            command.AddParam("@customerId", entity.CustomerId);
            command.AddParam("@deviceType", entity.GetDeviceType());
            command.AddParam("@brand", entity.Brand);
            command.AddParam("@model", entity.Model);
            command.AddParam("@serial", DbConnectionHelper.ToDbText(entity.SerialNumber));
            command.AddParam("@warranty", entity.UnderWarranty ? 1 : 0);
            command.AddParam("@osName", DbConnectionHelper.ToDbText(entity.OsName));

            // [BÖLÜM: AddDeviceParams > Türe özel sütunlar]
            // [AMAÇ: Laptop ise Processor/RamGb, Smartphone ise Imei yazılır; diğerleri NULL]
            if (entity is Laptop laptop)
            {
                command.AddParam("@processor", DbConnectionHelper.ToDbText(laptop.Processor));
                command.AddParam("@ramGb", laptop.RamGb > 0 ? laptop.RamGb : null);
                command.AddParam("@imei", null);
            }
            else if (entity is Smartphone phone)
            {
                command.AddParam("@processor", null);
                command.AddParam("@ramGb", null);
                command.AddParam("@imei", DbConnectionHelper.ToDbText(phone.Imei));
            }
            else
            {
                command.AddParam("@processor", null);
                command.AddParam("@ramGb", null);
                command.AddParam("@imei", null);
            }
        }

        // [BÖLÜM: DeviceRepository > Query (yardımcı)]
        // [AMAÇ: SELECT çalıştırıp her satırı Map ile uygun alt sınıfa dönüştürür]
        private static List<Device> Query(string sql, Action<SqliteCommand>? addParams = null)
        {
            var list = new List<Device>();
            using var connection = DbConnectionHelper.CreateConnection();
            using var command = connection.CreateCommand();
            command.CommandText = sql;
            addParams?.Invoke(command);
            using var reader = command.ExecuteReader();

            // [BÖLÜM: Query > Okuma döngüsü]
            // [AMAÇ: Her satırı polimorfik Device nesnesine çevirip listeye ekler]
            while (reader.Read())
                list.Add(Map(reader));
            return list;
        }

        // [BÖLÜM: DeviceRepository > Map (polimorfizm)]
        // [AMAÇ: DeviceType sütununa göre Laptop veya Smartphone nesnesi üretir, ortak alanları doldurur]
        private static Device Map(SqliteDataReader reader)
        {
            string type = reader.GetStringOrEmpty("DeviceType");
            Device device = type switch
            {
                "Laptop" => new Laptop
                {
                    Processor = reader.GetNullableString("Processor"),
                    RamGb = reader.GetNullableInt("RamGb") ?? 0
                },
                "Smartphone" => new Smartphone
                {
                    Imei = reader.GetNullableString("Imei")
                },
                _ => throw new DataAccessException($"Unknown device type: '{type}'.")
            };

            device.Id = reader.GetInt("Id");
            device.CustomerId = reader.GetInt("CustomerId");
            device.Brand = reader.GetStringOrEmpty("Brand");
            device.Model = reader.GetStringOrEmpty("Model");
            device.SerialNumber = reader.GetNullableString("SerialNumber");
            device.UnderWarranty = reader.GetBool("UnderWarranty");
            device.OsName = reader.GetNullableString("OsName");
            device.CreatedAt = reader.GetDate("CreatedAt");
            device.CustomerName = reader.GetStringOrEmpty("CustomerName");
            return device;
        }
    }
}
