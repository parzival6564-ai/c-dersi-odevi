// [DOSYA: MainDashboardForm.cs] [KATMAN: Forms (Arayüz)]
// [AÇIKLAMA: Giriş sonrası ana ekran - menü/yan menü ile modüller arası geçiş, gösterge paneli (KPI, grafikler, son fişler)]

using System.Globalization;
using TeknikServisOtomasyonu.Business;
using TeknikServisOtomasyonu.DataAccess;
using TeknikServisOtomasyonu.Entities;
using TeknikServisOtomasyonu.Utilities;

namespace TeknikServisOtomasyonu.Forms
{
    // [BÖLÜM: Forms > AppModule]
    // [AMAÇ: Ana panelde açılabilen modüllerin listesi (yan menü, üst menü ve UI testi aynı değerleri kullanır)]
    public enum AppModule
    {
        Dashboard,
        Customers,
        Devices,
        Tickets,
        Parts,
        Users,
        Reports
    }

    // [BÖLÜM: Forms > MainDashboardForm]
    // [AMAÇ: Uygulamanın kabuğu; modül formlarını içerik paneline gömer, rol bazlı menü yetkilerini uygular]
    public partial class MainDashboardForm : Form
    {
        // [BÖLÜM: Forms > MainDashboardForm > Alanlar]
        // [AMAÇ: İş katmanı servisleri, açık modül formu ve çıkış bayrağı]
        private readonly AuthService _authService = new AuthService();
        private readonly ReportService _reportService = new ReportService();
        private readonly TicketManager _ticketManager = new TicketManager();
        private readonly InventoryManager _inventoryManager = new InventoryManager();
        private Form? _activeModuleForm;
        private AppModule _activeModule = AppModule.Dashboard;

        // [BÖLÜM: Forms > MainDashboardForm > IsLogoutRequested]
        // [AMAÇ: LoginForm'un, ana pencere kapanınca giriş ekranını mı göstereceğini yoksa uygulamayı mı kapatacağını bilmesi için]
        public bool IsLogoutRequested { get; private set; }

        // [BÖLÜM: Forms > MainDashboardForm > ActiveModule]
        // [AMAÇ: Şu an açık olan modülü dışarıya (UI testi) bildirir]
        public AppModule ActiveModule => _activeModule;

        // [BÖLÜM: Forms > MainDashboardForm > Kurucu]
        // [AMAÇ: Designer kontrollerini yükler ve temayı uygular]
        public MainDashboardForm()
        {
            InitializeComponent();
            ApplyTheme();
        }

        // [BÖLÜM: Forms > MainDashboardForm > ApplyTheme]
        // [AMAÇ: Yan menü, başlık, menü/durum çubuğu ve gösterge paneli kartlarını UiTheme ile stillendirir]
        private void ApplyTheme()
        {
            UiTheme.ApplyForm(this);
            UiTheme.StyleSidebarPanel(pnlSidebar);
            foreach (Button button in GetNavButtons())
                UiTheme.StyleSidebarButton(button);
            UiTheme.StyleSidebarButton(btnNavLogout);
            btnNavLogout.ForeColor = Color.FromArgb(252, 165, 165);

            pnlHeader.BackColor = UiTheme.Surface;
            pnlHeaderLine.BackColor = UiTheme.Border;
            UiTheme.StyleHeadingLabel(lblPageTitle);
            UiTheme.StyleMutedLabel(lblPageSubtitle);
            UiTheme.StyleMutedLabel(lblUserInfo);

            mnuMain.BackColor = UiTheme.Surface;
            mnuMain.Font = UiTheme.FontRegular;
            stsMain.BackColor = UiTheme.Surface;
            stsMain.ForeColor = UiTheme.TextMuted;
            stsMain.Font = UiTheme.FontSmall;

            pnlContent.BackColor = UiTheme.Background;
            pnlHome.BackColor = UiTheme.Background;
            foreach (Panel card in new[] { pnlStatusChart, pnlRevenueChart, pnlRecent })
                card.BackColor = UiTheme.Surface;
            foreach (Label title in new[] { lblStatusChartTitle, lblRevenueChartTitle, lblRecentTitle })
            {
                title.Font = UiTheme.FontBold;
                title.ForeColor = UiTheme.TextPrimary;
            }
            UiTheme.StyleListView(lvwRecent);

            tipMain.SetToolTip(btnNavLogout, "Sign out and return to the login screen");
            tipMain.SetToolTip(lvwRecent, "Double-click a ticket to open it in the Tickets module");
        }

