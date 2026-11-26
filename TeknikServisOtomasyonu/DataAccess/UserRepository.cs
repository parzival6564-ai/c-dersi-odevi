// [DOSYA: UserRepository.cs] [KATMAN: DataAccess]
// [AÇIKLAMA: Users tablosu için CRUD ve kullanıcıya özel sorguları ADO.NET ile yapan sınıf]

using Microsoft.Data.Sqlite;
using TeknikServisOtomasyonu.Entities;

namespace TeknikServisOtomasyonu.DataAccess
{
    // [BÖLÜM: DataAccess > UserRepository]
    // [AMAÇ: Kullanıcı kayıtlarının veritabanı işlemleri (IRepository<User> uygulaması)]
    // [İÇERİK: CRUD + GetByUsername, GetTechnicians, UsernameExists, UpdatePassword, SetActive]
    public class UserRepository : IRepository<User>
    {
        // [BÖLÜM: UserRepository > Ortak SELECT]
        // [AMAÇ: Tüm okuma metotlarının kullandığı sütun listesi]
        private const string SelectSql =
            "SELECT Id, Username, PasswordHash, Salt, FullName, Role, IsActive, CreatedAt FROM Users";

        // [BÖLÜM: UserRepository > GetAll]
        // [AMAÇ: Tüm kullanıcıları ad soyada göre sıralı getirir (READ)]
        public List<User> GetAll()
        {
            try
            {
                return Query(SelectSql + " ORDER BY FullName;");
            }
            catch (Exception ex)
            {
                throw new DataAccessException("Users could not be loaded.", ex);
            }
        }

        // [BÖLÜM: UserRepository > GetById]
        // [AMAÇ: Id'ye göre tek kullanıcı getirir; yoksa null]
        public User? GetById(int id)
        {
            try
            {
                return Query(SelectSql + " WHERE Id = @id;", cmd => cmd.AddParam("@id", id)).FirstOrDefault();
            }
            catch (Exception ex)
            {
                throw new DataAccessException($"User #{id} could not be loaded.", ex);
            }
        }

        // [BÖLÜM: UserRepository > GetByUsername]
        // [AMAÇ: Giriş (login) için kullanıcı adına göre kullanıcı getirir (büyük/küçük harf duyarsız)]
        public User? GetByUsername(string username)
        {
            try
            {
                return Query(SelectSql + " WHERE Username = @username COLLATE NOCASE;",
                    cmd => cmd.AddParam("@username", username.Trim())).FirstOrDefault();
            }
            catch (Exception ex)
            {
                throw new DataAccessException("User could not be loaded by username.", ex);
            }
        }

        // [BÖLÜM: UserRepository > GetTechnicians]
        // [AMAÇ: Fiş atama ComboBox'ı için aktif teknisyenleri getirir]
        public List<User> GetTechnicians()
        {
            try
            {
                return Query(SelectSql + " WHERE Role = 'Technician' AND IsActive = 1 ORDER BY FullName;");
            }
            catch (Exception ex)
            {
                throw new DataAccessException("Technicians could not be loaded.", ex);
            }
        }

        // [BÖLÜM: UserRepository > UsernameExists]
        // [AMAÇ: Kullanıcı adı benzersizlik kontrolü; güncellemede kendi kaydını hariç tutmak için excludeId]
        public bool UsernameExists(string username, int excludeId = 0)
        {
            try
            {
                using var connection = DbConnectionHelper.CreateConnection();
                using var command = connection.CreateCommand();
                command.CommandText = "SELECT COUNT(*) FROM Users WHERE Username = @username COLLATE NOCASE AND Id <> @id;";
                command.AddParam("@username", username.Trim());
                command.AddParam("@id", excludeId);
                return Convert.ToInt64(command.ExecuteScalar()) > 0;
            }
            catch (Exception ex)
            {
                throw new DataAccessException("Username check failed.", ex);
            }
        }

        // [BÖLÜM: UserRepository > Add]
        // [AMAÇ: Yeni kullanıcı ekler (CREATE); PasswordHash/Salt önceden PasswordHasher ile doldurulmalıdır]
        // [İÇERİK: Parametreli INSERT, last_insert_rowid() ile yeni Id döndürür]
        public int Add(User entity)
        {
            try
            {
                using var connection = DbConnectionHelper.CreateConnection();
                using var command = connection.CreateCommand();
                command.CommandText = @"INSERT INTO Users (Username, PasswordHash, Salt, FullName, Role, IsActive, CreatedAt)
                                        VALUES (@username, @hash, @salt, @fullName, @role, @isActive, @createdAt);
                                        SELECT last_insert_rowid();";
                command.AddParam("@username", entity.Username);
                command.AddParam("@hash", entity.PasswordHash);
                command.AddParam("@salt", entity.Salt);
                command.AddParam("@fullName", entity.FullName);
                command.AddParam("@role", entity.Role.ToString());
                command.AddParam("@isActive", entity.IsActive ? 1 : 0);
                command.AddParam("@createdAt", DbConnectionHelper.ToDbDate(entity.CreatedAt));
                entity.Id = Convert.ToInt32(command.ExecuteScalar());
                return entity.Id;
            }
            catch (Exception ex) when (DbConnectionHelper.IsConstraintViolation(ex))
            {
                throw new DataAccessException($"Username '{entity.Username}' already exists.", ex);
            }
            catch (Exception ex)
            {
                throw new DataAccessException("User could not be added.", ex);
            }
        }

