# 01 — Veritabanı Tasarımı

Uygulama **SQLite** kullanır; dosya (`teknikservis.db`) ilk açılışta çıktı klasöründe kendiliğinden oluşur. ORM yoktur: tüm erişim **ADO.NET + parametreli SQL** ile `DataAccess` katmanındaki repository sınıflarından yapılır.

- Şema: `TeknikServisOtomasyonu/Database/schema.sql`
- Örnek veri: `TeknikServisOtomasyonu/Database/seed.sql` (kullanıcılar C# tarafında PBKDF2 ile hash'lenerek eklenir)
- Oluşturma: `DataAccess/DatabaseInitializer.cs` → schema + kullanıcılar + seed **tek transaction** içinde

## ER Diyagramı (4 tablo)

```mermaid
erDiagram
    Users ||--o{ ServiceTickets : "assigned to (TechnicianId, SET NULL)"
    Customers ||--o{ Devices : "owns (RESTRICT)"
    Devices ||--o{ ServiceTickets : "has (RESTRICT)"

    Users {
        INTEGER Id PK
        TEXT Username UK "COLLATE NOCASE"
        TEXT PasswordHash "PBKDF2 Base64"
        TEXT Salt
        TEXT FullName
        TEXT Role "Admin | Technician"
        TEXT CreatedAt
    }
    Customers {
        INTEGER Id PK
        TEXT FullName
        TEXT Phone
        TEXT Email "nullable"
        TEXT Address "nullable"
        TEXT CreatedAt
    }
    Devices {
        INTEGER Id PK
        INTEGER CustomerId FK
        TEXT DeviceType "Laptop | Smartphone"
        TEXT Brand
        TEXT Model
        TEXT SerialNumber "nullable"
        INTEGER UnderWarranty "0/1"
        TEXT CreatedAt
    }
    ServiceTickets {
        INTEGER Id PK
        INTEGER DeviceId FK
        INTEGER TechnicianId FK "nullable"
        TEXT ProblemDescription
        TEXT Status "Received | InRepair | Completed | Delivered"
        REAL LaborCost "Price (₺), >= 0"
        TEXT ReceivedDate
        TEXT CompletedDate "nullable"
        TEXT CreatedAt
    }
```

## Tablolar

| Tablo | Amaç | Önemli kısıtlar |
|---|---|---|
| **Users** | Giriş yapan kullanıcılar | `Username UNIQUE COLLATE NOCASE`, `Role CHECK IN ('Admin','Technician')`; şifre **asla düz metin değil** (hash + salt) |
| **Customers** | Servise cihaz getiren müşteriler | `FullName`, `Phone` NOT NULL; telefon biçimi iş katmanında doğrulanıp `05XXXXXXXXX` olarak saklanır |
| **Devices** | Müşteri cihazları | `DeviceType CHECK IN ('Laptop','Smartphone')` (düz metin), `UnderWarranty CHECK IN (0,1)`, `FK CustomerId → Customers ON DELETE RESTRICT` |
| **ServiceTickets** | Servis/arıza fişleri | `Status CHECK` (4 değer), `LaborCost >= 0`, `FK DeviceId → Devices RESTRICT`, `FK TechnicianId → Users SET NULL` |

### Silme kararları
- **Customers → Devices: RESTRICT** — cihazı olan müşteri silinemez (servis geçmişi korunur).
- **Devices → ServiceTickets: RESTRICT** — fişi olan cihaz silinemez.
- **Users → ServiceTickets: SET NULL** — teknisyen silinirse fişler kaybolmaz, "atanmamış" kalır.

İş katmanı bu kuralları silmeden **önce** kontrol eder (örn. `DeviceRepository.HasTickets`) ve kullanıcıya anlaşılır İngilizce mesaj gösterir; veritabanı kısıtı ise son güvenlik ağıdır.

## Fiş Durum Akışı

```mermaid
stateDiagram-v2
    [*] --> Received : ticket created
    Received --> InRepair
    InRepair --> Completed : CompletedDate set
    Completed --> Delivered
    Delivered --> [*]
```

- Kural (`TicketManager.CanTransition`): yalnız **bir adım ileri** — `(int)yeni == (int)eski + 1`. Geri dönüş ve adım atlama yoktur.
- Arayüzde durum ComboBox'ı yalnız **mevcut durum + bir sonraki adımı** listeler (`TicketManager.GetSelectableStatuses`).
- **Delivered** son durumdur; fiş artık düzenlenemez.

## Gelir Hesabı
- Gelir = `Status IN ('Completed','Delivered')` olan fişlerin `SUM(LaborCost)` değeri, tarih filtresi `CompletedDate` üzerinden.
- Dashboard: Revenue This Month (bu ayın 1'inden itibaren) ve Total Revenue (tüm zamanlar) — `ReportRepository.GetDashboardStats`.
- Rapor: Revenue by Month — `strftime('%Y','%m')` ile aylara gruplanır, geliri olmayan aylar 0 ile doldurulur.

## Veri Tipleri
- **Tarihler** ISO-8601 metin (`yyyy-MM-dd HH:mm:ss`) — SQLite'ta karşılaştırma/sıralama doğru çalışır.
- **Para** `REAL` saklanır, C# tarafında `decimal`'e çevrilir ve 2 haneye yuvarlanır (`DbConnectionHelper.ToDbMoney / GetMoney`).
- **Enum'lar** (Role, Status) metin olarak saklanır; okunurken `Enum.TryParse` ile çevrilir.

## Transaction Kullanımı
| Yer | Neden? |
|---|---|
| `DatabaseInitializer.Initialize` | Şema + kullanıcılar + seed ya tamamen kurulur ya hiç kurulmaz |
| `TicketRepository.Delete` | Silme transaction içinde; tam 1 satır silinirse `Commit`, aksi halde veya hata olursa `Rollback` |

## İndeksler
`Customers(FullName)`, `Devices(CustomerId)`, `ServiceTickets(DeviceId, TechnicianId, Status, ReceivedDate)` — arama, JOIN ve rapor filtreleri için.

## Seed Verisi
- 3 kullanıcı: admin/admin123 (Admin), tech/tech123 (Murat Arslan), ayse/ayse123 (Ayşe Koç)
- 5 müşteri, 7 cihaz (4 Laptop, 3 Smartphone)
- 10 fiş, son ~6 aya yayılmış: 5 Delivered, 2 Completed, 2 InRepair, 1 Received; gerçekçi fiyatlar (₺550 – ₺3.900)
- Tarihler `strftime('now', '-N days')` ile göreli hesaplanır; böylece demo her gün anlamlı "bu ay" verisi gösterir.
