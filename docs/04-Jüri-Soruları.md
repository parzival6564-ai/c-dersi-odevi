# 04 — Olası Jüri Soruları ve Model Cevaplar

> Cevapları ezberlemeyin; her cevaptaki **dosya/metot** adını açıp gösterebilecek durumda olun.

## A. Genel Tasarım

**1. Neden SQLite?**
Kurulum gerektirmez (sunucu yok), tek dosya (`teknikservis.db`), taşınabilir; ders projesi ve tek bilgisayarlı küçük bir servis için yeterli. Yine de gerçek ilişkisel veritabanı: FK, CHECK, UNIQUE, indeks ve transaction destekler. ADO.NET kullandığımız için SQL Server'a geçişte yalnız DataAccess katmanı (bağlantı sınıfı ve bazı SQL fonksiyonları) değişir.

**2. Neden katmanlı mimari?**
Sorumluluk ayrımı: Form yalnız gösterir, Business kuralları uygular, DataAccess SQL çalıştırır. Kurallar tek yerde olduğu için hem formdan hem `--selftest`'ten aynı kural çalışır; arayüz değişse kurallar değişmez; hata ayıklamak ve test etmek kolaylaşır. Form hiçbir yerde SQL içermez.

**3. Neden ORM (Entity Framework) kullanmadınız?**
Dersin amacı veritabanı ve SQL'i göstermek; ADO.NET ile parametreli sorgu, transaction, JOIN ve entity eşlemeyi (`Map` metotları) kendimiz yazdık. Ne olduğunu her satırda açıklayabiliyoruz.

**4. Kaç modül var?**
7: Dashboard, Müşteriler, Cihazlar, Servis Fişleri, Parça & Stok, Kullanıcılar (yalnız Admin), Raporlar. (+ Giriş, Şifre Değiştirme, Hakkında.) `Forms/MainDashboardForm.cs` → `AppModule` enum ve `NavigateTo`.

## B. Veritabanı

**5. Tabloları ve ilişkileri anlatın.**
6 tablo: Users, Customers, Devices, ServiceTickets, Parts, UsedParts. Customer 1-N Device, Device 1-N ServiceTicket, User 1-N ServiceTicket (teknisyen), ServiceTicket N-N Part (ara tablo UsedParts; adet ve o anki birim fiyat tutulur). Diyagram: [docs/01](01-Veritabani.md).

**6. Müşteriyi silersem ne olur?**
Cihazı varsa silinemez. Önce `CustomerManager.Delete` → `CustomerRepository.HasDevices` kontrolüyle anlaşılır mesaj verilir; arkasında `ON DELETE RESTRICT` FK kısıtı son güvencedir. Amaç servis geçmişini korumak.

**7. Neden bazı FK'lar CASCADE, bazıları SET NULL?**
- `UsedParts → ServiceTickets` **CASCADE**: parça satırı fişin parçasıdır, fiş yoksa anlamsızdır (silmeden önce stok iade edilir).
- `ServiceTickets → Users` **SET NULL**: teknisyen silinse de fiş kaybolmamalı, "atanmamış" olur.
- Diğerleri **RESTRICT**: geçmişi bozacak silme engellenir.

**8. Laptop ve Smartphone tabloda nasıl tutuluyor?**
Tek Tablo Kalıtımı (TPH): tek `Devices` tablosu, `DeviceType` ayırıcı sütunu (`CHECK IN ('Laptop','Smartphone')`). Türe özel sütunlar (Processor, RamGb / Imei) diğer türde NULL. `DeviceRepository.Map` satırı okuyup doğru alt sınıfı üretir.

**9. Transaction nedir, nerede kullandınız?**
Birden çok SQL işleminin "ya hepsi ya hiçbiri" çalışmasıdır (atomiklik). `UsedPartRepository.AddWithStockDecrease`: stok düşümü (UPDATE) + parça satırı ekleme (INSERT) tek transaction; biri başarısızsa `Rollback`. Ayrıca `DeleteWithStockRestore`, `UsedPartRepository.Update`, `TicketRepository.Delete` (stok iadesi + silme) ve `DatabaseInitializer.Initialize` (şema + seed).

