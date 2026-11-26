// [DOSYA: LoginForm.cs] [KATMAN: Forms (Arayüz)]
// [AÇIKLAMA: Kullanıcı adı/şifre ile giriş ekranı; 3 hatalı denemede 10 saniyelik kilit, başarılı girişte ana paneli açar]

using TeknikServisOtomasyonu.Business;
using TeknikServisOtomasyonu.Utilities;

namespace TeknikServisOtomasyonu.Forms
{
    // [BÖLÜM: Forms > LoginForm]
    // [AMAÇ: Uygulamanın ilk açılan formu; oturum açma ve çıkış sonrası tekrar giriş akışını yönetir]
    public partial class LoginForm : Form
    {
        // [BÖLÜM: Forms > LoginForm > Sabitler ve alanlar]
        // [AMAÇ: Kaba kuvvet denemelerine karşı deneme sayacı ve kilit süresi]
        private const int MaxFailedAttempts = 3;
        private const int LockoutSeconds = 10;
        private readonly AuthService _authService = new AuthService();
        private int _failedAttempts;
        private int _lockoutRemaining;

        // [BÖLÜM: Forms > LoginForm > Kurucu]
        // [AMAÇ: Designer kontrollerini yükler ve UiTheme stillerini uygular]
        // [İÇERİK: Tema InitializeComponent'ten SONRA uygulanır (Designer uyumluluğu için)]
        public LoginForm()
        {
            InitializeComponent();
            ApplyTheme();
        }

        // [BÖLÜM: Forms > LoginForm > ApplyTheme]
        // [AMAÇ: Form, buton ve metin kutularını ortak modern temaya getirir; ipuçlarını tanımlar]
        private void ApplyTheme()
        {
            UiTheme.ApplyForm(this);
            pnlBrand.BackColor = UiTheme.Sidebar;
            lblLogo.BackColor = UiTheme.Accent;
            pnlCard.BackColor = UiTheme.Surface;
            lblSignIn.Font = UiTheme.FontTitle;
            UiTheme.StyleMutedLabel(lblSignInHint);
            lblUsername.Font = UiTheme.FontBold;
            lblPassword.Font = UiTheme.FontBold;
            UiTheme.StyleTextBox(txtUsername);
            UiTheme.StyleTextBox(txtPassword);
            UiTheme.StylePrimaryButton(btnLogin);
            UiTheme.StyleSecondaryButton(btnExit);
            lblError.ForeColor = UiTheme.Danger;
            lblDemoHint.Font = UiTheme.FontSmall;
            lblDemoHint.ForeColor = UiTheme.TextMuted;
            tipLogin.SetToolTip(chkShowPassword, "Temporarily show the typed password");
            tipLogin.SetToolTip(btnLogin, "Sign in (Enter)");
        }

        // [BÖLÜM: Forms > LoginForm > LoginForm_Load]
        // [AMAÇ: Form açılınca imleci kullanıcı adı alanına koyar]
        private void LoginForm_Load(object? sender, EventArgs e)
        {
            ActiveControl = txtUsername;
        }

        // [BÖLÜM: Forms > LoginForm > Giriş işlemi]
        // [AMAÇ: AuthService.Login ile kimlik doğrular; başarılıysa ana paneli açar]
        // [İÇERİK: Boş alan kontrolü, butonu geçici kapatma (çift tıklama engeli), hatalı deneme sayacı,
        //          BusinessException → hata etiketi, diğer hatalar → log + genel mesaj]
        private void btnLogin_Click(object? sender, EventArgs e)
        {
            if (_lockoutRemaining > 0)
                return;

            lblError.Text = string.Empty;
            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                lblError.Text = "Please enter your username.";
                txtUsername.Focus();
                return;
            }
            if (string.IsNullOrEmpty(txtPassword.Text))
            {
                lblError.Text = "Please enter your password.";
                txtPassword.Focus();
                return;
            }

            btnLogin.Enabled = false;
            Cursor = Cursors.WaitCursor;
            try
            {
                _authService.Login(txtUsername.Text, txtPassword.Text);
                _failedAttempts = 0;
                Logger.Info("User logged in: " + txtUsername.Text.Trim());
                OpenMainDashboard();
            }
            catch (BusinessException ex)
            {
                RegisterFailedAttempt(ex.Message);
            }
            catch (Exception ex)
            {
                FormHelper.ShowUnexpectedError("signing in", ex);
            }
            finally
            {
                Cursor = Cursors.Default;
                if (_lockoutRemaining == 0)
                    btnLogin.Enabled = true;
            }
        }

