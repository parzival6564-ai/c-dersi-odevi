// [DOSYA: CustomerRepository.cs] [KATMAN: DataAccess]
// [AÇIKLAMA: Müşteri tablosu için CRUD işlemlerini ADO.NET ile yapan sınıf]

using Microsoft.Data.Sqlite;
using TeknikServisOtomasyonu.Entities;

namespace TeknikServisOtomasyonu.DataAccess
{
    // [BÖLÜM: DataAccess > CustomerRepository]
    // [AMAÇ: Müşteri kayıtlarının veritabanı işlemleri (IRepository<Customer> uygulaması)]
    // [İÇERİK: CRUD + Search (ad/telefon/e-posta) + HasDevices (silme öncesi kontrol)]
    public class CustomerRepository : IRepository<Customer>
    {
        // [BÖLÜM: CustomerRepository > Ortak SELECT]
        // [AMAÇ: Tüm okuma metotlarının kullandığı sütun listesi]
        private const string SelectSql = "SELECT Id, FullName, Phone, Email, Address, CreatedAt FROM Customers";

        // [BÖLÜM: CustomerRepository > GetAll]
        // [AMAÇ: Tüm müşterileri ada göre sıralı getirir (READ)]
        public List<Customer> GetAll()
        {
            try
            {
                return Query(SelectSql + " ORDER BY FullName;");
            }
            catch (Exception ex)
            {
                throw new DataAccessException("Customers could not be loaded.", ex);
            }
        }

        // [BÖLÜM: CustomerRepository > GetById]
        // [AMAÇ: Id'ye göre tek müşteri getirir; yoksa null]
        public Customer? GetById(int id)
        {
            try
            {
                return Query(SelectSql + " WHERE Id = @id;", cmd => cmd.AddParam("@id", id)).FirstOrDefault();
            }
            catch (Exception ex)
            {
                throw new DataAccessException($"Customer #{id} could not be loaded.", ex);
            }
        }

        // [BÖLÜM: CustomerRepository > Search]
        // [AMAÇ: Ad, telefon veya e-postada geçen metne göre arama (LIKE, parametreli); boş metin = tümü]
        public List<Customer> Search(string term)
        {
            if (string.IsNullOrWhiteSpace(term))
                return GetAll();
            try
            {
                return Query(SelectSql + @" WHERE FullName LIKE @term OR Phone LIKE @term OR IFNULL(Email, '') LIKE @term
                                            ORDER BY FullName;",
                    cmd => cmd.AddParam("@term", $"%{term.Trim()}%"));
            }
            catch (Exception ex)
            {
                throw new DataAccessException("Customer search failed.", ex);
            }
        }

        // [BÖLÜM: CustomerRepository > HasDevices]
        // [AMAÇ: Müşterinin kayıtlı cihazı var mı? (FK RESTRICT nedeniyle silme öncesi Business katmanı kontrol eder)]
        public bool HasDevices(int customerId)
        {
            try
            {
                using var connection = DbConnectionHelper.CreateConnection();
                using var command = connection.CreateCommand();
                command.CommandText = "SELECT COUNT(*) FROM Devices WHERE CustomerId = @id;";
                command.AddParam("@id", customerId);
                return Convert.ToInt64(command.ExecuteScalar()) > 0;
            }
            catch (Exception ex)
            {
                throw new DataAccessException("Customer device check failed.", ex);
            }
        }

        // [BÖLÜM: CustomerRepository > Add]
        // [AMAÇ: Yeni müşteriyi veritabanına ekler (CREATE)]
        // [İÇERİK: Parametreli INSERT, SQL injection koruması, try-catch, eklenen Id'yi döndürür]
        public int Add(Customer entity)
        {
            try
            {
                using var connection = DbConnectionHelper.CreateConnection();
                using var command = connection.CreateCommand();
                command.CommandText = @"INSERT INTO Customers (FullName, Phone, Email, Address, CreatedAt)
                                        VALUES (@fullName, @phone, @email, @address, @createdAt);
                                        SELECT last_insert_rowid();";
                command.AddParam("@fullName", entity.FullName);
                command.AddParam("@phone", entity.Phone);
                command.AddParam("@email", DbConnectionHelper.ToDbText(entity.Email));
                command.AddParam("@address", DbConnectionHelper.ToDbText(entity.Address));
                command.AddParam("@createdAt", DbConnectionHelper.ToDbDate(entity.CreatedAt));
                entity.Id = Convert.ToInt32(command.ExecuteScalar());
                return entity.Id;
            }
            catch (Exception ex)
            {
                throw new DataAccessException("Customer could not be added.", ex);
            }
        }

        // [BÖLÜM: CustomerRepository > Update]
        // [AMAÇ: Müşteri bilgilerini günceller (UPDATE)]
        public bool Update(Customer entity)
        {
            try
            {
                using var connection = DbConnectionHelper.CreateConnection();
                using var command = connection.CreateCommand();
                command.CommandText = @"UPDATE Customers SET FullName = @fullName, Phone = @phone,
                                        Email = @email, Address = @address WHERE Id = @id;";
                command.AddParam("@fullName", entity.FullName);
                command.AddParam("@phone", entity.Phone);
                command.AddParam("@email", DbConnectionHelper.ToDbText(entity.Email));
                command.AddParam("@address", DbConnectionHelper.ToDbText(entity.Address));
                command.AddParam("@id", entity.Id);
                return command.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                throw new DataAccessException($"Customer #{entity.Id} could not be updated.", ex);
            }
        }

        // [BÖLÜM: CustomerRepository > Delete]
        // [AMAÇ: Müşteriyi siler (DELETE); cihazı varsa FK RESTRICT nedeniyle anlamlı hata fırlatılır]
        public bool Delete(int id)
        {
            try
            {
                using var connection = DbConnectionHelper.CreateConnection();
                using var command = connection.CreateCommand();
                command.CommandText = "DELETE FROM Customers WHERE Id = @id;";
                command.AddParam("@id", id);
                return command.ExecuteNonQuery() > 0;
            }
            catch (Exception ex) when (DbConnectionHelper.IsConstraintViolation(ex))
            {
                throw new DataAccessException("This customer has registered devices and cannot be deleted.", ex);
            }
            catch (Exception ex)
            {
                throw new DataAccessException($"Customer #{id} could not be deleted.", ex);
            }
        }

        // [BÖLÜM: CustomerRepository > Query (yardımcı)]
        // [AMAÇ: SELECT çalıştırıp satırları Customer nesnelerine dönüştürür]
        private static List<Customer> Query(string sql, Action<SqliteCommand>? addParams = null)
        {
            var list = new List<Customer>();
            using var connection = DbConnectionHelper.CreateConnection();
            using var command = connection.CreateCommand();
            command.CommandText = sql;
            addParams?.Invoke(command);
            using var reader = command.ExecuteReader();

            // [BÖLÜM: Query > Okuma döngüsü]
            // [AMAÇ: Her satırı nesneye çevirip listeye ekler]
            while (reader.Read())
            {
                list.Add(new Customer
                {
                    Id = reader.GetInt("Id"),
                    FullName = reader.GetStringOrEmpty("FullName"),
                    Phone = reader.GetStringOrEmpty("Phone"),
                    Email = reader.GetNullableString("Email"),
                    Address = reader.GetNullableString("Address"),
                    CreatedAt = reader.GetDate("CreatedAt")
                });
            }
            return list;
        }
    }
}
