// [DOSYA: UiTestRunner.cs] [KATMAN: Uygulama Girişi (Test)]
// [AÇIKLAMA: '--uitest' argümanıyla çalışan otomatik arayüz duman testi - her rol için tüm formları açar ve PNG'ye çizer]

using System.Runtime.InteropServices;
using System.Text;
using TeknikServisOtomasyonu.Business;
using TeknikServisOtomasyonu.DataAccess;
using TeknikServisOtomasyonu.Forms;

namespace TeknikServisOtomasyonu
{
    // [BÖLÜM: Uygulama > UiTestRunner]
    // [AMAÇ: Formların Load olaylarının hatasız çalıştığını ve görünümlerinin düzgün olduğunu otomatik doğrular]
    // [İÇERİK: Admin ve teknisyen için giriş → her formu göster → DoEvents → DrawToBitmap → PNG kaydet → kapat.
    //          Beklenmeyen MessageBox açılırsa bir Timer onu kapatır ve hata olarak kaydeder (test asla takılmaz)]
    internal static class UiTestRunner
    {
        // [BÖLÜM: UiTestRunner > Alanlar]
        // [AMAÇ: Çıktı klasörü, rapor metni ve hata sayacı]
        private static readonly StringBuilder Log = new StringBuilder();
        private static string _outputDir = string.Empty;
        private static int _failures;

        // [BÖLÜM: UiTestRunner > Win32 yardımcıları]
        // [AMAÇ: Test sırasında açılan MessageBox pencerelerini bulup metnini okumak ve kapatmak için]
        private delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);
        [DllImport("user32.dll")] private static extern bool EnumThreadWindows(uint threadId, EnumWindowsProc callback, IntPtr lParam);
        [DllImport("kernel32.dll")] private static extern uint GetCurrentThreadId();
        [DllImport("user32.dll", CharSet = CharSet.Unicode)] private static extern int GetClassName(IntPtr hWnd, StringBuilder text, int max);
        [DllImport("user32.dll", CharSet = CharSet.Unicode)] private static extern uint GetDlgItemText(IntPtr hDlg, int id, StringBuilder text, int max);
        [DllImport("user32.dll")] private static extern bool IsWindowVisible(IntPtr hWnd);
        [DllImport("user32.dll")] private static extern bool PostMessage(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam);

        // [BÖLÜM: UiTestRunner > Run]
        // [AMAÇ: Testin giriş noktası; başarılıysa 0, herhangi bir hata varsa 1 döndürür]
        public static int Run()
        {
            ApplicationConfiguration.Initialize();
            DatabaseInitializer.Initialize();
            _outputDir = Path.Combine(AppContext.BaseDirectory, "uitest_output");
            if (Directory.Exists(_outputDir))
                Directory.Delete(_outputDir, true);
            Directory.CreateDirectory(_outputDir);

            using var dialogWatchdog = new System.Windows.Forms.Timer { Interval = 250 };
            dialogWatchdog.Tick += (_, _) => CloseUnexpectedDialogs();
            dialogWatchdog.Start();

            Capture("anonymous", "LoginForm", new LoginForm());

            foreach (var (username, password) in new[] { ("admin", "admin123"), ("tech", "tech123") })
            {
                try
                {
                    new AuthService().Login(username, password);
                }
                catch (Exception ex)
                {
                    Fail($"Login {username}", ex);
                    continue;
                }

                string role = Session.CurrentUser!.Role.ToString().ToLowerInvariant();
                Capture(role, "CustomerForm", new CustomerForm());
                Capture(role, "DeviceForm", new DeviceForm());
                Capture(role, "TicketManagementForm", new TicketManagementForm());
                Capture(role, "TicketManagementForm_selected", new TicketManagementForm(), form =>
                {
                    var tickets = new TicketManager().GetTicketsForCurrentUser();
                    var target = tickets.OrderByDescending(t => t.UsedParts.Count + (t.PartsTotalFromDb > 0 ? 1 : 0)).ThenByDescending(t => t.Id).FirstOrDefault();
                    if (target != null)
                        ((TicketManagementForm)form).SelectTicket(target.Id);
                });
                Capture(role, "PartsForm", new PartsForm());
                Capture(role, "UserManagementForm", new UserManagementForm());
                Capture(role, "ReportsForm", new ReportsForm());
                Capture(role, "ReportsForm_revenue", new ReportsForm(), form => ClickRadio(form, "rdoRevenue"));
                Capture(role, "ReportsForm_technician", new ReportsForm(), form => ClickRadio(form, "rdoTechnician"));
                Capture(role, "ReportsForm_status", new ReportsForm(), form => ClickRadio(form, "rdoStatus"));
                Capture(role, "ChangePasswordForm", new ChangePasswordForm());
                Capture(role, "AboutForm", new AboutForm());
                CaptureMainDashboard(role);
                Session.End();
            }

            dialogWatchdog.Stop();
            Log.AppendLine(_failures == 0 ? "RESULT: ALL PASSED" : $"RESULT: FAILED ({_failures} problem(s))");
            File.WriteAllText(Path.Combine(_outputDir, "summary.txt"), Log.ToString(), Encoding.UTF8);
            Console.WriteLine(Log.ToString());
            return _failures == 0 ? 0 : 1;
        }

