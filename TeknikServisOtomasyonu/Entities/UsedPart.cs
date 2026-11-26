// [DOSYA: UsedPart.cs] [KATMAN: Entities]
// [AÇIKLAMA: Bir servis fişinde kullanılan yedek parça satırını temsil eden varlık sınıfı]

namespace TeknikServisOtomasyonu.Entities
{
    // [BÖLÜM: Entities > UsedPart]
    // [AMAÇ: UsedParts (fiş-parça ara tablosu) nesne karşılığı]
    // [İÇERİK: Fiş Id, parça Id, adet (>0), kullanım anındaki birim fiyat, hesaplanan satır toplamı]
    public class UsedPart : BaseEntity
    {
        // [BÖLÜM: UsedPart > Kapsüllenmiş alanlar]
        // [AMAÇ: Adet ve fiyat için geçersiz değerleri engeller]
        private int _quantity = 1;
        private decimal _unitPrice;

        // [BÖLÜM: UsedPart > İlişki alanları]
        // [AMAÇ: Bağlı olduğu servis fişi ve parça]
        public int TicketId { get; set; }

        // [BÖLÜM: Entities > UsedPart > PartId]
        // [AMAÇ: Kullanılan yedek parçanın Id'si]
        // [İÇERİK: FK -> Parts.Id, ON DELETE RESTRICT (kullanılmış parça silinemez)]
        public int PartId { get; set; }

        // [BÖLÜM: UsedPart > Quantity]
        // [AMAÇ: Kullanılan adet; 0 veya negatif olamaz]
        public int Quantity
        {
            get => _quantity;
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Quantity must be greater than zero.", nameof(Quantity));
                _quantity = value;
            }
        }

        // [BÖLÜM: UsedPart > UnitPrice]
        // [AMAÇ: Kullanım anındaki birim fiyat (sonradan parça fiyatı değişse de fiş tutarı korunur)]
        public decimal UnitPrice
        {
            get => _unitPrice;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Unit price cannot be negative.", nameof(UnitPrice));
                _unitPrice = value;
            }
        }

        // [BÖLÜM: UsedPart > Görüntüleme alanları]
        // [AMAÇ: Listelemede parça adı/kodu; Repository JOIN ile doldurur]
        public string PartName { get; set; } = string.Empty;

        // [BÖLÜM: Entities > UsedPart > PartCode]
        // [AMAÇ: Kullanılan parçanın stok kodu]
        // [İÇERİK: Veritabanı sütunu değil; JOIN Parts ile doldurulur, PDF fişte gösterilir]
        public string PartCode { get; set; } = string.Empty;

        // [BÖLÜM: UsedPart > LineTotal]
        // [AMAÇ: Satır toplamı = Adet x Birim Fiyat]
        public decimal LineTotal => Quantity * UnitPrice;
    }
}
