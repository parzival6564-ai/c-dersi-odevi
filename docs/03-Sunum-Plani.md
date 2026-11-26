# 03 — Sunum Planı (10 dakika)

> Notun **%50'si** sunum + canlı demo + savunmadır. Hedef: 10 dakikada problem → tasarım → veritabanı → canlı demo → kod. Sorular için süre bırakın.

## Rol Dağılımı (3 öğrenci)

| Öğrenci | Bölüm | Süre |
|---|---|---|
| **Öğrenci 1** | Giriş, problem, mimari | 0:00 – 2:30 |
| **Öğrenci 2** | Veritabanı + canlı demo | 2:30 – 7:00 |
| **Öğrenci 3** | Kod gezintisi (OOP, güvenlik, kurallar) + kapanış | 7:00 – 10:00 |

> 2 kişiyseniz: Öğrenci 1 = giriş + mimari + veritabanı, Öğrenci 2 = demo + kod. Herkes [docs/04](04-Jüri-Soruları.md) dosyasını okumalı.

## Dakika Dakika Senaryo

### 0:00 – 1:00 · Giriş ve problem (Öğrenci 1)
- "Küçük teknik servisler cihaz kabulünü kâğıtla tutuyor: hangi cihaz hangi aşamada, kim ilgileniyor, müşteriye ne kadar fatura edilecek — takip edilemiyor."
- Çözüm: müşteri → cihaz → servis fişi → teslim sürecini yöneten, rol bazlı, **sade** bir WinForms uygulaması.
- Teknoloji: C# .NET 8 WinForms, SQLite (ADO.NET), QuestPDF, ClosedXML.

### 1:00 – 2:30 · Mimari (Öğrenci 1)
- [docs/02](02-Mimari-ve-OOP.md) katman diyagramı: **Forms → Business → DataAccess → SQLite**.
- "Form SQL bilmez. Her işlem bir Manager'dan geçer; yetki, doğrulama ve hata çevirisi tek yerde."

### 2:30 – 3:30 · Veritabanı (Öğrenci 2)
- [docs/01](01-Veritabani.md) ER diyagramı: **4 tablo** — Users, Customers, Devices, ServiceTickets.
- İlişkiler: müşteri 1-N cihaz, cihaz 1-N fiş, teknisyen 1-N fiş. RESTRICT / SET NULL kararlarını tek cümleyle açıklayın.
- 4 adımlı durum diyagramı: Received → InRepair → Completed → Delivered.

### 3:30 – 7:00 · Canlı Demo (Öğrenci 2)
1. **Giriş:** `admin / admin123` ile girin. (Yanlış şifreyi bir kez deneyip hata mesajını gösterin.)
2. **Dashboard:** "Welcome, System Administrator", 5 KPI kartı (açık fiş, bu ay tamamlanan, bu ay gelir, toplam gelir, müşteri sayısı) ve son 5 fiş. Çift tıklayınca fiş açılır.
3. **Customers:** yeni müşteri ekleyin; geçersiz telefon yazıp **ErrorProvider** uyarısını gösterin, sonra düzeltin.
4. **Devices:** bu müşteriye **Laptop** ekleyin (RadioButton), "Under warranty" CheckBox'ını işaretleyin.
5. **Service Tickets:** **New** → Customer seçin → Device listesi kendiliğinden dolar → arıza yazın → Price (₺) girin → **Save**. Mesajda fişin **rastgele bir teknisyene** atandığını gösterin.
6. Aynı fişte Status ComboBox'ını açın: yalnız **Received** ve **In Repair** var → "yalnız bir adım ileri". In Repair → Save, sonra Completed → Save.
7. **Print Receipt (PDF)** ile servis fişini kaydedip açın.
8. **Reports:** Revenue by Month → toplam gelir özeti → **Export Excel**.
9. **Logout** → `tech / tech123` ile girin: yalnız kendi fişleri görünür, **Users** menüsü yok, **Delete** butonu yok. Yeni fiş açınca fiş kendisine atanır.

### 7:00 – 9:30 · Kod Gezintisi (Öğrenci 3)
- `Entities/BaseEntity.cs` → kalıtım; `Device.ToString()` override → ComboBox'ta polimorfizm.
- `DataAccess/IRepository.cs` → arayüz + generic kısıt; `TicketRepository.Delete` → transaction (Commit/Rollback).
- `Business/TicketManager.cs` → `CanTransition` (tek satırlık kural) ve `ChooseTechnician` (Random).
- `Business/PasswordHasher.cs` → PBKDF2 + salt; parametreli SQL örneği.
- `--selftest` çıktısını gösterin: "Tüm iş kuralları otomatik test ediliyor."

### 9:30 – 10:00 · Kapanış (Öğrenci 3)
- "Basit tuttuk: 4 tablo, 4 durum, otomatik teknisyen ataması; ama katmanlı mimari, OOP, güvenlik ve testlerden taviz vermedik."

## Demo Öncesi Kontrol Listesi
- [ ] `teknikservis.db` silinip uygulama bir kez açıldı (temiz seed verisi).
- [ ] PDF/Excel için masaüstünde boş bir klasör hazır.
- [ ] Ekran çözünürlüğü ≥ 1280×800; pencere büyütülmüş.
- [ ] `dotnet run -- --selftest` son kez çalıştırıldı ve "ALL PASSED".
