// [DOSYA: BaseEntity.cs] [KATMAN: Entities]
// [AÇIKLAMA: Tüm varlık (entity) sınıflarının türediği soyut temel sınıf - ortak Id ve CreatedAt alanları]

namespace TeknikServisOtomasyonu.Entities
{
    // [BÖLÜM: Entities > BaseEntity]
    // [AMAÇ: Kalıtım (inheritance) ile tüm tablolara ortak alanları tek yerde tanımlar]
    // [İÇERİK: Id (birincil anahtar), CreatedAt (kayıt oluşturulma zamanı); IRepository<T> kısıtı bu sınıfa dayanır]
    public abstract class BaseEntity
    {
        // [BÖLÜM: BaseEntity > Özellikler]
        // [AMAÇ: Veritabanı birincil anahtarı ve oluşturulma tarihi]
        public int Id { get; set; }

        // [BÖLÜM: Entities > BaseEntity > CreatedAt]
        // [AMAÇ: Kaydın oluşturulma zamanı]
        // [İÇERİK: Varsayılan DateTime.Now; tüm varlıklara kalıtımla gelir]
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
