// [DOSYA: Smartphone.cs] [KATMAN: Entities]
// [AÇIKLAMA: Device soyut sınıfından türeyen akıllı telefon varlığı]

namespace TeknikServisOtomasyonu.Entities
{
    // [BÖLÜM: Entities > Smartphone]
    // [AMAÇ: Telefona özel IMEI alanını ekler ve polimorfik metotları override eder]
    public class Smartphone : Device
    {
        // [BÖLÜM: Smartphone > Imei]
        // [AMAÇ: 15 haneli cihaz kimlik numarası (biçim kontrolü ValidationHelper'da)]
        public string? Imei { get; set; }

        // [BÖLÜM: Smartphone > GetDeviceType (override)]
        // [AMAÇ: TPH ayırt edici değeri olarak 'Smartphone' döndürür]
        public override string GetDeviceType() => "Smartphone";

        // [BÖLÜM: Smartphone > GetSummary (override)]
        // [AMAÇ: Temel özete IMEI bilgisini ekler]
        public override string GetSummary()
        {
            var imei = string.IsNullOrWhiteSpace(Imei) ? string.Empty : $" (IMEI: {Imei})";
            return base.GetSummary() + imei;
        }
    }
}
