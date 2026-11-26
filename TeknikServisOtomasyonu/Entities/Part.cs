// [DOSYA: Part.cs] [KATMAN: Entities]
// [AÇIKLAMA: Yedek parça stok kartını temsil eden varlık sınıfı]

namespace TeknikServisOtomasyonu.Entities
{
    // [BÖLÜM: Entities > Part]
    // [AMAÇ: Parts tablosunun nesne karşılığı]
    // [İÇERİK: Ad, benzersiz parça kodu, stok, minimum stok, birim fiyat; negatif değerler engellenir; IsLowStock hesaplanır]
    public class Part : BaseEntity
    {
        // [BÖLÜM: Part > Kapsüllenmiş alanlar]
        // [AMAÇ: Geçersiz (boş / negatif) değer atanmasını engeller]
        private string _name = string.Empty;
        private string _partCode = string.Empty;
        private int _stockQuantity;
        private int _minStock;
        private decimal _unitPrice;

        // [BÖLÜM: Part > Name]
        // [AMAÇ: Parça adı; boş olamaz]
        public string Name
        {
            get => _name;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Part name cannot be empty.", nameof(Name));
                _name = value.Trim();
            }
        }

        // [BÖLÜM: Part > PartCode]
        // [AMAÇ: Benzersiz parça kodu; boş olamaz, büyük harfe çevrilir]
        public string PartCode
        {
            get => _partCode;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Part code cannot be empty.", nameof(PartCode));
                _partCode = value.Trim().ToUpperInvariant();
            }
        }

        // [BÖLÜM: Part > StockQuantity]
        // [AMAÇ: Eldeki stok adedi; negatif olamaz]
        public int StockQuantity
        {
            get => _stockQuantity;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Stock quantity cannot be negative.", nameof(StockQuantity));
                _stockQuantity = value;
            }
        }

        // [BÖLÜM: Part > MinStock]
        // [AMAÇ: Kritik stok eşiği; negatif olamaz]
        public int MinStock
        {
            get => _minStock;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Minimum stock cannot be negative.", nameof(MinStock));
                _minStock = value;
            }
        }

        // [BÖLÜM: Part > UnitPrice]
        // [AMAÇ: Birim satış fiyatı (decimal); negatif olamaz]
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

        // [BÖLÜM: Part > IsLowStock]
        // [AMAÇ: Stok minimum seviyede veya altındaysa true (düşük stok uyarısı)]
        public bool IsLowStock => StockQuantity <= MinStock;

        // [BÖLÜM: Part > ToString]
        // [AMAÇ: ComboBox'ta kod, ad ve stok gösterimi]
        public override string ToString() => $"{PartCode} - {Name} (Stock: {StockQuantity})";
    }
}
