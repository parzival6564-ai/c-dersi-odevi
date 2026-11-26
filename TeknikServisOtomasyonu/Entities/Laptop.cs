// [DOSYA: Laptop.cs] [KATMAN: Entities]
// [AÇIKLAMA: Device soyut sınıfından türeyen dizüstü bilgisayar varlığı]

namespace TeknikServisOtomasyonu.Entities
{
    // [BÖLÜM: Entities > Laptop]
    // [AMAÇ: Laptop'a özel alanları (işlemci, RAM) ekler ve polimorfik metotları override eder]
    public class Laptop : Device
    {
        // [BÖLÜM: Laptop > Kapsüllenmiş alan]
        // [AMAÇ: RAM miktarının negatif olmasını engeller]
        private int _ramGb;

        // [BÖLÜM: Laptop > Processor]
        // [AMAÇ: İşlemci modeli (isteğe bağlı)]
        public string? Processor { get; set; }

        // [BÖLÜM: Laptop > RamGb]
        // [AMAÇ: RAM kapasitesi (GB); negatif olamaz, 0 = bilinmiyor]
        public int RamGb
        {
            get => _ramGb;
            set
            {
                if (value < 0)
                    throw new ArgumentException("RAM cannot be negative.", nameof(RamGb));
                _ramGb = value;
            }
        }

        // [BÖLÜM: Laptop > GetDeviceType (override)]
        // [AMAÇ: TPH ayırt edici değeri olarak 'Laptop' döndürür]
        public override string GetDeviceType() => "Laptop";

        // [BÖLÜM: Laptop > GetSummary (override)]
        // [AMAÇ: Temel özete işlemci ve RAM bilgisini ekler]
        public override string GetSummary()
        {
            var extra = RamGb > 0 ? $", {RamGb} GB RAM" : string.Empty;
            var cpu = string.IsNullOrWhiteSpace(Processor) ? string.Empty : $" ({Processor}{extra})";
            return base.GetSummary() + cpu;
        }
    }
}
