// [DOSYA: UserManagementForm.cs] [KATMAN: Forms (Arayüz)]
// [AÇIKLAMA: Yalnız yöneticinin kullandığı kullanıcı yönetimi - ekleme, güncelleme, silme, şifre sıfırlama]

using TeknikServisOtomasyonu.Business;
using TeknikServisOtomasyonu.Entities;
using TeknikServisOtomasyonu.Utilities;

namespace TeknikServisOtomasyonu.Forms
{
    // [BÖLÜM: Forms > UserManagementForm]
    // [AMAÇ: Kullanıcı CRUD arayüzü; şifre hash/salt bilgisi hiçbir zaman listede gösterilmez]
    public partial class UserManagementForm : Form
    {
        // [BÖLÜM: Forms > UserManagementForm > Alanlar]
        // [AMAÇ: İş katmanı servisi, bellekteki kullanıcı listesi ve seçili kullanıcı]
        private readonly UserManager _userManager = new UserManager();
        private List<User> _allUsers = new List<User>();
        private User? _selectedUser;

        // [BÖLÜM: Forms > UserManagementForm > Kurucu]
        // [AMAÇ: Designer kontrollerini yükler, temayı uygular, grid'i elle tanımlı sütunlara bağlar]
        public UserManagementForm()
        {
            InitializeComponent();
            ApplyTheme();
            dgvUsers.AutoGenerateColumns = false;
        }

        // [BÖLÜM: Forms > UserManagementForm > ApplyTheme]
        // [AMAÇ: Grup, buton, metin kutusu ve grid'i UiTheme ile stillendirir]
        // [İÇERİK: Şifre ipucu küçük/soluk, yetki uyarısı yumuşak gül rengi]
        private void ApplyTheme()
        {
            UiTheme.ApplyForm(this);
            UiTheme.StyleGroupBox(grpUser);
            UiTheme.StyleInputs(this);
            UiTheme.StyleSuccessButton(btnAdd);
            UiTheme.StylePrimaryButton(btnUpdate);
            UiTheme.StyleDangerButton(btnDelete);
            UiTheme.StyleSecondaryButton(btnClear);
            UiTheme.StyleWarningButton(btnResetPassword);
            UiTheme.StyleDataGridView(dgvUsers);
            UiTheme.StyleMutedLabel(lblCount);
            UiTheme.StyleMutedLabel(lblSearch);
            lblPasswordHint.Font = UiTheme.FontSmall;
            lblPasswordHint.ForeColor = UiTheme.TextMuted;
            lblAccessInfo.ForeColor = UiTheme.Danger;

            tipUser.SetToolTip(chkShowPassword, "Show or hide the typed password");
            tipUser.SetToolTip(btnResetPassword, "Set the password typed above for the selected user");
        }

        // [BÖLÜM: Forms > UserManagementForm > UserManagementForm_Load]
        // [AMAÇ: Yetki kontrolü yapar, rol listesini doldurur ve kullanıcıları yükler]
        // [İÇERİK: Admin değilse ekran kilitlenir ve bilgi etiketi gösterilir (asıl kontrol UserManager'dadır)]
        private void UserManagementForm_Load(object? sender, EventArgs e)
        {
            try
            {
                cmbRole.Items.Clear();
                foreach (UserRole role in Enum.GetValues<UserRole>())
                    cmbRole.Items.Add(new ComboItem(role.ToString(), role));

                if (!Session.IsAdmin)
                {
                    grpUser.Enabled = false;
                    txtSearch.Enabled = false;
                    lblAccessInfo.Visible = true;
                    lblCount.Text = "Access denied";
                    return;
                }

                LoadUsers();
                ClearFields();
            }
            catch (BusinessException ex)
            {
                DialogHelper.ShowError(ex.Message);
            }
            catch (Exception ex)
            {
                FormHelper.ShowUnexpectedError("loading users", ex);
            }
        }

