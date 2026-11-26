// [DOSYA: ValidationHelper.cs] [KATMAN: Business]
// [AÇIKLAMA: Tüm girişler için ortak doğrulama kuralları (zorunlu alan, e-posta, telefon, uzunluk, sayı, cihaz türü) ve entity doğrulayıcıları]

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

        // [BÖLÜM: Business > ValidationHelper > NonNegative]
        // [AMAÇ: Para alanının (ücret) negatif olmamasını kontrol eder]
        // [İÇERİK: Geçerliyse null, değilse '<alan> cannot be negative.' mesajı döner]
        public static string? NonNegative(decimal value, string fieldName)
        {
            return value < 0 ? $"{fieldName} cannot be negative." : null;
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

        // [BÖLÜM: Business > ValidationHelper > IsValidDeviceType]
        // [AMAÇ: Cihaz türünün yalnız 'Laptop' veya 'Smartphone' olmasını kontrol eder]
        // [İÇERİK: Device sınıfındaki sabitlerle karşılaştırılır; veritabanındaki CHECK kısıtıyla aynı kural]
        public static bool IsValidDeviceType(string? deviceType)
        {
            return deviceType == Device.TypeLaptop || deviceType == Device.TypeSmartphone;
        }

        // [BÖLÜM: Business > ValidationHelper > ValidateDevice]
        // [AMAÇ: Cihazın müşteri, tür, marka, model ve seri no kurallarını kontrol eder]
        // [İÇERİK: Tüm hatalar tek ValidationResult içinde toplanır]
        public static ValidationResult ValidateDevice(Device device)
        {
            return new ValidationResult()
                .AddIf(device.CustomerId <= 0, "Please select a customer.")
                .AddIf(!IsValidDeviceType(device.DeviceType), "Device type must be Laptop or Smartphone.")
                .Add(Required(device.Brand, "Brand"))
                .Add(MaxLength(device.Brand, MaxShortTextLength, "Brand"))
                .Add(Required(device.Model, "Model"))
                .Add(MaxLength(device.Model, MaxShortTextLength, "Model"))
                .Add(MaxLength(device.SerialNumber, MaxShortTextLength, "Serial number"));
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

        // [BÖLÜM: Business > ValidationHelper > ValidateTicket]
        // [AMAÇ: Servis fişinin cihaz, arıza açıklaması ve ücret kurallarını kontrol eder]
        // [İÇERİK: Arıza açıklaması en az 5 karakter; ücret negatif olamaz]
        public static ValidationResult ValidateTicket(ServiceTicket ticket)
        {
            return new ValidationResult()
                .AddIf(ticket.DeviceId <= 0, "Please select a device.")
                .Add(Required(ticket.ProblemDescription, "Problem description"))
                .Add(MinLength(ticket.ProblemDescription, MinProblemDescriptionLength, "Problem description"))
                .Add(MaxLength(ticket.ProblemDescription, MaxTextLength, "Problem description"))
                .Add(NonNegative(ticket.LaborCost, "Price"));
        }
    }
}
