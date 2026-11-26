# 02 — Mimari ve OOP

## Katmanlı Mimari

```mermaid
flowchart TD
    F["Forms (WinForms arayüz)<br/>LoginForm, MainDashboardForm, CustomerForm, DeviceForm,<br/>TicketManagementForm, UserManagementForm, ReportsForm"]
    B["Business (iş kuralları)<br/>AuthService, Session, *Manager, ReportService, ValidationHelper"]
    D["DataAccess (ADO.NET)<br/>IRepository&lt;T&gt;, *Repository, DbConnectionHelper, DatabaseInitializer"]
    DB[("SQLite<br/>teknikservis.db")]
    E["Entities<br/>BaseEntity, User, Customer, Device, ServiceTicket"]
    U["Utilities<br/>UiTheme, Logger, PdfReceiptGenerator, ExcelExportHelper"]
    F --> B --> D --> DB
    F -.-> E
    B -.-> E
    D -.-> E
    F -.-> U
```

- **Form SQL bilmez.** Her işlem bir Manager'dan geçer; yetki (`Session.RequireAdmin`), doğrulama (`ValidationHelper`) ve hata çevirisi tek yerde yapılır.
- **Hata zinciri:** `SqliteException → DataAccessException (repository) → BusinessException (ManagerBase.Execute) → kullanıcıya anlaşılır mesaj (DialogHelper)`. Beklenmeyen hatalar `Logger` ile `logs/app.log` dosyasına yazılır.

## OOP İlkeleri — Nerede?

### 1. Kalıtım (Inheritance) — ana örnek: `BaseEntity`
```csharp
public abstract class BaseEntity { public int Id { get; set; } public DateTime CreatedAt { get; set; } }
public class User : BaseEntity { ... }
public class Customer : BaseEntity { ... }
public class Device : BaseEntity { ... }
public class ServiceTicket : BaseEntity { ... }
```
- Tüm tabloların ortak alanları (Id, CreatedAt) **tek yerde** tanımlanır; 4 varlık bunları kalıtımla alır.
- İkinci örnek: `ManagerBase` → `CustomerManager`, `DeviceManager`, `TicketManager`, `UserManager`, `AuthService`, `ReportService` (ortak `Execute` hata çevirisi).
- Üçüncü örnek: tüm formlar `Form` sınıfından türer; `BusinessException`/`DataAccessException` → `Exception`.

### 2. Polimorfizm — `ToString()` override'ları
Her varlık `object.ToString()` metodunu kendi biçiminde ezer:

| Sınıf | `ToString()` sonucu | Nerede kullanılır? |
|---|---|---|
| `Customer` | `Ahmet Yılmaz - 05321234567` | Fiş formundaki müşteri ComboBox'ı |
| `Device` | `[Laptop] Lenovo ThinkPad T14` | Fiş formundaki cihaz ComboBox'ı, silme onayı |
| `User` | `Murat Arslan (tech)` | Log ve listeler |
| `ServiceTicket` | `#7 - Dell Inspiron (InRepair)` | Log mesajları |

ComboBox'a nesnenin kendisi eklenir (`cmbDevice.Items.Add(device)`); ComboBox hangi tür olduğunu bilmeden `ToString()` çağırır → **çalışma zamanında doğru sürüm** çalışır.

### 3. Soyutlama (Abstraction) — `IRepository<T>` ve abstract sınıflar
```csharp
public interface IRepository<T> where T : BaseEntity
{
    List<T> GetAll(); T? GetById(int id); int Add(T entity); bool Update(T entity); bool Delete(int id);
}
```
- `UserRepository`, `CustomerRepository`, `DeviceRepository`, `TicketRepository` aynı CRUD sözleşmesini uygular.
- **Generic kısıt** `where T : BaseEntity` → yalnız varlık sınıfları kullanılabilir (kalıtım + generic birlikte).
- `BaseEntity` ve `ManagerBase` **abstract**'tır; doğrudan örneklenemez.

