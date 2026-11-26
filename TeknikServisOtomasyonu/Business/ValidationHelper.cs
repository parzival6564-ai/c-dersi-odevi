// [DOSYA: ValidationHelper.cs] [KATMAN: Business]
// [AÇIKLAMA: Tüm girişler için ortak doğrulama kuralları (zorunlu alan, e-posta, telefon, IMEI, uzunluk, sayı) ve entity doğrulayıcıları]

using System.Text.RegularExpressions;
using TeknikServisOtomasyonu.Entities;

namespace TeknikServisOtomasyonu.Business
{
    // [BÖLÜM: Business > ValidationHelper]
    // [AMAÇ: Doğrulama kurallarını tek merkezde toplamak; formlar (ErrorProvider) ve manager'lar aynı kuralları kullanır]
    // [İÇERİK: 1) bool döndüren Is... kontrolleri, 2) hata mesajı (string?) döndüren kural metotları,
    //          3) entity bazlı Validate... metotları (ValidationResult döndürür)]
    public static class ValidationHelper
    {
        // [BÖLÜM: ValidationHelper > Sabitler]
        // [AMAÇ: Alan uzunluk sınırları ve şifre kuralı tek yerde tanımlanır]
        public const int MinPasswordLength = 6;
        public const int MinProblemDescriptionLength = 5;
        public const int MaxNameLength = 100;
        public const int MaxEmailLength = 100;
        public const int MaxAddressLength = 250;
        public const int MaxTextLength = 1000;
        public const int MaxShortTextLength = 50;
        public const int MaxRamGb = 512;

        // [BÖLÜM: ValidationHelper > Regex tanımları]
        // [AMAÇ: E-posta formatı ve telefondan atılacak ayraç karakterleri (boşluk, tire, nokta, parantez)]
        private static readonly Regex EmailRegex =
            new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]{2,}$", RegexOptions.Compiled | RegexOptions.IgnoreCase);
        private static readonly Regex PhoneSeparatorRegex = new Regex(@"[\s\-\.\(\)]", RegexOptions.Compiled);

        // =====================================================================
        // 1) Temel kontroller (bool)
        // =====================================================================

        // [BÖLÜM: ValidationHelper > IsValidEmail]
        // [AMAÇ: Basit ve güvenilir e-posta format kontrolü (kullanıcı@alan.uzantı)]
        public static bool IsValidEmail(string? email)
        {
            return !string.IsNullOrWhiteSpace(email) && EmailRegex.IsMatch(email.Trim());
        }

        // [BÖLÜM: ValidationHelper > NormalizePhone]
        // [AMAÇ: Türkiye telefon numarasını standart 11 haneli "0XXXXXXXXXX" biçimine çevirir]
        // [İÇERİK: Boşluk/tire/parantez atılır; +90, 90 veya baştaki 0 eksikliği düzeltilir; geçersizse null döner]
        public static string? NormalizePhone(string? phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
                return null;

            string digits = PhoneSeparatorRegex.Replace(phone.Trim(), string.Empty);
            if (digits.StartsWith("+90"))
                digits = "0" + digits[3..];
            else if (digits.StartsWith("90") && digits.Length == 12)
                digits = "0" + digits[2..];
            else if (!digits.StartsWith("0") && digits.Length == 10)
                digits = "0" + digits;

            // [BÖLÜM: NormalizePhone > Son kontrol]
            // [AMAÇ: 0 + alan/operatör kodu (2-5 ile başlar) + 9 hane = toplam 11 rakam olmalı]
            bool valid = digits.Length == 11
                         && digits[0] == '0'
                         && digits[1] >= '2' && digits[1] <= '5'
                         && digits.All(char.IsDigit);
            return valid ? digits : null;
        }

        // [BÖLÜM: ValidationHelper > IsValidPhone]
        // [AMAÇ: 05XXXXXXXXX, +90 5XX XXX XX XX, 0212 XXX XX XX gibi Türkiye formatlarını kabul eder]
        public static bool IsValidPhone(string? phone) => NormalizePhone(phone) != null;