        // [BÖLÜM: Forms > UserManagementForm > LoadUsers]
        // [AMAÇ: Kullanıcıları yükler ve arama filtresini uygular; istenirse kaydı seçer]
        private void LoadUsers(int? selectId = null)
        {
            _allUsers = _userManager.GetAll();
            ApplyFilter(selectId);
        }

        // [BÖLÜM: Forms > UserManagementForm > ApplyFilter]
        // [AMAÇ: Kullanıcı adı veya tam ada göre bellekte filtreler ve kayıt sayısını yazar]
        private void ApplyFilter(int? selectId = null)
        {
            string term = txtSearch.Text.Trim();
            List<User> filtered = term.Length == 0
                ? _allUsers
                : _allUsers.Where(u => u.Username.Contains(term, StringComparison.CurrentCultureIgnoreCase)
                                       || u.FullName.Contains(term, StringComparison.CurrentCultureIgnoreCase)).ToList();

            dgvUsers.DataSource = null;
            dgvUsers.DataSource = filtered;
            lblCount.Text = $"{filtered.Count} user(s)  ·  {_allUsers.Count(u => u.IsAdmin)} admin";

            if (!selectId.HasValue)
                return;
            foreach (DataGridViewRow row in dgvUsers.Rows)
            {
                if (row.DataBoundItem is User user && user.Id == selectId.Value)
                {
                    dgvUsers.CurrentCell = row.Cells[0];
                    row.Selected = true;
                    break;
                }
            }
        }

        // [BÖLÜM: Forms > UserManagementForm > txtSearch_TextChanged]
        // [AMAÇ: Yazdıkça listeyi canlı filtreler]
        private void txtSearch_TextChanged(object? sender, EventArgs e)
        {
            try
            {
                ApplyFilter(_selectedUser?.Id);
            }
            catch (Exception ex)
            {
                FormHelper.ShowUnexpectedError("searching users", ex);
            }
        }

        // [BÖLÜM: Forms > UserManagementForm > dgvUsers_CellFormatting]
        // [AMAÇ: Rol sütununu yumuşak renklerle yazar (Admin pastel mavi, Technician soluk gri)]
        // [İÇERİK: Yalnız colRole sütununa uygulanır]
        private void dgvUsers_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.CellStyle == null || dgvUsers.Rows[e.RowIndex].DataBoundItem is not User user)
                return;