        // [BÖLÜM: Forms > MainDashboardForm > GetNavButtons]
        // [AMAÇ: Modül gezinme butonlarını sırayla döndürür (aktif vurgu ve tema için)]
        private Button[] GetNavButtons()
        {
            return new[] { btnNavDashboard, btnNavCustomers, btnNavDevices, btnNavTickets,
                           btnNavParts, btnNavUsers, btnNavReports };
        }

        // [BÖLÜM: Forms > MainDashboardForm > MainDashboardForm_Load]
        // [AMAÇ: Oturum bilgilerini gösterir, rol kısıtlarını uygular, saati başlatır ve gösterge panelini açar]
        private void MainDashboardForm_Load(object? sender, EventArgs e)
        {
            try
            {
                User user = Session.RequireLogin();
                lblUserInfo.Text = $"Logged in as {user.FullName} ({user.Role})";
                tslUser.Text = "User: " + user.FullName;
                tslRole.Text = "Role: " + user.Role;
                tslLoginTime.Text = "Login: " + Formatters.FormatDateTime(Session.LoginTime);
                tslDatabase.Text = "Database: " + DbConnectionHelper.DatabaseFileName;
                Text = $"TechFix Service Desk - {user.FullName}";
                ApplyRolePermissions();
                UpdateClock();
                tmrClock.Start();
                NavigateTo(AppModule.Dashboard);
            }
            catch (BusinessException ex)
            {
                DialogHelper.ShowError(ex.Message);
            }
            catch (Exception ex)
            {
                FormHelper.ShowUnexpectedError("opening the main window", ex);
            }
        }

        // [BÖLÜM: Forms > MainDashboardForm > ApplyRolePermissions]
        // [AMAÇ: Teknisyen rolünde kullanıcı yönetimi menüsünü ve butonunu gizler]
        // [İÇERİK: Gerçek yetki kontrolü iş katmanındadır (Session.RequireAdmin); burası yalnız arayüz kolaylığıdır]
        private void ApplyRolePermissions()
        {
            bool isAdmin = Session.IsAdmin;
            btnNavUsers.Visible = isAdmin;
            mnuUsers.Visible = isAdmin;

            // [AMAÇ: Users butonu gizlenince altındaki Reports butonu boşluk kalmaması için yukarı kayar]
            btnNavReports.Top = isAdmin ? btnNavUsers.Bottom + 2 : btnNavUsers.Top;
        }

        // [BÖLÜM: Forms > MainDashboardForm > NavigateTo]
        // [AMAÇ: İstenen modülü içerik paneline açar, başlığı ve aktif menü vurgusunu günceller]
        // [İÇERİK: Önceki modül formu kapatılıp Dispose edilir (bellek sızıntısı olmaz, her açılışta güncel veri);
        //          Dashboard seçilirse gömülü form kapatılır ve panel verisi yenilenir]
        public void NavigateTo(AppModule module)
        {
            if (module == AppModule.Users && !Session.IsAdmin)
            {
                DialogHelper.ShowWarning("Only administrators can manage users.");
                return;
            }

            CloseActiveModule();
            _activeModule = module;
            HighlightNavButton(module);

            switch (module)
            {
                case AppModule.Dashboard:
                    SetPageTitle("Dashboard", "Overview of the service workload");
                    pnlHome.Visible = true;
                    LoadDashboard();
                    break;
                case AppModule.Customers:
                    SetPageTitle("Customers", "Add, update and search customer records");
                    ShowModuleForm(new CustomerForm());
                    break;
                case AppModule.Devices:
                    SetPageTitle("Devices", "Laptops and smartphones registered for service");
                    ShowModuleForm(new DeviceForm());
                    break;
                case AppModule.Tickets:
                    SetPageTitle("Service Tickets", "Open tickets, change status and add used parts");
                    ShowModuleForm(new TicketManagementForm());
                    break;
                case AppModule.Parts:
                    SetPageTitle("Parts & Stock", Session.IsAdmin ? "Spare parts inventory and restocking"
                                                                   : "Spare parts inventory (read-only)");
                    ShowModuleForm(new PartsForm());
                    break;
                case AppModule.Users:
                    SetPageTitle("User Management", "System users, roles and passwords");
                    ShowModuleForm(new UserManagementForm());
                    break;
                case AppModule.Reports:
                    SetPageTitle("Reports", "Ticket, revenue, technician and status reports");
                    ShowModuleForm(new ReportsForm());
                    break;
            }
        }

