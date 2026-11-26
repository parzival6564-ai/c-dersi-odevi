// [DOSYA: IRepository.cs] [KATMAN: DataAccess]
// [AÇIKLAMA: Tüm repository sınıflarının uyguladığı generic CRUD arayüzü]

using TeknikServisOtomasyonu.Entities;

namespace TeknikServisOtomasyonu.DataAccess
{
    // [BÖLÜM: DataAccess > IRepository<T>]
    // [AMAÇ: Arayüz + generic kullanımı; her varlık için aynı CRUD sözleşmesi]
    // [İÇERİK: T yalnızca BaseEntity'den türeyen sınıflar olabilir (generic kısıt)]
    public interface IRepository<T> where T : BaseEntity
    {
        // [BÖLÜM: IRepository > READ]
        // [AMAÇ: Tüm kayıtları veya Id'ye göre tek kaydı getirir (bulunamazsa null)]
        // [İÇERİK: GetAll → tüm kayıtlar listesi (sıralama her repository'nin SELECT'inde)]
        List<T> GetAll();

        // [BÖLÜM: IRepository > GetById]
        // [AMAÇ: Birincil anahtara göre tek kaydı getirir]
        // [İÇERİK: Kayıt yoksa null döner (T? nullable dönüş); null kontrolü Business katmanında yapılır]
        T? GetById(int id);

        // [BÖLÜM: IRepository > CREATE]
        // [AMAÇ: Yeni kayıt ekler, oluşan Id'yi döndürür (entity.Id de güncellenir)]
        int Add(T entity);

        // [BÖLÜM: IRepository > UPDATE]
        // [AMAÇ: Kaydı günceller; etkilenen satır varsa true]
        bool Update(T entity);

        // [BÖLÜM: IRepository > DELETE]
        // [AMAÇ: Kaydı siler; silinen satır varsa true]
        bool Delete(int id);
    }
}
