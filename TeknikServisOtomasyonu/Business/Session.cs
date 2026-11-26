// [DOSYA: Session.cs] [KATMAN: Business]
// [AÇIKLAMA: Oturum açmış kullanıcıyı uygulama boyunca tutan statik oturum sınıfı ve rol kontrolleri]

using TeknikServisOtomasyonu.Entities;

namespace TeknikServisOtomasyonu.Business
{
    // [BÖLÜM: Business > Session]
    // [AMAÇ: Giriş yapan kullanıcıyı tüm formlar ve manager'lar için tek noktada saklamak]
    // [İÇERİK: CurrentUser, IsLoggedIn, IsAdmin, LoginTime, Start/End, RequireLogin/RequireAdmin rol kontrolleri]
    public static class Session
    {
        // [BÖLÜM: Session > Özellikler]
        // [AMAÇ: Oturum bilgileri dışarıdan yalnız okunabilir; değişiklik Start/End ile yapılır]
        public static User? CurrentUser { get; private set; }

        // [BÖLÜM: Business > Session > LoginTime]
        // [AMAÇ: Oturumun açıldığı zaman (oturum yoksa null)]
        // [İÇERİK: Dışarıdan yalnız okunur (private set); Start ile atanır, End ile temizlenir]
        public static DateTime? LoginTime { get; private set; }

        // [BÖLÜM: Business > Session > IsLoggedIn]
        // [AMAÇ: Şu an giriş yapmış bir kullanıcı olup olmadığını söyler]
        // [İÇERİK: CurrentUser null değilse true (hesaplanan, expression-bodied özellik)]
        public static bool IsLoggedIn => CurrentUser != null;

        // [BÖLÜM: Business > Session > IsAdmin]
        // [AMAÇ: Oturumdaki kullanıcının Admin rolünde olup olmadığını söyler]
        // [İÇERİK: Oturum yoksa false; rol bazlı menü/işlem yetkilerinde kullanılır]
        public static bool IsAdmin => CurrentUser?.IsAdmin == true;

        // [BÖLÜM: Session > Start]
        // [AMAÇ: Başarılı girişten sonra kullanıcıyı oturuma yerleştirir ve giriş zamanını kaydeder]
        public static void Start(User user)
        {
            CurrentUser = user ?? throw new ArgumentNullException(nameof(user));
            LoginTime = DateTime.Now;
        }

        // [BÖLÜM: Session > End]
        // [AMAÇ: Çıkış yapıldığında oturum bilgisini temizler]
        public static void End()
        {
            CurrentUser = null;
            LoginTime = null;
        }

        // [BÖLÜM: Session > RequireLogin]
        // [AMAÇ: Oturum yoksa işlemi engeller; varsa oturumdaki kullanıcıyı döndürür]
        public static User RequireLogin()
        {
            return CurrentUser ?? throw new BusinessException("Please log in to perform this operation.");
        }

        // [BÖLÜM: Session > RequireAdmin]
        // [AMAÇ: Yalnız yöneticinin yapabileceği işlemlerde rol kontrolü yapar]
        // [İÇERİK: Önce oturum kontrolü, sonra Admin rolü; değilse BusinessException]
        public static void RequireAdmin()
        {
            RequireLogin();
            if (!IsAdmin)
                throw new BusinessException("This operation requires administrator privileges.");
        }
    }
}
