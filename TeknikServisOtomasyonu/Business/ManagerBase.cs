// [DOSYA: ManagerBase.cs] [KATMAN: Business]
// [AÇIKLAMA: Tüm manager/servis sınıflarının ortak atası; alt katman hatalarını BusinessException'a çevirir]

using TeknikServisOtomasyonu.DataAccess;

namespace TeknikServisOtomasyonu.Business
{
    // [BÖLÜM: Business > ManagerBase]
    // [AMAÇ: Her manager'da tekrar eden try-catch kodunu tek yerde toplamak (DRY + kalıtım)]
    // [İÇERİK: Execute metotları; DataAccessException/ArgumentException/InvalidOperationException → BusinessException]
    public abstract class ManagerBase
    {
        // [BÖLÜM: ManagerBase > Execute (değer döndüren)]
        // [AMAÇ: Verilen işlemi çalıştırır ve sonucunu döndürür; hataları kullanıcı dostu hale getirir]
        // [İÇERİK: BusinessException olduğu gibi geçer; diğer hatalar iç exception korunarak sarılır]
        protected static T Execute<T>(Func<T> operation)
        {
            try
            {
                return operation();
            }
            catch (BusinessException)
            {
                throw;
            }
            catch (DataAccessException ex)
            {
                throw new BusinessException(ex.Message, ex);
            }
            catch (ArgumentException ex)
            {
                // [BÖLÜM: Execute > Entity doğrulama hatası]
                // [AMAÇ: Entity setter mesajı ("Brand cannot be empty." gibi) .NET parametre eki olmadan gösterilir]
                throw new BusinessException(StripParameterSuffix(ex), ex);
            }
            catch (InvalidOperationException ex)
            {
                throw new BusinessException(ex.Message, ex);
            }
            catch (Exception ex)
            {
                throw new BusinessException("An unexpected error occurred: " + ex.Message, ex);
            }
        }

        // [BÖLÜM: ManagerBase > Execute (değer döndürmeyen)]
        // [AMAÇ: Dönüş değeri olmayan işlemler için aynı hata çevirisini uygular]
        protected static void Execute(Action operation)
        {
            Execute(() =>
            {
                operation();
                return true;
            });
        }

        // [BÖLÜM: ManagerBase > StripParameterSuffix (yardımcı)]
        // [AMAÇ: ArgumentException mesajının sonuna .NET'in eklediği " (Parameter 'x')" kısmını atar]
        private static string StripParameterSuffix(ArgumentException ex)
        {
            string message = ex.Message;
            int index = message.LastIndexOf(" (Parameter '", StringComparison.Ordinal);
            return index > 0 ? message[..index] : message;
        }
    }
}
