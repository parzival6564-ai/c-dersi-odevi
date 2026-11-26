// [DOSYA: BusinessSelfTest.cs] [KATMAN: Business]
// [AÇIKLAMA: Business katmanının kurallarını arayüz açmadan doğrulayan duman testi ('--selftest' tarafından çağrılır)]

using System.Text;
using TeknikServisOtomasyonu.Entities;

namespace TeknikServisOtomasyonu.Business
{
    // [BÖLÜM: Business > BusinessSelfTest]
    // [AMAÇ: Doğrulama, 4 adımlı durum akışı, otomatik teknisyen ataması, rol kuralları ve rapor tablolarını test etmek]
    // [İÇERİK: Varsayılan seed kullanıcıları (admin/admin123, tech/tech123) ile çalışır; oluşturduğu test
    //          kayıtlarını sonunda siler; sonuç metnini (PASS/FAIL satırları) döndürür]
    public static class BusinessSelfTest
    {
        // [BÖLÜM: Business > BusinessSelfTest > Run]
        // [AMAÇ: Tüm testleri sırayla çalıştırır ve rapor metni döndürür]
        // [İÇERİK: Veritabanı önceden Initialize edilmiş olmalı]
        public static string Run()
        {
            var log = new StringBuilder();
            int passed = 0, failed = 0;

            // [BÖLÜM: Business > BusinessSelfTest > Run > Check (yerel yardımcı)]
            // [AMAÇ: Bir koşulu PASS/FAIL olarak kaydeder]
            // [İÇERİK: Sayaçları artırır ve log'a satır ekler]
            void Check(string name, bool condition)
            {
                if (condition) passed++; else failed++;
                log.AppendLine($"{(condition ? "PASS" : "FAIL")}  {name}");
            }

            // [BÖLÜM: Business > BusinessSelfTest > Run > Throws (yerel yardımcı)]
            // [AMAÇ: İşlemin BusinessException fırlatması bekleniyorsa kontrol eder]
            // [İÇERİK: Exception mesajı log'a yazılır]
            void Throws(string name, Action action)
            {
                try
                {
                    action();
                    Check(name + " (expected BusinessException)", false);
                }
                catch (BusinessException ex)
                {
                    Check(name + " -> \"" + ex.Message.Replace(Environment.NewLine, " | ") + "\"", true);
                }
            }

            // [BÖLÜM: Business > BusinessSelfTest > Run > Saf doğrulama testleri]
            // [AMAÇ: Veritabanı gerektirmeyen kurallar]
            // [İÇERİK: Telefon, e-posta, şifre, cihaz türü ve durum geçiş kuralı]
            Check("Phone 0532 123 45 67 valid", ValidationHelper.IsValidPhone("0532 123 45 67"));
            Check("Phone +90 532-123-45-67 normalized", ValidationHelper.NormalizePhone("+90 532-123-45-67") == "05321234567");
            Check("Phone 12345 invalid", !ValidationHelper.IsValidPhone("12345"));
            Check("Email valid", ValidationHelper.IsValidEmail("test@example.com"));
            Check("Email invalid", !ValidationHelper.IsValidEmail("test@"));
            Check("Password 'abc' too short", !ValidationHelper.IsStrongEnoughPassword("abc"));
            Check("Device type 'Laptop' valid", ValidationHelper.IsValidDeviceType("Laptop"));
            Check("Device type 'Tablet' invalid", !ValidationHelper.IsValidDeviceType("Tablet"));
            Check("Transition Received->InRepair allowed", TicketManager.CanTransition(TicketStatus.Received, TicketStatus.InRepair));
            Check("Transition Received->Completed rejected (no skipping)", !TicketManager.CanTransition(TicketStatus.Received, TicketStatus.Completed));
            Check("Transition Completed->InRepair rejected (no going back)", !TicketManager.CanTransition(TicketStatus.Completed, TicketStatus.InRepair));
            Check("Delivered is final", TicketManager.IsFinalStatus(TicketStatus.Delivered)
                                        && TicketManager.GetSelectableStatuses(TicketStatus.Delivered).Count == 1);
            Check("Selectable from InRepair = InRepair, Completed",
                TicketManager.GetSelectableStatuses(TicketStatus.InRepair).SequenceEqual(new[] { TicketStatus.InRepair, TicketStatus.Completed }));

            // [BÖLÜM: Business > BusinessSelfTest > Run > Veritabanı senaryosu]
            // [AMAÇ: Gerçek repository'lerle uçtan uca iş akışı]
            // [İÇERİK: Hata olursa test FAIL sayılır, temizlik yine yapılır]
            var auth = new AuthService();
            var customers = new CustomerManager();
            var devices = new DeviceManager();
            var tickets = new TicketManager();
            var users = new UserManager();
            var reports = new ReportService();
            int customerId = 0, deviceId = 0;
            var ticketIds = new List<int>();

            try
            {
                // [BÖLÜM: Business > BusinessSelfTest > Senaryo > Giriş]
                // [AMAÇ: Hatalı ve doğru şifre ile giriş]
                // [İÇERİK: Yanlış şifre BusinessException fırlatmalı]
                Throws("Login with wrong password", () => auth.Login("admin", "wrong-password"));
                User admin = auth.Login("admin", "admin123");
                Check("Admin login", Session.IsLoggedIn && Session.IsAdmin && admin.Username == "admin");

                // [BÖLÜM: Business > BusinessSelfTest > Senaryo > Müşteri ve cihaz]
                // [AMAÇ: Müşteri doğrulaması, cihaz türü doğrulaması ve silme kısıtı]
                // [İÇERİK: Cihazı olan müşteri silinemez]
                Throws("Customer with invalid phone", () =>
                    customers.Add(new Customer { FullName = "Self Test", Phone = "123" }));
                customerId = customers.Add(new Customer { FullName = "Self Test Customer", Phone = "+90 555 111 22 33" });
                Check("Customer phone normalized", customers.GetById(customerId).Phone == "05551112233");

                var device = new Device { CustomerId = customerId, DeviceType = "Tablet", Brand = "TestBrand", Model = "X1" };
                Throws("Device with invalid type", () => devices.Add(device));
                device.DeviceType = Device.TypeSmartphone;
                deviceId = devices.Add(device);
                Check("Device added (Smartphone)", deviceId > 0 && devices.GetById(deviceId).DeviceType == "Smartphone");
                Check("Device ToString override", devices.GetById(deviceId).ToString() == "[Smartphone] TestBrand X1");
                Throws("Delete customer with devices", () => customers.Delete(customerId));

                // [BÖLÜM: Business > BusinessSelfTest > Senaryo > Admin fiş açar → rastgele teknisyen]
                // [AMAÇ: Admin'in açtığı fiş teknisyen listesinden birine atanmalı]
                // [İÇERİK: Birkaç fiş açılır; her birinin TechnicianId'si teknisyen Id'lerinden biri olmalı]
                Throws("Ticket with short description", () => tickets.CreateTicket(deviceId, "abc", 50m));
                var technicianIds = users.GetTechnicians().Select(u => u.Id).ToList();
                bool allAssignedToTechnician = true;
                for (int i = 0; i < 4; i++)
                {
                    ServiceTicket t = tickets.CreateTicket(deviceId, "Self test screen issue " + i, 500m);
                    ticketIds.Add(t.Id);
                    allAssignedToTechnician &= t.TechnicianId.HasValue && technicianIds.Contains(t.TechnicianId.Value);
                }
                Check("Admin ticket assigned to a random technician", allAssignedToTechnician);
                int ticketId = ticketIds[0];
                Check("Ticket created as Received, total = price",
                    tickets.GetById(ticketId) is { Status: TicketStatus.Received, TotalCost: 500m });

                // [BÖLÜM: Business > BusinessSelfTest > Senaryo > Durum akışı]
                // [AMAÇ: Yalnız bir adım ileri; CompletedDate Completed'da atanır]
                // [İÇERİK: Adım atlama reddedilir]
                Throws("Received -> Completed rejected", () => tickets.ChangeStatus(ticketId, TicketStatus.Completed));
                tickets.ChangeStatus(ticketId, TicketStatus.InRepair);
                ServiceTicket completed = tickets.ChangeStatus(ticketId, TicketStatus.Completed);
                Check("Completed with CompletedDate", completed.Status == TicketStatus.Completed && completed.CompletedDate.HasValue);
                Throws("Completed -> InRepair rejected", () => tickets.ChangeStatus(ticketId, TicketStatus.InRepair));

                // [BÖLÜM: Business > BusinessSelfTest > Senaryo > Teknisyen kuralları]
                // [AMAÇ: Teknisyenin açtığı fiş kendisine atanır; yalnız kendi fişlerini görür; silemez]
                // [İÇERİK: tech kullanıcısı ile oturum açılır]
                auth.Logout();
                User tech = auth.Login("tech", "tech123");
                ServiceTicket own = tickets.CreateTicket(deviceId, "Technician opened ticket", 100m);
                ticketIds.Add(own.Id);
                Check("Technician ticket assigned to himself", own.TechnicianId == tech.Id);
                Check("Technician sees only own tickets", tickets.GetTicketsForCurrentUser().All(t => t.TechnicianId == tech.Id));
                Throws("Technician cannot delete tickets", () => tickets.DeleteTicket(own.Id));
                Throws("Technician cannot list users", () => users.GetAll());
                auth.Logout();
                auth.Login("admin", "admin123");

                // [BÖLÜM: Business > BusinessSelfTest > Senaryo > Delivered son durum]
                // [AMAÇ: Teslim edilen fiş artık düzenlenemez]
                // [İÇERİK: UpdateTicket BusinessException fırlatmalı]
                ServiceTicket delivered = tickets.ChangeStatus(ticketId, TicketStatus.Delivered);
                delivered.LaborCost = 999m;
                Throws("Delivered ticket cannot be modified", () => tickets.UpdateTicket(delivered));

                // [BÖLÜM: Business > BusinessSelfTest > Senaryo > Kullanıcı kuralları]
                // [AMAÇ: Yönetici kendini silemez]
                // [İÇERİK: Son Admin kuralı UserManager'da]
                Throws("Admin cannot delete himself", () => users.Delete(admin.Id));

                // [BÖLÜM: Business > BusinessSelfTest > Senaryo > Rapor tabloları]
                // [AMAÇ: 3 rapor tablosu doğru sütun/satır sayısıyla üretilmeli]
                // [İÇERİK: Tarih aralığı hatası da test edilir]
                DateTime today = DateTime.Today;
                Check("Ticket list table has rows", reports.BuildTicketReportTable(today, today).Rows.Count >= 2);
                Check("Revenue table has 3 columns", reports.BuildRevenueTable(today.AddMonths(-5), today).Columns.Count == 3);
                Check("Status summary has 4 statuses + total",
                    reports.BuildStatusSummaryTable(today.AddDays(-30), today).Rows.Count == Enum.GetValues<TicketStatus>().Length + 1);
                Check("Dashboard total revenue >= month revenue",
                    reports.GetDashboardStats() is var s && s.TotalRevenue >= s.RevenueThisMonth && s.RevenueThisMonth >= 500m);
                Throws("Report with from > to", () => reports.BuildTicketReportTable(today, today.AddDays(-1)));
            }
            catch (Exception ex)
            {
                Check("Unexpected exception: " + ex.Message, false);
            }
            finally
            {
                // [BÖLÜM: Business > BusinessSelfTest > Run > Temizlik]
                // [AMAÇ: Test kayıtlarını ters sırayla siler]
                // [İÇERİK: Fişler → cihaz → müşteri]
                try
                {
                    if (!Session.IsAdmin)
                        auth.Login("admin", "admin123");
                    foreach (int id in ticketIds) tickets.DeleteTicket(id);
                    if (deviceId > 0) devices.Delete(deviceId);
                    if (customerId > 0) customers.Delete(customerId);
                    log.AppendLine("Cleanup completed.");
                }
                catch (Exception ex)
                {
                    log.AppendLine("Cleanup failed: " + ex.Message);
                }
                Session.End();
            }

            log.AppendLine($"Business self-test: {passed} passed, {failed} failed.");
            return log.ToString();
        }
    }
}