        // [BÖLÜM: UserRepository > Update]
        // [AMAÇ: Kullanıcı bilgilerini günceller (UPDATE); şifre DEĞİŞMEZ, bunun için UpdatePassword kullanılır]
        public bool Update(User entity)
        {
            try
            {
                using var connection = DbConnectionHelper.CreateConnection();
                using var command = connection.CreateCommand();
                command.CommandText = @"UPDATE Users SET Username = @username, FullName = @fullName,
                                        Role = @role, IsActive = @isActive WHERE Id = @id;";
                command.AddParam("@username", entity.Username);
                command.AddParam("@fullName", entity.FullName);
                command.AddParam("@role", entity.Role.ToString());
                command.AddParam("@isActive", entity.IsActive ? 1 : 0);
                command.AddParam("@id", entity.Id);
                return command.ExecuteNonQuery() > 0;
            }
            catch (Exception ex) when (DbConnectionHelper.IsConstraintViolation(ex))
            {
                throw new DataAccessException($"Username '{entity.Username}' already exists.", ex);
            }
            catch (Exception ex)
            {
                throw new DataAccessException($"User #{entity.Id} could not be updated.", ex);
            }
        }

        // [BÖLÜM: UserRepository > UpdatePassword]
        // [AMAÇ: Kullanıcının şifre hash'ini ve salt değerini değiştirir]
        public bool UpdatePassword(int userId, string passwordHash, string salt)
        {
            try
            {
                using var connection = DbConnectionHelper.CreateConnection();
                using var command = connection.CreateCommand();
                command.CommandText = "UPDATE Users SET PasswordHash = @hash, Salt = @salt WHERE Id = @id;";
                command.AddParam("@hash", passwordHash);
                command.AddParam("@salt", salt);
                command.AddParam("@id", userId);
                return command.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                throw new DataAccessException($"Password of user #{userId} could not be updated.", ex);
            }
        }

        // [BÖLÜM: UserRepository > SetActive]
        // [AMAÇ: Kullanıcıyı silmeden pasif/aktif yapar (pasif kullanıcı giriş yapamaz)]
        public bool SetActive(int userId, bool isActive)
        {
            try
            {
                using var connection = DbConnectionHelper.CreateConnection();
                using var command = connection.CreateCommand();
                command.CommandText = "UPDATE Users SET IsActive = @isActive WHERE Id = @id;";
                command.AddParam("@isActive", isActive ? 1 : 0);
                command.AddParam("@id", userId);
                return command.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                throw new DataAccessException($"User #{userId} status could not be changed.", ex);
            }
        }

        // [BÖLÜM: UserRepository > Delete]
        // [AMAÇ: Kullanıcıyı siler (DELETE); atanmış fişlerin TechnicianId'si FK kuralıyla NULL olur]
        public bool Delete(int id)
        {
            try
            {
                using var connection = DbConnectionHelper.CreateConnection();
                using var command = connection.CreateCommand();
                command.CommandText = "DELETE FROM Users WHERE Id = @id;";
                command.AddParam("@id", id);
                return command.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                throw new DataAccessException($"User #{id} could not be deleted.", ex);
            }
        }

        // [BÖLÜM: UserRepository > Query (yardımcı)]
        // [AMAÇ: SELECT çalıştırıp satırları User nesnelerine dönüştürür; parametreler lambda ile eklenir]
        private static List<User> Query(string sql, Action<SqliteCommand>? addParams = null)
        {
            var list = new List<User>();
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

        // [BÖLÜM: UserRepository > Map]
        // [AMAÇ: Veri satırını User nesnesine eşler; Role metni enum'a çevrilir]
        private static User Map(SqliteDataReader reader)
        {
            return new User
            {
                Id = reader.GetInt("Id"),
                Username = reader.GetStringOrEmpty("Username"),
                PasswordHash = reader.GetStringOrEmpty("PasswordHash"),
                Salt = reader.GetStringOrEmpty("Salt"),
                FullName = reader.GetStringOrEmpty("FullName"),
                Role = Enum.TryParse<UserRole>(reader.GetStringOrEmpty("Role"), out var role) ? role : UserRole.Technician,
                IsActive = reader.GetBool("IsActive"),
                CreatedAt = reader.GetDate("CreatedAt")
            };
        }
    }
}
