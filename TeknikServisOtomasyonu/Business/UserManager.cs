// [DOSYA: UserManager.cs] [KATMAN: Business]
// [AÇIKLAMA: Kullanıcı (Admin/Teknisyen) yönetimi için iş kuralları; tüm değişiklikler yalnız Admin yetkisiyle]

using TeknikServisOtomasyonu.DataAccess;
using TeknikServisOtomasyonu.Entities;

namespace TeknikServisOtomasyonu.Business
{
    // [BÖLÜM: Business > UserManager]
    // [AMAÇ: Kullanıcı ekleme, güncelleme, silme ve şifre sıfırlama işlemlerini kurallarla yönetmek]
    // [İÇERİK: RequireAdmin, kullanıcı adı tekilliği, şifre hash'leme, yöneticinin kendini silme /
    //          yetkisini düşürme engeli, sistemde en az bir Admin kalması kuralı]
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
        // [AMAÇ: Tüm kullanıcılar (yalnız Admin), tek kullanıcı ve teknisyen listesi]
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
        // [AMAÇ: Sistemdeki teknisyenleri listeler]
        // [İÇERİK: Self-test ve raporlama amaçlı; fiş ataması TicketManager.ChooseTechnician ile otomatik yapılır]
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
        // [AMAÇ: Kullanıcı adı, ad soyad ve rol bilgisini günceller (şifre değişmez)]
        // [İÇERİK: Yönetici kendi Admin rolünü kaldıramaz; sistemde en az bir Admin kalmalıdır]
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
                if (IsCurrentUser(user.Id) && user.Role != UserRole.Admin)
                    throw new BusinessException("You cannot remove your own administrator role.");

                // [BÖLÜM: Update > Son Admin kontrolü]
                // [AMAÇ: Bir Admin'in yetkisi düşürülüyorsa sistemde başka Admin olmalı]
                if (existing.IsAdmin && !user.IsAdmin)
                    EnsureAnotherAdminExists(user.Id);

                if (!_userRepository.Update(user))
                    throw new BusinessException($"User #{user.Id} was not found.");
            });
        }

        // [BÖLÜM: UserManager > Delete]
        // [AMAÇ: Kullanıcıyı siler; atandığı fişlerde teknisyen alanı boşalır (FK: ON DELETE SET NULL)]
        // [İÇERİK: Kendini silme engeli ve son Admin kontrolü]
        public void Delete(int userId)
        {
            Session.RequireAdmin();
            if (IsCurrentUser(userId))
                throw new BusinessException("You cannot delete your own account.");

            Execute(() =>
            {
                User user = GetById(userId);
                if (user.IsAdmin)
                    EnsureAnotherAdminExists(userId);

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
        // [İÇERİK: Kullanıcının kendi hesabını silmesini / kendi Admin rolünü kaldırmasını engelleyen kontroller kullanır]
        private static bool IsCurrentUser(int userId)
        {
            return Session.CurrentUser?.Id == userId;
        }

        // [BÖLÜM: Business > UserManager > EnsureAnotherAdminExists (iş kuralı)]
        // [AMAÇ: Sistemde en az bir yöneticinin kalmasını garanti eder]
        // [İÇERİK: Hariç tutulan kullanıcı dışında Admin yoksa BusinessException; silme ve rol düşürmede çağrılır]
        private void EnsureAnotherAdminExists(int excludedUserId)
        {
            bool anotherAdmin = _userRepository.GetAll()
                .Any(u => u.Id != excludedUserId && u.IsAdmin);
            if (!anotherAdmin)
                throw new BusinessException("At least one administrator must remain in the system.");
        }
    }
}
