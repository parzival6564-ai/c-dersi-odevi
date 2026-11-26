// [DOSYA: LoginForm.Designer.cs] [KATMAN: Forms (Arayüz)]
// [AÇIKLAMA: Giriş ekranının Visual Studio Designer kodu - sol marka paneli ve ortalanmış giriş kartı]

#nullable disable

namespace TeknikServisOtomasyonu.Forms
{
    // [BÖLÜM: Forms > LoginForm (Designer kısmı)]
    // [AMAÇ: LoginForm sınıfının Visual Studio Designer tarafından yönetilen partial yarısı]
    // [İÇERİK: Kontrol alanları, Dispose ve InitializeComponent; olay/iş mantığı LoginForm.cs dosyasındadır]
    partial class LoginForm
    {
        // [BÖLÜM: Designer > Bileşen kabı]
        // [AMAÇ: Timer, ToolTip, ErrorProvider gibi bileşenlerin yaşam döngüsünü yönetir]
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
            this.pnlBrand = new System.Windows.Forms.Panel();
            this.lblBrandFooter = new System.Windows.Forms.Label();
            this.lblAppSubtitle = new System.Windows.Forms.Label();
            this.lblAppTitle = new System.Windows.Forms.Label();
            this.lblLogo = new System.Windows.Forms.Label();
            this.pnlCard = new System.Windows.Forms.Panel();
            this.lblDemoHint = new System.Windows.Forms.Label();
            this.btnExit = new System.Windows.Forms.Button();
            this.btnLogin = new System.Windows.Forms.Button();
            this.lblError = new System.Windows.Forms.Label();
            this.chkShowPassword = new System.Windows.Forms.CheckBox();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.lblUsername = new System.Windows.Forms.Label();
            this.lblSignInHint = new System.Windows.Forms.Label();
            this.lblSignIn = new System.Windows.Forms.Label();
            this.tmrLockout = new System.Windows.Forms.Timer(this.components);
            this.tipLogin = new System.Windows.Forms.ToolTip(this.components);
            this.pnlBrand.SuspendLayout();
            this.pnlCard.SuspendLayout();
            this.SuspendLayout();
            //
            // [BÖLÜM: Designer > Marka paneli (sol lacivert alan)]
            //
            this.pnlBrand.BackColor = System.Drawing.Color.FromArgb(59, 74, 92);
            this.pnlBrand.Controls.Add(this.lblBrandFooter);
            this.pnlBrand.Controls.Add(this.lblAppSubtitle);
            this.pnlBrand.Controls.Add(this.lblAppTitle);
            this.pnlBrand.Controls.Add(this.lblLogo);
            this.pnlBrand.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlBrand.Location = new System.Drawing.Point(0, 0);
            this.pnlBrand.Name = "pnlBrand";
            this.pnlBrand.Size = new System.Drawing.Size(360, 540);
            this.pnlBrand.TabIndex = 0;
            //
            // lblLogo
            //
            this.lblLogo.BackColor = System.Drawing.Color.FromArgb(108, 155, 210);
            this.lblLogo.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblLogo.ForeColor = System.Drawing.Color.White;
            this.lblLogo.Location = new System.Drawing.Point(40, 120);
            this.lblLogo.Name = "lblLogo";
            this.lblLogo.Size = new System.Drawing.Size(64, 64);
            this.lblLogo.TabIndex = 0;
            this.lblLogo.Text = "TF";
            this.lblLogo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblAppTitle
            //
            this.lblAppTitle.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblAppTitle.ForeColor = System.Drawing.Color.White;
            this.lblAppTitle.Location = new System.Drawing.Point(36, 204);
            this.lblAppTitle.Name = "lblAppTitle";
            this.lblAppTitle.Size = new System.Drawing.Size(290, 90);
            this.lblAppTitle.TabIndex = 1;
            this.lblAppTitle.Text = "TechFix\r\nService Desk";
            //
            // lblAppSubtitle
            //
            this.lblAppSubtitle.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.lblAppSubtitle.ForeColor = System.Drawing.Color.FromArgb(230, 236, 242);
            this.lblAppSubtitle.Location = new System.Drawing.Point(40, 302);
            this.lblAppSubtitle.Name = "lblAppSubtitle";
            this.lblAppSubtitle.Size = new System.Drawing.Size(290, 70);
            this.lblAppSubtitle.TabIndex = 2;
            this.lblAppSubtitle.Text = "Technical service and fault tracking automation. Customers, devices, tickets and reports in one place.";
            //
            // lblBrandFooter
            //
            this.lblBrandFooter.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblBrandFooter.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblBrandFooter.ForeColor = System.Drawing.Color.FromArgb(170, 183, 197);
            this.lblBrandFooter.Location = new System.Drawing.Point(40, 496);
            this.lblBrandFooter.Name = "lblBrandFooter";
            this.lblBrandFooter.Size = new System.Drawing.Size(290, 20);
            this.lblBrandFooter.TabIndex = 3;
            this.lblBrandFooter.Text = "Visual Programming – Graduation Project";
            //
            // [BÖLÜM: Designer > Giriş kartı (beyaz panel ve içindeki alanlar)]
            //
            this.pnlCard.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.pnlCard.BackColor = System.Drawing.Color.FromArgb(247, 249, 251);
            this.pnlCard.Controls.Add(this.lblDemoHint);
            this.pnlCard.Controls.Add(this.btnExit);
            this.pnlCard.Controls.Add(this.btnLogin);
            this.pnlCard.Controls.Add(this.lblError);
            this.pnlCard.Controls.Add(this.chkShowPassword);
            this.pnlCard.Controls.Add(this.txtPassword);
            this.pnlCard.Controls.Add(this.lblPassword);
            this.pnlCard.Controls.Add(this.txtUsername);
            this.pnlCard.Controls.Add(this.lblUsername);
            this.pnlCard.Controls.Add(this.lblSignInHint);
            this.pnlCard.Controls.Add(this.lblSignIn);
            this.pnlCard.Location = new System.Drawing.Point(430, 52);
            this.pnlCard.Name = "pnlCard";
            this.pnlCard.Size = new System.Drawing.Size(380, 436);
            this.pnlCard.TabIndex = 1;
            //
            // lblSignIn
            //
            this.lblSignIn.AutoSize = true;
            this.lblSignIn.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblSignIn.Location = new System.Drawing.Point(30, 26);
            this.lblSignIn.Name = "lblSignIn";
            this.lblSignIn.Size = new System.Drawing.Size(92, 32);
            this.lblSignIn.TabIndex = 0;
            this.lblSignIn.Text = "Sign in";
            //
            // lblSignInHint
            //
            this.lblSignInHint.AutoSize = true;
            this.lblSignInHint.Location = new System.Drawing.Point(32, 64);
            this.lblSignInHint.Name = "lblSignInHint";
            this.lblSignInHint.Size = new System.Drawing.Size(230, 17);
            this.lblSignInHint.TabIndex = 1;
            this.lblSignInHint.Text = "Enter your credentials to continue.";
            //
            // lblUsername
            //
            this.lblUsername.AutoSize = true;
            this.lblUsername.Location = new System.Drawing.Point(32, 104);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.Size = new System.Drawing.Size(68, 17);
            this.lblUsername.TabIndex = 2;
            this.lblUsername.Text = "Username";
            //
            // txtUsername
            //
            this.txtUsername.Location = new System.Drawing.Point(32, 126);
            this.txtUsername.MaxLength = 50;
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.Size = new System.Drawing.Size(316, 25);
            this.txtUsername.TabIndex = 3;
            this.txtUsername.TextChanged += new System.EventHandler(this.txtCredentials_TextChanged);
            //
            // lblPassword
            //
            this.lblPassword.AutoSize = true;
            this.lblPassword.Location = new System.Drawing.Point(32, 164);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(64, 17);
            this.lblPassword.TabIndex = 4;
            this.lblPassword.Text = "Password";
            //
            // txtPassword
            //
            this.txtPassword.Location = new System.Drawing.Point(32, 186);
            this.txtPassword.MaxLength = 100;
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(316, 25);
            this.txtPassword.TabIndex = 5;
            this.txtPassword.UseSystemPasswordChar = true;
            this.txtPassword.TextChanged += new System.EventHandler(this.txtCredentials_TextChanged);
            //
            // chkShowPassword
            //
            this.chkShowPassword.AutoSize = true;
            this.chkShowPassword.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkShowPassword.Location = new System.Drawing.Point(32, 222);
            this.chkShowPassword.Name = "chkShowPassword";
            this.chkShowPassword.Size = new System.Drawing.Size(118, 21);
            this.chkShowPassword.TabIndex = 6;
            this.chkShowPassword.Text = "Show password";
            this.chkShowPassword.UseVisualStyleBackColor = true;
            this.chkShowPassword.CheckedChanged += new System.EventHandler(this.chkShowPassword_CheckedChanged);
            //
            // lblError
            //
            this.lblError.ForeColor = System.Drawing.Color.FromArgb(201, 120, 120);
            this.lblError.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblError.Location = new System.Drawing.Point(32, 250);
            this.lblError.Name = "lblError";
            this.lblError.Size = new System.Drawing.Size(316, 40);
            this.lblError.TabIndex = 7;
            this.lblError.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // btnLogin
            //
            this.btnLogin.Location = new System.Drawing.Point(32, 296);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(316, 42);
            this.btnLogin.TabIndex = 8;
            this.btnLogin.Text = "Login";
            this.btnLogin.UseVisualStyleBackColor = true;
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
            //
            // btnExit
            //
            this.btnExit.Location = new System.Drawing.Point(32, 346);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(316, 38);
            this.btnExit.TabIndex = 9;
            this.btnExit.Text = "Exit";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            //
            // lblDemoHint
            //
            this.lblDemoHint.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblDemoHint.ForeColor = System.Drawing.Color.FromArgb(107, 122, 138);
            this.lblDemoHint.Location = new System.Drawing.Point(32, 398);
            this.lblDemoHint.Name = "lblDemoHint";
            this.lblDemoHint.Size = new System.Drawing.Size(316, 20);
            this.lblDemoHint.TabIndex = 10;
            this.lblDemoHint.Text = "Demo accounts:  admin / admin123   ·   tech / tech123";
            this.lblDemoHint.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // [BÖLÜM: Designer > Bileşenler (kilit sayacı Timer'ı)]
            //
            this.tmrLockout.Interval = 1000;
            this.tmrLockout.Tick += new System.EventHandler(this.tmrLockout_Tick);
            //
            // [BÖLÜM: Designer > Form ayarları]
            //
            this.AcceptButton = this.btnLogin;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(232, 237, 242);
            this.ClientSize = new System.Drawing.Size(880, 540);
            this.Controls.Add(this.pnlCard);
            this.Controls.Add(this.pnlBrand);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "LoginForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "TechFix Service Desk - Login";
            this.Load += new System.EventHandler(this.LoginForm_Load);
            this.pnlBrand.ResumeLayout(false);
            this.pnlCard.ResumeLayout(false);
            this.pnlCard.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        // [BÖLÜM: Designer > Kontrol alanları]
        private System.Windows.Forms.Panel pnlBrand;
        private System.Windows.Forms.Label lblLogo;
        private System.Windows.Forms.Label lblAppTitle;
        private System.Windows.Forms.Label lblAppSubtitle;
        private System.Windows.Forms.Label lblBrandFooter;
        private System.Windows.Forms.Panel pnlCard;
        private System.Windows.Forms.Label lblSignIn;
        private System.Windows.Forms.Label lblSignInHint;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.CheckBox chkShowPassword;
        private System.Windows.Forms.Label lblError;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Label lblDemoHint;
        private System.Windows.Forms.Timer tmrLockout;
        private System.Windows.Forms.ToolTip tipLogin;
    }
}
