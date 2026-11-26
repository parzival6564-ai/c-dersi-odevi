# Teknik Servis ve Arıza Takip Otomasyonu

Bir teknik servisin **müşteri → cihaz → servis fişi → teslim** sürecini yöneten, sade ve anlaşılır bir C# .NET 8 WinForms masaüstü uygulaması. Görsel Programlama dersi bitirme projesidir.

- Arayüz dili: İngilizce · Kod yorumları: Türkçe, etiketli (`// [BÖLÜM] [AMAÇ] [İÇERİK]`)
- Mimari: Katmanlı (Forms → Business → DataAccess → SQLite) + Entities + Utilities
- Veritabanı: SQLite, **4 ilişkisel tablo** (Users, Customers, Devices, ServiceTickets), ilk açılışta kendiliğinden oluşur
- Tasarım: "Calm Blue-Grey" yumuşak palet (arduvaz yan menü, açık mavi-gri zemin, pastel durum hapları)

Ayrıntılı dokümanlar:

| Doküman | İçerik |
|---|---|
| [docs/01-Veritabani.md](docs/01-Veritabani.md) | ER diyagramı, 4 tablo, kısıtlar, transaction |
| [docs/02-Mimari-ve-OOP.md](docs/02-Mimari-ve-OOP.md) | Katmanlar, sınıflar, OOP ilkeleri, güvenlik, 4 adımlı durum akışı |
| [docs/03-Sunum-Plani.md](docs/03-Sunum-Plani.md) | 10 dakikalık sunum senaryosu + canlı demo adımları |
| [docs/04-Jüri-Soruları.md](docs/04-Jüri-Soruları.md) | Olası jüri soruları ve cevapları |

---

## Özellikler

| Modül | Ne yapar? |
|---|---|
| **Giriş (LoginForm)** | Kullanıcı adı/şifre, "Show password", 3 hatalı denemede kısa süreli kilit |
| **Dashboard** | "Welcome, Ad Soyad" başlığı, 5 KPI kartı (Open Tickets, Completed This Month, Revenue This Month, Total Revenue, Total Customers), son 5 fiş listesi |
| **Müşteriler** | CRUD, canlı arama, seçili müşterinin cihazları (Type/Brand/Model); cihazı olan müşteri silinemez |
| **Cihazlar** | Laptop / Smartphone (RadioButton), marka, model, seri no, garanti; fişi olan cihaz silinemez |
| **Servis Fişleri** | Arama + liste (No, Received, Customer, Device, Status, Total); detayda Müşteri → Cihaz, arıza, **Price (₺)**, durum; New / Save / Delete (Admin) / **Print Receipt (PDF)**. Teknisyen seçilmez, otomatik atanır |
| **Kullanıcılar** | Yalnız Admin: kullanıcı CRUD, rol, şifre sıfırlama; en az bir Admin kalır, kişi kendini silemez |
| **Raporlar** | Ticket List, Revenue by Month, Status Summary; tarih aralığı + tablo + özet satırı; **PDF ve Excel** dışa aktarma |
| **Diğer** | Şifre değiştirme, Hakkında penceresi, global hata yakalama, `logs/app.log` dosyasına loglama |

### İş kuralları (özet)
- **Durumlar:** `Received → InRepair → Completed → Delivered` — yalnız **bir adım ileri** gidilir; Delivered son durumdur ve fiş artık düzenlenemez. Completed/Delivered'a geçişte `CompletedDate` atanır.
- **Teknisyen ataması:** Teknisyen fiş açarsa fiş kendisine, Admin açarsa **rastgele bir teknisyene** atanır (`TicketManager.ChooseTechnician`). Teknisyen yalnız kendi fişlerini görür.
- **Gelir:** Completed/Delivered fişlerin ücret (`LaborCost`) toplamı. Toplam tutar = ücret.

## Teknoloji Yığını

| Bileşen | Sürüm / Ayar (`TeknikServisOtomasyonu.csproj`) |
|---|---|
| Hedef çatı | `net8.0-windows` (WinForms, `Nullable` ve `ImplicitUsings` açık) |
| `RollForward` | `Major` — makinede yalnız .NET 10 runtime varsa uygulama yine çalışır |
| Veritabanı | `Microsoft.Data.Sqlite` 9.0.11 (ADO.NET, ORM yok, parametreli SQL) |
| PDF | `QuestPDF` 2026.9.2 (Community lisansı, `Program.Main` içinde ayarlanır) |
| Excel | `ClosedXML` 0.105.1 |

## Kurulum ve Çalıştırma

**Gereksinim:** Windows 10/11, .NET 8 SDK (veya .NET 10 SDK; `RollForward=Major` sayesinde .NET 10 runtime ile de çalışır).

### Visual Studio 2022
1. `TeknikServisOtomasyonu.sln` dosyasını açın.
2. NuGet paketleri otomatik geri yüklenir.
3. **F5** ile çalıştırın. Formlar Designer'da açılabilir (tema kurucuda `InitializeComponent()`'ten sonra uygulanır).

### Komut satırı
```bash
cd "TeknikServisOtomasyonu"
dotnet run
```

### Varsayılan kullanıcılar

