// [DOSYA: InventoryManager.cs] [KATMAN: Business]
// [AÇIKLAMA: Yedek parça stoğu için iş kuralları: yetki kontrolü, parça kodu tekilliği, stok girişi, düşük stok uyarısı]

using System.Text;
using TeknikServisOtomasyonu.DataAccess;
using TeknikServisOtomasyonu.Entities;

namespace TeknikServisOtomasyonu.Business
{
    // [BÖLÜM: Business > InventoryManager]
    // [AMAÇ: Stok kayıtlarını yönetmek; teknisyenler yalnız görüntüler, değişiklikleri yalnız Admin yapar]
    // [İÇERİK: GetAll/GetById/Search/GetLowStockParts, Add/Update/Delete/RestockPart (Admin), uyarı metni üretimi]
    public class InventoryManager : ManagerBase
    {
        // [BÖLÜM: InventoryManager > Bağımlılıklar]
        // [AMAÇ: Parça verisine erişim için repository]
        private readonly PartRepository _partRepository;

        // [BÖLÜM: InventoryManager > Kurucu]
        // [AMAÇ: Varsayılan repository ile veya dışarıdan verilen repository ile oluşturma]
        public InventoryManager() : this(new PartRepository())
        {
        }

        // [BÖLÜM: Business > InventoryManager > Kurucu (bağımlılık enjeksiyonu)]
        // [AMAÇ: Dışarıdan verilen PartRepository ile stok yöneticisini oluşturur]
        // [İÇERİK: Parametresiz kurucu new PartRepository() ile bu kurucuya zincirlenir]
        public InventoryManager(PartRepository partRepository)
        {
            _partRepository = partRepository;
        }

        // [BÖLÜM: InventoryManager > Okuma metotları]
        // [AMAÇ: Tüm parçalar, tek parça, arama ve minimum stok seviyesindeki/altındaki parçalar]
        public List<Part> GetAll()
        {
            return Execute(() => _partRepository.GetAll());
        }

        // [BÖLÜM: Business > InventoryManager > GetById]
        // [AMAÇ: Id'si verilen yedek parçayı getirir]
        // [İÇERİK: Kayıt yoksa BusinessException ('Part #id was not found') fırlatır]
        public Part GetById(int id)
        {
            return Execute(() => _partRepository.GetById(id)
                                 ?? throw new BusinessException($"Part #{id} was not found."));
        }

        // [BÖLÜM: Business > InventoryManager > Search]
        // [AMAÇ: Parça adı/koduna göre arama yapar]
        // [İÇERİK: Terim boşsa tüm parçalar; değilse kırpılmış terimle repository LIKE araması]
        public List<Part> Search(string? term)
        {
            if (string.IsNullOrWhiteSpace(term))
                return GetAll();
            return Execute(() => _partRepository.Search(term.Trim()));
        }

        // [BÖLÜM: Business > InventoryManager > GetLowStockParts]
        // [AMAÇ: Stok miktarı kritik seviyeye (Part.MinStock) inmiş veya altına düşmüş parçaları listeler]
        // [İÇERİK: Dashboard uyarısı ve stok ekranındaki kritik stok filtresi bu metodu kullanır]
        public List<Part> GetLowStockParts()
        {
            return Execute(() => _partRepository.GetLowStock());
        }

        // [BÖLÜM: InventoryManager > Add]
        // [AMAÇ: Yeni parça ekler (yalnız Admin); parça kodu benzersiz olmalı]
        // [İÇERİK: Rol kontrolü → doğrulama → kod tekilliği → INSERT]
        public int Add(Part part)
        {
            Session.RequireAdmin();
            return Execute(() =>
            {
                Prepare(part);
                return _partRepository.Add(part);
            });
        }

        // [BÖLÜM: InventoryManager > Update]
        // [AMAÇ: Parça bilgilerini (fiyat dahil) günceller (yalnız Admin)]
        public void Update(Part part)
        {
            Session.RequireAdmin();
            Execute(() =>
            {
                Prepare(part);
                if (!_partRepository.Update(part))
                    throw new BusinessException($"Part #{part.Id} was not found.");
            });
        }

        // [BÖLÜM: InventoryManager > Delete]
        // [AMAÇ: Parçayı siler (yalnız Admin); fişlerde kullanılmışsa repository anlaşılır mesajla reddeder]
        public void Delete(int id)
        {
            Session.RequireAdmin();
            Execute(() =>
            {
                if (!_partRepository.Delete(id))
                    throw new BusinessException($"Part #{id} was not found.");
            });
        }

        // [BÖLÜM: InventoryManager > RestockPart]
        // [AMAÇ: Depoya gelen parçayı stoğa ekler (yalnız Admin) ve güncel parçayı döndürür]
        // [İÇERİK: Adet > 0 kontrolü, AdjustStock ile atomik artırma]
        public Part RestockPart(int partId, int quantity)
        {
            Session.RequireAdmin();
            new ValidationResult()
                .Add(ValidationHelper.Positive(quantity, "Quantity"))
                .ThrowIfInvalid();

            return Execute(() =>
            {
                if (!_partRepository.AdjustStock(partId, quantity))
                    throw new BusinessException($"Part #{partId} was not found.");
                return GetById(partId);
            });
        }

        // [BÖLÜM: InventoryManager > GetStockWarning]
        // [AMAÇ: Tek parça için düşük stok uyarı metni üretir; stok yeterliyse null döner]
        public static string? GetStockWarning(Part part)
        {
            if (!part.IsLowStock)
                return null;
            return part.StockQuantity == 0
                ? $"{part.Name} ({part.PartCode}) is out of stock."
                : $"{part.Name} ({part.PartCode}) is low on stock: {part.StockQuantity} left (minimum {part.MinStock}).";
        }

        // [BÖLÜM: InventoryManager > GetLowStockWarning]
        // [AMAÇ: Tüm düşük stoklu parçalar için tek bir uyarı metni (ana ekran/giriş sonrası bildirim) üretir]
        // [İÇERİK: Düşük stok yoksa null; varsa başlık + her parça için bir satır]
        public string? GetLowStockWarning()
        {
            List<Part> lowStock = GetLowStockParts();
            if (lowStock.Count == 0)
                return null;

            var builder = new StringBuilder();
            builder.AppendLine($"{lowStock.Count} part(s) are at or below minimum stock:");
            foreach (Part part in lowStock)
                builder.AppendLine("- " + GetStockWarning(part));
            return builder.ToString().TrimEnd();
        }

        // [BÖLÜM: InventoryManager > Prepare (yardımcı)]
        // [AMAÇ: Doğrulama ve parça kodu tekilliği kontrolü]
        private void Prepare(Part part)
        {
            if (part == null)
                throw new BusinessException("Part information is missing.");

            ValidationHelper.ValidatePart(part).ThrowIfInvalid();

            if (_partRepository.PartCodeExists(part.PartCode, part.Id))
                throw new BusinessException($"Part code '{part.PartCode}' is already in use.");
        }
    }
}
