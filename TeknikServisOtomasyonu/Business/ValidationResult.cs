// [DOSYA: ValidationResult.cs] [KATMAN: Business]
// [AÇIKLAMA: Doğrulama hatalarını toplayan ve gerekirse tek bir BusinessException olarak fırlatan sonuç nesnesi]

namespace TeknikServisOtomasyonu.Business
{
    // [BÖLÜM: Business > ValidationResult]
    // [AMAÇ: Bir formdaki TÜM hataları tek seferde toplamak (kullanıcı hataları tek tek değil, birlikte görür)]
    // [İÇERİK: Errors listesi, IsValid, birleştirilmiş ErrorMessage, Add/AddIf yardımcıları, ThrowIfInvalid]
    public class ValidationResult
    {
        // [BÖLÜM: ValidationResult > Alanlar ve özellikler]
        // [AMAÇ: Hata listesi dışarıya salt okunur verilir; ekleme yalnız Add metotlarıyla yapılır (kapsülleme)]
        private readonly List<string> _errors = new List<string>();

        // [BÖLÜM: Business > ValidationResult > Errors]
        // [AMAÇ: Toplanan doğrulama hatalarını salt okunur olarak dışarı verir]
        // [İÇERİK: Liste dışarıdan değiştirilemez; ekleme yalnız Add ile yapılır (kapsülleme)]
        public IReadOnlyList<string> Errors => _errors;

        // [BÖLÜM: Business > ValidationResult > IsValid]
        // [AMAÇ: Hiç hata yoksa true döner]
        // [İÇERİK: _errors.Count == 0 hesaplanan özelliği; ThrowIfInvalid bu değere bakar]
        public bool IsValid => _errors.Count == 0;

        // [BÖLÜM: Business > ValidationResult > ErrorMessage]
        // [AMAÇ: Tüm hataları kullanıcıya tek mesaj kutusunda göstermek için birleştirir]
        // [İÇERİK: Hatalar Environment.NewLine ile alt alta eklenir]
        public string ErrorMessage => string.Join(Environment.NewLine, _errors);

        // [BÖLÜM: ValidationResult > Add]
        // [AMAÇ: Kural metodundan dönen hata mesajını ekler; null/boş ise (kural geçti) hiçbir şey yapmaz]
        public ValidationResult Add(string? error)
        {
            if (!string.IsNullOrWhiteSpace(error))
                _errors.Add(error);
            return this;
        }

        // [BÖLÜM: ValidationResult > AddIf]
        // [AMAÇ: Koşul sağlanıyorsa verilen hata mesajını ekler]
        public ValidationResult AddIf(bool condition, string error)
        {
            if (condition)
                _errors.Add(error);
            return this;
        }

        // [BÖLÜM: ValidationResult > ThrowIfInvalid]
        // [AMAÇ: Hata varsa tüm mesajları alt alta birleştirip BusinessException fırlatır]
        public void ThrowIfInvalid()
        {
            if (!IsValid)
                throw new BusinessException(ErrorMessage);
        }
    }
}
