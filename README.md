# Teknik Servis ve Arıza Takip Otomasyonu

Bir teknik servisin **müşteri → cihaz → servis fişi → yedek parça → teslim** sürecini uçtan uca yöneten, C# .NET 8 WinForms masaüstü uygulaması. Görsel Programlama dersi bitirme projesidir.

- Arayüz dili: İngilizce · Kod yorumları: Türkçe, etiketli (`// [BÖLÜM] [AMAÇ] [İÇERİK]`)
- Mimari: Katmanlı (Forms → Business → DataAccess → SQLite) + Entities + Utilities
- Veritabanı: SQLite, 6 ilişkisel tablo, ilk açılışta kendiliğinden oluşur

Ayrıntılı dokümanlar:

| Doküman | İçerik |
|---|---|
| [docs/01-Veritabani.md](docs/01-Veritabani.md) | ER diyagramı, tablolar, kısıtlar, TPH, transaction |
| [docs/02-Mimari-ve-OOP.md](docs/02-Mimari-ve-OOP.md) | Katmanlar, sınıflar, OOP ilkeleri, güvenlik, durum makinesi |
| [docs/03-Sunum-Plani.md](docs/03-Sunum-Plani.md) | 10 dakikalık sunum senaryosu + canlı demo adımları |
| [docs/04-Jüri-Soruları.md](docs/04-Jüri-Soruları.md) | Olası jüri soruları ve cevapları |

---

## Özellikler

| Modül | Ne yapar? |
|---|---|
| **Giriş (LoginForm)** | Kullanıcı adı/şifre, şifre göster, 3 hatalı denemede 10 sn kilit, pasif hesap engeli |
| **Dashboard (MainDashboardForm)** | KPI kartları, durum dağılımı pasta grafiği, aylık gelir bar grafiği, son fişler, rol bazlı menü |
| **Müşteriler (CustomerForm)** | CRUD, canlı arama, müşterinin cihazları alt listesi, cihazı olan müşteri silinemez |
| **Cihazlar (DeviceForm)** | Laptop / Smartphone (RadioButton ile türe özel alanlar), IMEI Luhn kontrolü, fişi olan cihaz silinemez |
| **Servis Fişleri (TicketManagementForm)** | Fiş açma/güncelleme, müşteri→cihaz kademeli seçim, teknisyen atama, durum akışı, parça ekleme/çıkarma (stok düşümü), maliyet özeti, **PDF servis fişi** |
| **Parça & Stok (PartsForm)** | Parça CRUD, stok ekleme (restock), "Low stock only" filtresi, kritik stok uyarısı; teknisyen için salt okunur |
| **Kullanıcılar (UserManagementForm)** | Yalnız Admin: kullanıcı CRUD, rol, aktif/pasif, şifre sıfırlama; son aktif admin korunur |
| **Raporlar (ReportsForm)** | Fiş listesi, aylık gelir, teknisyen performansı, durum özeti; grafik + tablo; **PDF ve Excel** dışa aktarma |
| **Diğer** | Şifre değiştirme, Hakkında penceresi, global hata yakalama, `logs/app.log` dosyasına loglama |

## Teknoloji Yığını

| Bileşen | Sürüm / Ayar (`TeknikServisOtomasyonu.csproj`) |
|---|---|
| Hedef çatı | `net8.0-windows10.0.19041.0` (WinForms, `Nullable` ve `ImplicitUsings` açık) |
| `RollForward` | `Major` — makinede yalnız .NET 10 runtime varsa uygulama yine çalışır |
| Veritabanı | `Microsoft.Data.Sqlite` 9.0.11 (ADO.NET, ORM yok, parametreli SQL) |
| PDF | `QuestPDF` 2026.9.2 (Community lisansı, `Program.Main` içinde ayarlanır) |
| Excel | `ClosedXML` 0.105.1 |
| Grafik | `ScottPlot.WinForms` 5.1.59 |

> Neden Windows SDK sürümlü TFM? ScottPlot'un bağımlılığı SkiaSharp.Views.WindowsForms'un .NET 8 derlemesinin seçilmesi için gereklidir (aksi halde net462 derlemesine düşer).

## Kurulum ve Çalıştırma

**Gereksinim:** Windows 10/11, .NET 8 SDK (veya .NET 10 SDK; `RollForward=Major` sayesinde .NET 10 runtime ile de çalışır).

### Visual Studio 2022
1. `TeknikServisOtomasyonu.sln` dosyasını açın.
2. NuGet paketleri otomatik geri yüklenir (gerekirse *Restore NuGet Packages*).
3. **F5** ile çalıştırın.

> Not: Visual Studio 2022 en fazla .NET 8/9 SDK ile çalışır. Makinede yalnız .NET 10 SDK varsa VS 2026 (veya komut satırı) kullanın.

### Komut satırı
```bash
cd "TeknikServisOtomasyonu"
dotnet run
```

### Varsayılan kullanıcılar

| Kullanıcı | Şifre | Rol | Not |
|---|---|---|---|
| `admin` | `admin123` | Admin | Tüm modüller, kullanıcı yönetimi, silme, fiyat/stok düzenleme |
| `tech` | `tech123` | Technician (Murat Arslan) | Yalnız kendisine atanmış fişler |
| `ayse` | `ayse123` | Technician (Ayşe Koç) | Yalnız kendisine atanmış fişler |