        // [BÖLÜM: ValidationHelper > IsValidImei]
        // [AMAÇ: IMEI numarasının 15 rakam olduğunu ve Luhn (mod 10) kontrol hanesinin doğru olduğunu denetler]
        // [İÇERİK: Sağdan itibaren her ikinci hane 2 ile çarpılır, 9'dan büyükse 9 çıkarılır; toplam 10'a bölünmeli]
        public static bool IsValidImei(string? imei)
        {
            if (string.IsNullOrWhiteSpace(imei))
                return false;

            string digits = imei.Trim();
            if (digits.Length != 15 || !digits.All(char.IsDigit))
                return false;

            // [BÖLÜM: IsValidImei > Luhn döngüsü]
            // [AMAÇ: Her haneyi sağdan sola dolaşıp Luhn toplamını hesaplar]
            int sum = 0;
            for (int i = 0; i < digits.Length; i++)
            {
                int digit = digits[digits.Length - 1 - i] - '0';
                if (i % 2 == 1)
                {
                    digit *= 2;
                    if (digit > 9)
                        digit -= 9;
                }
                sum += digit;
            }
            return sum % 10 == 0;
        }

        // [BÖLÜM: ValidationHelper > IsStrongEnoughPassword]
        // [AMAÇ: Şifrenin en az MinPasswordLength (6) karakter ve boşluksuz olmasını kontrol eder]
        public static bool IsStrongEnoughPassword(string? password)
        {
            return !string.IsNullOrEmpty(password)
                   && password.Length >= MinPasswordLength
                   && !password.Any(char.IsWhiteSpace);
        }

        // =====================================================================
        // 2) Kural metotları: geçerse null, geçmezse kullanıcıya gösterilecek mesaj döner
        // =====================================================================

        // [BÖLÜM: ValidationHelper > Required]
        // [AMAÇ: Zorunlu metin alanının boş olmadığını kontrol eder]
        public static string? Required(string? value, string fieldName)
        {
            return string.IsNullOrWhiteSpace(value) ? $"{fieldName} is required." : null;
        }

        // [BÖLÜM: ValidationHelper > MaxLength]
        // [AMAÇ: Metnin izin verilen en fazla karakter sayısını aşmadığını kontrol eder (boş metin geçerlidir)]
        public static string? MaxLength(string? value, int maxLength, string fieldName)
        {
            return value != null && value.Trim().Length > maxLength
                ? $"{fieldName} cannot be longer than {maxLength} characters."
                : null;
        }

        // [BÖLÜM: ValidationHelper > MinLength]
        // [AMAÇ: Doldurulmuş metnin en az belirtilen uzunlukta olmasını kontrol eder (boş metni Required yakalar)]
        public static string? MinLength(string? value, int minLength, string fieldName)
        {
            return !string.IsNullOrWhiteSpace(value) && value.Trim().Length < minLength
                ? $"{fieldName} must be at least {minLength} characters."
                : null;
        }

        // [BÖLÜM: ValidationHelper > Email (kural)]
        // [AMAÇ: E-posta isteğe bağlıdır; girildiyse formatı doğru olmalıdır]
        public static string? OptionalEmail(string? email, string fieldName = "Email")
        {
            return !string.IsNullOrWhiteSpace(email) && !IsValidEmail(email)
                ? $"{fieldName} is not a valid email address."
                : null;
        }

        // [BÖLÜM: ValidationHelper > Phone (kural)]
        // [AMAÇ: Zorunlu telefon alanının dolu ve Türkiye formatında olmasını kontrol eder]
        public static string? Phone(string? phone, string fieldName = "Phone")
        {
            if (string.IsNullOrWhiteSpace(phone))
                return $"{fieldName} is required.";
            return IsValidPhone(phone)
                ? null
                : $"{fieldName} must be a valid Turkish phone number (e.g. 0532 123 45 67).";
        }

