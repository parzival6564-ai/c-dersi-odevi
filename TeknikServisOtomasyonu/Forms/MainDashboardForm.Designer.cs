// [DOSYA: MainDashboardForm.Designer.cs] [KATMAN: Forms (Arayüz)]
// [AÇIKLAMA: Ana panelin Designer kodu - menü, yan menü, başlık, durum çubuğu, içerik alanı ve gösterge paneli (dashboard)]

#nullable disable

namespace TeknikServisOtomasyonu.Forms
{
    // [BÖLÜM: Forms > MainDashboardForm (Designer kısmı)]
    // [AMAÇ: MainDashboardForm sınıfının Visual Studio Designer tarafından yönetilen partial yarısı]
    // [İÇERİK: Kontrol alanları, Dispose ve InitializeComponent; olay/iş mantığı MainDashboardForm.cs dosyasındadır]
    partial class MainDashboardForm
    {
        // [BÖLÜM: Designer > Bileşen kabı]
        // [AMAÇ: Timer ve ToolTip bileşenlerinin yaşam döngüsünü yönetir]
        private System.ComponentModel.IContainer components = null;

        // [BÖLÜM: Designer > Dispose]
        // [AMAÇ: Form kapanırken bileşenleri serbest bırakır]
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        // [BÖLÜM: Designer > InitializeComponent]
        // [AMAÇ: Formdaki tüm kontrolleri oluşturur, konum/boyut/stil ve olay bağlantılarını ayarlar]
        // [İÇERİK: Kurucuda (constructor) ilk iş çağrılır; Designer yeniden ürettiğinde bu bölgenin içi değişebilir]
        private void InitializeComponent()
        {
            // [BÖLÜM: Designer > Kontrol nesnelerinin oluşturulması ve SuspendLayout]
            this.components = new System.ComponentModel.Container();
            this.mnuMain = new System.Windows.Forms.MenuStrip();
            this.mnuFile = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuChangePassword = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuFileSeparator = new System.Windows.Forms.ToolStripSeparator();
            this.mnuLogout = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuExit = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuModules = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDashboard = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuCustomers = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDevices = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuTickets = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuParts = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuUsers = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuReports = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuHelp = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuAbout = new System.Windows.Forms.ToolStripMenuItem();
            this.stsMain = new System.Windows.Forms.StatusStrip();
            this.tslUser = new System.Windows.Forms.ToolStripStatusLabel();
            this.tslRole = new System.Windows.Forms.ToolStripStatusLabel();
            this.tslLoginTime = new System.Windows.Forms.ToolStripStatusLabel();
            this.tslDatabase = new System.Windows.Forms.ToolStripStatusLabel();
            this.tslSpring = new System.Windows.Forms.ToolStripStatusLabel();
            this.tslClock = new System.Windows.Forms.ToolStripStatusLabel();
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.btnNavLogout = new System.Windows.Forms.Button();
            this.btnNavReports = new System.Windows.Forms.Button();
            this.btnNavUsers = new System.Windows.Forms.Button();
            this.btnNavParts = new System.Windows.Forms.Button();
            this.btnNavTickets = new System.Windows.Forms.Button();
            this.btnNavDevices = new System.Windows.Forms.Button();
            this.btnNavCustomers = new System.Windows.Forms.Button();
            this.btnNavDashboard = new System.Windows.Forms.Button();
            this.lblBrandSub = new System.Windows.Forms.Label();
            this.lblBrand = new System.Windows.Forms.Label();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.pnlHeaderLine = new System.Windows.Forms.Panel();
            this.lblUserInfo = new System.Windows.Forms.Label();
            this.lblPageSubtitle = new System.Windows.Forms.Label();
            this.lblPageTitle = new System.Windows.Forms.Label();
            this.pnlContent = new System.Windows.Forms.Panel();
            this.pnlHome = new System.Windows.Forms.Panel();
            this.pnlRecent = new System.Windows.Forms.Panel();
            this.lvwRecent = new System.Windows.Forms.ListView();
            this.colRecentNo = new System.Windows.Forms.ColumnHeader();
            this.colRecentDate = new System.Windows.Forms.ColumnHeader();
            this.colRecentCustomer = new System.Windows.Forms.ColumnHeader();
            this.colRecentDevice = new System.Windows.Forms.ColumnHeader();
            this.colRecentTechnician = new System.Windows.Forms.ColumnHeader();
            this.colRecentStatus = new System.Windows.Forms.ColumnHeader();
            this.colRecentPriority = new System.Windows.Forms.ColumnHeader();
            this.colRecentTotal = new System.Windows.Forms.ColumnHeader();
            this.lblRecentTitle = new System.Windows.Forms.Label();
            this.pnlRevenueChart = new System.Windows.Forms.Panel();
            this.fpRevenue = new ScottPlot.WinForms.FormsPlot();
            this.lblRevenueChartTitle = new System.Windows.Forms.Label();
            this.pnlStatusChart = new System.Windows.Forms.Panel();
            this.fpStatus = new ScottPlot.WinForms.FormsPlot();
            this.lblStatusChartTitle = new System.Windows.Forms.Label();
            this.lblLowStock = new System.Windows.Forms.Label();
            this.flpKpi = new System.Windows.Forms.FlowLayoutPanel();
            this.tmrClock = new System.Windows.Forms.Timer(this.components);
            this.tipMain = new System.Windows.Forms.ToolTip(this.components);
            this.mnuMain.SuspendLayout();
            this.stsMain.SuspendLayout();
            this.pnlSidebar.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.pnlContent.SuspendLayout();
            this.pnlHome.SuspendLayout();
            this.pnlRecent.SuspendLayout();
            this.pnlRevenueChart.SuspendLayout();
            this.pnlStatusChart.SuspendLayout();
            this.SuspendLayout();
            //
            // [BÖLÜM: Designer > Üst menü (MenuStrip: File / Modules / Help)]
            //
            this.mnuMain.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuFile,
            this.mnuModules,
            this.mnuHelp});
            this.mnuMain.Location = new System.Drawing.Point(0, 0);
            this.mnuMain.Name = "mnuMain";
            this.mnuMain.Size = new System.Drawing.Size(1280, 25);
            this.mnuMain.TabIndex = 4;
            //
            // mnuFile
            //
            this.mnuFile.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuChangePassword,
            this.mnuFileSeparator,
            this.mnuLogout,
            this.mnuExit});
            this.mnuFile.Name = "mnuFile";
            this.mnuFile.Size = new System.Drawing.Size(39, 21);
            this.mnuFile.Text = "&File";
            //
            // mnuChangePassword
            //
            this.mnuChangePassword.Name = "mnuChangePassword";
            this.mnuChangePassword.Size = new System.Drawing.Size(180, 22);
            this.mnuChangePassword.Text = "Change &Password...";
            this.mnuChangePassword.Click += new System.EventHandler(this.mnuChangePassword_Click);
            //
            // mnuFileSeparator
            //
            this.mnuFileSeparator.Name = "mnuFileSeparator";
            this.mnuFileSeparator.Size = new System.Drawing.Size(177, 6);
            //
            // mnuLogout
            //
            this.mnuLogout.Name = "mnuLogout";
            this.mnuLogout.Size = new System.Drawing.Size(180, 22);
            this.mnuLogout.Text = "&Logout";
            this.mnuLogout.Click += new System.EventHandler(this.btnNavLogout_Click);
            //
            // mnuExit
            //
            this.mnuExit.Name = "mnuExit";
            this.mnuExit.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Alt | System.Windows.Forms.Keys.F4)));
            this.mnuExit.Size = new System.Drawing.Size(180, 22);
            this.mnuExit.Text = "E&xit";
            this.mnuExit.Click += new System.EventHandler(this.mnuExit_Click);
            //
            // mnuModules
            //
            this.mnuModules.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuDashboard,
            this.mnuCustomers,
            this.mnuDevices,
            this.mnuTickets,
            this.mnuParts,
            this.mnuUsers,
            this.mnuReports});
            this.mnuModules.Name = "mnuModules";
            this.mnuModules.Size = new System.Drawing.Size(67, 21);
            this.mnuModules.Text = "&Modules";
            //
            // mnuDashboard
            //
            this.mnuDashboard.Name = "mnuDashboard";
            this.mnuDashboard.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.D1)));
            this.mnuDashboard.Size = new System.Drawing.Size(200, 22);
            this.mnuDashboard.Text = "&Dashboard";
            this.mnuDashboard.Click += new System.EventHandler(this.btnNavDashboard_Click);
            //
            // mnuCustomers
            //
            this.mnuCustomers.Name = "mnuCustomers";
            this.mnuCustomers.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.D2)));
            this.mnuCustomers.Size = new System.Drawing.Size(200, 22);
            this.mnuCustomers.Text = "&Customers";
            this.mnuCustomers.Click += new System.EventHandler(this.btnNavCustomers_Click);
            //
            // mnuDevices
            //
            this.mnuDevices.Name = "mnuDevices";
            this.mnuDevices.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.D3)));
            this.mnuDevices.Size = new System.Drawing.Size(200, 22);
            this.mnuDevices.Text = "D&evices";
            this.mnuDevices.Click += new System.EventHandler(this.btnNavDevices_Click);
            //
            // mnuTickets
            //
            this.mnuTickets.Name = "mnuTickets";
            this.mnuTickets.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.D4)));
            this.mnuTickets.Size = new System.Drawing.Size(200, 22);
            this.mnuTickets.Text = "&Tickets";
            this.mnuTickets.Click += new System.EventHandler(this.btnNavTickets_Click);
            //
            // mnuParts
            //
            this.mnuParts.Name = "mnuParts";
            this.mnuParts.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.D5)));
            this.mnuParts.Size = new System.Drawing.Size(200, 22);
            this.mnuParts.Text = "&Parts && Stock";
            this.mnuParts.Click += new System.EventHandler(this.btnNavParts_Click);
            //
            // mnuUsers
            //
            this.mnuUsers.Name = "mnuUsers";
            this.mnuUsers.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.D6)));
            this.mnuUsers.Size = new System.Drawing.Size(200, 22);
            this.mnuUsers.Text = "&Users";
            this.mnuUsers.Click += new System.EventHandler(this.btnNavUsers_Click);
            //
            // mnuReports
            //
            this.mnuReports.Name = "mnuReports";
            this.mnuReports.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.D7)));
            this.mnuReports.Size = new System.Drawing.Size(200, 22);
            this.mnuReports.Text = "&Reports";
            this.mnuReports.Click += new System.EventHandler(this.btnNavReports_Click);
            //
            // mnuHelp
            //
            this.mnuHelp.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuAbout});
            this.mnuHelp.Name = "mnuHelp";
            this.mnuHelp.Size = new System.Drawing.Size(45, 21);
            this.mnuHelp.Text = "&Help";
            //
            // mnuAbout
            //
            this.mnuAbout.Name = "mnuAbout";
            this.mnuAbout.ShortcutKeys = System.Windows.Forms.Keys.F1;
            this.mnuAbout.Size = new System.Drawing.Size(160, 22);
            this.mnuAbout.Text = "&About...";
            this.mnuAbout.Click += new System.EventHandler(this.mnuAbout_Click);
            //
            // [BÖLÜM: Designer > Durum çubuğu (StatusStrip: kullanıcı, rol, giriş saati, veritabanı, saat)]
            //
            this.stsMain.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tslUser,
            this.tslRole,
            this.tslLoginTime,
            this.tslDatabase,
            this.tslSpring,
            this.tslClock});
            this.stsMain.Location = new System.Drawing.Point(0, 776);
            this.stsMain.Name = "stsMain";
            this.stsMain.Size = new System.Drawing.Size(1280, 24);
            this.stsMain.TabIndex = 3;
            //
            // tslUser
            //
            this.tslUser.Name = "tslUser";
            this.tslUser.Size = new System.Drawing.Size(40, 19);
            this.tslUser.Text = "User: -";
            //
            // tslRole
            //
            this.tslRole.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Left;
            this.tslRole.Name = "tslRole";
            this.tslRole.Size = new System.Drawing.Size(45, 19);
            this.tslRole.Text = "Role: -";
            //
            // tslLoginTime
            //
            this.tslLoginTime.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Left;
            this.tslLoginTime.Name = "tslLoginTime";
            this.tslLoginTime.Size = new System.Drawing.Size(50, 19);
            this.tslLoginTime.Text = "Login: -";
            //
            // tslDatabase
            //
            this.tslDatabase.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Left;
            this.tslDatabase.Name = "tslDatabase";
            this.tslDatabase.Size = new System.Drawing.Size(70, 19);
            this.tslDatabase.Text = "Database: -";
            //
            // tslSpring
            //
            this.tslSpring.Name = "tslSpring";
            this.tslSpring.Size = new System.Drawing.Size(900, 19);
            this.tslSpring.Spring = true;
            //
            // tslClock
            //
            this.tslClock.Name = "tslClock";
            this.tslClock.Size = new System.Drawing.Size(60, 19);
            this.tslClock.Text = "00:00:00";
            //
            // [BÖLÜM: Designer > Yan menü (lacivert panel, marka ve gezinme butonları)]
            //
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(30, 42, 58);
            this.pnlSidebar.Controls.Add(this.btnNavLogout);
            this.pnlSidebar.Controls.Add(this.btnNavReports);
            this.pnlSidebar.Controls.Add(this.btnNavUsers);
            this.pnlSidebar.Controls.Add(this.btnNavParts);
            this.pnlSidebar.Controls.Add(this.btnNavTickets);
            this.pnlSidebar.Controls.Add(this.btnNavDevices);
            this.pnlSidebar.Controls.Add(this.btnNavCustomers);
            this.pnlSidebar.Controls.Add(this.btnNavDashboard);
            this.pnlSidebar.Controls.Add(this.lblBrandSub);
            this.pnlSidebar.Controls.Add(this.lblBrand);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 25);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(220, 751);
            this.pnlSidebar.TabIndex = 2;
            //
            // lblBrand
            //
            this.lblBrand.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblBrand.ForeColor = System.Drawing.Color.White;
            this.lblBrand.Location = new System.Drawing.Point(18, 18);
            this.lblBrand.Name = "lblBrand";
            this.lblBrand.Size = new System.Drawing.Size(190, 32);
            this.lblBrand.TabIndex = 0;
            this.lblBrand.Text = "TechFix";
            //
            // lblBrandSub
            //
            this.lblBrandSub.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblBrandSub.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.lblBrandSub.Location = new System.Drawing.Point(20, 50);
            this.lblBrandSub.Name = "lblBrandSub";
            this.lblBrandSub.Size = new System.Drawing.Size(190, 18);
            this.lblBrandSub.TabIndex = 1;
            this.lblBrandSub.Text = "SERVICE DESK";
            //
            // btnNavDashboard
            //
            this.btnNavDashboard.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.btnNavDashboard.Location = new System.Drawing.Point(0, 96);
            this.btnNavDashboard.Name = "btnNavDashboard";
            this.btnNavDashboard.Size = new System.Drawing.Size(220, 44);
            this.btnNavDashboard.TabIndex = 2;
            this.btnNavDashboard.Text = "Dashboard";
            this.btnNavDashboard.UseVisualStyleBackColor = true;
            this.btnNavDashboard.Click += new System.EventHandler(this.btnNavDashboard_Click);
            //
            // btnNavCustomers
            //
            this.btnNavCustomers.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.btnNavCustomers.Location = new System.Drawing.Point(0, 142);
            this.btnNavCustomers.Name = "btnNavCustomers";
            this.btnNavCustomers.Size = new System.Drawing.Size(220, 44);
            this.btnNavCustomers.TabIndex = 3;
            this.btnNavCustomers.Text = "Customers";
            this.btnNavCustomers.UseVisualStyleBackColor = true;
            this.btnNavCustomers.Click += new System.EventHandler(this.btnNavCustomers_Click);
            //
            // btnNavDevices
            //
            this.btnNavDevices.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.btnNavDevices.Location = new System.Drawing.Point(0, 188);
            this.btnNavDevices.Name = "btnNavDevices";
            this.btnNavDevices.Size = new System.Drawing.Size(220, 44);
            this.btnNavDevices.TabIndex = 4;
            this.btnNavDevices.Text = "Devices";
            this.btnNavDevices.UseVisualStyleBackColor = true;
            this.btnNavDevices.Click += new System.EventHandler(this.btnNavDevices_Click);
            //
            // btnNavTickets
            //
            this.btnNavTickets.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.btnNavTickets.Location = new System.Drawing.Point(0, 234);
            this.btnNavTickets.Name = "btnNavTickets";
            this.btnNavTickets.Size = new System.Drawing.Size(220, 44);
            this.btnNavTickets.TabIndex = 5;
            this.btnNavTickets.Text = "Service Tickets";
            this.btnNavTickets.UseVisualStyleBackColor = true;
            this.btnNavTickets.Click += new System.EventHandler(this.btnNavTickets_Click);
            //
            // btnNavParts
            //
            this.btnNavParts.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.btnNavParts.Location = new System.Drawing.Point(0, 280);
            this.btnNavParts.Name = "btnNavParts";
            this.btnNavParts.Size = new System.Drawing.Size(220, 44);
            this.btnNavParts.TabIndex = 6;
            this.btnNavParts.Text = "Parts && Stock";
            this.btnNavParts.UseVisualStyleBackColor = true;
            this.btnNavParts.Click += new System.EventHandler(this.btnNavParts_Click);
            //
            // btnNavUsers
            //
            this.btnNavUsers.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.btnNavUsers.Location = new System.Drawing.Point(0, 326);
            this.btnNavUsers.Name = "btnNavUsers";
            this.btnNavUsers.Size = new System.Drawing.Size(220, 44);
            this.btnNavUsers.TabIndex = 7;
            this.btnNavUsers.Text = "Users";
            this.btnNavUsers.UseVisualStyleBackColor = true;
            this.btnNavUsers.Click += new System.EventHandler(this.btnNavUsers_Click);
            //
            // btnNavReports
            //
            this.btnNavReports.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.btnNavReports.Location = new System.Drawing.Point(0, 372);
            this.btnNavReports.Name = "btnNavReports";
            this.btnNavReports.Size = new System.Drawing.Size(220, 44);
            this.btnNavReports.TabIndex = 8;
            this.btnNavReports.Text = "Reports";
            this.btnNavReports.UseVisualStyleBackColor = true;
            this.btnNavReports.Click += new System.EventHandler(this.btnNavReports_Click);
            //
            // btnNavLogout
            //
            this.btnNavLogout.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.btnNavLogout.Location = new System.Drawing.Point(0, 691);
            this.btnNavLogout.Name = "btnNavLogout";
            this.btnNavLogout.Size = new System.Drawing.Size(220, 44);
            this.btnNavLogout.TabIndex = 9;
            this.btnNavLogout.Text = "Logout";
            this.btnNavLogout.UseVisualStyleBackColor = true;
            this.btnNavLogout.Click += new System.EventHandler(this.btnNavLogout_Click);
            //
            // [BÖLÜM: Designer > Sayfa başlığı (başlık, alt başlık, oturum bilgisi)]
            //
            this.pnlHeader.BackColor = System.Drawing.Color.White;
            this.pnlHeader.Controls.Add(this.pnlHeaderLine);
            this.pnlHeader.Controls.Add(this.lblUserInfo);
            this.pnlHeader.Controls.Add(this.lblPageSubtitle);
            this.pnlHeader.Controls.Add(this.lblPageTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(220, 25);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1060, 66);
            this.pnlHeader.TabIndex = 1;
            //
            // lblPageTitle
            //
            this.lblPageTitle.AutoSize = true;
            this.lblPageTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblPageTitle.UseMnemonic = false;
            this.lblPageTitle.Location = new System.Drawing.Point(22, 8);
            this.lblPageTitle.Name = "lblPageTitle";
            this.lblPageTitle.Size = new System.Drawing.Size(106, 25);
            this.lblPageTitle.TabIndex = 0;
            this.lblPageTitle.Text = "Dashboard";
            //
            // lblPageSubtitle
            //
            this.lblPageSubtitle.AutoSize = true;
            this.lblPageSubtitle.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblPageSubtitle.Location = new System.Drawing.Point(24, 38);
            this.lblPageSubtitle.Name = "lblPageSubtitle";
            this.lblPageSubtitle.Size = new System.Drawing.Size(200, 17);
            this.lblPageSubtitle.TabIndex = 1;
            this.lblPageSubtitle.Text = "Overview of the service workload";
            //
            // lblUserInfo
            //
            this.lblUserInfo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblUserInfo.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblUserInfo.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblUserInfo.Location = new System.Drawing.Point(560, 20);
            this.lblUserInfo.Name = "lblUserInfo";
            this.lblUserInfo.Size = new System.Drawing.Size(476, 24);
            this.lblUserInfo.TabIndex = 2;
            this.lblUserInfo.Text = "Logged in as -";
            this.lblUserInfo.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // pnlHeaderLine
            //
            this.pnlHeaderLine.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.pnlHeaderLine.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlHeaderLine.Location = new System.Drawing.Point(0, 65);
            this.pnlHeaderLine.Name = "pnlHeaderLine";
            this.pnlHeaderLine.Size = new System.Drawing.Size(1060, 1);
            this.pnlHeaderLine.TabIndex = 3;
            //
            // [BÖLÜM: Designer > İçerik alanı (modül formları buraya gömülür)]
            //
            this.pnlContent.BackColor = System.Drawing.Color.FromArgb(244, 246, 249);
            this.pnlContent.Controls.Add(this.pnlHome);
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Location = new System.Drawing.Point(220, 91);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Size = new System.Drawing.Size(1060, 685);
            this.pnlContent.TabIndex = 0;
            //
            // [BÖLÜM: Designer > Gösterge paneli (KPI kartları, uyarı, grafikler, son fişler)]
            //
            this.pnlHome.AutoScroll = true;
            this.pnlHome.Controls.Add(this.pnlRecent);
            this.pnlHome.Controls.Add(this.pnlRevenueChart);
            this.pnlHome.Controls.Add(this.pnlStatusChart);
            this.pnlHome.Controls.Add(this.lblLowStock);
            this.pnlHome.Controls.Add(this.flpKpi);
            this.pnlHome.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlHome.Location = new System.Drawing.Point(0, 0);
            this.pnlHome.Name = "pnlHome";
            this.pnlHome.Size = new System.Drawing.Size(1060, 685);
            this.pnlHome.TabIndex = 0;
            this.pnlHome.Resize += new System.EventHandler(this.pnlHome_Resize);
            //
            // flpKpi
            //
            this.flpKpi.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.flpKpi.Location = new System.Drawing.Point(8, 8);
            this.flpKpi.Name = "flpKpi";
            this.flpKpi.Size = new System.Drawing.Size(1044, 116);
            this.flpKpi.TabIndex = 0;
            this.flpKpi.WrapContents = false;
            //
            // lblLowStock
            //
            this.lblLowStock.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.lblLowStock.BackColor = System.Drawing.Color.FromArgb(255, 247, 230);
            this.lblLowStock.ForeColor = System.Drawing.Color.FromArgb(146, 90, 0);
            this.lblLowStock.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblLowStock.Location = new System.Drawing.Point(16, 128);
            this.lblLowStock.Name = "lblLowStock";
            this.lblLowStock.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.lblLowStock.Size = new System.Drawing.Size(1028, 32);
            this.lblLowStock.TabIndex = 1;
            this.lblLowStock.Text = "Stock status";
            this.lblLowStock.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // pnlStatusChart
            //
            this.pnlStatusChart.BackColor = System.Drawing.Color.White;
            this.pnlStatusChart.Controls.Add(this.fpStatus);
            this.pnlStatusChart.Controls.Add(this.lblStatusChartTitle);
            this.pnlStatusChart.Location = new System.Drawing.Point(16, 170);
            this.pnlStatusChart.Name = "pnlStatusChart";
            this.pnlStatusChart.Padding = new System.Windows.Forms.Padding(12, 8, 12, 8);
            this.pnlStatusChart.Size = new System.Drawing.Size(400, 262);
            this.pnlStatusChart.TabIndex = 2;
            //
            // lblStatusChartTitle
            //
            this.lblStatusChartTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblStatusChartTitle.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblStatusChartTitle.Location = new System.Drawing.Point(12, 8);
            this.lblStatusChartTitle.Name = "lblStatusChartTitle";
            this.lblStatusChartTitle.Size = new System.Drawing.Size(376, 26);
            this.lblStatusChartTitle.TabIndex = 0;
            this.lblStatusChartTitle.Text = "Tickets by Status";
            //
            // fpStatus
            //
            this.fpStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fpStatus.Location = new System.Drawing.Point(12, 34);
            this.fpStatus.Name = "fpStatus";
            this.fpStatus.Size = new System.Drawing.Size(376, 220);
            this.fpStatus.TabIndex = 1;
            //
            // pnlRevenueChart
            //
            this.pnlRevenueChart.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlRevenueChart.BackColor = System.Drawing.Color.White;
            this.pnlRevenueChart.Controls.Add(this.fpRevenue);
            this.pnlRevenueChart.Controls.Add(this.lblRevenueChartTitle);
            this.pnlRevenueChart.Location = new System.Drawing.Point(428, 170);
            this.pnlRevenueChart.Name = "pnlRevenueChart";
            this.pnlRevenueChart.Padding = new System.Windows.Forms.Padding(12, 8, 12, 8);
            this.pnlRevenueChart.Size = new System.Drawing.Size(616, 262);
            this.pnlRevenueChart.TabIndex = 3;
            //
            // lblRevenueChartTitle
            //
            this.lblRevenueChartTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblRevenueChartTitle.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblRevenueChartTitle.Location = new System.Drawing.Point(12, 8);
            this.lblRevenueChartTitle.Name = "lblRevenueChartTitle";
            this.lblRevenueChartTitle.Size = new System.Drawing.Size(592, 26);
            this.lblRevenueChartTitle.TabIndex = 0;
            this.lblRevenueChartTitle.Text = "Monthly Revenue (last 6 months)";
            //
            // fpRevenue
            //
            this.fpRevenue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fpRevenue.Location = new System.Drawing.Point(12, 34);
            this.fpRevenue.Name = "fpRevenue";
            this.fpRevenue.Size = new System.Drawing.Size(592, 220);
            this.fpRevenue.TabIndex = 1;
            //
            // pnlRecent
            //
            this.pnlRecent.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlRecent.BackColor = System.Drawing.Color.White;
            this.pnlRecent.Controls.Add(this.lvwRecent);
            this.pnlRecent.Controls.Add(this.lblRecentTitle);
            this.pnlRecent.Location = new System.Drawing.Point(16, 444);
            this.pnlRecent.Name = "pnlRecent";
            this.pnlRecent.Padding = new System.Windows.Forms.Padding(12, 8, 12, 8);
            this.pnlRecent.Size = new System.Drawing.Size(1028, 226);
            this.pnlRecent.TabIndex = 4;
            //
            // lblRecentTitle
            //
            this.lblRecentTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblRecentTitle.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblRecentTitle.Location = new System.Drawing.Point(12, 8);
            this.lblRecentTitle.Name = "lblRecentTitle";
            this.lblRecentTitle.Size = new System.Drawing.Size(1004, 26);
            this.lblRecentTitle.TabIndex = 0;
            this.lblRecentTitle.Text = "Recent Tickets (double-click to open)";
            //
            // lvwRecent
            //
            this.lvwRecent.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colRecentNo,
            this.colRecentDate,
            this.colRecentCustomer,
            this.colRecentDevice,
            this.colRecentTechnician,
            this.colRecentStatus,
            this.colRecentPriority,
            this.colRecentTotal});
            this.lvwRecent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvwRecent.FullRowSelect = true;
            this.lvwRecent.Location = new System.Drawing.Point(12, 34);
            this.lvwRecent.MultiSelect = false;
            this.lvwRecent.Name = "lvwRecent";
            this.lvwRecent.Size = new System.Drawing.Size(1004, 184);
            this.lvwRecent.TabIndex = 1;
            this.lvwRecent.UseCompatibleStateImageBehavior = false;
            this.lvwRecent.View = System.Windows.Forms.View.Details;
            this.lvwRecent.DoubleClick += new System.EventHandler(this.lvwRecent_DoubleClick);
            //
            // colRecentNo
            //
            this.colRecentNo.Text = "Ticket No";
            this.colRecentNo.Width = 90;
            //
            // colRecentDate
            //
            this.colRecentDate.Text = "Received";
            this.colRecentDate.Width = 95;
            //
            // colRecentCustomer
            //
            this.colRecentCustomer.Text = "Customer";
            this.colRecentCustomer.Width = 150;
            //
            // colRecentDevice
            //
            this.colRecentDevice.Text = "Device";
            this.colRecentDevice.Width = 220;
            //
            // colRecentTechnician
            //
            this.colRecentTechnician.Text = "Technician";
            this.colRecentTechnician.Width = 130;
            //
            // colRecentStatus
            //
            this.colRecentStatus.Text = "Status";
            this.colRecentStatus.Width = 125;
            //
            // colRecentPriority
            //
            this.colRecentPriority.Text = "Priority";
            this.colRecentPriority.Width = 75;
            //
            // colRecentTotal
            //
            this.colRecentTotal.Text = "Total";
            this.colRecentTotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.colRecentTotal.Width = 100;
            //
            // [BÖLÜM: Designer > Bileşenler (saat Timer'ı)]
            //
            this.tmrClock.Interval = 1000;
            this.tmrClock.Tick += new System.EventHandler(this.tmrClock_Tick);
            //
            // [BÖLÜM: Designer > Form ayarları]
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(244, 246, 249);
            this.ClientSize = new System.Drawing.Size(1280, 800);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlSidebar);
            this.Controls.Add(this.stsMain);
            this.Controls.Add(this.mnuMain);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.MainMenuStrip = this.mnuMain;
            this.MinimumSize = new System.Drawing.Size(1180, 760);
            this.Name = "MainDashboardForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "TechFix Service Desk";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.MainDashboardForm_FormClosed);
            this.Load += new System.EventHandler(this.MainDashboardForm_Load);
            this.mnuMain.ResumeLayout(false);
            this.mnuMain.PerformLayout();
            this.stsMain.ResumeLayout(false);
            this.stsMain.PerformLayout();
            this.pnlSidebar.ResumeLayout(false);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlContent.ResumeLayout(false);
            this.pnlHome.ResumeLayout(false);
            this.pnlRecent.ResumeLayout(false);
            this.pnlRevenueChart.ResumeLayout(false);
            this.pnlStatusChart.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        // [BÖLÜM: Designer > Kontrol alanları]
        private System.Windows.Forms.MenuStrip mnuMain;
        private System.Windows.Forms.ToolStripMenuItem mnuFile;
        private System.Windows.Forms.ToolStripMenuItem mnuChangePassword;
        private System.Windows.Forms.ToolStripSeparator mnuFileSeparator;
        private System.Windows.Forms.ToolStripMenuItem mnuLogout;
        private System.Windows.Forms.ToolStripMenuItem mnuExit;
        private System.Windows.Forms.ToolStripMenuItem mnuModules;
        private System.Windows.Forms.ToolStripMenuItem mnuDashboard;
        private System.Windows.Forms.ToolStripMenuItem mnuCustomers;
        private System.Windows.Forms.ToolStripMenuItem mnuDevices;
        private System.Windows.Forms.ToolStripMenuItem mnuTickets;
        private System.Windows.Forms.ToolStripMenuItem mnuParts;
        private System.Windows.Forms.ToolStripMenuItem mnuUsers;
        private System.Windows.Forms.ToolStripMenuItem mnuReports;
        private System.Windows.Forms.ToolStripMenuItem mnuHelp;
        private System.Windows.Forms.ToolStripMenuItem mnuAbout;
        private System.Windows.Forms.StatusStrip stsMain;
        private System.Windows.Forms.ToolStripStatusLabel tslUser;
        private System.Windows.Forms.ToolStripStatusLabel tslRole;
        private System.Windows.Forms.ToolStripStatusLabel tslLoginTime;
        private System.Windows.Forms.ToolStripStatusLabel tslDatabase;
        private System.Windows.Forms.ToolStripStatusLabel tslSpring;
        private System.Windows.Forms.ToolStripStatusLabel tslClock;
        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Label lblBrand;
        private System.Windows.Forms.Label lblBrandSub;
        private System.Windows.Forms.Button btnNavDashboard;
        private System.Windows.Forms.Button btnNavCustomers;
        private System.Windows.Forms.Button btnNavDevices;
        private System.Windows.Forms.Button btnNavTickets;
        private System.Windows.Forms.Button btnNavParts;
        private System.Windows.Forms.Button btnNavUsers;
        private System.Windows.Forms.Button btnNavReports;
        private System.Windows.Forms.Button btnNavLogout;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblPageTitle;
        private System.Windows.Forms.Label lblPageSubtitle;
        private System.Windows.Forms.Label lblUserInfo;
        private System.Windows.Forms.Panel pnlHeaderLine;
        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.Panel pnlHome;
        private System.Windows.Forms.FlowLayoutPanel flpKpi;
        private System.Windows.Forms.Label lblLowStock;
        private System.Windows.Forms.Panel pnlStatusChart;
        private System.Windows.Forms.Label lblStatusChartTitle;
        private ScottPlot.WinForms.FormsPlot fpStatus;
        private System.Windows.Forms.Panel pnlRevenueChart;
        private System.Windows.Forms.Label lblRevenueChartTitle;
        private ScottPlot.WinForms.FormsPlot fpRevenue;
        private System.Windows.Forms.Panel pnlRecent;
        private System.Windows.Forms.Label lblRecentTitle;
        private System.Windows.Forms.ListView lvwRecent;
        private System.Windows.Forms.ColumnHeader colRecentNo;
        private System.Windows.Forms.ColumnHeader colRecentDate;
        private System.Windows.Forms.ColumnHeader colRecentCustomer;
        private System.Windows.Forms.ColumnHeader colRecentDevice;
        private System.Windows.Forms.ColumnHeader colRecentTechnician;
        private System.Windows.Forms.ColumnHeader colRecentStatus;
        private System.Windows.Forms.ColumnHeader colRecentPriority;
        private System.Windows.Forms.ColumnHeader colRecentTotal;
        private System.Windows.Forms.Timer tmrClock;
        private System.Windows.Forms.ToolTip tipMain;
    }
}
