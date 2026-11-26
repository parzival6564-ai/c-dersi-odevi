// [DOSYA: Enums.cs] [KATMAN: Entities]
// [AÇIKLAMA: Uygulama genelinde kullanılan sabit değer kümeleri (kullanıcı rolü, fiş durumu)]

namespace TeknikServisOtomasyonu.Entities
{
    // [BÖLÜM: Entities > UserRole]
    // [AMAÇ: Kullanıcı rolleri]
    // [İÇERİK: Veritabanında metin ('Admin' / 'Technician') olarak saklanır]
    public enum UserRole
    {
        Admin,
        Technician
    }

    // [BÖLÜM: Entities > TicketStatus]
    // [AMAÇ: Servis fişinin 4 adımlı doğrusal yaşam döngüsü]
    // [İÇERİK: Received → InRepair → Completed → Delivered (Delivered son durumdur);
    //          sayısal sıra (0..3) TicketManager'daki "yalnız ileri" kuralında kullanılır]
    public enum TicketStatus
    {
        Received,
        InRepair,
        Completed,
        Delivered
    }
}