        // [BÖLÜM: ValidationHelper > NonNegative / Positive]
        // [AMAÇ: Para ve adet alanlarının negatif / sıfır olmamasını kontrol eder]
        public static string? NonNegative(decimal value, string fieldName)
        {
            return value < 0 ? $"{fieldName} cannot be negative." : null;
        }

        // [BÖLÜM: Business > ValidationHelper > NonNegative (int)]
        // [AMAÇ: Tam sayı alanın (örn. stok adedi) negatif olmadığını doğrular]
        // [İÇERİK: Geçerliyse null, değilse '<alan> cannot be negative.' mesajı döner (decimal sürümünün aşırı yüklemesi)]
        public static string? NonNegative(int value, string fieldName)
        {
            return value < 0 ? $"{fieldName} cannot be negative." : null;
        }

        // [BÖLÜM: Business > ValidationHelper > Positive (decimal)]
        // [AMAÇ: Para alanı için negatif değer kontrolü yapar]
        // [İÇERİK: value < 0 ise hata mesajı, aksi halde null döner (sıfır kabul edilir)]
        public static string? Positive(decimal value, string fieldName)
        {
            return value <= 0 ? $"{fieldName} must be greater than zero." : null;
        }

        // [BÖLÜM: Business > ValidationHelper > Positive (int)]
        // [AMAÇ: Adet gibi tam sayı alanın sıfırdan büyük olmasını doğrular]
        // [İÇERİK: value <= 0 ise '<alan> must be greater than zero.' mesajı, aksi halde null]
        public static string? Positive(int value, string fieldName)
        {
            return value <= 0 ? $"{fieldName} must be greater than zero." : null;
        }

        // [BÖLÜM: ValidationHelper > Password (kural)]
        // [AMAÇ: Şifre kuralını kullanıcıya açıklayan mesajla döndürür]
        public static string? Password(string? password, string fieldName = "Password")
        {
            return IsStrongEnoughPassword(password)
                ? null
                : $"{fieldName} must be at least {MinPasswordLength} characters and must not contain spaces.";
        }

        // [BÖLÜM: ValidationHelper > DateRange (kural)]
        // [AMAÇ: Başlangıç tarihinin bitiş tarihinden sonra olmamasını kontrol eder (gün bazında)]
        public static string? DateRange(DateTime from, DateTime to)
        {
            return from.Date > to.Date ? "Start date cannot be later than end date." : null;
        }

        // =====================================================================
        // 3) Entity doğrulayıcıları: tüm hatalar tek ValidationResult içinde toplanır
        // =====================================================================

        // [BÖLÜM: ValidationHelper > ValidateCustomer]
        // [AMAÇ: Müşteri kaydının ad, telefon, e-posta ve adres kurallarını kontrol eder]
        public static ValidationResult ValidateCustomer(Customer customer)
        {
            return new ValidationResult()
                .Add(Required(customer.FullName, "Full name"))
                .Add(MaxLength(customer.FullName, MaxNameLength, "Full name"))
                .Add(Phone(customer.Phone))
                .Add(OptionalEmail(customer.Email))
                .Add(MaxLength(customer.Email, MaxEmailLength, "Email"))
                .Add(MaxLength(customer.Address, MaxAddressLength, "Address"));
        }

