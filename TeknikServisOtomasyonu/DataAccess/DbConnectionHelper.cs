// [DOSYA: DbConnectionHelper.cs] [KATMAN: DataAccess]
// [AÇIKLAMA: SQLite bağlantısını oluşturan ve SQLite <-> C# tip dönüşümlerini yapan yardımcı sınıf]

using System.Globalization;
using Microsoft.Data.Sqlite;

namespace TeknikServisOtomasyonu.DataAccess
{
    // [BÖLÜM: DataAccess > DbConnectionHelper]
    // [AMAÇ: Tüm repository'lerin kullandığı tek bağlantı noktası + ortak dönüşüm metotları]
    // [İÇERİK: Veritabanı yolu, açık bağlantı üretimi (foreign_keys = ON), tarih/para/null dönüşümleri]
    public static class DbConnectionHelper
    {
        // [BÖLÜM: DbConnectionHelper > Sabitler]
        // [AMAÇ: Veritabanı dosya adı ve ISO-8601 tarih biçimi (SQLite TEXT olarak saklanır)]
        public const string DatabaseFileName = "teknikservis.db";
        public const string DateFormat = "yyyy-MM-dd HH:mm:ss";

        // [BÖLÜM: DbConnectionHelper > DatabasePath]
        // [AMAÇ: Veritabanı dosyasının tam yolu (uygulama klasörü + teknikservis.db)]
        public static string DatabasePath { get; } = Path.Combine(AppContext.BaseDirectory, DatabaseFileName);

        // [BÖLÜM: DbConnectionHelper > ConnectionString]
        // [AMAÇ: SQLite bağlantı cümlesi; dosya yoksa oluşturulur (ReadWriteCreate)]
        public static string ConnectionString { get; } = new SqliteConnectionStringBuilder
        {
            DataSource = DatabasePath,
            Mode = SqliteOpenMode.ReadWriteCreate,
            ForeignKeys = true
        }.ToString();

        // [BÖLÜM: DbConnectionHelper > CreateConnection]
        // [AMAÇ: Açılmış ve yabancı anahtar kontrolü etkinleştirilmiş yeni bir bağlantı döndürür]
        // [İÇERİK: Çağıran taraf 'using' ile kapatmalıdır; hata olursa DataAccessException fırlatılır]
        public static SqliteConnection CreateConnection()
        {
            var connection = new SqliteConnection(ConnectionString);
            try
            {
                connection.Open();

                // [BÖLÜM: CreateConnection > PRAGMA]
                // [AMAÇ: SQLite'ta FK kısıtları varsayılan kapalıdır; her bağlantıda açıkça etkinleştirilir]
                using var pragma = connection.CreateCommand();
                pragma.CommandText = "PRAGMA foreign_keys = ON;";
                pragma.ExecuteNonQuery();
                return connection;
            }
            catch (Exception ex)
            {
                connection.Dispose();
                throw new DataAccessException("Could not open the database connection.", ex);
            }
        }

        // [BÖLÜM: DbConnectionHelper > Parametre dönüşümleri]
        // [AMAÇ: C# değerlerini SQLite parametre değerine çevirir (null -> DBNull, tarih -> ISO metin, decimal -> REAL)]
        public static object ToDbValue(object? value) => value ?? DBNull.Value;

        // [BÖLÜM: DataAccess > DbConnectionHelper > ToDbDate (DateTime)]
        // [AMAÇ: Tarihi SQLite'ta saklanacak ISO metnine çevirir]
        // [İÇERİK: DateFormat + InvariantCulture: kültürden bağımsız, sıralanabilir 'yyyy-MM-dd HH:mm:ss' metni]
        public static object ToDbDate(DateTime value) => value.ToString(DateFormat, CultureInfo.InvariantCulture);

        // [BÖLÜM: DataAccess > DbConnectionHelper > ToDbDate (DateTime?)]
        // [AMAÇ: Boş olabilen tarihi parametre değerine çevirir]
        // [İÇERİK: Değer varsa ISO metin, yoksa DBNull.Value (aşırı yükleme / overload)]
        public static object ToDbDate(DateTime? value) =>
            value.HasValue ? value.Value.ToString(DateFormat, CultureInfo.InvariantCulture) : DBNull.Value;

        // [BÖLÜM: DataAccess > DbConnectionHelper > ToDbMoney]
        // [AMAÇ: Para değerini SQLite REAL sütununa yazılacak biçime çevirir]
        // [İÇERİK: İki ondalığa yuvarlanır ve double'a dönüştürülür]
        public static object ToDbMoney(decimal value) => (double)Math.Round(value, 2);

        // [BÖLÜM: DataAccess > DbConnectionHelper > ToDbText]
        // [AMAÇ: İsteğe bağlı metin alanlarını parametre değerine çevirir]
        // [İÇERİK: Boş/boşluk metin DBNull.Value olarak, dolu metin kırpılarak yazılır]
        public static object ToDbText(string? value) =>
            string.IsNullOrWhiteSpace(value) ? DBNull.Value : value.Trim();

