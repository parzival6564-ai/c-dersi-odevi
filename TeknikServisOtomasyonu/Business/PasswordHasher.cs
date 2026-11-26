// [DOSYA: PasswordHasher.cs] [KATMAN: Business]
// [AÇIKLAMA: Şifreleri PBKDF2 (SHA256, 100.000 iterasyon, 16 byte salt) ile hash'leyen ve doğrulayan güvenlik sınıfı]

using System.Security.Cryptography;

namespace TeknikServisOtomasyonu.Business
{
    // [BÖLÜM: Business > PasswordHasher]
    // [AMAÇ: Düz metin şifreyi asla saklamadan güvenli hash üretmek ve girişte doğrulamak]
    // [İÇERİK: Rastgele salt, Rfc2898DeriveBytes.Pbkdf2, Base64 çıktı, zamanlama saldırısına karşı FixedTimeEquals]
    public static class PasswordHasher
    {
        // [BÖLÜM: PasswordHasher > Sabitler]
        // [AMAÇ: Algoritma parametreleri (değiştirilirse mevcut hash'ler doğrulanamaz)]
        private const int SaltSize = 16;
        private const int HashSize = 32;
        private const int Iterations = 100_000;
        private static readonly HashAlgorithmName Algorithm = HashAlgorithmName.SHA256;

        // [BÖLÜM: PasswordHasher > HashPassword]
        // [AMAÇ: Şifre için yeni rastgele salt üretir ve PBKDF2 hash'ini hesaplar]
        // [İÇERİK: (hash, salt) ikilisini Base64 metin olarak döndürür; boş şifre kabul edilmez]
        public static (string hash, string salt) HashPassword(string password)
        {
            if (string.IsNullOrEmpty(password))
                throw new ArgumentException("Password cannot be empty.", nameof(password));

            byte[] saltBytes = RandomNumberGenerator.GetBytes(SaltSize);
            byte[] hashBytes = Rfc2898DeriveBytes.Pbkdf2(password, saltBytes, Iterations, Algorithm, HashSize);
            return (Convert.ToBase64String(hashBytes), Convert.ToBase64String(saltBytes));
        }

        // [BÖLÜM: PasswordHasher > Verify]
        // [AMAÇ: Girilen şifrenin kayıtlı hash ile eşleşip eşleşmediğini kontrol eder]
        // [İÇERİK: Aynı salt ile yeniden hash'ler, sabit zamanlı karşılaştırır; bozuk veri gelirse false döner]
        public static bool Verify(string password, string hash, string salt)
        {
            if (string.IsNullOrEmpty(password) || string.IsNullOrEmpty(hash) || string.IsNullOrEmpty(salt))
                return false;

            try
            {
                byte[] saltBytes = Convert.FromBase64String(salt);
                byte[] expected = Convert.FromBase64String(hash);
                byte[] actual = Rfc2898DeriveBytes.Pbkdf2(password, saltBytes, Iterations, Algorithm, expected.Length);
                return CryptographicOperations.FixedTimeEquals(actual, expected);
            }
            catch (FormatException)
            {
                // [BÖLÜM: Verify > Hatalı Base64]
                // [AMAÇ: Veritabanındaki hash/salt bozuksa giriş reddedilir (çökme yerine false)]
                return false;
            }
        }
    }
}
