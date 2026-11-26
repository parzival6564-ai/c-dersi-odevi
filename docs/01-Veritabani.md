# 01 — Veritabanı Tasarımı

- **Motor:** SQLite (tek dosya: `teknikservis.db`, exe'nin yanında)
- **Erişim:** ADO.NET (`Microsoft.Data.Sqlite`), ORM yok; tüm sorgular parametreli
- **Betikler:** `TeknikServisOtomasyonu/Database/schema.sql` (şema), `Database/seed.sql` (örnek veri)
- **Oluşturan sınıf:** `DataAccess/DatabaseInitializer.cs`

## ER Diyagramı

```mermaid
erDiagram
    Users ||--o{ ServiceTickets : "atanır (TechnicianId, SET NULL)"
    Customers ||--o{ Devices : "sahibi (CustomerId, RESTRICT)"
    Devices ||--o{ ServiceTickets : "servise gelir (DeviceId, RESTRICT)"
    ServiceTickets ||--o{ UsedParts : "içerir (TicketId, CASCADE)"
    Parts ||--o{ UsedParts : "kullanılır (PartId, RESTRICT)"

    Users {
        INTEGER Id PK
        TEXT Username UK "NOCASE"
        TEXT PasswordHash
        TEXT Salt
        TEXT FullName
        TEXT Role "Admin | Technician"
        INTEGER IsActive "0 | 1"
        TEXT CreatedAt
    }
    Customers {
        INTEGER Id PK
        TEXT FullName
        TEXT Phone
        TEXT Email "NULL olabilir"
        TEXT Address "NULL olabilir"
        TEXT CreatedAt
    }
    Devices {
        INTEGER Id PK
        INTEGER CustomerId FK
        TEXT DeviceType "Laptop | Smartphone (TPH ayırıcı)"
        TEXT Brand
        TEXT Model
        TEXT SerialNumber
        INTEGER UnderWarranty "0 | 1"
        TEXT Processor "yalnız Laptop"
        INTEGER RamGb "yalnız Laptop, > 0"
        TEXT Imei "yalnız Smartphone"
        TEXT OsName
        TEXT CreatedAt
    }
    ServiceTickets {
        INTEGER Id PK
        INTEGER DeviceId FK
        INTEGER TechnicianId FK "NULL = atanmamış"
        TEXT ProblemDescription
        TEXT Diagnosis
        TEXT Status "7 durum"
        TEXT Priority "Low | Normal | High | Urgent"
        REAL LaborCost ">= 0"
        TEXT ReceivedDate
        TEXT EstimatedDate
        TEXT CompletedDate
        TEXT CreatedAt
    }
    Parts {
        INTEGER Id PK
        TEXT Name
        TEXT PartCode UK "NOCASE"
        INTEGER StockQuantity ">= 0"
        INTEGER MinStock ">= 0"
        REAL UnitPrice ">= 0"
        TEXT CreatedAt
    }
    UsedParts {
        INTEGER Id PK
        INTEGER TicketId FK
        INTEGER PartId FK
        INTEGER Quantity "> 0"
        REAL UnitPrice "kullanım anındaki fiyat"
        TEXT CreatedAt
    }
```

**İlişki özeti:** Bir müşterinin çok cihazı, bir cihazın çok servis fişi olur. Bir teknisyene çok fiş atanır. `UsedParts`, fiş ile parça arasındaki **çoka-çok** ilişkinin ara tablosudur (ek olarak adet ve birim fiyat taşır).

## Tablolar

### Users — sisteme giriş yapan kullanıcılar
| Sütun | Açıklama |
|---|---|
| `Id` | PK, AUTOINCREMENT |
| `Username` | `UNIQUE COLLATE NOCASE` → "Admin" ile "admin" aynı kabul edilir |
| `PasswordHash`, `Salt` | PBKDF2-SHA256 (100.000 iterasyon) hash'i ve 16 byte rastgele salt, Base64. **Düz şifre yok.** |
| `FullName` | Ad soyad (fiş/raporlarda teknisyen adı) |
| `Role` | `CHECK (Role IN ('Admin','Technician'))` |
| `IsActive` | `CHECK (IsActive IN (0,1))`; pasif kullanıcı giriş yapamaz |

### Customers — servise cihaz getiren müşteriler
`FullName`, `Phone` zorunlu; `Email`, `Address` isteğe bağlı. Telefon iş katmanında normalize edilir (`ValidationHelper.NormalizePhone`).

### Devices — müşteri cihazları (TPH)
Ortak sütunlar: `Brand`, `Model`, `SerialNumber`, `UnderWarranty`, `OsName`. Türe özel: `Processor`, `RamGb` (Laptop), `Imei` (Smartphone). `DeviceType` sütunu `CHECK` ile iki değerle sınırlıdır.

### ServiceTickets — servis / arıza fişleri
| Sütun | Açıklama |
|---|---|
| `DeviceId` | FK → Devices, zorunlu |
| `TechnicianId` | FK → Users, NULL olabilir (henüz atanmamış) |
| `Status` | `CHECK`: Received, Diagnosing, WaitingForParts, InRepair, Completed, Delivered, Cancelled; varsayılan `Received` |
| `Priority` | `CHECK`: Low, Normal, High, Urgent; varsayılan `Normal` |
| `LaborCost` | İşçilik, `CHECK (LaborCost >= 0)` |
| `ReceivedDate` / `EstimatedDate` / `CompletedDate` | Kabul / tahmini teslim / tamamlanma. `CompletedDate`, durum Completed/Delivered olunca repository tarafından doldurulur |

### Parts — yedek parça stok kartları
`PartCode` benzersiz; `StockQuantity >= 0` (stok negatife düşemez); `MinStock` kritik seviye (`StockQuantity <= MinStock` → düşük stok uyarısı, `PartRepository.GetLowStock`).

### UsedParts — fişte kullanılan parçalar
`Quantity > 0`; `UnitPrice` **kullanım anındaki fiyatı** saklar — parça fiyatı sonradan değişse bile eski fişlerin tutarı bozulmaz.

## Kısıtlar

### Yabancı anahtar silme davranışları (ve neden)
SQLite'ta FK kontrolü varsayılan kapalıdır; `DbConnectionHelper.CreateConnection()` her bağlantıda `PRAGMA foreign_keys = ON;` çalıştırır (bağlantı cümlesinde de `ForeignKeys = true`).

| İlişki | Davranış | Neden |
|---|---|---|
| Customers → Devices | `RESTRICT` | Cihazı olan müşteri silinirse servis geçmişi kaybolur. İş katmanı önce `CustomerRepository.HasDevices` ile anlaşılır mesaj verir. |
| Devices → ServiceTickets | `RESTRICT` | Fişi olan cihaz silinemez (`DeviceRepository.HasTickets`). |
| Users → ServiceTickets | `SET NULL` | Teknisyen silinse de fiş kaybolmamalı; fiş "atanmamış" duruma düşer. |
| ServiceTickets → UsedParts | `CASCADE` | Parça satırları fişe aittir, fiş olmadan anlamı yoktur. Silmeden önce stok iadesi yapılır (aşağıda). |
| Parts → UsedParts | `RESTRICT` | Bir fişte kullanılmış parça silinirse fiş tutarı/geçmişi bozulur. |

### CHECK ve UNIQUE
- `UNIQUE`: `Users.Username`, `Parts.PartCode` (ikisi de `COLLATE NOCASE`)
- `CHECK`: rol, aktiflik, cihaz türü, garanti (0/1), `RamGb > 0`, durum, öncelik, `LaborCost >= 0`, `StockQuantity >= 0`, `MinStock >= 0`, `UnitPrice >= 0`, `Quantity > 0`
- Kısıt ihlali (SQLite hata kodu 19) `DbConnectionHelper.IsConstraintViolation` ile tanınır ve anlaşılır `DataAccessException` mesajına çevrilir.
- **Çift savunma:** Aynı kurallar `ValidationHelper` + entity setter'larında da var; veritabanı son güvenlik ağıdır.

### İndeksler
Arama/JOIN/filtre sütunlarında: `Customers(FullName)`, `Devices(CustomerId)`, `Devices(SerialNumber)`, `ServiceTickets(DeviceId | TechnicianId | Status | ReceivedDate)`, `UsedParts(TicketId | PartId)`.

### Veri tipleri
- Tarihler `TEXT`, ISO-8601 `yyyy-MM-dd HH:mm:ss` (`DbConnectionHelper.DateFormat`, InvariantCulture) → metin olarak da doğru sıralanır, `julianday()` ile gün farkı hesaplanabilir.
- Para `REAL` saklanır; C# tarafında `decimal`e çevrilir ve 2 haneye yuvarlanır (`ToDbMoney`, `GetMoney`).

## Tek Tablo Kalıtımı (TPH) — Devices

C# tarafında `Device` **abstract** sınıftır; `Laptop` ve `Smartphone` ondan türer. Veritabanında ayrı tablolar yerine **tek `Devices` tablosu** + ayırıcı sütun `DeviceType` kullanılır.

```mermaid
flowchart LR
    R[(Devices satırı)] -->|DeviceType = 'Laptop'| L[new Laptop: Processor, RamGb]
    R -->|DeviceType = 'Smartphone'| S[new Smartphone: Imei]
    L --> D[Device referansı olarak döner]
    S --> D
```

- **Okuma:** `DeviceRepository` (Map metodu) `DeviceType` değerine göre `switch` ile `new Laptop {…}` veya `new Smartphone {…}` üretir.
- **Yazma:** `DeviceType` sütununa `entity.GetDeviceType()` yazılır (polimorfik çağrı); diğer türün sütunları NULL kalır.
- **Neden TPH?** Yalnız 2 tür var ve alanların çoğu ortak; JOIN gerektirmez, sorgular basit kalır. Bedeli: türe özel sütunlar NULL olabilir (NOT NULL konamaz) — bu kural iş katmanındaki doğrulamaya bırakılır.

## Transaction'lar

### 1) Fişe parça ekleme + stok düşümü — `UsedPartRepository.AddWithStockDecrease`

```mermaid
sequenceDiagram
    participant F as TicketManagementForm
    participant M as TicketManager.AddUsedPart
    participant R as UsedPartRepository
    participant DB as SQLite
    F->>M: AddUsedPart(ticketId, partId, qty)
    M->>M: Oturum, adet > 0, fiş değiştirilebilir mi?
    M->>M: Stok ön kontrolü (yetersizse "available: n" mesajı)
    M->>R: AddWithStockDecrease(usedPart)
    R->>DB: BEGIN TRANSACTION
    R->>DB: SELECT StockQuantity, UnitPrice
    R->>DB: UPDATE Parts SET StockQuantity = StockQuantity - @qty WHERE Id=@partId AND StockQuantity >= @qty
    alt 0 satır etkilendi (stok yetmedi)
        R->>DB: ROLLBACK
        R-->>M: InvalidOperationException → BusinessException
    else
        R->>DB: INSERT INTO UsedParts ... ; SELECT last_insert_rowid()
        R->>DB: COMMIT
    end
```

- Stok düşümü ile satır ekleme **ya ikisi birden olur ya hiçbiri** (atomiklik).
- `WHERE … AND StockQuantity >= @qty` koşulu, iki kullanıcı aynı anda son parçayı alırsa negatif stoğu engeller; ayrıca `CHECK (StockQuantity >= 0)` son savunmadır.

### 2) Diğer transaction'lar
| Metot | Ne yapar? |
|---|---|
| `UsedPartRepository.DeleteWithStockRestore` | Parça satırını siler + adedi stoğa iade eder |
| `UsedPartRepository.Update` | Adet farkı kadar stok düşer/iade eder |
| `TicketRepository.Delete` | Fişteki tüm parçaları stoğa iade eder, sonra fişi siler (UsedParts CASCADE ile silinir) |
| `DatabaseInitializer.Initialize` | Şema + kullanıcılar + seed tek transaction; hata olursa yarım veritabanı kalmaz |

## Seed Verisi (`seed.sql` + `DatabaseInitializer.DefaultUsers`)
- 3 kullanıcı: `admin` (Id 1), `tech` (Id 2), `ayse` (Id 3) — şifreler kodda PBKDF2 ile hash'lenir (SQL içinde hesaplanamaz).
- 5 müşteri, 7 cihaz, 9 parça (bazıları bilerek düşük stoklu: RAM DDR4 8GB = 2/5, iPhone 13 Battery = 1/3, HP Pavilion klavye = 0/2).
- 10 fiş: tüm durumlara dağılmış, son ~6 aya yayılmış (aylık gelir grafiği dolu görünsün diye); 9 kullanılan parça satırı.
