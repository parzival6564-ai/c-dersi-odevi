// [DOSYA: Enums.cs] [KATMAN: Entities]
// [AÇIKLAMA: Uygulama genelinde kullanılan sabit değer kümeleri (rol, fiş durumu, öncelik)]

namespace TeknikServisOtomasyonu.Entities
{
    // [BÖLÜM: Entities > UserRole]
    // [AMAÇ: Kullanıcı rolleri; veritabanında metin ('Admin' / 'Technician') olarak saklanır]
    public enum UserRole
    {
        Admin,
        Technician
    }

    // [BÖLÜM: Entities > TicketStatus]
    // [AMAÇ: Servis fişi yaşam döngüsü durumları]
    // [İÇERİK: Received → Diagnosing → WaitingForParts → InRepair → Completed → Delivered (+ Cancelled)]
    public enum TicketStatus
    {
        Received,
        Diagnosing,
        WaitingForParts,
        InRepair,
        Completed,
        Delivered,
        Cancelled
    }

    // [BÖLÜM: Entities > TicketPriority]
    // [AMAÇ: Servis fişinin aciliyet seviyesi]
    public enum TicketPriority
    {
        Low,
        Normal,
        High,
        Urgent
    }
}
