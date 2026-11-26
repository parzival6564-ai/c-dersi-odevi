// [DOSYA: DatabaseInitializer.cs] [KATMAN: DataAccess]
// [AÇIKLAMA: Uygulama ilk açıldığında veritabanını şema + örnek verilerle oluşturan sınıf]

using Microsoft.Data.Sqlite;
using TeknikServisOtomasyonu.Business;

namespace TeknikServisOtomasyonu.DataAccess
{
    // [BÖLÜM: DataAccess > DatabaseInitializer]
    // [AMAÇ: teknikservis.db yoksa / boşsa tabloları oluşturur ve başlangıç verilerini ekler]
    // [İÇERİK: Idempotent (tekrar çağrılması zararsız); tüm işlem tek transaction içinde, hata olursa geri alınır]
    public static class DatabaseInitializer
    {
        // [BÖLÜM: DatabaseInitializer > Betik yolları]
        // [AMAÇ: Çıktı klasörüne kopyalanan Database\schema.sql ve Database\seed.sql dosyaları]
        private static string ScriptFolder => Path.Combine(AppContext.BaseDirectory, "Database");

        // [BÖLÜM: DataAccess > DatabaseInitializer > SchemaPath]
        // [AMAÇ: Tablo/indeks oluşturma betiğinin (schema.sql) tam yolu]
        // [İÇERİK: ScriptFolder + 'schema.sql'; dosya derlemede çıktı klasörüne kopyalanır]
        private static string SchemaPath => Path.Combine(ScriptFolder, "schema.sql");

        // [BÖLÜM: DataAccess > DatabaseInitializer > SeedPath]
        // [AMAÇ: Örnek veri betiğinin (seed.sql) tam yolu]
        // [İÇERİK: İlk kurulumda demo müşteri/cihaz/parça/fiş/kullanılan parça verilerini yükler (kullanıcılar kodla hash'lenerek eklenir)]
        private static string SeedPath => Path.Combine(ScriptFolder, "seed.sql");

        // [BÖLÜM: DatabaseInitializer > Varsayılan kullanıcılar]
        // [AMAÇ: Seed kullanıcıları (sıra önemli: Id 1 = admin, 2 = tech, 3 = ayse; seed.sql fişleri 2/3'e bağlıdır)]
        private static readonly (string Username, string Password, string FullName, string Role)[] DefaultUsers =
        {
            ("admin", "admin123", "System Administrator", "Admin"),
            ("tech",  "tech123",  "Murat Arslan",         "Technician"),
            ("ayse",  "ayse123",  "Ayşe Koç",             "Technician")
        };

        // [BÖLÜM: DatabaseInitializer > Initialize]
        // [AMAÇ: Veritabanı hazır değilse oluşturur; hazırsa hiçbir şey yapmaz]
        // [İÇERİK: Users tablosu varlığı kontrol edilir -> yoksa schema + kullanıcılar (PBKDF2) + seed tek transaction]
        public static void Initialize()
        {
            try
            {
                using var connection = DbConnectionHelper.CreateConnection();

                if (IsInitialized(connection))
                    return;

                // [BÖLÜM: Initialize > Betik kontrolü]
                // [AMAÇ: SQL dosyaları eksikse anlamlı hata verir]
                if (!File.Exists(SchemaPath) || !File.Exists(SeedPath))
                    throw new DataAccessException($"Database scripts not found in: {ScriptFolder}");

                string schemaSql = File.ReadAllText(SchemaPath);
                string seedSql = File.ReadAllText(SeedPath);

                // [BÖLÜM: Initialize > Transaction]
                // [AMAÇ: Şema, kullanıcılar ve seed verileri ya tamamen eklenir ya hiç eklenmez]
                using var transaction = connection.BeginTransaction();
                try
                {
                    ExecuteScript(connection, transaction, schemaSql);
                    InsertDefaultUsers(connection, transaction);
                    ExecuteScript(connection, transaction, seedSql);
                    transaction.Commit();
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
            catch (DataAccessException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new DataAccessException("Database initialization failed.", ex);
            }
        }

        // [BÖLÜM: DatabaseInitializer > IsInitialized]
        // [AMAÇ: Users tablosu var mı kontrol eder (sqlite_master sistem tablosu sorgusu)]
        private static bool IsInitialized(SqliteConnection connection)
        {
            using var command = connection.CreateCommand();
            command.CommandText = "SELECT COUNT(*) FROM sqlite_master WHERE type = 'table' AND name = 'Users';";
            return Convert.ToInt64(command.ExecuteScalar()) > 0;
        }

        // [BÖLÜM: DatabaseInitializer > ExecuteScript]
        // [AMAÇ: Çok ifadeli SQL betiğini transaction içinde tek komutla çalıştırır]
        private static void ExecuteScript(SqliteConnection connection, SqliteTransaction transaction, string sql)
        {
            using var command = connection.CreateCommand();
            command.Transaction = transaction;
            command.CommandText = sql;
            command.ExecuteNonQuery();
        }

        // [BÖLÜM: DatabaseInitializer > InsertDefaultUsers]
        // [AMAÇ: Seed kullanıcılarını PasswordHasher ile hash'leyerek ekler (SQL içinde PBKDF2 hesaplanamaz)]
        // [İÇERİK: Parametreli INSERT, döngü ile 3 kullanıcı]
        private static void InsertDefaultUsers(SqliteConnection connection, SqliteTransaction transaction)
        {
            foreach (var u in DefaultUsers)
            {
                var (hash, salt) = PasswordHasher.HashPassword(u.Password);
                using var command = connection.CreateCommand();
                command.Transaction = transaction;
                command.CommandText = @"INSERT INTO Users (Username, PasswordHash, Salt, FullName, Role, IsActive)
                                        VALUES (@username, @hash, @salt, @fullName, @role, 1);";
                command.AddParam("@username", u.Username);
                command.AddParam("@hash", hash);
                command.AddParam("@salt", salt);
                command.AddParam("@fullName", u.FullName);
                command.AddParam("@role", u.Role);
                command.ExecuteNonQuery();
            }
        }
    }
}