            if (dgvUsers.Columns[e.ColumnIndex] == colRole)
            {
                e.CellStyle.Font = UiTheme.FontBold;
                e.CellStyle.ForeColor = user.IsAdmin ? UiTheme.Blend(UiTheme.Accent, Color.Black, 0.2) : UiTheme.TextMuted;
                e.CellStyle.SelectionForeColor = e.CellStyle.ForeColor;
            }
        }

        // [BÖLÜM: Forms > UserManagementForm > dgvUsers_SelectionChanged]
        // [AMAÇ: Seçilen kullanıcının bilgilerini alanlara doldurur (şifre alanı boş bırakılır)]
        private void dgvUsers_SelectionChanged(object? sender, EventArgs e)
        {
            try
            {
                if (dgvUsers.SelectedRows.Count == 0 || dgvUsers.SelectedRows[0].DataBoundItem is not User user)
                    return;

                _selectedUser = user;
                errUser.Clear();
                txtUsername.Text = user.Username;
                txtFullName.Text = user.FullName;
                SelectRole(user.Role);
                txtPassword.Clear();
                UpdateButtonStates();
            }
            catch (Exception ex)
            {
                FormHelper.ShowUnexpectedError("loading the user", ex);
            }
        }

        // [BÖLÜM: Forms > UserManagementForm > SelectRole]
        // [AMAÇ: Rol ComboBox'ında verilen rolü seçer]
        private void SelectRole(UserRole role)
        {
            for (int i = 0; i < cmbRole.Items.Count; i++)
            {
                if (cmbRole.Items[i] is ComboItem item && Equals(item.Value, role))
                {
                    cmbRole.SelectedIndex = i;
                    return;
                }
            }
        }

        // [BÖLÜM: Forms > UserManagementForm > SelectedRole]
        // [AMAÇ: ComboBox'ta seçili rolü döndürür (seçim yoksa Technician)]
        private UserRole SelectedRole => (cmbRole.SelectedItem as ComboItem)?.Value is UserRole role ? role : UserRole.Technician;

        // [BÖLÜM: Forms > UserManagementForm > ValidateInputs]
        // [AMAÇ: Kullanıcı adı (boşluksuz), tam ad ve gerekiyorsa şifre kurallarını kontrol eder (ErrorProvider)]
        private bool ValidateInputs(bool passwordRequired)
        {
            errUser.Clear();
            string username = txtUsername.Text.Trim();
            var checks = new List<(Control control, string? error)>
            {
                (txtUsername, ValidationHelper.Required(username, "Username")
                              ?? ValidationHelper.MaxLength(username, ValidationHelper.MaxShortTextLength, "Username")
                              ?? (username.Any(char.IsWhiteSpace) ? "Username must not contain spaces." : null)),
                (txtFullName, ValidationHelper.Required(txtFullName.Text, "Full name")
                              ?? ValidationHelper.MaxLength(txtFullName.Text, ValidationHelper.MaxNameLength, "Full name"))
            };
            if (passwordRequired)
                checks.Add((txtPassword, ValidationHelper.Password(txtPassword.Text)));

            Control? firstInvalid = null;
            foreach (var (control, error) in checks)
            {
                if (error == null) continue;
                errUser.SetError(control, error);
                firstInvalid ??= control;
            }

            firstInvalid?.Focus();
            return firstInvalid == null;
        }

        // [BÖLÜM: Forms > UserManagementForm > btnAdd_Click]
        // [AMAÇ: Yeni kullanıcı oluşturur (şifre iş katmanında PBKDF2 ile hash'lenir)]
        private void btnAdd_Click(object? sender, EventArgs e)
        {
            if (!ValidateInputs(passwordRequired: true))
                return;

            btnAdd.Enabled = false;
            try
            {
                var user = new User
                {
                    Username = txtUsername.Text.Trim(),
                    FullName = txtFullName.Text.Trim(),
                    Role = SelectedRole
                };
                int newId = _userManager.Add(user, txtPassword.Text);
                txtPassword.Clear();
                LoadUsers(newId);
                DialogHelper.ShowInfo($"User '{user.Username}' was created.");
            }
            catch (BusinessException ex)
            {
                DialogHelper.ShowError(ex.Message);
            }
            catch (Exception ex)
            {
                FormHelper.ShowUnexpectedError("adding the user", ex);
            }
            finally
            {
                UpdateButtonStates();
            }
        }

        // [BÖLÜM: Forms > UserManagementForm > btnUpdate_Click]
        // [AMAÇ: Seçili kullanıcının adını ve rolünü günceller (şifre değişmez)]
        // [İÇERİK: Mevcut kayıt GetById ile alınıp yalnız düzenlenebilir alanlar değiştirilir (hash/salt korunur)]
        private void btnUpdate_Click(object? sender, EventArgs e)
        {
            if (_selectedUser == null)
            {
                DialogHelper.ShowWarning("Please select a user to update.");
                return;
            }
            if (!ValidateInputs(passwordRequired: false))
                return;

            btnUpdate.Enabled = false;
            try
            {
                User user = _userManager.GetById(_selectedUser.Id);
                user.Username = txtUsername.Text.Trim();
                user.FullName = txtFullName.Text.Trim();
                user.Role = SelectedRole;
                _userManager.Update(user);
                LoadUsers(user.Id);
                DialogHelper.ShowInfo("User updated successfully.");
            }
            catch (BusinessException ex)
            {
                DialogHelper.ShowError(ex.Message);
            }
            catch (Exception ex)
            {
                FormHelper.ShowUnexpectedError("updating the user", ex);
            }
            finally
            {
                UpdateButtonStates();
            }
        }

        // [BÖLÜM: Forms > UserManagementForm > btnDelete_Click]
        // [AMAÇ: Onay alarak kullanıcıyı siler (kendi hesabını veya son yöneticiyi iş katmanı reddeder)]
        private void btnDelete_Click(object? sender, EventArgs e)
        {
            if (_selectedUser == null)
            {
                DialogHelper.ShowWarning("Please select a user to delete.");
                return;
            }
            if (!DialogHelper.Confirm($"Delete user '{_selectedUser.Username}'?"))
                return;

            try
            {
                _userManager.Delete(_selectedUser.Id);
                ClearFields();
                LoadUsers();
                DialogHelper.ShowInfo("User deleted.");
            }
            catch (BusinessException ex)
            {
                DialogHelper.ShowError(ex.Message);
            }
            catch (Exception ex)
            {
                FormHelper.ShowUnexpectedError("deleting the user", ex);
            }
        }

        // [BÖLÜM: Forms > UserManagementForm > btnResetPassword_Click]
        // [AMAÇ: Seçili kullanıcının şifresini Password alanına yazılan yeni şifreyle sıfırlar]
        private void btnResetPassword_Click(object? sender, EventArgs e)
        {
            if (_selectedUser == null)
            {
                DialogHelper.ShowWarning("Please select a user first.");
                return;
            }

            errUser.Clear();
            string? error = ValidationHelper.Password(txtPassword.Text, "New password");
            if (error != null)
            {
                errUser.SetError(txtPassword, error);
                txtPassword.Focus();
                return;
            }
            if (!DialogHelper.Confirm($"Reset the password of '{_selectedUser.Username}'?"))
                return;

            try
            {
                _userManager.ResetPassword(_selectedUser.Id, txtPassword.Text);
                txtPassword.Clear();
                DialogHelper.ShowInfo("The password was reset.");
            }
            catch (BusinessException ex)
            {
                DialogHelper.ShowError(ex.Message);
            }
            catch (Exception ex)
            {
                FormHelper.ShowUnexpectedError("resetting the password", ex);
            }
        }

        // [BÖLÜM: Forms > UserManagementForm > btnClear_Click]
        // [AMAÇ: Alanları temizleyerek yeni kullanıcı girişine hazırlar]
        private void btnClear_Click(object? sender, EventArgs e)
        {
            ClearFields();
        }

        // [BÖLÜM: Forms > UserManagementForm > ClearFields]
        // [AMAÇ: Alanları varsayılana döndürür (rol Technician) ve seçimi kaldırır]
        // [İÇERİK: Şifre gizli moda döner]
        private void ClearFields()
        {
            _selectedUser = null;
            errUser.Clear();
            txtUsername.Clear();
            txtFullName.Clear();
            txtPassword.Clear();
            SelectRole(UserRole.Technician);
            chkShowPassword.Checked = false;
            dgvUsers.ClearSelection();
            UpdateButtonStates();
        }

        // [BÖLÜM: Forms > UserManagementForm > UpdateButtonStates]
        // [AMAÇ: Seçim yokken Güncelle/Sil/Şifre Sıfırla butonlarını pasif yapar]
        private void UpdateButtonStates()
        {
            bool hasSelection = _selectedUser != null;
            btnAdd.Enabled = true;
            btnUpdate.Enabled = hasSelection;
            btnDelete.Enabled = hasSelection;
            btnResetPassword.Enabled = hasSelection;
        }

        // [BÖLÜM: Forms > UserManagementForm > chkShowPassword_CheckedChanged]
        // [AMAÇ: "Show password" işaretlenince şifre kutusundaki metni görünür yapar]
        // [İÇERİK: UseSystemPasswordChar özelliği tersine çevrilir]
        private void chkShowPassword_CheckedChanged(object? sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }
    }
}
