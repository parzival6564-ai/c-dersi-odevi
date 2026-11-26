// [DOSYA: CustomerForm.cs] [KATMAN: Forms (Arayüz)]
// [AÇIKLAMA: Müşteri ekleme, güncelleme, silme, canlı arama ve seçili müşterinin cihazlarını listeleme ekranı]

using TeknikServisOtomasyonu.Business;
using TeknikServisOtomasyonu.Entities;
using TeknikServisOtomasyonu.Utilities;

namespace TeknikServisOtomasyonu.Forms
{
    // [BÖLÜM: Forms > CustomerForm]
    // [AMAÇ: Müşteri CRUD işlemlerinin arayüzü; tüm kurallar CustomerManager'da, burada yalnız ön doğrulama ve gösterim var]
    public partial class CustomerForm : Form
    {
        // [BÖLÜM: Forms > CustomerForm > Alanlar]
        // [AMAÇ: İş katmanı servisleri, bellekteki müşteri listesi (canlı arama için) ve seçili kayıt]
        private readonly CustomerManager _customerManager = new CustomerManager();
        private readonly DeviceManager _deviceManager = new DeviceManager();
        private List<Customer> _allCustomers = new List<Customer>();
        private Customer? _selectedCustomer;

        // [BÖLÜM: Forms > CustomerForm > Kurucu]
        // [AMAÇ: Designer kontrollerini yükler, temayı uygular ve grid'leri elle tanımlı sütunlara bağlar]
        public CustomerForm()
        {
            InitializeComponent();
            ApplyTheme();
            dgvCustomers.AutoGenerateColumns = false;
            dgvCustomerDevices.AutoGenerateColumns = false;
        }

        // [BÖLÜM: Forms > CustomerForm > ApplyTheme]
        // [AMAÇ: Grup, buton, metin kutusu ve grid'leri UiTheme ile stillendirir; ipuçlarını tanımlar]
        private void ApplyTheme()
        {
            UiTheme.ApplyForm(this);
            UiTheme.StyleGroupBox(grpCustomer);
            foreach (TextBox textBox in new[] { txtFullName, txtPhone, txtEmail, txtAddress, txtSearch })
                UiTheme.StyleTextBox(textBox);
            UiTheme.StyleSuccessButton(btnAdd);
            UiTheme.StylePrimaryButton(btnUpdate);
            UiTheme.StyleDangerButton(btnDelete);
            UiTheme.StyleSecondaryButton(btnClear);
            UiTheme.StyleSecondaryButton(btnShowDevices);
            UiTheme.StyleDataGridView(dgvCustomers);
            UiTheme.StyleDataGridView(dgvCustomerDevices);
            UiTheme.StyleMutedLabel(lblCount);
            UiTheme.StyleMutedLabel(lblHint);
            UiTheme.StyleMutedLabel(lblSearch);
            lblDevicesTitle.Font = UiTheme.FontBold;

            tipCustomer.SetToolTip(txtSearch, "Filters the list while you type");
            tipCustomer.SetToolTip(btnShowDevices, "Open the device screen for the selected customer");
            tipCustomer.SetToolTip(btnClear, "Clear the fields to enter a new customer");
        }

        // [BÖLÜM: Forms > CustomerForm > CustomerForm_Load]
        // [AMAÇ: Form açılınca müşteri listesini yükler]
        private void CustomerForm_Load(object? sender, EventArgs e)
        {
            try
            {
                LoadCustomers();
                ClearFields();
            }
            catch (BusinessException ex)
            {
                DialogHelper.ShowError(ex.Message);
            }
            catch (Exception ex)
            {
                FormHelper.ShowUnexpectedError("loading customers", ex);
            }
        }

        // [BÖLÜM: Forms > CustomerForm > LoadCustomers]
        // [AMAÇ: Tüm müşterileri veritabanından çeker ve arama filtresini uygular; istenirse kaydı seçer]
        private void LoadCustomers(int? selectId = null)
        {
            _allCustomers = _customerManager.GetAll();
            ApplyFilter(selectId);
        }

