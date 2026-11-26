# 02 — Mimari ve OOP

## Katmanlı Mimari

```mermaid
flowchart TB
    subgraph UI["Forms (Sunum katmanı)"]
        LF[LoginForm] --> MD[MainDashboardForm]
        MD --> CF[CustomerForm] & DF[DeviceForm] & TF[TicketManagementForm] & PF[PartsForm] & UF[UserManagementForm] & RF[ReportsForm]
    end
    subgraph BL["Business (İş katmanı)"]
        MB[ManagerBase.Execute] --- CM[CustomerManager] & DM[DeviceManager] & TM[TicketManager] & IM[InventoryManager] & UM[UserManager] & RS[ReportService]
        AS[AuthService] --- SS[Session] --- PH[PasswordHasher]
        VH[ValidationHelper / ValidationResult]
    end
    subgraph DA["DataAccess (Veri katmanı)"]
        IR["IRepository&lt;T&gt;"] --- REPO[User/Customer/Device/Ticket/Part/UsedPart Repository]
        RR[ReportRepository]
        DB[DbConnectionHelper] --- DI[DatabaseInitializer]
    end
    SQL[(SQLite: teknikservis.db)]
    ENT["Entities (tüm katmanlarda ortak model)"]
    UT["Utilities: UiTheme, Logger, Formatters, DialogHelper, PdfReceiptGenerator, ExcelExportHelper"]

    UI -->|yalnız Manager/Service çağırır| BL
    BL -->|Repository çağırır| DA
    DA -->|parametreli SQL| SQL
    ENT -.-> UI & BL & DA
    UT -.-> UI
```

**Kural:** Form asla repository veya SQL'e dokunmaz; tek giriş noktası Business katmanıdır. Böylece doğrulama, yetki ve hata çevirisi tek yerde olur, arayüz değişse bile iş kuralları değişmez.

| Katman | Sorumluluk | Hata tipi |
|---|---|---|
| **Forms** | Kullanıcı girişi, ön doğrulama (ErrorProvider), gösterim, mesaj kutuları | `BusinessException` yakalar, beklenmeyeni `FormHelper.ShowUnexpectedError` ile loglar |
| **Business** | İş kuralları, yetki (Session), doğrulama, durum makinesi | `BusinessException` fırlatır |
| **DataAccess** | Bağlantı, parametreli SQL, entity eşleme, transaction | `DataAccessException` fırlatır |
| **Entities** | Veri modeli + kendi kendini koruyan setter'lar | `ArgumentException` (setter) |
| **Utilities** | Tema, log, biçimlendirme, PDF/Excel | — |

## Sınıflar (her biri bir satır)

### Entities
| Sınıf | Görev |
|---|---|
| `BaseEntity` (abstract) | `Id` + `CreatedAt`; tüm varlıkların atası, `IRepository<T>` kısıtı |
| `Enums` | `UserRole`, `TicketStatus` (7 durum), `TicketPriority` |
| `User` | Kullanıcı; hash/salt, rol, `IsAdmin`, aktiflik |
| `Customer` | Müşteri; ad ve telefon setter'da korunur |
| `Device` (abstract) | Cihaz atası; `abstract GetDeviceType()`, `virtual GetSummary()` |
| `Laptop` / `Smartphone` | Türe özel alanlar (Processor/RamGb, Imei) + override'lar |
| `ServiceTicket` | Fiş; `PartsTotal`, `TotalCost` hesaplanan özellikler |
| `Part` | Yedek parça; `IsLowStock` |
| `UsedPart` | Fiş-parça satırı; `LineTotal = Quantity × UnitPrice` |
| `ReportModels` | DTO'lar: `StatusCount`, `MonthlyRevenue`, `TechnicianPerformance`, `DashboardStats` |

