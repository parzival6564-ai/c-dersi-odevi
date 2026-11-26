// [DOSYA: UserManager.cs] [KATMAN: Business]
// [AÇIKLAMA: Kullanıcı (Admin/Teknisyen) yönetimi için iş kuralları; tüm değişiklikler yalnız Admin yetkisiyle]

using TeknikServisOtomasyonu.DataAccess;
using TeknikServisOtomasyonu.Entities;

namespace TeknikServisOtomasyonu.Business
{
    // [BÖLÜM: Business > UserManager]
    // [AMAÇ: Kullanıcı ekleme, güncelleme, pasife alma, silme ve şifre sıfırlama işlemlerini kurallarla yönetmek]
    // [İÇERİK: RequireAdmin, kullanıcı adı tekilliği, şifre hash'leme, yöneticinin kendini silme/pasife alma/
    //          yetkisini düşürme engeli, sistemde en az bir aktif Admin kalması kuralı]
    public class UserManager : ManagerBase
    {
        // [BÖLÜM: UserManager > Bağımlılıklar]
        // [AMAÇ: Kullanıcı verisine erişim için repository]
        private readonly UserRepository _userRepository;

        // [BÖLÜM: UserManager > Kurucu]
        // [AMAÇ: Varsayılan repository ile veya dışarıdan verilen repository ile oluşturma]
        public UserManager() : this(new UserRepository())
        {
        }

