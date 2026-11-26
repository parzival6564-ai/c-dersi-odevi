// [DOSYA: AuthService.cs] [KATMAN: Business]
// [AÇIKLAMA: Kullanıcı girişi, çıkışı ve şifre değiştirme işlemlerini yöneten kimlik doğrulama servisi]

using TeknikServisOtomasyonu.DataAccess;
using TeknikServisOtomasyonu.Entities;

namespace TeknikServisOtomasyonu.Business
{
    // [BÖLÜM: Business > AuthService]
    // [AMAÇ: Kullanıcı adı/şifre doğrulayıp oturumu başlatmak ve şifre değişikliğini güvenli yapmak]
    // [İÇERİK: PBKDF2 doğrulama (PasswordHasher), pasif kullanıcı engeli, genel hata mesajı (kullanıcı adı ifşa edilmez)]
    public class AuthService : ManagerBase
    {
        // [BÖLÜM: AuthService > Sabitler ve bağımlılıklar]
        // [AMAÇ: Yanlış kullanıcı adı ve yanlış şifre için AYNI mesaj verilir (hesap tahmini engellenir)]
        private const string InvalidCredentialsMessage = "Invalid username or password.";
        private readonly UserRepository _userRepository;

        // [BÖLÜM: AuthService > Kurucu]
        // [AMAÇ: Repository'yi oluşturur; test için dışarıdan da verilebilir]
        public AuthService() : this(new UserRepository())
        {
        }

        // [BÖLÜM: Business > AuthService > Kurucu (bağımlılık enjeksiyonu)]
        // [AMAÇ: Dışarıdan verilen UserRepository ile servisi oluşturur (test edilebilirlik için)]
        // [İÇERİK: Parametresiz kurucu bu kurucuyu new UserRepository() ile çağırır; alan _userRepository'ye atanır]
        public AuthService(UserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        // [BÖLÜM: AuthService > Login]
        // [AMAÇ: Kimlik bilgilerini doğrular, başarılıysa Session.Start ile oturumu açar]
        // [İÇERİK: Boş alan kontrolü → kullanıcıyı bul → şifre doğrula → aktiflik kontrolü → oturum başlat]
        public User Login(string username, string password)
        {
            // [BÖLÜM: Login > Giriş doğrulama]
            // [AMAÇ: Veritabanına gitmeden önce boş alanları yakalar]
            new ValidationResult()
                .Add(ValidationHelper.Required(username, "Username"))
                .Add(ValidationHelper.Required(password, "Password"))
                .ThrowIfInvalid();

            return Execute(() =>
            {
                // [BÖLÜM: Login > Kimlik kontrolü]
                // [AMAÇ: Kullanıcı yoksa veya şifre tutmuyorsa aynı genel mesaj fırlatılır]
                User? user = _userRepository.GetByUsername(username.Trim());
                if (user == null || !PasswordHasher.Verify(password, user.PasswordHash, user.Salt))
                    throw new BusinessException(InvalidCredentialsMessage);

                // [BÖLÜM: Login > Aktiflik kontrolü]
                // [AMAÇ: Pasife alınmış hesap doğru şifreyle bile giriş yapamaz]
                if (!user.IsActive)
                    throw new BusinessException("This account is inactive. Please contact the administrator.");

                Session.Start(user);
                return user;
            });
        }

        // [BÖLÜM: AuthService > Logout]
        // [AMAÇ: Oturumu kapatır]
        public void Logout()
        {
            Session.End();
        }

        // [BÖLÜM: AuthService > ChangePassword]
        // [AMAÇ: Kullanıcının kendi şifresini eski şifresini doğrulayarak değiştirmesi]
        // [İÇERİK: Yalnız oturumdaki kullanıcı kendi şifresini değiştirebilir (yönetici için UserManager.ResetPassword);
        //          yeni şifre kural kontrolü, eski şifreyle aynı olamaz, yeni salt + hash kaydedilir]
        public void ChangePassword(int userId, string oldPassword, string newPassword)
        {
            // [BÖLÜM: ChangePassword > Rol/sahiplik kontrolü]
            // [AMAÇ: Başka bir kullanıcının şifresinin bu yolla değiştirilmesini engeller]
            User current = Session.RequireLogin();
            if (current.Id != userId)
                throw new BusinessException("You can only change your own password.");

            // [BÖLÜM: ChangePassword > Giriş doğrulama]
            // [AMAÇ: Eski şifre zorunlu, yeni şifre kurala uygun ve eskisinden farklı olmalı]
            new ValidationResult()
                .Add(ValidationHelper.Required(oldPassword, "Current password"))
                .Add(ValidationHelper.Password(newPassword, "New password"))
                .AddIf(!string.IsNullOrEmpty(oldPassword) && oldPassword == newPassword,
                    "New password must be different from the current password.")
                .ThrowIfInvalid();

            Execute(() =>
            {
                // [BÖLÜM: ChangePassword > Eski şifre doğrulama ve kayıt]
                // [AMAÇ: Eski şifre doğruysa yeni hash/salt üretilip veritabanına yazılır]
                User user = _userRepository.GetById(userId)
                            ?? throw new BusinessException("User was not found.");
                if (!PasswordHasher.Verify(oldPassword, user.PasswordHash, user.Salt))
                    throw new BusinessException("Current password is incorrect.");

                var (hash, salt) = PasswordHasher.HashPassword(newPassword);
                if (!_userRepository.UpdatePassword(userId, hash, salt))
                    throw new BusinessException("Password could not be changed.");

                // [BÖLÜM: ChangePassword > Oturum güncelleme]
                // [AMAÇ: Oturumdaki kullanıcı nesnesinin hash bilgisi de güncel tutulur]
                current.PasswordHash = hash;
                current.Salt = salt;
            });
        }
    }
}
