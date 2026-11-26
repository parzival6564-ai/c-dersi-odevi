// [DOSYA: DataAccessException.cs] [KATMAN: DataAccess]
// [AÇIKLAMA: Veri erişim katmanında oluşan hataları anlamlı mesajla üst katmana taşıyan özel exception sınıfı]

namespace TeknikServisOtomasyonu.DataAccess
{
    // [BÖLÜM: DataAccess > DataAccessException]
    // [AMAÇ: SqliteException gibi düşük seviyeli hataları sarmalar; kullanıcı dostu mesaj + orijinal hata (InnerException)]
    // [İÇERİK: Hatalar asla sessizce yutulmaz, her zaman bu sınıfla yeniden fırlatılır]
    public class DataAccessException : Exception
    {
        // [BÖLÜM: DataAccessException > Kurucular]
        // [AMAÇ: Yalnız mesajla veya mesaj + iç hata ile oluşturma]
        public DataAccessException(string message) : base(message)
        {
        }

        // [BÖLÜM: DataAccess > DataAccessException > Kurucu (iç hata ile)]
        // [AMAÇ: SqliteException gibi düşük seviye hatayı sarmalayarak veri katmanı hatası üretir]
        // [İÇERİK: Asıl hata InnerException'da korunur; Business katmanı bunu BusinessException'a çevirir]
        public DataAccessException(string message, Exception innerException) : base(message, innerException)
        {
        }
    }
}