### DataAccess
| Sınıf | Görev |
|---|---|
| `IRepository<T>` | Generic CRUD sözleşmesi (`where T : BaseEntity`) |
| `DbConnectionHelper` | Bağlantı cümlesi, `CreateConnection` (+ FK PRAGMA), parametre ve okuma extension metotları |
| `DatabaseInitializer` | DB yoksa şema + kullanıcı + seed (tek transaction) |
| `DataAccessException` | Veri katmanı özel istisnası |
| `UserRepository` | Kullanıcı CRUD, `GetByUsername`, `GetTechnicians`, `UsernameExists`, `UpdatePassword`, `SetActive` |
| `CustomerRepository` | Müşteri CRUD, `Search`, `HasDevices` |
| `DeviceRepository` | Cihaz CRUD, `GetByCustomer`, `Search`, `HasTickets`, polimorfik `Map` |
| `TicketRepository` | Fiş CRUD + JOIN'li listeler, `UpdateStatus`, stok iadeli `Delete` |
| `PartRepository` | Parça CRUD, `GetLowStock` |
| `UsedPartRepository` | Stok düşümlü/iadeli parça satırı işlemleri (transaction) |
| `ReportRepository` | GROUP BY rapor sorguları (durum dağılımı, aylık gelir, teknisyen performansı, dashboard) |

### Business
| Sınıf | Görev |
|---|---|
| `ManagerBase` (abstract) | `Execute` ile ortak try-catch ve hata çevirisi |
| `BusinessException` | Kullanıcıya gösterilecek iş kuralı hatası |
| `Session` (static) | Oturumdaki kullanıcı, `RequireLogin`, `RequireAdmin` |
| `AuthService` | Login, Logout, ChangePassword |
| `PasswordHasher` | PBKDF2 hash + doğrulama |
| `ValidationHelper` / `ValidationResult` | Alan kuralları (e-posta, telefon, IMEI Luhn, şifre, tarih aralığı) ve hata toplama |
| `CustomerManager` | Müşteri kuralları (cihazı olan silinemez) |
| `DeviceManager` | `CreateDevice` fabrikası, müşteri varlık kontrolü, fişi olan cihaz silinemez |
| `TicketManager` | Fiş yaşam döngüsü, durum makinesi, rol filtresi, parça ekleme/çıkarma, toplam |
| `InventoryManager` | Parça CRUD + restock (yalnız Admin), düşük stok uyarısı |
| `UserManager` | Kullanıcı yönetimi (yalnız Admin), son aktif admin koruması |
| `ReportService` | Rapor verisi + PDF/Excel için `DataTable` üretimi |
| `BusinessSelfTest` | `--selftest` içinde iş kuralı testleri |

### Utilities ve Forms
| Sınıf | Görev |
|---|---|
| `UiTheme` | Renk paleti, fontlar, buton/grid/etiket stilleri, KPI kartı |
| `Logger` | `logs/app.log` dosyasına thread-safe (lock) INFO/WARNING/ERROR yazar |
| `Formatters` | tr-TR para (₺) ve tarih biçimi |
| `DialogHelper` | Standart bilgi/uyarı/hata/onay mesaj kutuları |
| `PdfReceiptGenerator` | QuestPDF ile servis fişi ve tablo raporu PDF'i |
| `ExcelExportHelper` | ClosedXML ile DataTable/DataGridView → .xlsx |
| `FormHelper` | Grafik çizimi (ScottPlot pasta/bar), `ComboItem`, ortak hata gösterimi |
| `*Form` + `*.Designer.cs` | Her ekranın olay kodu (.cs) ve Designer tarafından üretilen kontrol kodu (partial class) |

## OOP İlkeleri — Kodda Nerede?

### 1. Kalıtım (Inheritance)
- `Entities/BaseEntity.cs` → `User`, `Customer`, `Device`, `ServiceTicket`, `Part`, `UsedPart` hepsi `Id`/`CreatedAt` miras alır.
- `Entities/Device.cs` (abstract) → `Laptop.cs`, `Smartphone.cs`.
- `Business/ManagerBase.cs` → tüm Manager'lar ve `ReportService` (`Execute` miras alınır).
- Özel istisnalar `Exception`'dan türer: `BusinessException`, `DataAccessException`.

