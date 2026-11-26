// [DOSYA: MainDashboardForm.cs] [KATMAN: Forms (Arayüz)]
// [AÇIKLAMA: Giriş sonrası ana ekran - menü/yan menü ile modüller arası geçiş, gösterge paneli (KPI kartları, son fişler)]

using TeknikServisOtomasyonu.Business;
using TeknikServisOtomasyonu.DataAccess;
using TeknikServisOtomasyonu.Entities;
using TeknikServisOtomasyonu.Utilities;

namespace TeknikServisOtomasyonu.Forms
{
    // [BÖLÜM: Forms > AppModule]
    // [AMAÇ: Ana panelde açılabilen modüllerin listesi (yan menü, üst menü ve UI testi aynı değerleri kullanır)]
    // [İÇERİK: Sıra yan menüdeki buton sırasıyla aynıdır (HighlightNavButton indeksle eşler)]
    public enum AppModule
    {
        Dashboard,
        Customers,
        Devices,
        Tickets,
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
        // [İÇERİK: Başlık şeridi zeminle aynı renkte (saf beyaz alan yok); son fişler paneli yuvarlak köşeli kart]
        private void ApplyTheme()
        {
            UiTheme.ApplyForm(this);
            UiTheme.StyleSidebarPanel(pnlSidebar);
            foreach (Button button in GetNavButtons())
                UiTheme.StyleSidebarButton(button);
            UiTheme.StyleSidebarButton(btnNavLogout);
            btnNavLogout.ForeColor = UiTheme.SidebarMuted;

            pnlHeader.BackColor = UiTheme.Background;
            UiTheme.StyleHeadingLabel(lblPageTitle);
            UiTheme.StyleMutedLabel(lblPageSubtitle);
            UiTheme.StyleMutedLabel(lblUserInfo);

            mnuMain.BackColor = UiTheme.Surface;
            mnuMain.ForeColor = UiTheme.TextPrimary;
            stsMain.BackColor = UiTheme.Surface;
            stsMain.ForeColor = UiTheme.TextMuted;

            pnlContent.BackColor = UiTheme.Background;
            pnlHome.BackColor = UiTheme.Background;
            flpKpi.BackColor = UiTheme.Background;
            UiTheme.MakeCard(pnlRecent);
            lblRecentTitle.ForeColor = UiTheme.TextPrimary;
            UiTheme.StyleListView(lvwRecent);

            tipMain.SetToolTip(btnNavLogout, "Sign out and return to the login screen");
            tipMain.SetToolTip(lvwRecent, "Double-click a ticket to open it in Service Tickets");
        }

