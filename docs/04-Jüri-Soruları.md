# 04 — Olası Jüri Soruları ve Cevaplar

## Mimari

**S: Neden katmanlı mimari?**
C: Sorumluluklar ayrıldı: Forms yalnız gösterir, Business kuralları uygular, DataAccess SQL çalıştırır. Bir kuralı (örn. durum geçişi) değiştirmek için tek bir sınıfa (`TicketManager`) bakmak yeterli; form koduna dokunmayız.

**S: Bir form veritabanına doğrudan erişiyor mu?**
C: Hayır. Formlar yalnız Manager/Service sınıflarını çağırır (`_ticketManager.CreateTicket(...)`). SQL yalnız `DataAccess` klasöründeki repository'lerde vardır.

**S: Hatalar nasıl yönetiliyor?**
C: Repository'ler veritabanı hatasını `DataAccessException`'a sarar; `ManagerBase.Execute` bunu `BusinessException`'a çevirir; form `try-catch` ile yakalayıp `DialogHelper` ile gösterir. Beklenmeyen hatalar `Logger` ile `logs/app.log`'a yazılır, `Program`'daki global yakalayıcı uygulamanın çökmesini engeller.

## OOP

**S: Kalıtımı nerede kullandınız?**
C: `BaseEntity` soyut sınıfı `Id` ve `CreatedAt` alanlarını tanımlar; `User`, `Customer`, `Device`, `ServiceTicket` bundan türer. Ayrıca tüm manager'lar `ManagerBase`'den türeyip ortak `Execute` hata çevirisini kalıtımla alır.

**S: Polimorfizm örneği?**
C: Her varlık `ToString()` metodunu override eder. Fiş formunda cihaz ComboBox'ına `Device` nesnesi eklenir; ComboBox `ToString()` çağırır ve `"[Laptop] Lenovo ThinkPad T14"` görünür. Aynı çağrı `Customer` için `"Ahmet Yılmaz - 0532..."` döndürür — hangi metodun çalışacağı çalışma zamanında nesnenin türüne göre belirlenir.

**S: `IRepository<T>` ne işe yarıyor?**
C: Tüm repository'ler aynı CRUD sözleşmesini (GetAll, GetById, Add, Update, Delete) uygular. `where T : BaseEntity` kısıtı yalnız varlık sınıflarının kullanılmasını garanti eder. Bu hem soyutlama (arayüz) hem generic kullanımıdır.

**S: Kapsülleme örneği?**
C: `ServiceTicket.LaborCost` setter'ı negatif değeri reddeder; `Customer.Phone` boş atanamaz. `Session.CurrentUser`'ın setter'ı `private`'tır; oturum yalnız `Start/End` ile değişir.

## Veritabanı

**S: Kaç tablo var, ilişkiler neler?**
C: 4 tablo: Users, Customers, Devices, ServiceTickets. Müşteri 1-N cihaz, cihaz 1-N fiş, teknisyen (User) 1-N fiş. Cihazı olan müşteri ve fişi olan cihaz silinemez (RESTRICT); teknisyen silinirse fişleri "atanmamış" kalır (SET NULL).

**S: Neden `DeviceType` bir metin sütunu, ayrı tablo veya sınıf değil?**
C: Laptop ve Smartphone artık aynı alanlara sahip (marka, model, seri no, garanti); davranış farkı yok. Ayrı sınıf/tablo karmaşıklık eklerdi. Geçerli değerler üç yerde korunur: `Device.TypeLaptop/TypeSmartphone` sabitleri, `ValidationHelper.IsValidDeviceType` ve veritabanındaki `CHECK (DeviceType IN ('Laptop','Smartphone'))`.

**S: Transaction nerede kullanılıyor?**
C: (1) `DatabaseInitializer`: şema + kullanıcılar + örnek veri ya tamamen kurulur ya hiç. (2) `TicketRepository.Delete`: fiş silme transaction içinde yapılır; tam 1 satır silinirse `Commit`, aksi halde ya da hata olursa `Rollback`.