**10. Stok yetersizse ne olur?**
Üç katmanlı koruma:
1. `TicketManager.AddUsedPart` ön kontrol → "Insufficient stock for X (available: n)" mesajı.
2. Transaction içinde `UPDATE … WHERE Id=@partId AND StockQuantity >= @qty` → 0 satır etkilenirse `InvalidOperationException` + `Rollback` (aynı anda iki kullanıcı son parçayı alırsa bile).
3. Veritabanında `CHECK (StockQuantity >= 0)`.

**11. Tarihleri neden TEXT sakladınız?**
SQLite'ın ayrı tarih tipi yok. ISO-8601 (`yyyy-MM-dd HH:mm:ss`, InvariantCulture) metin olarak doğru sıralanır, `julianday()` ile gün farkı hesaplanır (ortalama onarım süresi raporu). Dönüşüm `DbConnectionHelper.ToDbDate / GetDate`.

**12. İndeksleri neden eklediniz?**
Sık arama/JOIN/filtre yapılan sütunlar: `Devices.CustomerId`, `ServiceTickets.Status / TechnicianId / ReceivedDate`, `UsedParts.TicketId` vb. Veri büyüdüğünde tam tablo taramasını önler.

## C. OOP

**13. Kalıtım nerede?**
`BaseEntity` (Id, CreatedAt) → tüm entity'ler; `Device` (abstract) → `Laptop`, `Smartphone`; `ManagerBase` → tüm Manager'lar; `Exception` → `BusinessException`, `DataAccessException`.

**14. Polimorfizm nerede?**
`Device.GetDeviceType()` abstract, `GetSummary()` virtual; alt sınıflar override eder. `DeviceRepository` INSERT'te `entity.GetDeviceType()` çağırır — elindekinin Laptop mı Smartphone mı olduğunu bilmeden doğru değer yazılır. Fiş ekranındaki cihaz ComboBox'ı `ToString()` → `GetSummary()` ile her cihazın kendi özetini gösterir. `DeviceManager.CreateDevice` fabrika metodu `Device` tipinde doğru alt sınıfı döndürür. Ayrıca metot aşırı yükleme (overload): `ValidationHelper.Positive(int)` / `Positive(decimal)`.

**15. Kapsülleme örneği?**
`Customer.Phone`, `Device.Brand`, `ServiceTicket.LaborCost`, `Part.StockQuantity` gibi özelliklerin setter'ı private alanı korur; geçersiz değerde `ArgumentException` fırlatır — nesne hiçbir zaman geçersiz durumda olamaz. `Session.CurrentUser { get; private set; }`, `ValidationResult.Errors` salt okunur liste.

**16. Abstract class ile interface farkı burada ne?**
`Device` abstract class: ortak alan ve kod (Brand, Model, doğrulama, `GetSummary` varsayılanı) taşır, "Laptop **bir** Device'tır" (is-a). `IRepository<T>` interface: yalnız sözleşme (GetAll/GetById/Add/Update/Delete), kod yok; her repository kendi SQL'iyle uygular (can-do). Bir sınıf tek sınıftan türeyebilir ama birden çok interface uygulayabilir.

**17. Generic nerede ve ne kazandırıyor?**
`IRepository<T> where T : BaseEntity` — 6 entity için tek CRUD sözleşmesi; kısıt sayesinde `T` mutlaka `Id`'ye sahip. `ManagerBase.Execute<T>(Func<T>)` — her dönüş tipinde aynı try-catch. Tip güvenliği + kod tekrarının önlenmesi.

**18. Özel exception sınıflarına neden ihtiyaç duydunuz?**
Hatanın kaynağını ayırt etmek için: `DataAccessException` (veri katmanı), `BusinessException` (kullanıcıya gösterilecek kural ihlali). `ManagerBase.Execute` alt katman hatalarını iç istisnayı (`InnerException`) koruyarak `BusinessException`'a çevirir; form yalnız `BusinessException` mesajını gösterir, beklenmeyen hatalar loglanır.

## D. Güvenlik ve Roller