        // [BÖLÜM: Business > UserManager > Kurucu (bağımlılık enjeksiyonu)]
        // [AMAÇ: Dışarıdan verilen UserRepository ile kullanıcı yöneticisini oluşturur]
        // [İÇERİK: Parametresiz kurucu new UserRepository() ile bu kurucuya zincirlenir]
        public UserManager(UserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        // [BÖLÜM: UserManager > Okuma metotları]
        // [AMAÇ: Tüm kullanıcılar (yalnız Admin), tek kullanıcı ve aktif teknisyen listesi (fiş atama ComboBox'ı)]
        public List<User> GetAll()
        {
            Session.RequireAdmin();
            return Execute(() => _userRepository.GetAll());
        }

        // [BÖLÜM: Business > UserManager > GetById]
        // [AMAÇ: Id'si verilen kullanıcıyı getirir]
        // [İÇERİK: Kayıt yoksa BusinessException ('User #id was not found') fırlatır]
        public User GetById(int id)
        {
            return Execute(() => _userRepository.GetById(id)
                                 ?? throw new BusinessException($"User #{id} was not found."));
        }

        // [BÖLÜM: Business > UserManager > GetTechnicians]
        // [AMAÇ: Fiş atamasında seçilebilecek aktif teknisyenleri listeler]
        // [İÇERİK: Servis fişi formundaki teknisyen ComboBox'ının veri kaynağıdır]
        public List<User> GetTechnicians()
        {
            return Execute(() => _userRepository.GetTechnicians());
        }

        // [BÖLÜM: UserManager > Search]
        // [AMAÇ: Kullanıcı adı veya ad soyada göre bellek içinde arama (yalnız Admin)]
        public List<User> Search(string? term)
        {
            List<User> users = GetAll();
            if (string.IsNullOrWhiteSpace(term))
                return users;

            string text = term.Trim();
            return users.Where(u => u.Username.Contains(text, StringComparison.OrdinalIgnoreCase)
                                    || u.FullName.Contains(text, StringComparison.OrdinalIgnoreCase))
                        .ToList();
        }

        // [BÖLÜM: UserManager > Add]
        // [AMAÇ: Yeni kullanıcı ekler; şifre PBKDF2 ile hash'lenir, düz metin asla saklanmaz]
        // [İÇERİK: Rol kontrolü → doğrulama (şifre dahil) → kullanıcı adı tekilliği → hash + salt → INSERT]
        public int Add(User user, string password)
        {
            Session.RequireAdmin();
            if (user == null)
                throw new BusinessException("User information is missing.");

            ValidationHelper.ValidateUser(user)
                .Add(ValidationHelper.Password(password))
                .ThrowIfInvalid();

            return Execute(() =>
            {
                EnsureUsernameIsFree(user.Username, 0);
                var (hash, salt) = PasswordHasher.HashPassword(password);
                user.PasswordHash = hash;
                user.Salt = salt;
                return _userRepository.Add(user);
            });
        }

        // [BÖLÜM: UserManager > Update]
        // [AMAÇ: Kullanıcı adı, ad soyad, rol ve aktiflik bilgisini günceller (şifre değişmez)]
        // [İÇERİK: Yönetici kendi rolünü düşüremez / kendini pasife alamaz; son aktif Admin korunur]
        public void Update(User user)
        {
            Session.RequireAdmin();
            if (user == null)
                throw new BusinessException("User information is missing.");

            ValidationHelper.ValidateUser(user).ThrowIfInvalid();

            Execute(() =>
            {
                User existing = GetById(user.Id);
                EnsureUsernameIsFree(user.Username, user.Id);

                // [BÖLÜM: Update > Kendi hesabını koruma]
                // [AMAÇ: Oturumdaki yönetici kendini kilitleyecek değişiklik yapamaz]
                if (IsCurrentUser(user.Id))
                {
                    if (user.Role != UserRole.Admin)
                        throw new BusinessException("You cannot remove your own administrator role.");
                    if (!user.IsActive)
                        throw new BusinessException("You cannot deactivate your own account.");
                }

                // [BÖLÜM: Update > Son Admin kontrolü]
                // [AMAÇ: Aktif bir Admin'in yetkisi düşürülüyor veya pasife alınıyorsa başka aktif Admin olmalı]
                bool losesAdmin = existing.IsAdmin && existing.IsActive && (!user.IsAdmin || !user.IsActive);
                if (losesAdmin)
                    EnsureAnotherActiveAdminExists(user.Id);

                if (!_userRepository.Update(user))
                    throw new BusinessException($"User #{user.Id} was not found.");
            });
        }

        // [BÖLÜM: UserManager > SetActive]
        // [AMAÇ: Kullanıcıyı aktif/pasif yapar; pasif kullanıcı giriş yapamaz]
        public void SetActive(int userId, bool isActive)
        {
            Session.RequireAdmin();
            Execute(() =>
            {
                User user = GetById(userId);
                if (!isActive)
                {
                    if (IsCurrentUser(userId))
                        throw new BusinessException("You cannot deactivate your own account.");
                    if (user.IsAdmin && user.IsActive)
                        EnsureAnotherActiveAdminExists(userId);
                }

                if (!_userRepository.SetActive(userId, isActive))
                    throw new BusinessException($"User #{userId} was not found.");
            });
        }

        // [BÖLÜM: UserManager > Delete]
        // [AMAÇ: Kullanıcıyı siler; atandığı fişlerde teknisyen alanı boşalır (FK: ON DELETE SET NULL)]
        // [İÇERİK: Kendini silme engeli ve son aktif Admin kontrolü]
        public void Delete(int userId)
        {
            Session.RequireAdmin();
            if (IsCurrentUser(userId))
                throw new BusinessException("You cannot delete your own account.");

            Execute(() =>
            {
                User user = GetById(userId);
                if (user.IsAdmin && user.IsActive)
                    EnsureAnotherActiveAdminExists(userId);

                if (!_userRepository.Delete(userId))
                    throw new BusinessException($"User #{userId} was not found.");
            });
        }

        // [BÖLÜM: UserManager > ResetPassword]
        // [AMAÇ: Yöneticinin, eski şifreyi bilmeden bir kullanıcıya yeni şifre ataması]
        public void ResetPassword(int userId, string newPassword)
        {
            Session.RequireAdmin();
            new ValidationResult()
                .Add(ValidationHelper.Password(newPassword, "New password"))
                .ThrowIfInvalid();

            Execute(() =>
            {
                GetById(userId);
                var (hash, salt) = PasswordHasher.HashPassword(newPassword);
                if (!_userRepository.UpdatePassword(userId, hash, salt))
                    throw new BusinessException($"User #{userId} was not found.");
            });
        }

        // [BÖLÜM: UserManager > Yardımcı metotlar]
        // [AMAÇ: Kullanıcı adı tekilliği, oturumdaki kullanıcı kontrolü ve son Admin koruması]
        private void EnsureUsernameIsFree(string username, int excludeId)
        {
            if (_userRepository.UsernameExists(username, excludeId))
                throw new BusinessException($"Username '{username}' is already taken.");
        }

        // [BÖLÜM: Business > UserManager > IsCurrentUser (yardımcı)]
        // [AMAÇ: Verilen Id'nin oturumdaki kullanıcıya ait olup olmadığını kontrol eder]
        // [İÇERİK: Kullanıcının kendi hesabını silmesini/pasifleştirmesini engelleyen kontroller kullanır]
        private static bool IsCurrentUser(int userId)
        {
            return Session.CurrentUser?.Id == userId;
        }

        // [BÖLÜM: Business > UserManager > EnsureAnotherActiveAdminExists (iş kuralı)]
        // [AMAÇ: Sistemde en az bir aktif yöneticinin kalmasını garanti eder]
        // [İÇERİK: Hariç tutulan kullanıcı dışında aktif Admin yoksa BusinessException; silme/rol düşürme/pasifleştirmede çağrılır]
        private void EnsureAnotherActiveAdminExists(int excludedUserId)
        {
            bool anotherAdmin = _userRepository.GetAll()
                .Any(u => u.Id != excludedUserId && u.IsAdmin && u.IsActive);
            if (!anotherAdmin)
                throw new BusinessException("At least one active administrator must remain in the system.");
        }
    }
}