### 4. Kapsülleme (Encapsulation)
- Zorunlu alanlar `private` alan + doğrulamalı `set` ile korunur: `Customer.FullName/Phone`, `Device.Brand/Model`, `ServiceTicket.ProblemDescription/LaborCost` (negatif fiyat → `ArgumentException`).
- `Session.CurrentUser { get; private set; }` — oturum yalnız `Start/End` ile değişir.

## Neden `DeviceType` bir metin sütunu?
Eski tasarımda `Laptop` ve `Smartphone` ayrı alt sınıflardı; ama iki tür arasında **davranış farkı kalmadı** (aynı alanlar: marka, model, seri no, garanti). Ayrı sınıf, fabrika metodu ve tür-özel sütunlar yalnız karmaşıklık ekliyordu. Şimdi `Device.DeviceType` düz metindir (`"Laptop"` / `"Smartphone"`), geçerli değerler `Device.TypeLaptop/TypeSmartphone` sabitleri + `ValidationHelper.IsValidDeviceType` + veritabanı `CHECK` kısıtı ile korunur. Kalıtım örneği olarak `BaseEntity` hiyerarşisi kullanılır.

## Teknisyen Ataması (`TicketManager.ChooseTechnician`)
```csharp
if (!currentUser.IsAdmin) return currentUser.Id;                 // teknisyen → kendisi
List<User> technicians = _userRepository.GetTechnicians();
if (technicians.Count == 0) return null;                          // teknisyen yoksa atanmamış
return technicians[Random.Shared.Next(technicians.Count)].Id;     // Admin → rastgele teknisyen
```
Arayüzde teknisyen seçimi yoktur; atanan kişi fiş detayında salt-okunur etikette gösterilir ("Technician: Murat Arslan"). Teknisyen rolündeki kullanıcı yalnız kendi fişlerini görür (`GetTicketsForCurrentUser`, `FilterForCurrentUser`).

## Durum Akışı
`Received → InRepair → Completed → Delivered` — yalnız bir adım ileri (`CanTransition`), Delivered son durum (`IsFinalStatus`). Completed/Delivered'a geçerken `CompletedDate` atanır (`ApplyStatus`). Ayrıntı ve diyagram: [01-Veritabani.md](01-Veritabani.md).

## Güvenlik
- **Şifre:** PBKDF2-SHA256, 100.000 iterasyon, 16 byte rastgele salt; karşılaştırma `CryptographicOperations.FixedTimeEquals` (`PasswordHasher`).
- **SQL Injection:** tüm sorgular parametreli (`command.AddParam("@id", id)`); kullanıcı metni SQL'e asla birleştirilmez.
- **Roller:** `Session.RequireAdmin()` iş katmanında kontrol edilir (arayüzde butonu gizlemek yalnız kolaylıktır).
- **Kullanıcı kuralları:** kişi kendini silemez / kendi Admin rolünü kaldıramaz; sistemde en az bir Admin kalır.
- **Giriş:** genel hata mesajı (kullanıcı adının var olup olmadığı ifşa edilmez), 3 hatalı denemede kısa kilit.

## Doğrulama
- `ValidationHelper` kural metotları (`Required`, `MinLength`, `Phone`, `OptionalEmail`, `NonNegative`, `DateRange`, `IsValidDeviceType`) hem formlarda (`ErrorProvider`) hem manager'larda kullanılır → aynı kural iki yerde yazılmaz.
- `ValidationResult` tüm hataları toplayıp tek `BusinessException` ile bildirir.

## Arayüz ve Tema
- Formlar Visual Studio Designer uyumludur: `InitializeComponent` yalnız düz serileştirilebilir kod içerir; renkler kurucuda `ApplyTheme()` ile `UiTheme`'dan uygulanır.
- `UiTheme` "Calm Blue-Grey" paleti: yan menü `#3B4A5C`, zemin `#E8EDF2`, kartlar `#F7F9FB`, vurgu `#6C9BD2`; durumlar pastel "hap" olarak çizilir (`DrawStatusPill`).
