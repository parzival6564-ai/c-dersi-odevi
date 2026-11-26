// [DOSYA: BaseEntity.cs] [KATMAN: Entities]
// [AÇIKLAMA: Tüm varlık (entity) sınıflarının türediği soyut temel sınıf - ortak Id ve CreatedAt alanları]

namespace TeknikServisOtomasyonu.Entities
{
    // [BÖLÜM: Entities > BaseEntity]
    // [AMAÇ: Kalıtımın (inheritance) ana örneği: User, Customer, Device ve ServiceTicket bu sınıftan türer]
    // [İÇERİK: Id (birincil anahtar), CreatedAt (kayıt oluşturulma zamanı); abstract olduğu için doğrudan örneklenemez;
    //          IRepository<T> generic kısıtı (where T : BaseEntity) bu sınıfa dayanır]
    public abstract class BaseEntity
    {
        // [BÖLÜM: Entities > BaseEntity > Id]
        // [AMAÇ: Veritabanı birincil anahtarı]
        // [İÇERİK: INSERT sonrası last_insert_rowid() ile doldurulur]
        public int Id { get; set; }

        // [BÖLÜM: Entities > BaseEntity > CreatedAt]
        // [AMAÇ: Kaydın oluşturulma zamanı]
        // [İÇERİK: Varsayılan DateTime.Now; tüm varlıklara kalıtımla gelir]
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