### 2. Polimorfizm (Polymorphism)
| Yer | Ne oluyor? |
|---|---|
| `Device.GetDeviceType()` (abstract) | `Laptop` → `"Laptop"`, `Smartphone` → `"Smartphone"`; `DeviceRepository` INSERT/UPDATE'te `entity.GetDeviceType()` yazar — tip bilinmeden doğru değer gider |
| `Device.GetSummary()` (virtual) | Alt sınıflar türe özel bilgi ekler; `ToString()` bunu çağırır → fiş ekranındaki cihaz ComboBox'ı her cihazın kendi özetini gösterir |
| `DeviceRepository.Map` | Satırdaki `DeviceType`'a göre `new Laptop` / `new Smartphone` üretir, `Device` olarak döner |
| `DeviceManager.CreateDevice(string)` | **Fabrika metodu**: seçilen tür adına göre doğru alt sınıfı üretir (abstract sınıf `new`lenemez) |
| `DeviceForm` | `if (device is Laptop laptop)` kalıbıyla çalışma zamanında tip kontrolü yapıp türe özel alanları doldurur |
| Overload | `ValidationHelper.NonNegative(int/decimal)`, `Positive(int/decimal)`, `DbConnectionHelper.ToDbDate(DateTime/DateTime?)` |

### 3. Kapsülleme (Encapsulation)
- Korunan setter'lar: `Customer.FullName/Phone`, `Device.Brand/Model`, `Laptop.RamGb`, `ServiceTicket.ProblemDescription/LaborCost`, `Part` stok/fiyat, `UsedPart.Quantity/UnitPrice` → geçersiz değerde `ArgumentException`.
- `Session.CurrentUser { get; private set; }` — dışarıdan değiştirilemez, yalnız `Start/End`.
- `ValidationResult.Errors` → `IReadOnlyList<string>`; ekleme yalnız `Add` ile.
- `TicketManager.AllowedTransitions` → `private static readonly`.

### 4. Soyutlama (Abstraction)
- `abstract class Device`: "cihaz" kavramı tanımlı ama tek başına nesnesi üretilemez.
- `interface IRepository<T>`: Ne yapılacağını söyler (`GetAll/GetById/Add/Update/Delete`), nasıl yapılacağını her repository kendisi belirler.
- `abstract class ManagerBase`, `abstract class BaseEntity`.

### 5. Generics
- `IRepository<T> where T : BaseEntity` — tek sözleşme, 6 entity.
- `ManagerBase.Execute<T>(Func<T> operation)` — her dönüş tipi için aynı hata yönetimi.
- `List<T>`, `IReadOnlyDictionary<TicketStatus, TicketStatus[]>`, `IReadOnlyList<T>`.

### Abstract class mı, interface mi?
| | `Device` (abstract class) | `IRepository<T>` (interface) |
|---|---|---|
| Ortak **durum/kod** var mı? | Evet: Brand, Model, setter doğrulaması, `GetSummary()` varsayılanı | Hayır, yalnız sözleşme |
| Neden? | "is-a" ilişkisi: Laptop **bir** Device'tır | "can-do": her repository CRUD **yapabilir** |

## Hata Yönetimi ve Loglama Akışı

```mermaid
flowchart LR
    A[SqliteException] -->|Repository catch| B[DataAccessException]
    B -->|ManagerBase.Execute| C[BusinessException]
    D["ArgumentException (entity setter)"] -->|Execute: parametre eki atılır| C
    E[InvalidOperationException<br/>ör. yetersiz stok] -->|Execute| C
    C -->|Form catch| F[DialogHelper.ShowError<br/>anlaşılır mesaj]
    G[Beklenmeyen Exception] -->|Form catch| H[FormHelper.ShowUnexpectedError + Logger.Error]
    I[Yakalanmamış hata] -->|Application.ThreadException /<br/>AppDomain.UnhandledException| J[Program.HandleFatalError + Logger.Error]
```

