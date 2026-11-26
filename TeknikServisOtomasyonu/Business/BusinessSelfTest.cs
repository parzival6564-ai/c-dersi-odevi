// [DOSYA: BusinessSelfTest.cs] [KATMAN: Business]
// [AÇIKLAMA: Business katmanının kurallarını arayüz açmadan doğrulayan duman testi ('--selftest' tarafından çağrılabilir)]

using System.Text;
using TeknikServisOtomasyonu.Entities;

namespace TeknikServisOtomasyonu.Business
{
    // [BÖLÜM: Business > BusinessSelfTest]
    // [AMAÇ: Doğrulama, durum akışı, rol kuralları, stok/transaction ve rapor tablolarını uçtan uca test etmek]
    // [İÇERİK: Varsayılan seed kullanıcıları (admin/admin123, tech/tech123) ile çalışır; oluşturduğu test
    //          kayıtlarını sonunda siler; sonuç metnini (PASS/FAIL satırları) döndürür]
    public static class BusinessSelfTest
    {
        // [BÖLÜM: BusinessSelfTest > Run]
        // [AMAÇ: Tüm testleri sırayla çalıştırır ve rapor metni döndürür; veritabanı önceden Initialize edilmiş olmalı]
        public static string Run()
        {
            var log = new StringBuilder();
            int passed = 0, failed = 0;

            // [BÖLÜM: Run > Check (yerel yardımcı)]
            // [AMAÇ: Bir koşulu PASS/FAIL olarak kaydeder]
            void Check(string name, bool condition)
            {
                if (condition) passed++; else failed++;
                log.AppendLine($"{(condition ? "PASS" : "FAIL")}  {name}");
            }

            // [BÖLÜM: Run > Throws (yerel yardımcı)]
            // [AMAÇ: İşlemin BusinessException fırlatması bekleniyorsa kontrol eder]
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

            // [BÖLÜM: Run > Saf doğrulama testleri]
            // [AMAÇ: Veritabanı gerektirmeyen kurallar]
            Check("IMEI 490154203237518 valid (Luhn)", ValidationHelper.IsValidImei("490154203237518"));
            Check("IMEI 490154203237519 invalid (Luhn)", !ValidationHelper.IsValidImei("490154203237519"));
            Check("Phone 0532 123 45 67 valid", ValidationHelper.IsValidPhone("0532 123 45 67"));
            Check("Phone +90 532-123-45-67 normalized", ValidationHelper.NormalizePhone("+90 532-123-45-67") == "05321234567");
            Check("Phone 12345 invalid", !ValidationHelper.IsValidPhone("12345"));
            Check("Email valid", ValidationHelper.IsValidEmail("test@example.com"));
            Check("Email invalid", !ValidationHelper.IsValidEmail("test@"));
            Check("Password 'abc' too short", !ValidationHelper.IsStrongEnoughPassword("abc"));
            Check("Transition Received->Diagnosing allowed", TicketManager.CanTransition(TicketStatus.Received, TicketStatus.Diagnosing));
            Check("Transition Received->Completed rejected", !TicketManager.CanTransition(TicketStatus.Received, TicketStatus.Completed));
            Check("Transition WaitingForParts<->InRepair allowed",
                TicketManager.CanTransition(TicketStatus.WaitingForParts, TicketStatus.InRepair)
                && TicketManager.CanTransition(TicketStatus.InRepair, TicketStatus.WaitingForParts));
            Check("Delivered is final", TicketManager.GetAllowedNextStatuses(TicketStatus.Delivered).Count == 0);

            // [BÖLÜM: Run > Veritabanı senaryosu]
            // [AMAÇ: Gerçek repository'lerle uçtan uca iş akışı; hata olursa test FAIL sayılır, temizlik yine yapılır]
            var auth = new AuthService();
            var customers = new CustomerManager();
            var devices = new DeviceManager();
            var inventory = new InventoryManager();
            var tickets = new TicketManager();
            var reports = new ReportService();
            int customerId = 0, deviceId = 0, partId = 0, ticketId = 0;

            try
            {
                // [BÖLÜM: Senaryo > Giriş]
                Throws("Login with wrong password", () => auth.Login("admin", "wrong-password"));
                User admin = auth.Login("admin", "admin123");
                Check("Admin login", Session.IsLoggedIn && Session.IsAdmin && admin.Username == "admin");

                // [BÖLÜM: Senaryo > Müşteri ve cihaz]
                Throws("Customer with invalid phone", () =>
                    customers.Add(new Customer { FullName = "Self Test", Phone = "123" }));
                customerId = customers.Add(new Customer { FullName = "Self Test Customer", Phone = "+90 555 111 22 33" });
                Check("Customer phone normalized", customers.GetById(customerId).Phone == "05551112233");

                var phone = (Smartphone)DeviceManager.CreateDevice(DeviceManager.SmartphoneType);
                phone.CustomerId = customerId;
                phone.Brand = "TestBrand";
                phone.Model = "X1";
                phone.Imei = "490154203237519";
                Throws("Smartphone with invalid IMEI", () => devices.Add(phone));
                phone.Imei = "490154203237518";
                deviceId = devices.Add(phone);
                Check("Device added", deviceId > 0);
                Throws("Delete customer with devices", () => customers.Delete(customerId));

                // [BÖLÜM: Senaryo > Parça ve fiş]
                partId = inventory.Add(new Part
                {
                    Name = "Self Test Screen", PartCode = "SELFTEST-" + DateTime.Now.Ticks,
                    StockQuantity = 2, MinStock = 1, UnitPrice = 100m
                });
                Throws("Ticket with short description", () =>
                    tickets.CreateTicket(deviceId, "abc", TicketPriority.Normal, 50m, null, null));
                ServiceTicket ticket = tickets.CreateTicket(deviceId, "Screen is broken", TicketPriority.High, 50m,
                    DateTime.Now.AddDays(2), 2);
                ticketId = ticket.Id;
                Check("Ticket created as Received", ticket.Status == TicketStatus.Received);

                // [BÖLÜM: Senaryo > Stok ve transaction]
                Throws("Add part with insufficient stock", () => tickets.AddUsedPart(ticketId, partId, 5));
                UsedPart used = tickets.AddUsedPart(ticketId, partId, 1);
                Check("Stock decreased to 1", inventory.GetById(partId).StockQuantity == 1);
                Check("Total = 50 + 100", tickets.CalculateTotal(tickets.GetById(ticketId)) == 150m);
                Check("Low stock warning produced", inventory.GetLowStockWarning() != null);

                // [BÖLÜM: Senaryo > Durum akışı]
                Throws("Received -> Completed rejected", () => tickets.ChangeStatus(ticketId, TicketStatus.Completed));
                tickets.ChangeStatus(ticketId, TicketStatus.Diagnosing);
                tickets.ChangeStatus(ticketId, TicketStatus.InRepair);
                Throws("Completed without diagnosis", () => tickets.ChangeStatus(ticketId, TicketStatus.Completed));
                ServiceTicket completed = tickets.ChangeStatus(ticketId, TicketStatus.Completed, "LCD replaced");
                Check("Completed with CompletedDate", completed.Status == TicketStatus.Completed && completed.CompletedDate.HasValue);

                // [BÖLÜM: Senaryo > Teknisyen rol kuralları]
                auth.Logout();
                auth.Login("tech", "tech123");
                Check("Technician sees ticket assigned to him",
                    tickets.GetTicketsForCurrentUser().Any(t => t.Id == ticketId));
                Throws("Technician cannot add parts to stock", () => inventory.RestockPart(partId, 5));
                Throws("Technician cannot delete tickets", () => tickets.DeleteTicket(ticketId));
                tickets.ChangeStatus(ticketId, TicketStatus.Delivered);
                Throws("Delivered ticket is final", () => tickets.AddUsedPart(ticketId, partId, 1));
                Throws("Technician cannot reassign", () => tickets.AssignTechnician(ticketId, 3));
                auth.Logout();
                auth.Login("admin", "admin123");

                // [BÖLÜM: Senaryo > Rapor tabloları]
                DateTime today = DateTime.Today;
                Check("Ticket report table has rows", reports.BuildTicketReportTable(today, today).Rows.Count >= 2);
                Check("Revenue table built", reports.BuildRevenueTable(6).Columns.Count == 5);
                Check("Status summary has all statuses",
                    reports.BuildStatusSummaryTable(today.AddDays(-30), today).Rows.Count == Enum.GetValues<TicketStatus>().Length + 1);
                Check("Technician table built", reports.BuildTechnicianPerformanceTable(today.AddDays(-30), today) != null);
                Throws("Report with from > to", () => reports.BuildTicketReportTable(today, today.AddDays(-1)));
                Check("Used part id assigned", used.Id > 0);
            }
            catch (Exception ex)
            {
                Check("Unexpected exception: " + ex.Message, false);
            }
            finally
            {
                // [BÖLÜM: Run > Temizlik]
                // [AMAÇ: Test kayıtlarını ters sırayla siler (fiş silinince parça stoğa iade edilir)]
                try
                {
                    if (!Session.IsAdmin)
                        auth.Login("admin", "admin123");
                    if (ticketId > 0) tickets.DeleteTicket(ticketId);
                    if (partId > 0) inventory.Delete(partId);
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
