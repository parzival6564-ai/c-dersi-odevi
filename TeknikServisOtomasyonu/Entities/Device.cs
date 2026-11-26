// [DOSYA: Device.cs] [KATMAN: Entities]
// [AÇIKLAMA: Tüm cihaz türlerinin soyut (abstract) temel sınıfı - Laptop ve Smartphone bundan türer]

namespace TeknikServisOtomasyonu.Entities
{
    // [BÖLÜM: Entities > Device]
    // [AMAÇ: Devices tablosunun (TPH) ortak alanlarını tanımlar; doğrudan örneklenemez]
    // [İÇERİK: Polimorfizm için abstract GetDeviceType() ve virtual GetSummary(); ToString() özeti döndürür]
    public abstract class Device : BaseEntity
    {
        // [BÖLÜM: Device > Kapsüllenmiş alanlar]
        // [AMAÇ: Marka/model boş atanmasını engeller]
        private string _brand = string.Empty;
        private string _model = string.Empty;
        private int _customerId;

        // [BÖLÜM: Device > CustomerId]
        // [AMAÇ: Cihazın sahibi olan müşterinin Id'si; pozitif olmalı]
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

        // [BÖLÜM: Device > Brand]
        // [AMAÇ: Cihaz markası; boş olamaz]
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

        // [BÖLÜM: Device > Model]
        // [AMAÇ: Cihaz modeli; boş olamaz]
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

        // [BÖLÜM: Device > Ortak özellikler]
        // [AMAÇ: Seri no, garanti durumu ve işletim sistemi]
        public string? SerialNumber { get; set; }

        // [BÖLÜM: Entities > Device > UnderWarranty]
        // [AMAÇ: Cihazın garanti kapsamında olup olmadığı]
        // [İÇERİK: Veritabanında 0/1 INTEGER olarak saklanır; fiş ekranında bilgi olarak gösterilir]
        public bool UnderWarranty { get; set; }

        // [BÖLÜM: Entities > Device > OsName]
        // [AMAÇ: Cihazın işletim sistemi (Windows, Android, iOS vb.)]
        // [İÇERİK: İsteğe bağlı; Laptop ve Smartphone'da ortak alan olarak tabanda tutulur]
        public string? OsName { get; set; }

        // [BÖLÜM: Device > Görüntüleme alanı]
        // [AMAÇ: Yalnızca listelemede kullanılır; Repository JOIN ile doldurur, veritabanına yazılmaz]
        public string CustomerName { get; set; } = string.Empty;

        // [BÖLÜM: Device > GetDeviceType (abstract)]
        // [AMAÇ: Alt sınıfın türünü döndürür ('Laptop' / 'Smartphone'); TPH DeviceType sütununa yazılır]
        public abstract string GetDeviceType();

        // [BÖLÜM: Device > DeviceType]
        // [AMAÇ: DataGridView'de sütun olarak gösterilebilmesi için GetDeviceType() sarmalayıcısı]
        public string DeviceType => GetDeviceType();

        // [BÖLÜM: Device > GetSummary (virtual)]
        // [AMAÇ: Cihazın kısa özetini döndürür; alt sınıflar türe özel bilgi ekleyerek override eder]
        public virtual string GetSummary() => $"[{GetDeviceType()}] {Brand} {Model}";

        // [BÖLÜM: Device > ToString]
        // [AMAÇ: ComboBox'ta cihaz özeti gösterimi (polimorfik GetSummary çağrısı)]
        public override string ToString() => GetSummary();
    }
}