        // [BÖLÜM: Forms > CustomerForm > ApplyFilter]
        // [AMAÇ: Arama kutusundaki metne göre listeyi bellekte filtreler (ad, telefon, e-posta, adres)]
        // [İÇERİK: Büyük/küçük harf duyarsız arama, kayıt sayısı etiketi, isteğe bağlı satır seçimi]
        private void ApplyFilter(int? selectId = null)
        {
            string term = txtSearch.Text.Trim();
            List<Customer> filtered = string.IsNullOrEmpty(term)
                ? _allCustomers
                : _allCustomers.Where(c => Contains(c.FullName, term) || Contains(c.Phone, term)
                                           || Contains(c.Email, term) || Contains(c.Address, term)).ToList();

            dgvCustomers.DataSource = null;
            dgvCustomers.DataSource = filtered;
            lblCount.Text = filtered.Count == _allCustomers.Count
                ? $"{filtered.Count} customer(s)"
                : $"{filtered.Count} of {_allCustomers.Count} customer(s)";

            if (selectId.HasValue)
                SelectRow(selectId.Value);
        }

        // [BÖLÜM: Forms > CustomerForm > Contains]
        // [AMAÇ: Boş olabilen metinde Türkçe kültürden bağımsız, büyük/küçük harf duyarsız arama yapar]
        private static bool Contains(string? source, string term)
        {
            return source != null && source.Contains(term, StringComparison.CurrentCultureIgnoreCase);
        }

        // [BÖLÜM: Forms > CustomerForm > SelectRow]
        // [AMAÇ: Verilen Id'ye sahip müşteri satırını seçer ve görünür hale getirir]
        private void SelectRow(int customerId)
        {
            foreach (DataGridViewRow row in dgvCustomers.Rows)
            {
                if (row.DataBoundItem is Customer customer && customer.Id == customerId)
                {
                    dgvCustomers.CurrentCell = row.Cells[0];
                    row.Selected = true;
                    return;
                }
            }
        }

        // [BÖLÜM: Forms > CustomerForm > txtSearch_TextChanged]
        // [AMAÇ: Kullanıcı yazdıkça listeyi canlı filtreler]
        private void txtSearch_TextChanged(object? sender, EventArgs e)
        {
            try
            {
                ApplyFilter(_selectedCustomer?.Id);
            }
            catch (Exception ex)
            {
                FormHelper.ShowUnexpectedError("searching customers", ex);
            }
        }

        // [BÖLÜM: Forms > CustomerForm > dgvCustomers_SelectionChanged]
        // [AMAÇ: Seçilen müşterinin bilgilerini alanlara doldurur ve cihazlarını alt listede gösterir]
        private void dgvCustomers_SelectionChanged(object? sender, EventArgs e)
        {
            try
            {
                if (dgvCustomers.SelectedRows.Count == 0 || dgvCustomers.SelectedRows[0].DataBoundItem is not Customer customer)
                    return;

                _selectedCustomer = customer;
                txtFullName.Text = customer.FullName;
                txtPhone.Text = customer.Phone;
                txtEmail.Text = customer.Email ?? string.Empty;
                txtAddress.Text = customer.Address ?? string.Empty;
                errCustomer.Clear();
                UpdateButtonStates();
                LoadCustomerDevices(customer);
            }
            catch (BusinessException ex)
            {
                DialogHelper.ShowError(ex.Message);
            }
            catch (Exception ex)
            {
                FormHelper.ShowUnexpectedError("loading the customer", ex);
            }
        }