        // [BÖLÜM: Forms > MainDashboardForm > ShowModuleForm]
        // [AMAÇ: Bir formu çerçevesiz alt form olarak içerik paneline gömer]
        // [İÇERİK: TopLevel=false, FormBorderStyle=None, Dock=Fill; gösterge paneli gizlenir]
        private void ShowModuleForm(Form moduleForm)
        {
            pnlHome.Visible = false;
            moduleForm.TopLevel = false;
            moduleForm.FormBorderStyle = FormBorderStyle.None;
            moduleForm.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(moduleForm);
            _activeModuleForm = moduleForm;
            moduleForm.Show();
            moduleForm.BringToFront();
        }

        // [BÖLÜM: Forms > MainDashboardForm > CloseActiveModule]
        // [AMAÇ: Açık modül formunu panelden çıkarır, kapatır ve kaynaklarını serbest bırakır]
        private void CloseActiveModule()
        {
            if (_activeModuleForm == null)
                return;

            Form form = _activeModuleForm;
            _activeModuleForm = null;
            pnlContent.Controls.Remove(form);
            form.Close();
            form.Dispose();
        }

        // [BÖLÜM: Forms > MainDashboardForm > HighlightNavButton]
        // [AMAÇ: Yan menüde açık modülün butonunu mavi (aktif) gösterir, diğerlerini normale döndürür]
        private void HighlightNavButton(AppModule module)
        {
            Button[] buttons = GetNavButtons();
            for (int i = 0; i < buttons.Length; i++)
                UiTheme.StyleSidebarButton(buttons[i], i == (int)module);
        }

        // [BÖLÜM: Forms > MainDashboardForm > SetPageTitle]
        // [AMAÇ: Başlık çubuğundaki sayfa adını ve açıklamasını günceller]
        private void SetPageTitle(string title, string subtitle)
        {
            lblPageTitle.Text = title;
            lblPageSubtitle.Text = subtitle;
        }

        // =====================================================================
        // Gösterge paneli (Dashboard)
        // =====================================================================

