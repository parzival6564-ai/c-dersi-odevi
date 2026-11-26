// [DOSYA: User.cs] [KATMAN: Entities]
// [AÇIKLAMA: Sisteme giriş yapan kullanıcıyı (Admin / Technician) temsil eden varlık sınıfı]

namespace TeknikServisOtomasyonu.Entities
{
    // [BÖLÜM: Entities > User]
    // [AMAÇ: Users tablosunun nesne karşılığı]
    // [İÇERİK: Kullanıcı adı, PBKDF2 şifre hash'i + salt, ad soyad, rol, aktiflik; düz şifre ASLA saklanmaz]
    public class User : BaseEntity
    {
        // [BÖLÜM: User > Kapsüllenmiş alanlar]
        // [AMAÇ: Boş kullanıcı adı / ad soyad atanmasını engeller (kapsülleme)]
        private string _username = string.Empty;
        private string _fullName = string.Empty;

        // [BÖLÜM: User > Username]
        // [AMAÇ: Giriş için kullanılan benzersiz kullanıcı adı; boş olamaz, kenar boşlukları kırpılır]
        public string Username
        {
            get => _username;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Username cannot be empty.", nameof(Username));
                _username = value.Trim();
            }
        }

        // [BÖLÜM: User > FullName]
        // [AMAÇ: Kullanıcının görünen adı; boş olamaz]
        public string FullName
        {
            get => _fullName;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Full name cannot be empty.", nameof(FullName));
                _fullName = value.Trim();
            }
        }

        // [BÖLÜM: User > Güvenlik ve yetki özellikleri]
        // [AMAÇ: Şifre hash'i, salt değeri, rol ve aktiflik durumu]
        public string PasswordHash { get; set; } = string.Empty;

        // [BÖLÜM: Entities > User > Salt]
        // [AMAÇ: Kullanıcıya özel rastgele tuz değeri]
        // [İÇERİK: PBKDF2 hash'ine girdi; aynı şifreler farklı hash üretir]
        public string Salt { get; set; } = string.Empty;

        // [BÖLÜM: Entities > User > Role]
        // [AMAÇ: Kullanıcının yetki rolü (Admin / Technician)]
        // [İÇERİK: Varsayılan Technician; Session.IsAdmin ve RequireAdmin bu değere bakar]
        public UserRole Role { get; set; } = UserRole.Technician;

        // [BÖLÜM: Entities > User > IsActive]
        // [AMAÇ: Hesabın aktif olup olmadığı]
        // [İÇERİK: Pasif kullanıcı giriş yapamaz; kayıt silinmeden devre dışı bırakılabilir]
        public bool IsActive { get; set; } = true;

        // [BÖLÜM: User > Hesaplanan özellikler]
        // [AMAÇ: Rol kontrolünü formlarda kolaylaştırır]
        public bool IsAdmin => Role == UserRole.Admin;

        // [BÖLÜM: User > ToString]
        // [AMAÇ: ComboBox gibi kontrollerde ad soyad + kullanıcı adı gösterimi]
        public override string ToString() => $"{FullName} ({Username})";
    }
}