### Veritabanı nasıl oluşur?
- İlk açılışta `DatabaseInitializer.Initialize()` çıktı klasöründe (`bin/Debug/net8.0-windows10.0.19041.0/`) **`teknikservis.db`** dosyasını oluşturur.
- `Database/schema.sql` (tablolar + indeksler) → kullanıcılar (PBKDF2 ile kodda hash'lenir) → `Database/seed.sql` (5 müşteri, 7 cihaz, 9 parça, 10 fiş, 9 kullanılan parça satırı) **tek transaction** içinde çalışır.
- **Sıfırlamak için:** uygulamayı kapatın, `teknikservis.db` dosyasını silin, tekrar açın — temiz seed verisi yeniden yüklenir.

### Otomatik testler
```bash
cd TeknikServisOtomasyonu
dotnet run -- --selftest   # arayüzsüz: DB, seed, login hash, raporlar, stok transaction'ı, iş kuralları
dotnet run -- --uitest     # tüm formları Admin ve Teknisyen olarak açar, PNG ekran görüntüsü alır
```
- `--selftest` sonucu: çıktı klasöründe `selftest.log` (+ `selftest_output/` içinde örnek PDF/Excel). Başarılıysa çıkış kodu 0.
- `--uitest` sonucu: çıktı klasöründe `uitest_output/` (her form için PNG + rapor). Beklenmeyen MessageBox açılırsa otomatik kapatılır ve hata sayılır.

## Klasör Yapısı

```
c# dersi/
├── README.md, .gitignore, TeknikServisOtomasyonu.sln
├── docs/                         Sunum ve savunma dokümanları
└── TeknikServisOtomasyonu/
    ├── Program.cs                Giriş noktası: QuestPDF lisansı, --selftest/--uitest, global hata yakalama, DB init, LoginForm
    ├── UiTestRunner.cs           --uitest arayüz duman testi
    ├── Database/                 schema.sql, seed.sql (çıktı klasörüne kopyalanır)
    ├── Entities/                 BaseEntity, Enums, User, Customer, Device (abstract), Laptop, Smartphone,
    │                             ServiceTicket, Part, UsedPart, ReportModels (DTO)
    ├── DataAccess/               DbConnectionHelper, DatabaseInitializer, IRepository<T>, DataAccessException,
    │                             User/Customer/Device/Ticket/Part/UsedPart/Report Repository
    ├── Business/                 ManagerBase, BusinessException, Session, AuthService, PasswordHasher,
    │                             ValidationHelper, ValidationResult, Customer/Device/Ticket/Inventory/User Manager,
    │                             ReportService, BusinessSelfTest
    ├── Utilities/                Logger, UiTheme, Formatters, DialogHelper, PdfReceiptGenerator, ExcelExportHelper
    └── Forms/                    Login, MainDashboard, Customer, Device, TicketManagement, Parts,
                                  UserManagement, Reports, ChangePassword, About (+ .Designer.cs)
```

## Ders Gereksinimi → Uygulama Eşlemesi

| Gereksinim | Nerede karşılanıyor? |
|---|---|
| C# + OOP (kalıtım, polimorfizm, kapsülleme, soyutlama) | `Entities/BaseEntity.cs`, `Entities/Device.cs` (abstract) → `Laptop.cs`, `Smartphone.cs`; `DataAccess/IRepository.cs`; `Business/ManagerBase.cs` — ayrıntı: [docs/02](docs/02-Mimari-ve-OOP.md) |
| WinForms GUI (Label, TextBox, Button, ComboBox, CheckBox, RadioButton, DataGridView, ListView, DateTimePicker, MenuStrip, Panel, GroupBox, ErrorProvider, Timer) | `Forms/*.cs` + `Forms/*.Designer.cs`; ortak stil `Utilities/UiTheme.cs` |
| 3–5+ ilişkisel tablo | 6 tablo: `Database/schema.sql` (Users, Customers, Devices, ServiceTickets, Parts, UsedParts) |
| CRUD | `DataAccess/*Repository.cs` (IRepository<T>: GetAll/GetById/Add/Update/Delete) + `Business/*Manager.cs` + formlar |
| Login + roller | `Forms/LoginForm.cs`, `Business/AuthService.cs`, `Business/PasswordHasher.cs`, `Business/Session.cs` (RequireLogin/RequireAdmin), `MainDashboardForm.ApplyRolePermissions` |
| 4–6+ modül | Dashboard, Müşteri, Cihaz, Servis Fişi, Parça/Stok, Kullanıcı, Rapor (`Forms/MainDashboardForm.cs` → `AppModule` enum) |
| Validation | `Business/ValidationHelper.cs`, `Business/ValidationResult.cs`, entity setter'ları, formlarda `ErrorProvider` |
| try-catch / hata yönetimi | `Business/ManagerBase.Execute`, repository'lerde `DataAccessException`, `Program.HandleFatalError`, `Utilities/Logger.cs` |
| Raporlar (tablo + grafik) | `Business/ReportService.cs`, `DataAccess/ReportRepository.cs`, `Forms/ReportsForm.cs`, `Forms/FormHelper.DrawStatusPie/DrawBarChart` |
| PDF | `Utilities/PdfReceiptGenerator.cs` (servis fişi + tablo raporu) |
| Excel | `Utilities/ExcelExportHelper.cs` |
| Transaction | `DataAccess/UsedPartRepository.AddWithStockDecrease` / `DeleteWithStockRestore`, `DatabaseInitializer.Initialize` |
