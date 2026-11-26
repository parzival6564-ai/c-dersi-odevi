// [DOSYA: BusinessException.cs] [KATMAN: Business]
// [AÇIKLAMA: İş kuralı ihlallerinde fırlatılan, mesajı doğrudan kullanıcıya gösterilebilen özel exception]

namespace TeknikServisOtomasyonu.Business
{
    // [BÖLÜM: Business > BusinessException]
    // [AMAÇ: Arayüzün MessageBox'ta doğrudan gösterebileceği kullanıcı dostu (İngilizce) hata mesajı taşımak]
    // [İÇERİK: Alt katman hatası (DataAccessException vb.) InnerException olarak korunur; loglamada kök neden kaybolmaz]
    public class BusinessException : Exception
    {
        // [BÖLÜM: BusinessException > Kurucular]
        // [AMAÇ: Yalnız mesajla veya mesaj + iç exception ile nesne oluşturmak]
        public BusinessException(string message) : base(message)
        {
        }

        // [BÖLÜM: Business > BusinessException > Kurucu (iç hata ile)]
        // [AMAÇ: İş kuralı hatasını, onu tetikleyen asıl istisnayı (örn. DataAccessException) koruyarak oluşturur]
        // [İÇERİK: ManagerBase.Execute bu kurucuyla katman hatasını çevirir; InnerException log için saklanır]
        public BusinessException(string message, Exception innerException) : base(message, innerException)
        {
        }
    }
}
