# 03 — Sunum Planı (10 dakika)

> Notun **%50'si** sunum + canlı demo + savunmadır. Hedef: 10 dakikada problem → tasarım → veritabanı → canlı demo → kod. Sorular için süre bırakın.

## Rol Dağılımı (3 öğrenci)

| Öğrenci | Bölüm | Süre |
|---|---|---|
| **Öğrenci 1** | Giriş, problem, mimari | 0:00 – 2:30 |
| **Öğrenci 2** | Veritabanı + canlı demo | 2:30 – 7:00 |
| **Öğrenci 3** | Kod gezintisi (OOP, güvenlik, transaction) + kapanış | 7:00 – 10:00 |

> 2 kişiyseniz: Öğrenci 1 = giriş + mimari + veritabanı, Öğrenci 2 = demo + kod. Herkes tüm soruları cevaplayabilecek kadar [docs/04](04-Jüri-Soruları.md) dosyasını okumalı.

## Dakika Dakika Senaryo

### 0:00 – 1:00 · Giriş ve problem (Öğrenci 1)
- "Küçük teknik servisler cihaz kabulünü kâğıt ve Excel ile tutuyor: hangi cihaz hangi aşamada, hangi parça kullanıldı, stok kaldı mı, müşteriye ne kadar fatura edilecek — takip edilemiyor."
- Çözüm: müşteri → cihaz → servis fişi → parça/stok → teslim sürecini yöneten, rol bazlı WinForms uygulaması.
- Teknoloji tek cümle: C# .NET 8 WinForms, SQLite (ADO.NET), QuestPDF, ClosedXML, ScottPlot.

### 1:00 – 2:30 · Mimari (Öğrenci 1)
- [docs/02](02-Mimari-ve-OOP.md) içindeki katman diyagramını gösterin: **Forms → Business → DataAccess → SQLite**.
- Vurgu: "Form SQL bilmez. Her işlem bir Manager'dan geçer; yetki, doğrulama ve hata çevirisi tek yerde."
- Hata zinciri: `SqliteException → DataAccessException → BusinessException → kullanıcıya anlaşılır mesaj` (`ManagerBase.Execute`).

### 2:30 – 3:30 · Veritabanı (Öğrenci 2)
- [docs/01](01-Veritabani.md) ER diyagramı: 6 tablo, `UsedParts` çoka-çok ara tablo.
- Silme kararları: müşteri/cihaz/parça **RESTRICT** (geçmiş korunur), teknisyen **SET NULL**, fiş → parça satırı **CASCADE**.
- TPH: `Devices.DeviceType` sütunu → C#'ta `Laptop` / `Smartphone` nesnesi.

### 3:30 – 7:00 · Canlı demo (Öğrenci 2 kullanır, Öğrenci 1 anlatır)

| # | Giriş | Tıklama adımları | Anlatılacak nokta |
|---|---|---|---|
| 1 | — | Login'de `admin` / `yanlis` → **Login** (3 kez) | Hatalı deneme sayacı, 10 sn kilit. *(Zaman kısaysa 1 deneme yeterli)* |
| 2 | `admin` / `admin123` | **Login** | Dashboard: KPI kartları, durum pasta grafiği, aylık gelir bar grafiği, son fişler |
| 3 | admin | Sol menü **Customers** → alanları doldur (ör. *Demo Müşteri*, `0532 111 22 33`) → **Add** | Validation + ErrorProvider; telefon normalize edilir. Boş ad ile Add → hata göster |
| 4 | admin | Yeni müşteri seçili → **Manage Devices of Customer...** → **Smartphone** radyo → Brand/Model → IMEI `490154203237518` → **Add** | RadioButton türe özel alanları açar; IMEI anlık Luhn kontrolü (bir hane değiştirip kırmızıyı göster) → **polimorfizm** (`CreateDevice`) |
| 5 | admin | Sol menü **Service Tickets** → **New** → müşteri seç → cihaz seç → açıklama → teknisyen `Murat Arslan` → **Save** | Kademeli müşteri→cihaz seçimi; fiş `Received` durumunda açılır |
| 6 | admin | Aynı fiş: "Move to" → **Diagnosing** → **Change Status** → **InRepair** → **Change Status** | Durum makinesi: listede yalnız izinli durumlar var |
| 7 | admin | Parça ComboBox → *SSD 512GB NVMe*, adet 1 → **Add Part** | Maliyet özeti anında güncellenir; stok 12 → 11 (**transaction**) |
| 8 | admin | Parça → *HP Pavilion 15 Keyboard* (stok 0) → **Add Part** | "Insufficient stock" mesajı — işlem geri alınır |
| 9 | admin | Teşhis boşken "Move to" **Completed** → **Change Status** | Reddedilir: teşhis zorunlu. Teşhis yaz → tekrar → Completed |
| 10 | admin | **Print Receipt (PDF)** → hazır klasöre kaydet → aç | QuestPDF servis fişi (müşteri, cihaz, parçalar, toplam ₺) |
| 11 | admin | Sol menü **Parts & Stock** → **Low stock only** işaretle | Kritik stok filtresi ve uyarı kutusu |
| 12 | admin | Sol menü **Reports** → **Revenue by Month** → **Generate Report** → **Export Excel**; **Status Summary** → **Export PDF** | Grafik + tablo, Excel ve PDF çıktısı |
| 13 | admin → `tech` / `tech123` | **Logout** → tech ile giriş → **Service Tickets** | **Users** menüsü yok; yalnız kendisine atanmış fişler görünür; **Delete** butonu yok; Parts salt okunur |

