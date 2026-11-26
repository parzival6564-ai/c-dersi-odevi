// [DOSYA: User.cs] [KATMAN: Entities]
// [AÇIKLAMA: Sisteme giriş yapan kullanıcıyı (Admin / Technician) temsil eden varlık sınıfı]

namespace TeknikServisOtomasyonu.Entities
{
    // [BÖLÜM: Entities > User]
    // [AMAÇ: Users tablosunun nesne karşılığı]
    // [İÇERİK: Kullanıcı adı, PBKDF2 şifre hash'i + salt, ad soyad, rol; düz şifre ASLA saklanmaz]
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

        // [BÖLÜM: Entities > User > PasswordHash]
        // [AMAÇ: PBKDF2 ile üretilmiş şifre özeti]
        // [İÇERİK: Base64 metin; düz şifre hiçbir zaman saklanmaz]
        public string PasswordHash { get; set; } = string.Empty;

        // [BÖLÜM: Entities > User > Salt]
        // [AMAÇ: Kullanıcıya özel rastgele tuz değeri]
        // [İÇERİK: PBKDF2 hash'ine girdi; aynı şifreler farklı hash üretir]
        public string Salt { get; set; } = string.Empty;

        // [BÖLÜM: Entities > User > Role]
        // [AMAÇ: Kullanıcının yetki rolü (Admin / Technician)]
        // [İÇERİK: Varsayılan Technician; Session.IsAdmin ve RequireAdmin bu değere bakar]
        public UserRole Role { get; set; } = UserRole.Technician;

        // [BÖLÜM: User > Hesaplanan özellikler]
        // [AMAÇ: Rol kontrolünü formlarda kolaylaştırır]
        public bool IsAdmin => Role == UserRole.Admin;

        // [BÖLÜM: Entities > User > ToString (override - polimorfizm)]
        // [AMAÇ: object.ToString() metodunu ezerek kullanıcının okunabilir adını döndürür]
        // [İÇERİK: "Ad Soyad (kullanıcıadı)" biçimi; liste ve loglarda kullanılır]
        public override string ToString() => $"{FullName} ({Username})";
    }
}