        // [BÖLÜM: Forms > CustomerForm > LoadCustomerDevices]
        // [AMAÇ: Seçili müşterinin cihazlarını alt grid'de listeler; seçim yoksa listeyi boşaltır]
        private void LoadCustomerDevices(Customer? customer)
        {
            if (customer == null)
            {
                dgvCustomerDevices.DataSource = null;
                lblDevicesTitle.Text = "Devices of the selected customer";
                return;
            }

            List<Device> devices = _deviceManager.GetByCustomer(customer.Id);
            dgvCustomerDevices.DataSource = devices;
            lblDevicesTitle.Text = $"Devices of {customer.FullName} ({devices.Count})";
        }

        // [BÖLÜM: Forms > CustomerForm > ValidateInputs]
        // [AMAÇ: Alanları kaydetmeden önce ValidationHelper kurallarıyla kontrol eder, hataları ErrorProvider ile gösterir]
        // [İÇERİK: Ad zorunlu/uzunluk, telefon formatı, isteğe bağlı e-posta formatı, adres uzunluğu; ilk hatalı alana odaklanır]
        private bool ValidateInputs()
        {
            errCustomer.Clear();
            var checks = new (Control control, string? error)[]
            {
                (txtFullName, ValidationHelper.Required(txtFullName.Text, "Full name")
                              ?? ValidationHelper.MaxLength(txtFullName.Text, ValidationHelper.MaxNameLength, "Full name")),
                (txtPhone, ValidationHelper.Phone(txtPhone.Text)),
                (txtEmail, ValidationHelper.OptionalEmail(txtEmail.Text)),
                (txtAddress, ValidationHelper.MaxLength(txtAddress.Text, ValidationHelper.MaxAddressLength, "Address"))
            };

            Control? firstInvalid = null;
            foreach (var (control, error) in checks)
            {
                if (error == null) continue;
                errCustomer.SetError(control, error);
                firstInvalid ??= control;
            }

            firstInvalid?.Focus();
            return firstInvalid == null;
        }

        // [BÖLÜM: Forms > CustomerForm > BuildCustomerFromFields]
        // [AMAÇ: Form alanlarından Customer nesnesi oluşturur (doğrulamadan sonra çağrılır, setter hatası oluşmaz)]
        private Customer BuildCustomerFromFields()
        {
            return new Customer
            {
                FullName = txtFullName.Text.Trim(),
                Phone = txtPhone.Text.Trim(),
                Email = string.IsNullOrWhiteSpace(txtEmail.Text) ? null : txtEmail.Text.Trim(),
                Address = string.IsNullOrWhiteSpace(txtAddress.Text) ? null : txtAddress.Text.Trim()
            };
        }

        // [BÖLÜM: Forms > CustomerForm > btnAdd_Click]
        // [AMAÇ: Yeni müşteri kaydeder ve listede seçili hale getirir]
        // [İÇERİK: Ön doğrulama, buton kilidi (çift tıklama engeli), CustomerManager.Add, listeyi yenileme, try-catch]
        private void btnAdd_Click(object? sender, EventArgs e)
        {
            if (!ValidateInputs())
                return;

            btnAdd.Enabled = false;
            try
            {
                int newId = _customerManager.Add(BuildCustomerFromFields());
                LoadCustomers(newId);
                DialogHelper.ShowInfo("Customer added successfully.");
            }
            catch (BusinessException ex)
            {
                DialogHelper.ShowError(ex.Message);
            }
            catch (Exception ex)
            {
                FormHelper.ShowUnexpectedError("adding the customer", ex);
            }
            finally
            {
                btnAdd.Enabled = true;
            }
        }

