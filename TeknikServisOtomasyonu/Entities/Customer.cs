// [DOSYA: Customer.cs] [KATMAN: Entities]
// [AÇIKLAMA: Servise cihaz getiren müşteriyi temsil eden varlık sınıfı]

namespace TeknikServisOtomasyonu.Entities
{
    // [BÖLÜM: Entities > Customer]
    // [AMAÇ: Customers tablosunun nesne karşılığı]
    // [İÇERİK: Ad soyad, telefon, e-posta, adres; ad soyad ve telefon zorunlu (kapsülleme ile korunur)]
    public class Customer : BaseEntity
    {
        // [BÖLÜM: Customer > Kapsüllenmiş alanlar]
        // [AMAÇ: Zorunlu alanların boş atanmasını engeller]
        private string _fullName = string.Empty;
        private string _phone = string.Empty;

        // [BÖLÜM: Customer > FullName]
        // [AMAÇ: Müşteri ad soyadı; boş olamaz]
        public string FullName
        {
            get => _fullName;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Customer name cannot be empty.", nameof(FullName));
                _fullName = value.Trim();
            }
        }

        // [BÖLÜM: Customer > Phone]
        // [AMAÇ: Müşteri telefon numarası; boş olamaz (biçim kontrolü Business katmanındaki ValidationHelper'da)]
        public string Phone
        {
            get => _phone;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Phone cannot be empty.", nameof(Phone));
                _phone = value.Trim();
            }
        }

        // [BÖLÜM: Customer > İsteğe bağlı alanlar]
        // [AMAÇ: E-posta ve adres boş bırakılabilir]
        public string? Email { get; set; }

        // [BÖLÜM: Entities > Customer > Address]
        // [AMAÇ: Müşterinin açık adresi (isteğe bağlı)]
        // [İÇERİK: Null olabilir; veritabanında Customers.Address sütunu]
        public string? Address { get; set; }

        // [BÖLÜM: Entities > Customer > ToString (override - polimorfizm)]
        // [AMAÇ: object.ToString() metodunu ezerek müşteriyi okunabilir biçimde döndürür]
        // [İÇERİK: ComboBox müşteri nesnesini listelerken bu metodu çağırır → "Ahmet Yılmaz - 0532..."]
        public override string ToString() => $"{FullName} - {Phone}";
    }
}