**19. Şifreler nasıl saklanıyor?**
Asla düz metin değil. `PasswordHasher.HashPassword`: 16 byte rastgele salt + PBKDF2-SHA256, 100.000 iterasyon, 32 byte hash; ikisi Base64 olarak `Users.PasswordHash` ve `Salt` sütunlarında. Girişte aynı salt ile yeniden hash'lenip `CryptographicOperations.FixedTimeEquals` ile karşılaştırılır (zamanlama saldırısına karşı). Salt sayesinde aynı şifreler farklı hash üretir, hazır tablo (rainbow table) saldırısı işe yaramaz.

**20. SQL injection'ı nasıl önlüyorsunuz?**
Tüm sorgular parametreli: `command.CommandText = "... WHERE Id = @id"; command.AddParam("@id", id);`. Kullanıcı girdisi SQL metnine hiç eklenmez; veritabanı onu veri olarak işler. Örn. arama kutusuna `' OR 1=1 --` yazılsa sadece bu metin aranır.

**21. Roller nasıl çalışıyor?**
`AuthService.Login` başarılıysa `Session.Start(user)`. Her Manager metodunda `Session.RequireLogin()` veya `Session.RequireAdmin()` çağrılır (örn. `UserManager`, `InventoryManager.Add/Update/Delete/RestockPart`, `TicketManager.DeleteTicket/AssignTechnician`). Teknisyen yalnız kendisine atanmış fişleri görür (`FilterForCurrentUser`, `EnsureCanAccess`). Arayüzde menü gizleme (`ApplyRolePermissions`) sadece kolaylık — gerçek kontrol iş katmanında, yani form atlatılsa bile işlem reddedilir.

**22. Admin kendini silerse ne olur?**
`UserManager` kullanıcının kendi hesabını silmesini/pasifleştirmesini engeller (`IsCurrentUser`) ve `EnsureAnotherActiveAdminExists` ile sistemde en az bir aktif Admin kalmasını garanti eder.

**23. Kaba kuvvet (brute force) girişe karşı önlem?**
`LoginForm`: 3 hatalı denemede 10 saniye kilit (`MaxFailedAttempts`, `LockoutSeconds`, Timer). Hatalı denemeler `Logger.Warning` ile loglanır. Kullanıcı yok / şifre yanlış durumlarında aynı mesaj verilir (kullanıcı adı tahmin edilemez).

## E. C# / WinForms Teknik

**24. `using` bağlantılarda ne işe yarıyor?**
`using var connection = DbConnectionHelper.CreateConnection();` — blok bittiğinde (hata olsa bile) `Dispose()` çağrılır, bağlantı kapanır, kaynak sızıntısı olmaz. Derleyici bunu `try/finally` bloğuna çevirir. Aynısı `SqliteCommand`, `SqliteDataReader` ve `SqliteTransaction` için de uygulanır.

**25. Designer dosyası ile .cs dosyası nasıl ilişkili?**
İkisi aynı sınıfın iki parçasıdır: `partial class CustomerForm`. `CustomerForm.Designer.cs` Visual Studio tasarımcısının ürettiği kontrol tanımlarını ve `InitializeComponent()` metodunu içerir; `CustomerForm.cs` olay işleyicileri ve iş mantığını içerir. Derleyici ikisini tek sınıf olarak birleştirir. Kurucuda ilk iş `InitializeComponent()` çağrılır. Böylece tasarımcı kodu ile bizim kodumuz birbirini ezmez.

**26. Validation nasıl yapılıyor?**
Üç seviye: (1) Formda `ErrorProvider` ile alan yanında anında uyarı; (2) Business'ta `ValidationHelper` kuralları `ValidationResult` içinde toplanıp `ThrowIfInvalid()` ile tek mesajda gösterilir (e-posta regex, telefon normalizasyonu, IMEI Luhn, şifre ≥ 6 karakter, tarih aralığı); (3) entity setter'ları ve veritabanı CHECK kısıtları.

**27. try-catch nerede ve neden?**
Repository'lerde SQLite hataları `DataAccessException`'a sarılır; `ManagerBase.Execute` bunları `BusinessException`'a çevirir; formlar `catch (BusinessException)` ile kullanıcıya mesaj gösterir, `catch (Exception)` ile beklenmeyeni loglar. Yakalanmayan her şey `Program.cs` içinde `Application.ThreadException` ve `AppDomain.UnhandledException` ile yakalanıp `logs/app.log`'a yazılır — uygulama çökmez.