        // [BÖLÜM: Forms > LoginForm > RegisterFailedAttempt]
        // [AMAÇ: Hatalı denemeyi sayar; sınır aşılırsa geçici kilidi başlatır, aksi halde kalan hakkı gösterir]
        private void RegisterFailedAttempt(string message)
        {
            _failedAttempts++;
            Logger.Warning($"Failed login attempt ({_failedAttempts}) for '{txtUsername.Text.Trim()}'");
            if (_failedAttempts >= MaxFailedAttempts)
            {
                StartLockout();
                return;
            }

            int left = MaxFailedAttempts - _failedAttempts;
            lblError.Text = $"{message} {left} attempt(s) left.";
            txtPassword.SelectAll();
            txtPassword.Focus();
        }

        // [BÖLÜM: Forms > LoginForm > StartLockout]
        // [AMAÇ: 3 hatalı denemeden sonra giriş butonunu 10 saniye kilitler ve geri sayımı başlatır]
        private void StartLockout()
        {
            _lockoutRemaining = LockoutSeconds;
            btnLogin.Enabled = false;
            txtPassword.Clear();
            UpdateLockoutMessage();
            tmrLockout.Start();
        }

        // [BÖLÜM: Forms > LoginForm > UpdateLockoutMessage]
        // [AMAÇ: Kilit süresince kalan saniyeyi hata etiketinde gösterir]
        private void UpdateLockoutMessage()
        {
            lblError.Text = $"Too many failed attempts. Please wait {_lockoutRemaining} second(s).";
        }

        // [BÖLÜM: Forms > LoginForm > tmrLockout_Tick]
        // [AMAÇ: Her saniye geri sayımı ilerletir; süre dolunca girişi tekrar açar ve sayacı sıfırlar]
        private void tmrLockout_Tick(object? sender, EventArgs e)
        {
            _lockoutRemaining--;
            if (_lockoutRemaining > 0)
            {
                UpdateLockoutMessage();
                return;
            }

            tmrLockout.Stop();
            _failedAttempts = 0;
            lblError.Text = string.Empty;
            btnLogin.Enabled = true;
            txtPassword.Focus();
        }

        // [BÖLÜM: Forms > LoginForm > OpenMainDashboard]
        // [AMAÇ: Giriş formunu gizler ve ana paneli açar; ana panel kapanınca ne olacağını dinler]
        private void OpenMainDashboard()
        {
            var main = new MainDashboardForm();
            main.FormClosed += MainDashboard_FormClosed;
            Hide();
            main.Show();
        }

        // [BÖLÜM: Forms > LoginForm > MainDashboard_FormClosed]
        // [AMAÇ: Çıkış (Logout) yapıldıysa giriş ekranını temiz şifreyle tekrar gösterir, aksi halde uygulamayı kapatır]
        private void MainDashboard_FormClosed(object? sender, FormClosedEventArgs e)
        {
            if (sender is MainDashboardForm main && main.IsLogoutRequested)
            {
                ResetForNewLogin();
                Show();
                Activate();
            }
            else
            {
                Close();
            }
        }

        // [BÖLÜM: Forms > LoginForm > ResetForNewLogin]
        // [AMAÇ: Çıkıştan sonra şifre alanını ve hata mesajını temizler, kullanıcı adını korur]
        private void ResetForNewLogin()
        {
            txtPassword.Clear();
            chkShowPassword.Checked = false;
            lblError.Text = string.Empty;
            txtPassword.Focus();
        }

        // [BÖLÜM: Forms > LoginForm > chkShowPassword_CheckedChanged]
        // [AMAÇ: "Show password" işaretliyse şifreyi düz metin olarak gösterir]
        private void chkShowPassword_CheckedChanged(object? sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        // [BÖLÜM: Forms > LoginForm > txtCredentials_TextChanged]
        // [AMAÇ: Kullanıcı yazmaya başlayınca eski hata mesajını temizler (kilit süresi hariç)]
        private void txtCredentials_TextChanged(object? sender, EventArgs e)
        {
            if (_lockoutRemaining == 0)
                lblError.Text = string.Empty;
        }

        // [BÖLÜM: Forms > LoginForm > btnExit_Click]
        // [AMAÇ: Uygulamayı kapatır]
        private void btnExit_Click(object? sender, EventArgs e)
        {
            Close();
        }
    }
}