        // [BÖLÜM: Forms > MainDashboardForm > GetNavButtons]
        // [AMAÇ: Modül gezinme butonlarını AppModule sırasıyla döndürür]
        // [İÇERİK: Aktif vurgu ve tema için kullanılır]
        private Button[] GetNavButtons()
        {
            return new[] { btnNavDashboard, btnNavCustomers, btnNavDevices, btnNavTickets, btnNavUsers, btnNavReports };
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
                    SetPageTitle($"Welcome, {Session.CurrentUser?.FullName}",
                        "Here is a calm overview of the service work  ·  " +
                        DateTime.Today.ToString("dd MMMM yyyy, dddd", System.Globalization.CultureInfo.InvariantCulture));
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
                    SetPageTitle("Service Tickets", "Create a ticket, set the price and move it through the 4 steps");
                    ShowModuleForm(new TicketManagementForm());
                    break;
                case AppModule.Users:
                    SetPageTitle("Users", "System users, roles and passwords");
                    ShowModuleForm(new UserManagementForm());
                    break;
                case AppModule.Reports:
                    SetPageTitle("Reports", "Ticket list, revenue by month and status summary");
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
        // [AMAÇ: Yan menüde açık modülün butonunu aktif gösterir (açık zemin + pastel mavi çizgi), diğerlerini normale döndürür]
        // [İÇERİK: AppModule sırası ile GetNavButtons sırası aynıdır]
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
        // [AMAÇ: Gösterge panelindeki bileşenleri güncel veriyle doldurur]
        // [İÇERİK: KPI kartları ve son 5 fiş listesi]
        private void LoadDashboard()
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                DashboardStats stats = _reportService.GetDashboardStats();
                BuildKpiCards(stats);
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
        // [AMAÇ: UiTheme.CreateKpiCard ile 5 sakin özet kartı oluşturur (eski kartlar Dispose edilir)]
        // [İÇERİK: Open Tickets (teknisyende "My Open Tickets"), Completed This Month, Revenue This Month,
        //          Total Revenue, Total Customers]
        private void BuildKpiCards(DashboardStats stats)
        {
            foreach (Control old in flpKpi.Controls.Cast<Control>().ToList())
                old.Dispose();
            flpKpi.Controls.Clear();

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
            flpKpi.Controls.Add(UiTheme.CreateKpiCard("Revenue This Month", Formatters.FormatCurrency(stats.RevenueThisMonth), UiTheme.Warning));
            flpKpi.Controls.Add(UiTheme.CreateKpiCard("Total Revenue", Formatters.FormatCurrency(stats.TotalRevenue),
                UiTheme.GetStatusColor(TicketStatus.Delivered)));
            flpKpi.Controls.Add(UiTheme.CreateKpiCard("Total Customers", stats.TotalCustomers.ToString(),
                UiTheme.GetStatusColor(TicketStatus.Received)));
            ResizeKpiCards();
        }

        // [BÖLÜM: Forms > MainDashboardForm > ResizeKpiCards]
        // [AMAÇ: KPI kartlarını panel genişliğine eşit bölerek tek satırda tutar]
        // [İÇERİK: Kartlar arası 16px boşluk; son kartın sağ boşluğu yoktur]
        private void ResizeKpiCards()
        {
            int count = flpKpi.Controls.Count;
            if (count == 0)
                return;

            const int gap = 16;
            int width = (flpKpi.ClientSize.Width - (count - 1) * gap) / count;
            for (int i = 0; i < count; i++)
            {
                Control card = flpKpi.Controls[i];
                card.Width = Math.Max(150, width);
                card.Height = flpKpi.ClientSize.Height - 4;
                card.Margin = new Padding(0, 0, i == count - 1 ? 0 : gap, 0);
            }
        }

        // [BÖLÜM: Forms > MainDashboardForm > pnlHome_Resize]
        // [AMAÇ: Gösterge paneli yeniden boyutlanınca kart ve liste sütun genişliklerini günceller]
        // [İÇERİK: ResizeKpiCards + ResizeRecentColumns]
        private void pnlHome_Resize(object? sender, EventArgs e)
        {
            ResizeKpiCards();
            ResizeRecentColumns();
        }

        // [BÖLÜM: Forms > MainDashboardForm > ResizeRecentColumns]
        // [AMAÇ: Son fişler listesinin sütunlarını liste genişliğine orantılı dağıtır (yatay kaydırma çubuğu oluşmaz)]
        // [İÇERİK: Oranlar: No 10%, Received 13%, Customer 21%, Device 26%, Status 15%, Total 15%]
        private void ResizeRecentColumns()
        {
            int width = lvwRecent.ClientSize.Width;
            if (width <= 0 || lvwRecent.Columns.Count != 6)
                return;
            double[] ratios = { 0.10, 0.13, 0.21, 0.26, 0.15, 0.15 };
            for (int i = 0; i < ratios.Length; i++)
                lvwRecent.Columns[i].Width = (int)(width * ratios[i]) - 1;
        }

        // [BÖLÜM: Forms > MainDashboardForm > LoadRecentTickets]
        // [AMAÇ: Son 5 fişi ListView'de listeler (teknisyen yalnız kendi fişlerini görür)]
        // [İÇERİK: Durum alt öğesinin Tag'ine TicketStatus konur → UiTheme bunu yumuşak renkli hap olarak çizer; Tag = fiş Id]
        private void LoadRecentTickets()
        {
            lvwRecent.BeginUpdate();
            try
            {
                lvwRecent.Items.Clear();
                foreach (ServiceTicket ticket in _ticketManager.GetRecent(5))
                {
                    var item = new ListViewItem(Formatters.FormatTicketNo(ticket.Id)) { Tag = ticket.Id };
                    item.SubItems.Add(Formatters.FormatDate(ticket.ReceivedDate));
                    item.SubItems.Add(ticket.CustomerName);
                    item.SubItems.Add(ticket.DeviceInfo);
                    ListViewItem.ListViewSubItem status = item.SubItems.Add(TicketManager.GetStatusDisplayName(ticket.Status));
                    status.Tag = ticket.Status;
                    item.SubItems.Add(Formatters.FormatCurrency(ticket.TotalCost));
                    lvwRecent.Items.Add(item);
                }
            }
            finally
            {
                lvwRecent.EndUpdate();
            }
            ResizeRecentColumns();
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
