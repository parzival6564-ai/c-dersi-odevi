// [DOSYA: ChangePasswordForm.cs] [KATMAN: Forms (Arayüz)]
// [AÇIKLAMA: Oturumdaki kullanıcının kendi şifresini eski şifresini doğrulayarak değiştirdiği küçük pencere]

using TeknikServisOtomasyonu.Business;
using TeknikServisOtomasyonu.Entities;
using TeknikServisOtomasyonu.Utilities;

namespace TeknikServisOtomasyonu.Forms
{
    // [BÖLÜM: Forms > ChangePasswordForm]
    // [AMAÇ: AuthService.ChangePassword çağrısı için ön doğrulamalı modal pencere]
    public partial class ChangePasswordForm : Form
    {
        // [BÖLÜM: Forms > ChangePasswordForm > Alanlar]
        // [AMAÇ: Kimlik doğrulama servisi]
        private readonly AuthService _authService = new AuthService();

        // [BÖLÜM: Forms > ChangePasswordForm > Kurucu]
        // [AMAÇ: Designer kontrollerini yükler ve temayı uygular]
        public ChangePasswordForm()
        {
            InitializeComponent();
            UiTheme.ApplyForm(this);
            BackColor = UiTheme.Surface;
            UiTheme.StyleHeadingLabel(lblTitle);
            UiTheme.StyleMutedLabel(lblInfo);
            foreach (TextBox textBox in new[] { txtOldPassword, txtNewPassword, txtConfirmPassword })
                UiTheme.StyleTextBox(textBox);
            UiTheme.StylePrimaryButton(btnChange);
            UiTheme.StyleSecondaryButton(btnCancel);
        }

        // [BÖLÜM: Forms > ChangePasswordForm > ChangePasswordForm_Load]
        // [AMAÇ: Oturumdaki kullanıcı adını gösterir]
        private void ChangePasswordForm_Load(object? sender, EventArgs e)
        {
            User? user = Session.CurrentUser;
            lblInfo.Text = user == null ? "Not signed in" : $"Signed in as {user.FullName} ({user.Username})";
            ActiveControl = txtOldPassword;
        }

        // [BÖLÜM: Forms > ChangePasswordForm > chkShowPasswords_CheckedChanged]
        // [AMAÇ: Üç şifre kutusunu birlikte gösterir/gizler]
        private void chkShowPasswords_CheckedChanged(object? sender, EventArgs e)
        {
            bool hide = !chkShowPasswords.Checked;
            txtOldPassword.UseSystemPasswordChar = hide;
            txtNewPassword.UseSystemPasswordChar = hide;
            txtConfirmPassword.UseSystemPasswordChar = hide;
        }

        // [BÖLÜM: Forms > ChangePasswordForm > ValidateInputs]
        // [AMAÇ: Eski şifre zorunlu, yeni şifre kurala uygun ve tekrarıyla aynı olmalı (ErrorProvider)]
        private bool ValidateInputs()
        {
            errPassword.Clear();
            var checks = new (Control control, string? error)[]
            {
                (txtOldPassword, ValidationHelper.Required(txtOldPassword.Text, "Current password")),
                (txtNewPassword, ValidationHelper.Password(txtNewPassword.Text, "New password")),
                (txtConfirmPassword, txtConfirmPassword.Text == txtNewPassword.Text ? null : "The passwords do not match.")
            };

            Control? firstInvalid = null;
            foreach (var (control, error) in checks)
            {
                if (error == null) continue;
                errPassword.SetError(control, error);
                firstInvalid ??= control;
            }

            firstInvalid?.Focus();
            return firstInvalid == null;
        }

        // [BÖLÜM: Forms > ChangePasswordForm > btnChange_Click]
        // [AMAÇ: Şifreyi AuthService.ChangePassword ile değiştirir; başarılıysa pencereyi kapatır]
        private void btnChange_Click(object? sender, EventArgs e)
        {
            if (!ValidateInputs())
                return;

            btnChange.Enabled = false;
            try
            {
                User user = Session.RequireLogin();
                _authService.ChangePassword(user.Id, txtOldPassword.Text, txtNewPassword.Text);
                DialogHelper.ShowInfo("Your password has been changed.");
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (BusinessException ex)
            {
                DialogHelper.ShowError(ex.Message);
            }
            catch (Exception ex)
            {
                FormHelper.ShowUnexpectedError("changing the password", ex);
            }
            finally
            {
                btnChange.Enabled = true;
            }
        }
    }
}