- İç istisna (`InnerException`) her çeviride korunur → log'da asıl sebep görünür.
- `Logger` (`Utilities/Logger.cs`): `logs/app.log`, `lock` ile eşzamanlı yazma güvenli; başarısız girişler `Logger.Warning` ile kaydedilir.

## Güvenlik

| Konu | Uygulama | Dosya |
|---|---|---|
| Şifre saklama | PBKDF2-SHA256, 100.000 iterasyon, 16 byte rastgele salt, 32 byte hash, Base64 | `Business/PasswordHasher.cs` |
| Şifre doğrulama | Aynı salt ile yeniden hash + `CryptographicOperations.FixedTimeEquals` (zamanlama saldırısına karşı) | `PasswordHasher.Verify` |
| Kullanıcı adı numaralandırma | Kullanıcı yok / şifre yanlış → **aynı** genel mesaj | `AuthService.Login` |
| Kaba kuvvet | 3 hatalı denemede 10 saniye kilit (Timer) | `Forms/LoginForm.cs` |
| SQL Injection | Tüm sorgular `@parametre` (`AddParam`); kullanıcı girdisi asla string birleştirilmez | `DataAccess/*Repository.cs` |
| Yetki | `Session.RequireLogin()` / `RequireAdmin()` **iş katmanında**; menü gizleme yalnız kolaylık | `Business/Session.cs`, Manager'lar |
| Satır düzeyi yetki | Teknisyen yalnız kendisine atanmış fişi görür/değiştirir (`FilterForCurrentUser`, `EnsureCanAccess`) | `Business/TicketManager.cs` |
| Sistem kilitlenmesini önleme | Son aktif Admin silinemez/pasifleştirilemez/rolü düşürülemez | `UserManager.EnsureAnotherActiveAdminExists` |

**Admin'e özel işlemler:** kullanıcı yönetimi (tümü), parça ekleme/güncelleme/silme/restock, fiş silme, teknisyen atama/değiştirme.

## Servis Fişi Durum Makinesi

`TicketManager.AllowedTransitions` sözlüğünde tanımlıdır; `ChangeStatus` tanımsız geçişi reddeder, arayüzdeki "Move to" listesi yalnız `GetAllowedNextStatuses` sonucunu gösterir.

```mermaid
stateDiagram-v2
    [*] --> Received : CreateTicket
    Received --> Diagnosing
    Diagnosing --> WaitingForParts
    Diagnosing --> InRepair
    WaitingForParts --> InRepair
    InRepair --> WaitingForParts
    InRepair --> Completed : Diagnosis zorunlu
    Completed --> Delivered
    Received --> Cancelled
    Diagnosing --> Cancelled
    WaitingForParts --> Cancelled
    InRepair --> Cancelled
    Completed --> Cancelled
    Delivered --> [*]
    Cancelled --> [*]
```

- **Completed**'a geçerken teşhis (`Diagnosis`) boşsa reddedilir.
- `Completed`/`Delivered`'da `CompletedDate` otomatik dolar (`TicketRepository.UpdateStatus`, `COALESCE` ile ilk değer korunur).
- `Delivered` ve `Cancelled` **son durumdur** (`IsFinalStatus`): fiş artık düzenlenemez, parça eklenemez (`EnsureCanModify`).

## Maliyet Hesabı
`Toplam = LaborCost + Σ(UsedPart.Quantity × UsedPart.UnitPrice)` — `ServiceTicket.TotalCost`, `TicketManager.CalculateTotal`. Parça satırları yüklü değilse SQL ile hesaplanan `PartsTotalFromDb` kullanılır.
