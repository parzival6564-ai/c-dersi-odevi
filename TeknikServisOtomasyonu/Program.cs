// [DOSYA: Program.cs] [KATMAN: Uygulama Girişi]
// [AÇIKLAMA: Uygulamanın başlangıç noktası - global hata yakalama, veritabanı hazırlama ve giriş formunu açma]

using System.Text;
using TeknikServisOtomasyonu.Business;
using TeknikServisOtomasyonu.DataAccess;
using TeknikServisOtomasyonu.Entities;
using TeknikServisOtomasyonu.Utilities;

namespace TeknikServisOtomasyonu
{
    // [BÖLÜM: Uygulama > Program]
    // [AMAÇ: WinForms uygulamasını başlatır]
    // [İÇERİK: Global exception handler'lar, DatabaseInitializer, LoginForm; '--selftest' argümanı ile arayüzsüz doğrulama]
    internal static class Program
    {
        // [BÖLÜM: Program > Main]
        // [AMAÇ: Giriş noktası; STAThread WinForms için zorunludur]
        [STAThread]
        static void Main(string[] args)
        {
            // [BÖLÜM: Main > QuestPDF lisansı]
            // [AMAÇ: QuestPDF Community lisansı (gelir < 1M$ / eğitim amaçlı ücretsiz); PDF üretiminden önce ayarlanmalı]
            // [NOT: QuestPDF 2026.9+ sistem fontlarını varsayılan kullanmaz; ₺ ve Türkçe karakterler için Segoe UI gerekir]
            QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;
            QuestPDF.Settings.UseSystemFonts = true;

            // [BÖLÜM: Main > Self-test modu]
            // [AMAÇ: 'dotnet run -- --selftest' ile veritabanı ve repository'leri arayüz açmadan test eder]
            if (args.Any(a => a.Equals("--selftest", StringComparison.OrdinalIgnoreCase)))
            {
                Environment.ExitCode = RunSelfTest();
                return;
            }

            // [BÖLÜM: Main > Arayüz testi modu]
            // [AMAÇ: 'dotnet run -- --uitest' ile her rol için tüm formları açar, PNG ekran görüntüsü alır ve kapatır]
            // [İÇERİK: Sonuçlar bin/.../uitest_output/ klasörüne yazılır; hata yoksa çıkış kodu 0, varsa 1 (bkz. UiTestRunner)]
            if (args.Any(a => a.Equals("--uitest", StringComparison.OrdinalIgnoreCase)))
            {
                Environment.ExitCode = UiTestRunner.Run();
                return;
            }

            // [BÖLÜM: Main > Global hata yakalama]
            // [AMAÇ: Yakalanmamış hatalarda uygulamanın çökmesi yerine kullanıcı dostu mesaj gösterilir ve loglanır]
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (_, e) => HandleFatalError(e.Exception);
            AppDomain.CurrentDomain.UnhandledException += (_, e) =>
                HandleFatalError(e.ExceptionObject as Exception ?? new Exception("Unknown error."));

            ApplicationConfiguration.Initialize();

            // [BÖLÜM: Main > Veritabanı hazırlama]
            // [AMAÇ: DB yoksa oluşturur; başarısızsa uygulama açılmaz]
            try
            {
                DatabaseInitializer.Initialize();
            }
            catch (Exception ex)
            {
                Logger.Error("Database initialization failed", ex);
                MessageBox.Show("The database could not be prepared. The application will close.\n\n" + ex.Message,
                    "Startup Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Logger.Info("Application started");
            Application.Run(new Forms.LoginForm());
        }

        // [BÖLÜM: Program > HandleFatalError]
        // [AMAÇ: Beklenmeyen hatayı loglar ve kullanıcıya anlaşılır bir mesaj gösterir]
        private static void HandleFatalError(Exception ex)
        {
            Logger.Error("Unhandled exception", ex);
            MessageBox.Show("An unexpected error occurred. Details have been written to the log file.\n\n" + ex.Message,
                "Unexpected Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        // [BÖLÜM: Program > RunSelfTest]
        // [AMAÇ: Arayüzsüz duman testi; sonuçları uygulama klasöründe selftest.log dosyasına yazar]
        // [İÇERİK: DB oluşturma, seed sayıları, login hash doğrulama, rapor sorguları,
        //          stok düşümü + fazla stok reddi + stok iadesi (transaction). Başarılıysa 0, değilse 1 döner]
        private static int RunSelfTest()
        {
            var log = new StringBuilder();
            bool ok = true;

            // [BÖLÜM: RunSelfTest > Check yardımcı]
            // [AMAÇ: Her kontrolü PASS/FAIL olarak kaydeder]
            void Check(string name, bool condition, string detail = "")
            {
                log.AppendLine($"{(condition ? "PASS" : "FAIL")} | {name} {detail}");
                if (!condition) ok = false;
            }

            try
            {
                DatabaseInitializer.Initialize();
                Check("Database file exists", File.Exists(DbConnectionHelper.DatabasePath), DbConnectionHelper.DatabasePath);

                var users = new UserRepository();
                var customers = new CustomerRepository();
                var devices = new DeviceRepository();
                var tickets = new TicketRepository();
                var parts = new PartRepository();
                var usedParts = new UsedPartRepository();
                var reports = new ReportRepository();

                // [BÖLÜM: RunSelfTest > Seed sayıları]
                // [AMAÇ: Tüm tablolarda örnek veri olduğunu doğrular]
                Check("Users seeded", users.GetAll().Count >= 3, $"count={users.GetAll().Count}");
                Check("Customers seeded", customers.GetAll().Count >= 5, $"count={customers.GetAll().Count}");
                var allDevices = devices.GetAll();
                Check("Devices seeded (polymorphic)", allDevices.OfType<Laptop>().Any() && allDevices.OfType<Smartphone>().Any(),
                    $"laptops={allDevices.OfType<Laptop>().Count()}, phones={allDevices.OfType<Smartphone>().Count()}");
                Check("Tickets seeded", tickets.GetAll().Count >= 10, $"count={tickets.GetAll().Count}");
                Check("Parts seeded", parts.GetAll().Count >= 9, $"count={parts.GetAll().Count}, lowStock={parts.GetLowStock().Count}");
                Check("UsedParts seeded", usedParts.GetAll().Count >= 9, $"count={usedParts.GetAll().Count}");

                // [BÖLÜM: RunSelfTest > Login hash doğrulama]
                // [AMAÇ: PBKDF2 hash'in doğru şifreyle eşleştiğini, yanlış şifreyle eşleşmediğini doğrular]
                var admin = users.GetByUsername("admin");
                Check("admin login hash verifies", admin != null && PasswordHasher.Verify("admin123", admin.PasswordHash, admin.Salt));
                Check("wrong password rejected", admin != null && !PasswordHasher.Verify("wrong", admin.PasswordHash, admin.Salt));
                var tech = users.GetByUsername("tech");
                Check("tech login hash verifies", tech != null && tech.Role == UserRole.Technician
                                                  && PasswordHasher.Verify("tech123", tech.PasswordHash, tech.Salt));
                Check("Technicians list", users.GetTechnicians().Count == 2);

                // [BÖLÜM: RunSelfTest > Sorgu kontrolleri]
                // [AMAÇ: JOIN'li fiş yükleme, arama ve rapor sorgularını çalıştırır]
                var t1 = tickets.GetById(1);
                Check("Ticket #1 with used parts", t1 != null && t1.UsedParts.Count == 2 && t1.TotalCost > t1.LaborCost,
                    $"total={t1?.TotalCost}, customer={t1?.CustomerName}, device={t1?.DeviceInfo}");
                Check("Tickets by technician", tech != null && tickets.GetByTechnician(tech.Id).Count > 0);
                Check("Customer search", customers.Search("Yılmaz").Count >= 1);
                Check("Device search", devices.Search("iPhone").Count >= 1);
                var monthly = reports.GetMonthlyRevenue(6);
                Check("Monthly revenue (6 months)", monthly.Count == 6 && monthly.Sum(m => m.Total) > 0,
                    string.Join(", ", monthly.Select(m => $"{m.Label}:{m.Total}")));
                Check("Status counts", reports.GetStatusCounts().Sum(s => s.Count) == tickets.GetAll().Count);
                var perf = reports.GetTechnicianPerformance(DateTime.Today.AddYears(-1), DateTime.Today);
                Check("Technician performance", perf.Count == 2,
                    string.Join(", ", perf.Select(p => $"{p.TechnicianName}:{p.CompletedCount}/{p.Revenue}")));
                var stats = reports.GetDashboardStats();
                Check("Dashboard stats", stats.TotalCustomers >= 5,
                    $"open={stats.OpenTickets}, lowStock={stats.LowStockParts}, monthRevenue={stats.RevenueThisMonth}");

                // [BÖLÜM: RunSelfTest > Stok transaction testi]
                // [AMAÇ: AddWithStockDecrease stoğu düşürür, fazla adedi reddeder; DeleteWithStockRestore iade eder]
                var ssd = parts.GetAll().First(p => p.PartCode == "SSD-512-NVME");
                int before = ssd.StockQuantity;
                int newId = usedParts.AddWithStockDecrease(new UsedPart { TicketId = 8, PartId = ssd.Id, Quantity = 2 });
                int afterAdd = parts.GetById(ssd.Id)!.StockQuantity;
                Check("AddWithStockDecrease decreases stock", afterAdd == before - 2, $"{before} -> {afterAdd}");

                bool rejected = false;
                try
                {
                    usedParts.AddWithStockDecrease(new UsedPart { TicketId = 8, PartId = ssd.Id, Quantity = 9999 });
                }
                catch (InvalidOperationException ex)
                {
                    rejected = true;
                    log.AppendLine($"     (expected) {ex.Message}");
                }
                Check("Over-stock rejected", rejected && parts.GetById(ssd.Id)!.StockQuantity == afterAdd);

                usedParts.DeleteWithStockRestore(newId);
                Check("DeleteWithStockRestore restores stock", parts.GetById(ssd.Id)!.StockQuantity == before);

                // [BÖLÜM: RunSelfTest > Utilities testi]
                // [AMAÇ: Logger, PDF fiş, PDF tablo raporu ve Excel export'un dosya ürettiğini doğrular]
                // [İÇERİK: Çıktılar bin/.../selftest_output/ klasörüne yazılır; dosya var ve boş değil mi kontrol edilir]
                string outDir = Path.Combine(AppContext.BaseDirectory, "selftest_output");
                Directory.CreateDirectory(outDir);

                // [BÖLÜM: RunSelfTest > FileOk (yerel fonksiyon)]
                // [AMAÇ: Üretilen çıktı dosyasının var ve boş olmadığını kontrol eder]
                // [İÇERİK: File.Exists + FileInfo.Length > 0]
                bool FileOk(string f) => File.Exists(f) && new FileInfo(f).Length > 0;

                Logger.Info("Self-test: utilities check started");
                Check("Logger writes app.log", FileOk(Logger.LogFilePath), Logger.LogFilePath);

                var receiptTicket = tickets.GetById(1)!;
                var receiptDevice = devices.GetById(receiptTicket.DeviceId)!;
                var receiptCustomer = customers.GetById(receiptDevice.CustomerId)!;
                string receiptPath = Path.Combine(outDir, "receipt_00001.pdf");
                PdfReceiptGenerator.GenerateReceipt(receiptTicket, receiptCustomer, receiptDevice, receiptPath);
                Check("Receipt PDF generated", FileOk(receiptPath), $"{receiptPath} ({new FileInfo(receiptPath).Length} bytes)");

                var ticketTable = ExcelExportHelper.ToDataTable(tickets.GetAll());
                Check("ToDataTable<T> reflection", ticketTable.Rows.Count == tickets.GetAll().Count && ticketTable.Columns.Contains("TotalCost"),
                    $"cols={ticketTable.Columns.Count}");
                string reportPdf = Path.Combine(outDir, "tickets_report.pdf");
                PdfReceiptGenerator.GenerateTableReport("Service Tickets", "All tickets (self-test)", ticketTable, reportPdf,
                    new[] { ("Tickets", ticketTable.Rows.Count.ToString()),
                            ("Revenue", Formatters.FormatCurrency(tickets.GetAll().Sum(t => t.TotalCost))) });
                Check("Table report PDF generated", FileOk(reportPdf), $"({new FileInfo(reportPdf).Length} bytes)");

                string excelPath = Path.Combine(outDir, "tickets_report.xlsx");
                ExcelExportHelper.ExportDataTable(ticketTable, excelPath, "Tickets", "Service Tickets");
                Check("Excel export generated", FileOk(excelPath), $"({new FileInfo(excelPath).Length} bytes)");
                Check("Currency format tr-TR", Formatters.FormatCurrency(1250m) == "₺1.250,00", Formatters.FormatCurrency(1250m));
            }
            catch (Exception ex)
            {
                ok = false;
                log.AppendLine("EXCEPTION | " + ex);
            }

            // [BÖLÜM: RunSelfTest > İş katmanı testleri]
            // [AMAÇ: BusinessSelfTest (yöneticiler, roller, durum akışı, doğrulama) sonucunu aynı rapora ekler]
            // [İÇERİK: Son satırdaki "x passed, y failed" bilgisine göre genel sonuç belirlenir]
            try
            {
                string businessLog = BusinessSelfTest.Run();
                log.AppendLine("---- Business layer self-test ----");
                log.Append(businessLog);
                string lastLine = businessLog.TrimEnd().Split(Environment.NewLine).Last();
                Check("Business self-test", lastLine.Contains(" 0 failed"), lastLine.Trim());
            }
            catch (Exception ex)
            {
                ok = false;
                log.AppendLine("EXCEPTION (business) | " + ex);
            }

            // [BÖLÜM: RunSelfTest > Sonuç]
            // [AMAÇ: Özeti dosyaya ve konsola yazar]
            log.AppendLine(ok ? "RESULT: ALL PASSED" : "RESULT: FAILED");
            string path = Path.Combine(AppContext.BaseDirectory, "selftest.log");
            File.WriteAllText(path, log.ToString(), Encoding.UTF8);
            Console.WriteLine(log.ToString());
            return ok ? 0 : 1;
        }
    }
}