> Demo süresi taşarsa sırayla 1, 11 ve 12'nin Excel kısmını atlayın. 7, 8, 9, 13 **mutlaka** gösterilmeli (transaction, iş kuralı, rol).

### 7:00 – 9:15 · Kod gezintisi (Öğrenci 3)
Visual Studio'da sırayla açın (her biri ~25 sn):

| Dosya : Metot | Gösterilecek |
|---|---|
| `Entities/Device.cs` → `GetDeviceType()` / `GetSummary()` ve `Entities/Laptop.cs` override | Kalıtım + soyut sınıf + polimorfizm |
| `DataAccess/DeviceRepository.cs : Map` | `DeviceType` → `new Laptop` / `new Smartphone` (TPH) |
| `DataAccess/IRepository.cs` | Generic arayüz, `where T : BaseEntity` |
| `Business/ManagerBase.cs : Execute<T>` | Ortak try-catch, istisna çevirisi |
| `Business/TicketManager.cs : AllowedTransitions` + `ChangeStatus` | Durum makinesi |
| `DataAccess/UsedPartRepository.cs : AddWithStockDecrease` | `BeginTransaction` → UPDATE … `WHERE StockQuantity >= @qty` → INSERT → `Commit` / `Rollback` |
| `Business/PasswordHasher.cs : HashPassword / Verify` | PBKDF2 + salt + `FixedTimeEquals` |
| Herhangi bir repository'de `AddParam("@id", id)` | Parametreli SQL = SQL injection koruması |

### 9:15 – 10:00 · Kapanış (Öğrenci 3)
- Gereksinim özeti: OOP ✓, WinForms ✓, 6 tablo + CRUD ✓, login + 2 rol ✓, 7 modül ✓, validation + try-catch ✓, grafik + PDF + Excel ✓.
- Kalite: `--selftest` ve `--uitest` otomatik testleri, her metotta Türkçe etiketli yorum.
- Geliştirme fikirleri: SMS/e-posta bildirimi, barkodlu cihaz kabulü, yeni cihaz türü (Tablet).
- "Sorularınızı alabiliriz."

## Demo Öncesi Kontrol Listesi

- [ ] **Temiz veri:** Uygulamayı kapatın → `TeknikServisOtomasyonu/bin/Debug/net8.0-windows10.0.19041.0/teknikservis.db` dosyasını silin → bir kez açıp kapatın (seed yeniden yüklenir, stoklar başlangıç değerinde).
- [ ] Projeyi önceden **derleyin** (`dotnet build`, 0 hata/0 uyarı); demo sırasında derleme beklemeyin.
- [ ] `dotnet run -- --selftest` çalıştırın → `RESULT: ALL PASSED` görün (savunmada kanıt olarak gösterilebilir).
- [ ] Masaüstünde **`Demo`** klasörü oluşturun (PDF ve Excel buraya kaydedilecek); PDF görüntüleyici ve Excel/LibreOffice açılabiliyor mu deneyin.
- [ ] Ekran çözünürlüğü / ölçekleme: projeksiyonda formlar sığıyor mu (1920×1080, %100–125).
- [ ] Visual Studio'da kod gezintisindeki dosyaları **sekme olarak önceden açın** (sıralı).
- [ ] Docs klasöründeki diyagramları gösterecek tarayıcı/VS Code Markdown önizlemesi açık olsun (Mermaid desteği).
- [ ] Bildirimleri kapatın (Windows "Rahatsız Etmeyin"), şarj kablosu takılı.
- [ ] Demo için girilecek metinleri (müşteri adı, telefon, IMEI `490154203237518`) bir not dosyasında hazır tutun.

## B Planı (bir şey ters giderse)

| Sorun | Çözüm |
|---|---|
| Uygulama açılmıyor / DB hatası | `teknikservis.db` dosyasını silip yeniden açın (otomatik yeniden oluşur). Hata metni `logs/app.log` içinde. |
| Derleme/çalışma hiç olmuyor | Önceden alınmış ekran görüntülerini gösterin: `dotnet run -- --uitest` çıktısı `bin/.../uitest_output/*.png` (her form, Admin ve Teknisyen). Yedeği USB'de/bulutta tutun. |
| PDF/Excel açılmıyor | Dosyanın oluştuğunu Gezgin'de gösterin; `--selftest` çıktısı `selftest_output/` içinde örnek PDF/Excel zaten var. |
| Veri demo sırasında bozuldu | Uygulamayı kapat → DB sil → aç (~5 sn). Demo adım 3'ten devam. |
| Süre yetmiyor | Demo adım 1, 11, 12'yi atlayın; kod gezintisini 4 dosyaya indirin (Device, ManagerBase, TicketManager, UsedPartRepository). |
| Projektör/ekran sorunu | Kod gezintisini docs diyagramları ve bu plan üzerinden sözlü anlatın. |
| Soru cevabını bilmiyorsanız | "Bunu kodda göstereyim" deyip ilgili dosyayı açın — yorum etiketleri (`[BÖLÜM]`, `[AMAÇ]`) hızlı bulmanızı sağlar (Ctrl+Shift+F ile `[BÖLÜM: TicketManager` gibi arayın). |