        // [BÖLÜM: ValidationHelper > ValidateDevice]
        // [AMAÇ: Cihazın ortak alanlarını ve türe özgü alanlarını (Laptop RAM, Smartphone IMEI) kontrol eder]
        // [İÇERİK: Polimorfik tür kontrolü (pattern matching) ile alt sınıf alanlarına erişilir]
        public static ValidationResult ValidateDevice(Device device)
        {
            var result = new ValidationResult()
                .AddIf(device.CustomerId <= 0, "Please select a customer.")
                .Add(Required(device.Brand, "Brand"))
                .Add(MaxLength(device.Brand, MaxShortTextLength, "Brand"))
                .Add(Required(device.Model, "Model"))
                .Add(MaxLength(device.Model, MaxShortTextLength, "Model"))
                .Add(MaxLength(device.SerialNumber, MaxShortTextLength, "Serial number"))
                .Add(MaxLength(device.OsName, MaxShortTextLength, "Operating system"));

            // [BÖLÜM: ValidateDevice > Türe özgü kurallar]
            // [AMAÇ: Laptop için RAM aralığı, Smartphone için (girildiyse) IMEI Luhn kontrolü]
            if (device is Laptop laptop)
            {
                result.AddIf(laptop.RamGb > MaxRamGb, $"RAM cannot be more than {MaxRamGb} GB.")
                      .Add(MaxLength(laptop.Processor, MaxShortTextLength, "Processor"));
            }
            else if (device is Smartphone phone)
            {
                result.AddIf(!string.IsNullOrWhiteSpace(phone.Imei) && !IsValidImei(phone.Imei),
                    "IMEI must be 15 digits with a valid check digit.");
            }
            return result;
        }

        // [BÖLÜM: ValidationHelper > ValidatePart]
        // [AMAÇ: Yedek parçanın kod, ad, stok, minimum stok ve fiyat kurallarını kontrol eder]
        public static ValidationResult ValidatePart(Part part)
        {
            return new ValidationResult()
                .Add(Required(part.PartCode, "Part code"))
                .Add(MaxLength(part.PartCode, MaxShortTextLength, "Part code"))
                .Add(Required(part.Name, "Part name"))
                .Add(MaxLength(part.Name, MaxNameLength, "Part name"))
                .Add(NonNegative(part.StockQuantity, "Stock quantity"))
                .Add(NonNegative(part.MinStock, "Minimum stock"))
                .Add(Positive(part.UnitPrice, "Unit price"));
        }

        // [BÖLÜM: ValidationHelper > ValidateUser]
        // [AMAÇ: Kullanıcı adı ve ad soyad kurallarını kontrol eder]
        // [İÇERİK: Şifre ayrı kontrol edilir (Password kuralı), çünkü güncellemede şifre değişmez]
        public static ValidationResult ValidateUser(User user)
        {
            return new ValidationResult()
                .Add(Required(user.Username, "Username"))
                .Add(MaxLength(user.Username, MaxShortTextLength, "Username"))
                .AddIf(!string.IsNullOrWhiteSpace(user.Username) && user.Username.Any(char.IsWhiteSpace),
                    "Username must not contain spaces.")
                .Add(Required(user.FullName, "Full name"))
                .Add(MaxLength(user.FullName, MaxNameLength, "Full name"));
        }

        // [BÖLÜM: ValidationHelper > ValidateTicket]
        // [AMAÇ: Servis fişinin cihaz, arıza açıklaması, işçilik ücreti ve tarih kurallarını kontrol eder]
        // [İÇERİK: Arıza açıklaması en az 5 karakter; tahmini teslim tarihi kabul tarihinden önce olamaz]
        public static ValidationResult ValidateTicket(ServiceTicket ticket)
        {
            return new ValidationResult()
                .AddIf(ticket.DeviceId <= 0, "Please select a device.")
                .Add(Required(ticket.ProblemDescription, "Problem description"))
                .Add(MinLength(ticket.ProblemDescription, MinProblemDescriptionLength, "Problem description"))
                .Add(MaxLength(ticket.ProblemDescription, MaxTextLength, "Problem description"))
                .Add(MaxLength(ticket.Diagnosis, MaxTextLength, "Diagnosis"))
                .Add(NonNegative(ticket.LaborCost, "Labor cost"))
                .AddIf(ticket.EstimatedDate.HasValue && ticket.EstimatedDate.Value.Date < ticket.ReceivedDate.Date,
                    "Estimated date cannot be earlier than the received date.");
        }
    }
}