        // [BÖLÜM: Forms > MainDashboardForm > LoadDashboard]
        // [AMAÇ: Gösterge panelindeki tüm bileşenleri güncel veriyle doldurur]
        // [İÇERİK: KPI kartları, düşük stok uyarısı, durum halka grafiği, aylık gelir grafiği, son fişler listesi]
        private void LoadDashboard()
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                DashboardStats stats = _reportService.GetDashboardStats();
                BuildKpiCards(stats);
                LoadLowStockWarning();
                FormHelper.DrawStatusPie(fpStatus, _reportService.GetStatusDistribution());
                LoadRevenueChart();
                LoadRecentTickets();
            }
            catch (BusinessException ex)
            {
                DialogHelper.ShowError(ex.Message);
            }
            catch (Exception ex)
            {
                FormHelper.ShowUnexpectedError("loading the dashboard", ex);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        // [BÖLÜM: Forms > MainDashboardForm > BuildKpiCards]
        // [AMAÇ: UiTheme.CreateKpiCard ile 5 renkli özet kartı oluşturur (eski kartlar Dispose edilir)]
        private void BuildKpiCards(DashboardStats stats)
        {
            foreach (Control old in flpKpi.Controls.Cast<Control>().ToList())
                old.Dispose();
            flpKpi.Controls.Clear();

            // [AMAÇ: Teknisyen ilk kartta kendi açık fişlerini, Admin tüm açık fişleri görür]
            if (Session.IsAdmin)
            {
                flpKpi.Controls.Add(UiTheme.CreateKpiCard("Open Tickets", stats.OpenTickets.ToString(), UiTheme.Accent));
            }
            else
            {
                int myOpen = _ticketManager.GetTicketsForCurrentUser().Count(t => FormHelper.IsOpenStatus(t.Status));
                flpKpi.Controls.Add(UiTheme.CreateKpiCard("My Open Tickets", myOpen.ToString(), UiTheme.Accent));
            }
            flpKpi.Controls.Add(UiTheme.CreateKpiCard("Completed This Month", stats.CompletedThisMonth.ToString(), UiTheme.Success));
            flpKpi.Controls.Add(UiTheme.CreateKpiCard("Revenue This Month", Formatters.FormatCurrency(stats.RevenueThisMonth),
                Color.FromArgb(139, 92, 246)));
            flpKpi.Controls.Add(UiTheme.CreateKpiCard("Customers", stats.TotalCustomers.ToString(), UiTheme.Sidebar));
            flpKpi.Controls.Add(UiTheme.CreateKpiCard("Low Stock Parts", stats.LowStockParts.ToString(),
                stats.LowStockParts > 0 ? UiTheme.Danger : UiTheme.Success));
            ResizeKpiCards();
        }

        // [BÖLÜM: Forms > MainDashboardForm > ResizeKpiCards]
        // [AMAÇ: KPI kartlarını panel genişliğine eşit bölerek tek satırda tutar (pencere büyüyünce kartlar da büyür)]
        private void ResizeKpiCards()
        {
            int count = flpKpi.Controls.Count;
            if (count == 0)
                return;

            int width = (flpKpi.ClientSize.Width - count * 16) / count;
            foreach (Control card in flpKpi.Controls)
                card.Width = Math.Max(150, width);
        }

        // [BÖLÜM: Forms > MainDashboardForm > pnlHome_Resize]
        // [AMAÇ: Gösterge paneli yeniden boyutlanınca kart genişliklerini günceller]
        private void pnlHome_Resize(object? sender, EventArgs e)
        {
            ResizeKpiCards();
        }

        // [BÖLÜM: Forms > MainDashboardForm > LoadLowStockWarning]
        // [AMAÇ: Kritik stoktaki parça varsa amber uyarı, yoksa yeşil bilgi şeridi gösterir]
        private void LoadLowStockWarning()
        {
            List<Part> lowStock = _inventoryManager.GetLowStockParts();
            lblLowStock.AutoEllipsis = true;
            if (lowStock.Count == 0)
            {
                lblLowStock.Text = "✔  All spare parts are above their minimum stock level.";
                lblLowStock.BackColor = Color.FromArgb(229, 246, 237);
                lblLowStock.ForeColor = Color.FromArgb(20, 110, 70);
                tipMain.SetToolTip(lblLowStock, null);
            }
            else
            {
                // [AMAÇ: Tek satırlık şeritte kısa liste (ad + kalan adet); ayrıntılı metin ipucu (ToolTip) olarak gösterilir]
                string parts = string.Join("  ·  ", lowStock.Select(p => $"{p.Name} ({p.StockQuantity} left)"));
                lblLowStock.Text = $"⚠  Low stock ({lowStock.Count}):  {parts}";
                lblLowStock.BackColor = Color.FromArgb(255, 247, 230);
                lblLowStock.ForeColor = Color.FromArgb(146, 90, 0);
                tipMain.SetToolTip(lblLowStock, _inventoryManager.GetLowStockWarning());
            }
        }

        // [BÖLÜM: Forms > MainDashboardForm > LoadRevenueChart]
        // [AMAÇ: Son 6 ayın toplam gelirini çubuk grafikte gösterir (etiket: "Jun 2026", değer: ₺ tutar)]
        private void LoadRevenueChart()
        {
            List<MonthlyRevenue> months = _reportService.GetMonthlyRevenue(6);
            var labels = months.Select(m => new DateTime(m.Year, m.Month, 1)
                .ToString("MMM yyyy", CultureInfo.InvariantCulture)).ToList();
            var values = months.Select(m => (double)m.Total).ToList();
            FormHelper.DrawBarChart(fpRevenue, labels, values, UiTheme.Accent,
                v => "₺" + v.ToString("N0", Formatters.TurkishCulture));
        }

        // [BÖLÜM: Forms > MainDashboardForm > LoadRecentTickets]
        // [AMAÇ: Son 15 fişi ListView'de durum rengiyle listeler (teknisyen yalnız kendi fişlerini görür)]
        // [İÇERİK: UseItemStyleForSubItems=false ile yalnız Status ve Priority hücreleri renklendirilir; Tag = fiş Id]
        private void LoadRecentTickets()
        {
            lvwRecent.BeginUpdate();
            try
            {
                lvwRecent.Items.Clear();
                foreach (ServiceTicket ticket in _ticketManager.GetRecent(15))
                {
                    var item = new ListViewItem(Formatters.FormatTicketNo(ticket.Id))
                    {
                        Tag = ticket.Id,
                        UseItemStyleForSubItems = false
                    };
                    item.SubItems.Add(Formatters.FormatDate(ticket.ReceivedDate));
                    item.SubItems.Add(ticket.CustomerName);
                    item.SubItems.Add(ticket.DeviceInfo);
                    item.SubItems.Add(string.IsNullOrWhiteSpace(ticket.TechnicianName) ? "-" : ticket.TechnicianName);
                    ListViewItem.ListViewSubItem status = item.SubItems.Add(TicketManager.GetStatusDisplayName(ticket.Status));
                    status.ForeColor = UiTheme.GetStatusColor(ticket.Status);
                    status.Font = UiTheme.FontBold;
                    ListViewItem.ListViewSubItem priority = item.SubItems.Add(ticket.Priority.ToString());
                    priority.ForeColor = UiTheme.GetPriorityColor(ticket.Priority);
                    item.SubItems.Add(Formatters.FormatCurrency(ticket.TotalCost));
                    lvwRecent.Items.Add(item);
                }
            }
            finally
            {
                lvwRecent.EndUpdate();
            }
        }

        // [BÖLÜM: Forms > MainDashboardForm > lvwRecent_DoubleClick]
        // [AMAÇ: Son fişler listesinde çift tıklanan fişi Tickets modülünde seçili olarak açar]
        private void lvwRecent_DoubleClick(object? sender, EventArgs e)
        {
            try
            {
                if (lvwRecent.SelectedItems.Count == 0 || lvwRecent.SelectedItems[0].Tag is not int ticketId)
                    return;

                NavigateTo(AppModule.Tickets);
                (_activeModuleForm as TicketManagementForm)?.SelectTicket(ticketId);
            }
            catch (BusinessException ex)
            {
                DialogHelper.ShowError(ex.Message);
            }
            catch (Exception ex)
            {
                FormHelper.ShowUnexpectedError("opening the ticket", ex);
            }
        }

        // =====================================================================
        // Saat, menü ve gezinme olayları
        // =====================================================================

        // [BÖLÜM: Forms > MainDashboardForm > tmrClock_Tick]
        // [AMAÇ: Durum çubuğundaki saati her saniye günceller]
        private void tmrClock_Tick(object? sender, EventArgs e)
        {
            UpdateClock();
        }

        // [BÖLÜM: Forms > MainDashboardForm > UpdateClock]
        // [AMAÇ: Tarih ve saati "26.11.2026 14:30:05" biçiminde gösterir]
        private void UpdateClock()
        {
            tslClock.Text = DateTime.Now.ToString("dd.MM.yyyy  HH:mm:ss", Formatters.TurkishCulture);
        }

        // [BÖLÜM: Forms > MainDashboardForm > btnNavDashboard_Click]
        // [AMAÇ: Gösterge panelini açar ve verileri yeniler]
        private void btnNavDashboard_Click(object? sender, EventArgs e) => NavigateTo(AppModule.Dashboard);

        // [BÖLÜM: Forms > MainDashboardForm > btnNavCustomers_Click]
        // [AMAÇ: Müşteri modülünü açar]
        private void btnNavCustomers_Click(object? sender, EventArgs e) => NavigateTo(AppModule.Customers);

        // [BÖLÜM: Forms > MainDashboardForm > btnNavDevices_Click]
        // [AMAÇ: Cihaz modülünü açar]
        private void btnNavDevices_Click(object? sender, EventArgs e) => NavigateTo(AppModule.Devices);

        // [BÖLÜM: Forms > MainDashboardForm > btnNavTickets_Click]
        // [AMAÇ: Servis fişi modülünü açar]
        private void btnNavTickets_Click(object? sender, EventArgs e) => NavigateTo(AppModule.Tickets);

        // [BÖLÜM: Forms > MainDashboardForm > btnNavParts_Click]
        // [AMAÇ: Parça ve stok modülünü açar]
        private void btnNavParts_Click(object? sender, EventArgs e) => NavigateTo(AppModule.Parts);

        // [BÖLÜM: Forms > MainDashboardForm > btnNavUsers_Click]
        // [AMAÇ: Kullanıcı yönetimi modülünü açar (yalnız Admin)]
        private void btnNavUsers_Click(object? sender, EventArgs e) => NavigateTo(AppModule.Users);

        // [BÖLÜM: Forms > MainDashboardForm > btnNavReports_Click]
        // [AMAÇ: Raporlar modülünü açar]
        private void btnNavReports_Click(object? sender, EventArgs e) => NavigateTo(AppModule.Reports);

        // [BÖLÜM: Forms > MainDashboardForm > btnNavLogout_Click]
        // [AMAÇ: Onay alıp oturumu kapatır; ana pencere kapanır ve LoginForm tekrar görünür]
        private void btnNavLogout_Click(object? sender, EventArgs e)
        {
            if (!DialogHelper.Confirm("Do you want to log out?"))
                return;

            IsLogoutRequested = true;
            Close();
        }

        // [BÖLÜM: Forms > MainDashboardForm > mnuChangePassword_Click]
        // [AMAÇ: Şifre değiştirme penceresini modal olarak açar]
        private void mnuChangePassword_Click(object? sender, EventArgs e)
        {
            try
            {
                using var dialog = new ChangePasswordForm();
                dialog.ShowDialog(this);
            }
            catch (Exception ex)
            {
                FormHelper.ShowUnexpectedError("opening the change password window", ex);
            }
        }

        // [BÖLÜM: Forms > MainDashboardForm > mnuAbout_Click]
        // [AMAÇ: Hakkında penceresini modal olarak açar]
        private void mnuAbout_Click(object? sender, EventArgs e)
        {
            try
            {
                using var dialog = new AboutForm();
                dialog.ShowDialog(this);
            }
            catch (Exception ex)
            {
                FormHelper.ShowUnexpectedError("opening the about window", ex);
            }
        }

        // [BÖLÜM: Forms > MainDashboardForm > mnuExit_Click]
        // [AMAÇ: Ana pencereyi kapatır; LoginForm de kapanır ve uygulama sonlanır]
        private void mnuExit_Click(object? sender, EventArgs e)
        {
            Close();
        }

        // [BÖLÜM: Forms > MainDashboardForm > MainDashboardForm_FormClosed]
        // [AMAÇ: Pencere kapanırken saati durdurur, açık modülü serbest bırakır ve oturumu sonlandırır]
        private void MainDashboardForm_FormClosed(object? sender, FormClosedEventArgs e)
        {
            tmrClock.Stop();
            CloseActiveModule();
            _authService.Logout();
            Logger.Info(IsLogoutRequested ? "User logged out" : "Main window closed");
        }
    }
}