**S: SQL Injection'a karşı ne yaptınız?**
C: Tüm sorgular parametreli: `WHERE Id = @id` + `command.AddParam("@id", id)`. Kullanıcı metni SQL metnine asla birleştirilmez.

**S: Para neden REAL saklanıp decimal kullanılıyor?**
C: SQLite'ın ondalık tipi yok; REAL saklayıp C#'ta `decimal`'e çevirip 2 haneye yuvarlıyoruz (`DbConnectionHelper.GetMoney/ToDbMoney`). Hesaplar C# tarafında `decimal` ile hatasız yapılır.

## İş Kuralları

**S: Teknisyen nasıl atanıyor?**
C: Arayüzde teknisyen seçimi yok. `TicketManager.ChooseTechnician`: fişi açan kişi Technician ise fiş kendisine atanır; Admin ise `UserRepository.GetTechnicians()` listesinden `Random.Shared` ile rastgele bir teknisyen seçilir; hiç teknisyen yoksa fiş atanmamış (null) kalır. Atanan kişi fiş detayında salt-okunur etikette gösterilir.

**S: Durum geçişleri nasıl kontrol ediliyor?**
C: 4 durum var: Received → InRepair → Completed → Delivered. Kural tek satır: `(int)yeni == (int)eski + 1` (yalnız bir adım ileri). Arayüz de yalnız mevcut durumu ve bir sonrakini gösterir. Delivered son durumdur; fiş artık düzenlenemez. Completed/Delivered'a geçerken `CompletedDate` atanır.

**S: Gelir nasıl hesaplanıyor?**
C: Completed veya Delivered fişlerin `LaborCost` (arayüzde "Price") toplamı; tarih filtresi `CompletedDate` üzerinden. Dashboard'da bu ay ve tüm zamanlar, raporda aylara göre gösterilir.

**S: Teknisyen başkasının fişini görebilir mi?**
C: Hayır. `GetTicketsForCurrentUser` teknisyen için yalnız `TechnicianId = kendi Id` olan fişleri getirir; `GetById` başkasının fişinde hata verir. Fiş silme ve kullanıcı yönetimi `Session.RequireAdmin()` ile korunur — kontrol iş katmanında, sadece butonu gizlemek değil.

## Güvenlik

**S: Şifreler nasıl saklanıyor?**
C: Düz metin değil. PBKDF2-SHA256, 100.000 iterasyon, kullanıcıya özel 16 byte rastgele salt. Doğrulamada `FixedTimeEquals` kullanılır (zamanlama saldırısına karşı).

**S: Admin kendini silebilir mi?**
C: Hayır; kendi Admin rolünü de kaldıramaz. Ayrıca sistemde en az bir Admin kalmak zorundadır (`UserManager.EnsureAnotherAdminExists`).

## Arayüz ve Test

**S: Hangi WinForms kontrollerini kullandınız?**
C: Label, TextBox, Button, ComboBox, CheckBox ("Show password", "Under warranty"), RadioButton (cihaz türü, rapor türü), DataGridView, ListView (dashboard son fişler), DateTimePicker (raporlar), NumericUpDown (fiyat), MenuStrip, StatusStrip, Panel, GroupBox, ErrorProvider, ToolTip, Timer.

**S: Doğrulama hataları kullanıcıya nasıl gösteriliyor?**
C: `ErrorProvider` ile ilgili alanın yanında kırmızı ikon + açıklama; aynı kurallar `ValidationHelper`'da tanımlı olduğu için iş katmanı da aynı kontrolü yapar.

**S: Projeyi nasıl test ettiniz?**
C: `dotnet run -- --selftest`: veritabanı, seed, şifre hash'i, raporlar, transaction'lı silme ve iş kuralları (rastgele teknisyen ataması, 4 adımlı akış, rol kısıtları) otomatik test edilir. `--uitest`: tüm formlar Admin ve Teknisyen olarak açılıp PNG ekran görüntüsü alınır.
