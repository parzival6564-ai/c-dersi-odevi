// [DOSYA: Device.cs] [KATMAN: Entities]
// [AÇIKLAMA: Müşteriye ait bir cihazı (Laptop veya Smartphone) temsil eden varlık sınıfı]

namespace TeknikServisOtomasyonu.Entities
{
    // [BÖLÜM: Entities > Device]
    // [AMAÇ: Devices tablosunun nesne karşılığı; BaseEntity'den kalıtımla Id ve CreatedAt alır]
    // [İÇERİK: Müşteri Id, cihaz türü (düz metin: 'Laptop' / 'Smartphone'), marka, model, seri no, garanti;
    //          ToString() override edilerek ComboBox'ta okunabilir özet gösterilir]
    public class Device : BaseEntity
    {
        // [BÖLÜM: Entities > Device > Sabit türler]
        // [AMAÇ: İzin verilen cihaz türlerini tek yerde tutar]
        // [İÇERİK: Formdaki RadioButton'lar ve ValidationHelper bu sabitleri kullanır; veritabanında CHECK kısıtı ile eşleşir]
        public const string TypeLaptop = "Laptop";

        // [BÖLÜM: Entities > Device > TypeSmartphone]
        // [AMAÇ: Akıllı telefon türünün metin değeri]
        // [İÇERİK: Devices.DeviceType sütununa aynen yazılır]
        public const string TypeSmartphone = "Smartphone";

        // [BÖLÜM: Entities > Device > Kapsüllenmiş alanlar]
        // [AMAÇ: Marka/model boş atanmasını ve negatif müşteri Id'sini engeller]
        // [İÇERİK: Değerler property set bloklarında denetlenir (kapsülleme)]
        private string _brand = string.Empty;
        private string _model = string.Empty;
        private int _customerId;

        // [BÖLÜM: Entities > Device > CustomerId]
        // [AMAÇ: Cihazın sahibi olan müşterinin Id'si]
        // [İÇERİK: Negatif değer atanırsa ArgumentException fırlatılır]
        public int CustomerId
        {
            get => _customerId;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Customer Id cannot be negative.", nameof(CustomerId));
                _customerId = value;
            }
        }

        // [BÖLÜM: Entities > Device > DeviceType]
        // [AMAÇ: Cihaz türü ('Laptop' veya 'Smartphone')]
        // [İÇERİK: Düz metin alan; geçerlilik ValidationHelper ve veritabanı CHECK kısıtı ile denetlenir]
        public string DeviceType { get; set; } = TypeLaptop;

        // [BÖLÜM: Entities > Device > Brand]
        // [AMAÇ: Cihaz markası; boş olamaz]
        // [İÇERİK: Kenar boşlukları kırpılarak saklanır]
        public string Brand
        {
            get => _brand;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Brand cannot be empty.", nameof(Brand));
                _brand = value.Trim();
            }
        }

        // [BÖLÜM: Entities > Device > Model]
        // [AMAÇ: Cihaz modeli; boş olamaz]
        // [İÇERİK: Kenar boşlukları kırpılarak saklanır]
        public string Model
        {
            get => _model;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Model cannot be empty.", nameof(Model));
                _model = value.Trim();
            }
        }

        // [BÖLÜM: Entities > Device > SerialNumber]
        // [AMAÇ: Cihazın seri numarası (isteğe bağlı)]
        // [İÇERİK: Boş bırakılırsa veritabanına NULL yazılır]
        public string? SerialNumber { get; set; }

        // [BÖLÜM: Entities > Device > UnderWarranty]
        // [AMAÇ: Cihazın garanti kapsamında olup olmadığı]
        // [İÇERİK: Veritabanında 0/1 INTEGER olarak saklanır; formda CheckBox ile seçilir]
        public bool UnderWarranty { get; set; }

        // [BÖLÜM: Entities > Device > CustomerName]
        // [AMAÇ: Listelemede müşteri adını göstermek]
        // [İÇERİK: Veritabanı sütunu değil; DeviceRepository JOIN ile doldurur]
        public string CustomerName { get; set; } = string.Empty;

        // [BÖLÜM: Entities > Device > ToString (override - polimorfizm)]
        // [AMAÇ: object.ToString() metodunu ezerek cihazın okunabilir özetini döndürür]
        // [İÇERİK: ComboBox bir Device nesnesini listelerken otomatik bu metodu çağırır → "[Laptop] Lenovo ThinkPad T14"]
        public override string ToString() => $"[{DeviceType}] {Brand} {Model}";
    }
}