        // [BÖLÜM: UiTestRunner > CaptureMainDashboard]
        // [AMAÇ: Ana paneli açar, gösterge panelini ve gömülü her modülü ayrı ayrı PNG'ye çizer, sonra kapatır]
        // [İÇERİK: Teknisyende Users modülü menüden gizli olduğu için atlanır]
        private static void CaptureMainDashboard(string role)
        {
            MainDashboardForm? main = null;
            try
            {
                main = new MainDashboardForm();
                ShowForCapture(main);
                Save(main, $"{role}_MainDashboard");
                foreach (AppModule module in Enum.GetValues<AppModule>())
                {
                    if (module == AppModule.Dashboard || (module == AppModule.Users && !Session.IsAdmin))
                        continue;
                    main.NavigateTo(module);
                    Pump();
                    Save(main, $"{role}_MainDashboard_{module}");
                }
                main.NavigateTo(AppModule.Dashboard);
                Pump();
                Log.AppendLine($"PASS | {role} MainDashboardForm (+ embedded modules)");
            }
            catch (Exception ex)
            {
                Fail($"{role} MainDashboardForm", ex);
            }
            finally
            {
                main?.Close();
                main?.Dispose();
                Pump();
            }
        }

        // [BÖLÜM: UiTestRunner > Capture]
        // [AMAÇ: Tek bir formu gösterir, isteğe bağlı bir işlem uygular, PNG'ye çizer ve kapatır]
        private static void Capture(string role, string name, Form form, Action<Form>? afterShow = null)
        {
            try
            {
                ShowForCapture(form);
                if (afterShow != null)
                {
                    afterShow(form);
                    Pump();
                }
                Save(form, $"{role}_{name}");
                Log.AppendLine($"PASS | {role} {name}");
            }
            catch (Exception ex)
            {
                Fail($"{role} {name}", ex);
            }
            finally
            {
                form.Close();
                form.Dispose();
                Pump();
            }
        }

        // [BÖLÜM: UiTestRunner > ShowForCapture]
        // [AMAÇ: Formu ekranın sol üstünde gösterir ve Load/Paint olaylarının tamamlanmasını bekler]
        private static void ShowForCapture(Form form)
        {
            form.StartPosition = FormStartPosition.Manual;
            form.Location = new Point(0, 0);
            form.Show();
            Pump();
        }

        // [BÖLÜM: UiTestRunner > ClickRadio]
        // [AMAÇ: Raporlar formunda adı verilen RadioButton'ı seçer (rapor otomatik üretilir)]
        private static void ClickRadio(Form form, string name)
        {
            if (form.Controls.Find(name, true).FirstOrDefault() is RadioButton radio)
                radio.Checked = true;
        }

        // [BÖLÜM: UiTestRunner > Pump]
        // [AMAÇ: Bekleyen pencere mesajlarını (Load, Layout, Paint) birkaç tur işler]
        private static void Pump()
        {
            for (int i = 0; i < 6; i++)
            {
                Application.DoEvents();
                Thread.Sleep(40);
            }
        }

        // [BÖLÜM: UiTestRunner > Save]
        // [AMAÇ: Formu DrawToBitmap ile PNG dosyasına çizer]
        private static void Save(Form form, string fileName)
        {
            using var bitmap = new Bitmap(form.Width, form.Height);
            form.DrawToBitmap(bitmap, new Rectangle(0, 0, form.Width, form.Height));
            bitmap.Save(Path.Combine(_outputDir, fileName + ".png"), System.Drawing.Imaging.ImageFormat.Png);
        }

        // [BÖLÜM: UiTestRunner > Fail]
        // [AMAÇ: Hatayı rapora yazar ve hata sayacını artırır]
        private static void Fail(string step, Exception ex)
        {
            _failures++;
            Log.AppendLine($"FAIL | {step}: {ex.GetType().Name}: {ex.Message}");
            Log.AppendLine("       " + ex.StackTrace?.Split(Environment.NewLine).FirstOrDefault()?.Trim());
        }

        // [BÖLÜM: UiTestRunner > CloseUnexpectedDialogs]
        // [AMAÇ: Test sırasında açılan MessageBox'ları (#32770) bulur, metnini hata olarak kaydeder ve kapatır]
        private static void CloseUnexpectedDialogs()
        {
            EnumThreadWindows(GetCurrentThreadId(), (hWnd, _) =>
            {
                var className = new StringBuilder(64);
                GetClassName(hWnd, className, className.Capacity);
                if (className.ToString() == "#32770" && IsWindowVisible(hWnd))
                {
                    var text = new StringBuilder(1024);
                    GetDlgItemText(hWnd, 0xFFFF, text, text.Capacity);
                    _failures++;
                    Log.AppendLine("FAIL | Unexpected dialog: " + text.ToString().Replace(Environment.NewLine, " "));
                    const uint WM_COMMAND = 0x0111;
                    PostMessage(hWnd, WM_COMMAND, (IntPtr)2, IntPtr.Zero);  // IDCANCEL / OK
                    PostMessage(hWnd, WM_COMMAND, (IntPtr)7, IntPtr.Zero);  // IDNO
                }
                return true;
            }, IntPtr.Zero);
        }
    }
}