        // [BÖLÜM: Forms > CustomerForm > btnUpdate_Click]
        // [AMAÇ: Seçili müşterinin bilgilerini günceller]
        private void btnUpdate_Click(object? sender, EventArgs e)
        {
            if (_selectedCustomer == null)
            {
                DialogHelper.ShowWarning("Please select a customer to update.");
                return;
            }
            if (!ValidateInputs())
                return;

            btnUpdate.Enabled = false;
            try
            {
                Customer customer = BuildCustomerFromFields();
                customer.Id = _selectedCustomer.Id;
                customer.CreatedAt = _selectedCustomer.CreatedAt;
                _customerManager.Update(customer);
                LoadCustomers(customer.Id);
                DialogHelper.ShowInfo("Customer updated successfully.");
            }
            catch (BusinessException ex)
            {
                DialogHelper.ShowError(ex.Message);
            }
            catch (Exception ex)
            {
                FormHelper.ShowUnexpectedError("updating the customer", ex);
            }
            finally
            {
                UpdateButtonStates();
            }
        }

        // [BÖLÜM: Forms > CustomerForm > btnDelete_Click]
        // [AMAÇ: Onay alarak seçili müşteriyi siler (cihazı olan müşteriyi iş katmanı reddeder)]
        private void btnDelete_Click(object? sender, EventArgs e)
        {
            if (_selectedCustomer == null)
            {
                DialogHelper.ShowWarning("Please select a customer to delete.");
                return;
            }
            if (!DialogHelper.Confirm($"Delete customer '{_selectedCustomer.FullName}'?\nThis action cannot be undone."))
                return;

            try
            {
                _customerManager.Delete(_selectedCustomer.Id);
                ClearFields();
                LoadCustomers();
                DialogHelper.ShowInfo("Customer deleted.");
            }
            catch (BusinessException ex)
            {
                DialogHelper.ShowError(ex.Message);
            }
            catch (Exception ex)
            {
                FormHelper.ShowUnexpectedError("deleting the customer", ex);
            }
        }

        // [BÖLÜM: Forms > CustomerForm > btnClear_Click]
        // [AMAÇ: Alanları temizleyerek yeni kayıt girişine hazırlar]
        private void btnClear_Click(object? sender, EventArgs e)
        {
            ClearFields();
        }

        // [BÖLÜM: Forms > CustomerForm > ClearFields]
        // [AMAÇ: Metin kutularını, hata işaretlerini, seçimi ve alt cihaz listesini sıfırlar]
        private void ClearFields()
        {
            _selectedCustomer = null;
            txtFullName.Clear();
            txtPhone.Clear();
            txtEmail.Clear();
            txtAddress.Clear();
            errCustomer.Clear();
            dgvCustomers.ClearSelection();
            LoadCustomerDevices(null);
            UpdateButtonStates();
            txtFullName.Focus();
        }

        // [BÖLÜM: Forms > CustomerForm > UpdateButtonStates]
        // [AMAÇ: Kayıt seçili değilken Güncelle/Sil/Cihazlar butonlarını pasif yapar]
        private void UpdateButtonStates()
        {
            bool hasSelection = _selectedCustomer != null;
            btnAdd.Enabled = true;
            btnUpdate.Enabled = hasSelection;
            btnDelete.Enabled = hasSelection;
            btnShowDevices.Enabled = hasSelection;
        }

        // [BÖLÜM: Forms > CustomerForm > btnShowDevices_Click]
        // [AMAÇ: Seçili müşteri için cihaz ekranını (DeviceForm) modal pencerede açar; kapanınca alt listeyi yeniler]
        private void btnShowDevices_Click(object? sender, EventArgs e)
        {
            if (_selectedCustomer == null)
            {
                DialogHelper.ShowWarning("Please select a customer first.");
                return;
            }

            try
            {
                using var deviceForm = new DeviceForm(_selectedCustomer.Id);
                deviceForm.StartPosition = FormStartPosition.CenterParent;
                deviceForm.ShowDialog(this);
                LoadCustomerDevices(_selectedCustomer);
            }
            catch (BusinessException ex)
            {
                DialogHelper.ShowError(ex.Message);
            }
            catch (Exception ex)
            {
                FormHelper.ShowUnexpectedError("opening the devices of the customer", ex);
            }
        }
    }
}