        // [BÖLÜM: DbConnectionHelper > AddParam]
        // [AMAÇ: Komuta parametre eklemeyi kısaltır (parametreli sorgu = SQL injection koruması)]
        public static void AddParam(this SqliteCommand command, string name, object? value)
        {
            command.Parameters.AddWithValue(name, value ?? DBNull.Value);
        }

        // [BÖLÜM: DbConnectionHelper > Okuma dönüşümleri]
        // [AMAÇ: SqliteDataReader'dan sütun adıyla güvenli (null kontrollü) değer okuma extension metotları]
        public static string GetStringOrEmpty(this SqliteDataReader reader, string column)
        {
            int i = reader.GetOrdinal(column);
            return reader.IsDBNull(i) ? string.Empty : reader.GetString(i);
        }

        // [BÖLÜM: DataAccess > DbConnectionHelper > GetNullableString (extension)]
        // [AMAÇ: Sütun adına göre boş olabilen metni okur]
        // [İÇERİK: DBNull ise null döner; GetOrdinal ile sütun indeksi bulunur]
        public static string? GetNullableString(this SqliteDataReader reader, string column)
        {
            int i = reader.GetOrdinal(column);
            return reader.IsDBNull(i) ? null : reader.GetString(i);
        }

        // [BÖLÜM: DataAccess > DbConnectionHelper > GetInt (extension)]
        // [AMAÇ: Sütun adına göre tam sayı okur]
        // [İÇERİK: DBNull ise 0 döner]
        public static int GetInt(this SqliteDataReader reader, string column)
        {
            int i = reader.GetOrdinal(column);
            return reader.IsDBNull(i) ? 0 : reader.GetInt32(i);
        }

        // [BÖLÜM: DataAccess > DbConnectionHelper > GetNullableInt (extension)]
        // [AMAÇ: Boş olabilen yabancı anahtarları (örn. TechnicianId) okur]
        // [İÇERİK: DBNull ise null, değilse Int32 döner]
        public static int? GetNullableInt(this SqliteDataReader reader, string column)
        {
            int i = reader.GetOrdinal(column);
            return reader.IsDBNull(i) ? null : reader.GetInt32(i);
        }

        // [BÖLÜM: DataAccess > DbConnectionHelper > GetBool (extension)]
        // [AMAÇ: SQLite'ta 0/1 tam sayı olarak saklanan mantıksal değeri okur]
        // [İÇERİK: Değer null değilse ve 0'dan farklıysa true]
        public static bool GetBool(this SqliteDataReader reader, string column)
        {
            int i = reader.GetOrdinal(column);
            return !reader.IsDBNull(i) && reader.GetInt64(i) != 0;
        }

        // [BÖLÜM: DataAccess > DbConnectionHelper > GetMoney (extension)]
        // [AMAÇ: REAL sütundaki para değerini decimal olarak okur]
        // [İÇERİK: DBNull ise 0m; değer iki ondalığa yuvarlanır]
        public static decimal GetMoney(this SqliteDataReader reader, string column)
        {
            int i = reader.GetOrdinal(column);
            return reader.IsDBNull(i) ? 0m : Math.Round(Convert.ToDecimal(reader.GetDouble(i)), 2);
        }

        // [BÖLÜM: DataAccess > DbConnectionHelper > GetDate (extension)]
        // [AMAÇ: Metin olarak saklanan zorunlu tarihi DateTime'a çevirir]
        // [İÇERİK: DBNull ise DateTime.MinValue; çözümleme ParseDate ile yapılır]
        public static DateTime GetDate(this SqliteDataReader reader, string column)
        {
            int i = reader.GetOrdinal(column);
            return reader.IsDBNull(i) ? DateTime.MinValue : ParseDate(reader.GetString(i));
        }

        // [BÖLÜM: DataAccess > DbConnectionHelper > GetNullableDate (extension)]
        // [AMAÇ: Boş olabilen tarihi (örn. CompletedDate) okur]
        // [İÇERİK: DBNull ise null, değilse ParseDate ile DateTime]
        public static DateTime? GetNullableDate(this SqliteDataReader reader, string column)
        {
            int i = reader.GetOrdinal(column);
            return reader.IsDBNull(i) ? null : ParseDate(reader.GetString(i));
        }

        // [BÖLÜM: DbConnectionHelper > ParseDate]
        // [AMAÇ: ISO-8601 metni DateTime'a çevirir; biçim farklıysa genel ayrıştırmaya düşer]
        public static DateTime ParseDate(string text)
        {
            if (DateTime.TryParseExact(text, DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out var exact))
                return exact;
            return DateTime.Parse(text, CultureInfo.InvariantCulture);
        }

        // [BÖLÜM: DbConnectionHelper > IsConstraintViolation]
        // [AMAÇ: Hatanın FK/UNIQUE/CHECK kısıt ihlali olup olmadığını kontrol eder (SQLite hata kodu 19)]
        public static bool IsConstraintViolation(Exception ex) =>
            ex is SqliteException sqlEx && sqlEx.SqliteErrorCode == 19;
    }
}