**28. Raporlar ve grafikler nasıl üretiliyor?**
`ReportRepository` GROUP BY sorguları (durum dağılımı, aylık gelir, teknisyen performansı) → `ReportService` `DataTable` üretir → `ReportsForm` tabloyu DataGridView'de, grafiği ScottPlot ile (`FormHelper.DrawStatusPie`, `DrawBarChart`) gösterir. Dışa aktarma: `PdfReceiptGenerator.GenerateTableReport` (QuestPDF) ve `ExcelExportHelper.ExportDataTable` (ClosedXML). Servis fişi PDF'i: `PdfReceiptGenerator.GenerateReceipt`.

**29. Servis fişinin durumu rastgele değiştirilebilir mi?**
Hayır. `TicketManager.AllowedTransitions` bir durum makinesi tanımlar (örn. Received → Diagnosing veya Cancelled). `ChangeStatus` tanımsız geçişi reddeder; Completed için teşhis zorunlu; Delivered/Cancelled son durumdur, fiş kilitlenir. Arayüzdeki "Move to" listesi yalnız izinli durumları gösterir.

**30. Test ettiniz mi, nasıl?**
`dotnet run -- --selftest`: arayüz açmadan veritabanı oluşturma, seed sayıları, login hash doğrulaması, rapor sorguları, stok düşümü / fazla stok reddi / stok iadesi (transaction) ve `BusinessSelfTest` iş kuralı testleri (39 kontrol) — sonuç `selftest.log`. `dotnet run -- --uitest`: tüm formları Admin ve Teknisyen olarak açıp PNG ekran görüntüsü alır, beklenmeyen MessageBox'u hata sayar.

## F. Genişletme

**31. Yeni bir cihaz türü (Tablet) nasıl eklenir?** (Adım adım)
1. **Entity:** `Entities/Tablet.cs` → `public class Tablet : Device`; türe özel özellik (örn. `ScreenInches`, setter doğrulamalı); `public override string GetDeviceType() => "Tablet";` ve `GetSummary()` override.
2. **Veritabanı:** `schema.sql` → `Devices.DeviceType` CHECK listesine `'Tablet'` ekle; yeni sütun gerekiyorsa (`ScreenInches REAL`) ekle. Mevcut `teknikservis.db` silinmeli (veya `ALTER TABLE` ile migrasyon).
3. **DataAccess:** `DeviceRepository.Map` switch'ine `"Tablet" => new Tablet { … }` dalı; SELECT'e ve INSERT/UPDATE parametrelerine (`AddDeviceParams`) yeni sütun.
4. **Business:** `DeviceManager` → `public const string TabletType = "Tablet";`, `DeviceTypes` listesine ekle, `CreateDevice` switch'ine `TabletType => new Tablet()`. `ValidationHelper.ValidateDevice` içine `else if (device is Tablet t)` kuralları.
5. **Forms:** `DeviceForm.Designer.cs`'e `rdoTablet` RadioButton + alan grubu; `DeviceForm.cs` → `BuildDeviceFromFields` (tür seçimi ve `is Tablet` dalı), seçili cihazı forma doldurma, tür alan grubunu gösterme ve grid renk biçimlendirmesi.
6. **Test:** `--selftest` ve demo.
> Dikkat: Fiş, rapor, PDF kodu **değişmez** — hepsi `Device` ve `GetSummary()` üzerinden çalıştığı için polimorfizm sayesinde Tablet'i otomatik destekler. Bu, açık/kapalı (open/closed) prensibinin pratik örneğidir.

**32. Çok kullanıcılı (ağ) ortama nasıl taşınır?**
DataAccess katmanında `Microsoft.Data.Sqlite` yerine SQL Server sağlayıcısı (`Microsoft.Data.SqlClient`), bağlantı cümlesi ve SQLite'a özgü fonksiyonlar (`julianday`, `last_insert_rowid`, `strftime`) değiştirilir. Forms ve Business katmanları değişmez — katmanlı mimarinin faydası. Stok düşümündeki `WHERE StockQuantity >= @qty` koşulu eşzamanlı kullanımda zaten güvenlidir.