| Kullanıcı | Şifre | Rol | Not |
|---|---|---|---|
| `admin` | `admin123` | Admin | Tüm modüller, kullanıcı yönetimi, fiş silme |
| `tech` | `tech123` | Technician (Murat Arslan) | Yalnız kendisine atanmış fişler |
| `ayse` | `ayse123` | Technician (Ayşe Koç) | Yalnız kendisine atanmış fişler |

### Veritabanı nasıl oluşur?
- İlk açılışta `DatabaseInitializer.Initialize()` çıktı klasöründe (`bin/Debug/net8.0-windows/`) **`teknikservis.db`** dosyasını oluşturur (yalnız dosya/tablo yoksa).
- `Database/schema.sql` (4 tablo + indeksler) → kullanıcılar (PBKDF2 ile kodda hash'lenir) → `Database/seed.sql` (5 müşteri, 7 cihaz, son ~6 aya yayılmış 10 fiş) **tek transaction** içinde çalışır.
- **Sıfırlamak için:** uygulamayı kapatın, `teknikservis.db` dosyasını silin, tekrar açın.

### Otomatik testler
```bash
cd TeknikServisOtomasyonu
dotnet run -- --selftest   # arayüzsüz: DB, seed, login hash, raporlar, transaction'lı silme, iş kuralları
dotnet run -- --uitest     # tüm formları Admin ve Teknisyen olarak açar, PNG ekran görüntüsü alır
```
- `--selftest` sonucu: çıktı klasöründe `selftest.log` (+ `selftest_output/` içinde örnek PDF/Excel). Başarılıysa çıkış kodu 0.
- `--uitest` sonucu: çıktı klasöründe `uitest_output/` (her form için PNG + `summary.txt`).

## Klasör Yapısı

```
c# dersi/
├── README.md, .gitignore, TeknikServisOtomasyonu.sln
├── docs/                         Sunum ve savunma dokümanları
└── TeknikServisOtomasyonu/
    ├── Program.cs                Giriş noktası: QuestPDF lisansı, --selftest/--uitest, global hata yakalama, DB init, LoginForm
    ├── UiTestRunner.cs           --uitest arayüz duman testi
    ├── Database/                 schema.sql, seed.sql (çıktı klasörüne kopyalanır)
    ├── Entities/                 BaseEntity (abstract), Enums, User, Customer, Device, ServiceTicket, ReportModels (DTO)
    ├── DataAccess/               DbConnectionHelper, DatabaseInitializer, IRepository<T>, DataAccessException,
    │                             User/Customer/Device/Ticket/Report Repository
    ├── Business/                 ManagerBase, BusinessException, Session, AuthService, PasswordHasher,
    │                             ValidationHelper, ValidationResult, Customer/Device/Ticket/User Manager,
    │                             ReportService, BusinessSelfTest
    ├── Utilities/                Logger, UiTheme, Formatters, DialogHelper, PdfReceiptGenerator, ExcelExportHelper
    └── Forms/                    Login, MainDashboard, Customer, Device, TicketManagement,
                                  UserManagement, Reports, ChangePassword, About (+ .Designer.cs), FormHelper
```

## Ders Gereksinimi → Uygulama Eşlemesi

| Gereksinim | Nerede karşılanıyor? |
|---|---|
| C# + OOP (kalıtım, polimorfizm, kapsülleme, soyutlama) | `Entities/BaseEntity.cs` (abstract) → User, Customer, Device, ServiceTicket; `ToString()` override'ları; `DataAccess/IRepository.cs`; `Business/ManagerBase.cs` — ayrıntı: [docs/02](docs/02-Mimari-ve-OOP.md) |
| WinForms GUI (Label, TextBox, Button, ComboBox, CheckBox, RadioButton, DataGridView, ListView, DateTimePicker, NumericUpDown, MenuStrip, StatusStrip, Panel, GroupBox, ErrorProvider) | `Forms/*.cs` + `Forms/*.Designer.cs`; ortak stil `Utilities/UiTheme.cs` |
| 3–5 ilişkisel tablo | 4 tablo: `Database/schema.sql` (Users, Customers, Devices, ServiceTickets) |
| CRUD | `DataAccess/*Repository.cs` (IRepository<T>: GetAll/GetById/Add/Update/Delete) + `Business/*Manager.cs` + formlar |
| Login + roller | `Forms/LoginForm.cs`, `Business/AuthService.cs`, `Business/PasswordHasher.cs`, `Business/Session.cs` (RequireLogin/RequireAdmin) |
| 4–6 modül | Dashboard, Customers, Devices, Service Tickets, Users, Reports (`Forms/MainDashboardForm.cs` → `AppModule` enum) |
| Validation | `Business/ValidationHelper.cs`, `Business/ValidationResult.cs`, entity setter'ları, formlarda `ErrorProvider` |
| try-catch / hata yönetimi | `Business/ManagerBase.Execute`, repository'lerde `DataAccessException`, `Program.HandleFatalError`, `Utilities/Logger.cs` |
| Raporlar | `Business/ReportService.cs`, `DataAccess/ReportRepository.cs`, `Forms/ReportsForm.cs` |
| PDF / Excel | `Utilities/PdfReceiptGenerator.cs` (servis fişi + tablo raporu), `Utilities/ExcelExportHelper.cs` |
| Transaction | `DataAccess/TicketRepository.Delete` (Commit/Rollback), `DatabaseInitializer.Initialize` |
