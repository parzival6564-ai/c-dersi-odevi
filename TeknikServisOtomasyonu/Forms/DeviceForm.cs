// [DOSYA: DeviceForm.cs] [KATMAN: Forms (Arayüz)]
// [AÇIKLAMA: Müşteri cihazlarının (Laptop / Smartphone) eklendiği, güncellendiği, silindiği ve listelendiği ekran]

using TeknikServisOtomasyonu.Business;
using TeknikServisOtomasyonu.Entities;
using TeknikServisOtomasyonu.Utilities;

namespace TeknikServisOtomasyonu.Forms
{
    // [BÖLÜM: Forms > DeviceForm]
    // [AMAÇ: Cihaz CRUD arayüzü; tüm kurallar DeviceManager'da, burada ön doğrulama ve gösterim var]
    // [İÇERİK: Cihaz türü iki RadioButton ile seçilir ve Device.DeviceType metin alanına yazılır ("Laptop"/"Smartphone")]
    public partial class DeviceForm : Form
    {
        // [BÖLÜM: Forms > DeviceForm > Alanlar]
        // [AMAÇ: İş katmanı servisleri, bellekteki cihaz listesi (canlı arama) ve seçili cihaz]
        // [İÇERİK: _allDevices bir kez yüklenir, arama bellekte yapılır]
        private readonly DeviceManager _deviceManager = new DeviceManager();
        private readonly CustomerManager _customerManager = new CustomerManager();
        private List<Device> _allDevices = new List<Device>();
        private Device? _selectedDevice;

        // [BÖLÜM: Forms > DeviceForm > Kurucu]
        // [AMAÇ: Designer kontrollerini yükler, temayı uygular ve grid'i elle tanımlı sütunlara bağlar]
        // [İÇERİK: Tema InitializeComponent'ten sonra uygulanır (Designer uyumluluğu)]
        public DeviceForm()
        {
            InitializeComponent();
            ApplyTheme();
            dgvDevices.AutoGenerateColumns = false;
        }

        // [BÖLÜM: Forms > DeviceForm > ApplyTheme]
        // [AMAÇ: Grupları, butonları, giriş kutularını ve grid'i UiTheme ile stillendirir]
        // [İÇERİK: Dış grup önce, iç tür grubu sonra stillendirilir]
        private void ApplyTheme()
        {
            UiTheme.ApplyForm(this);
            UiTheme.StyleGroupBox(grpDevice);
            UiTheme.StyleGroupBox(grpType);
            UiTheme.StyleInputs(this);
            UiTheme.StyleSuccessButton(btnAdd);
            UiTheme.StylePrimaryButton(btnUpdate);
            UiTheme.StyleDangerButton(btnDelete);
            UiTheme.StyleSecondaryButton(btnClear);
            UiTheme.StyleDataGridView(dgvDevices);
            UiTheme.StyleMutedLabel(lblCount);
            UiTheme.StyleMutedLabel(lblSearch);
            tipDevice.SetToolTip(grpType, "Choose whether the device is a laptop or a smartphone");
        }

        // [BÖLÜM: Forms > DeviceForm > DeviceForm_Load]
        // [AMAÇ: Müşteri listesini ve cihazları yükler, formu yeni kayıt moduna getirir]
        // [İÇERİK: Hatalar DialogHelper ile gösterilir]
        private void DeviceForm_Load(object? sender, EventArgs e)
        {
            try
            {
                LoadCustomers();
                LoadDevices();
                ClearFields();
            }
            catch (BusinessException ex)
            {
                DialogHelper.ShowError(ex.Message);
            }
            catch (Exception ex)
            {
                FormHelper.ShowUnexpectedError("loading devices", ex);
            }
        }

        // [BÖLÜM: Forms > DeviceForm > LoadCustomers]
        // [AMAÇ: Müşteri ComboBox'ını doldurur]
        // [İÇERİK: DisplayMember = ad, ValueMember = Id]
        private void LoadCustomers()
        {
            cmbCustomer.DisplayMember = nameof(Customer.FullName);
            cmbCustomer.ValueMember = nameof(Customer.Id);
            cmbCustomer.DataSource = _customerManager.GetAll();
        }

        // [BÖLÜM: Forms > DeviceForm > LoadDevices]
        // [AMAÇ: Cihazları veritabanından çeker ve arama filtresini uygular]
        // [İÇERİK: İstenirse verilen Id'li cihazı seçer]
        private void LoadDevices(int? selectId = null)
        {
            _allDevices = _deviceManager.GetAll();
            ApplyFilter(selectId);
        }

        // [BÖLÜM: Forms > DeviceForm > ApplyFilter]
        // [AMAÇ: Arama metnine göre cihaz listesini bellekte filtreler ve kayıt sayısını yazar]
        // [İÇERİK: Tür, marka, model, seri no ve müşteri adında arar]
        private void ApplyFilter(int? selectId = null)
        {
            string term = txtSearch.Text.Trim();
            List<Device> filtered = string.IsNullOrEmpty(term)
                ? _allDevices
                : _allDevices.Where(d => Contains(d.Brand, term) || Contains(d.Model, term) || Contains(d.SerialNumber, term)
                                         || Contains(d.CustomerName, term) || Contains(d.DeviceType, term)).ToList();

            dgvDevices.DataSource = null;
            dgvDevices.DataSource = filtered;
            int laptops = filtered.Count(d => d.DeviceType == Device.TypeLaptop);
            lblCount.Text = $"{filtered.Count} device(s)  ·  {laptops} laptop, {filtered.Count - laptops} smartphone";

            dgvDevices.ClearSelection();
            if (selectId.HasValue)
            {
                foreach (DataGridViewRow row in dgvDevices.Rows)
                {
                    if (row.DataBoundItem is Device device && device.Id == selectId.Value)
                    {
                        dgvDevices.CurrentCell = row.Cells[0];
                        row.Selected = true;
                        break;
                    }
                }
            }
        }

        // [BÖLÜM: Forms > DeviceForm > Contains]
        // [AMAÇ: Boş olabilen metinde büyük/küçük harf duyarsız arama]
        // [İÇERİK: null kaynak için false döner]
        private static bool Contains(string? source, string term)
        {
            return source != null && source.Contains(term, StringComparison.CurrentCultureIgnoreCase);
        }

        // [BÖLÜM: Forms > DeviceForm > txtSearch_TextChanged]
        // [AMAÇ: Yazdıkça listeyi canlı filtreler]
        // [İÇERİK: Seçili cihaz listede kalırsa seçili tutulur]
        private void txtSearch_TextChanged(object? sender, EventArgs e)
        {
            try
            {
                ApplyFilter(_selectedDevice?.Id);
            }
            catch (Exception ex)
            {
                FormHelper.ShowUnexpectedError("searching devices", ex);
            }
        }

        // [BÖLÜM: Forms > DeviceForm > dgvDevices_CellFormatting]
        // [AMAÇ: Tür sütununu yumuşak renkle yazar (Laptop pastel mavi, Smartphone soft teal)]
        // [İÇERİK: Yalnız colType sütununa uygulanır]
        private void dgvDevices_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || dgvDevices.Columns[e.ColumnIndex] != colType || e.CellStyle == null)
                return;

            bool isLaptop = Equals(e.Value, Device.TypeLaptop);
            e.CellStyle.ForeColor = UiTheme.Blend(isLaptop ? UiTheme.Accent : UiTheme.GetStatusColor(TicketStatus.Delivered), Color.Black, 0.25);
            e.CellStyle.SelectionForeColor = e.CellStyle.ForeColor;
            e.CellStyle.Font = UiTheme.FontBold;
        }

        // [BÖLÜM: Forms > DeviceForm > dgvDevices_SelectionChanged]
        // [AMAÇ: Seçilen cihazı forma doldurur]
        // [İÇERİK: DeviceType metnine göre ilgili RadioButton işaretlenir]
        private void dgvDevices_SelectionChanged(object? sender, EventArgs e)
        {
            try
            {
                if (dgvDevices.SelectedRows.Count == 0 || dgvDevices.SelectedRows[0].DataBoundItem is not Device device)
                    return;

                _selectedDevice = device;
                errDevice.Clear();
                cmbCustomer.SelectedValue = device.CustomerId;
                rdoLaptop.Checked = device.DeviceType == Device.TypeLaptop;
                rdoSmartphone.Checked = device.DeviceType == Device.TypeSmartphone;
                txtBrand.Text = device.Brand;
                txtModel.Text = device.Model;
                txtSerial.Text = device.SerialNumber ?? string.Empty;
                chkWarranty.Checked = device.UnderWarranty;
                UpdateButtonStates();
            }
            catch (Exception ex)
            {
                FormHelper.ShowUnexpectedError("loading the device", ex);
            }
        }

        // [BÖLÜM: Forms > DeviceForm > ValidateInputs]
        // [AMAÇ: Kaydetmeden önce alanları kontrol eder ve hataları ErrorProvider ile gösterir]
        // [İÇERİK: Müşteri seçimi, marka/model zorunlu, uzunluk sınırları; ilk hatalı alana odaklanır]
        private bool ValidateInputs()
        {
            errDevice.Clear();
            var checks = new List<(Control control, string? error)>
            {
                (cmbCustomer, cmbCustomer.SelectedItem is Customer ? null : "Please select a customer."),
                (txtBrand, ValidationHelper.Required(txtBrand.Text, "Brand")
                           ?? ValidationHelper.MaxLength(txtBrand.Text, ValidationHelper.MaxShortTextLength, "Brand")),
                (txtModel, ValidationHelper.Required(txtModel.Text, "Model")
                           ?? ValidationHelper.MaxLength(txtModel.Text, ValidationHelper.MaxShortTextLength, "Model")),
                (txtSerial, ValidationHelper.MaxLength(txtSerial.Text, ValidationHelper.MaxShortTextLength, "Serial number"))
            };

            Control? firstInvalid = null;
            foreach (var (control, error) in checks)
            {
                if (error == null) continue;
                errDevice.SetError(control, error);
                firstInvalid ??= control;
            }

            firstInvalid?.Focus();
            return firstInvalid == null;
        }

        // [BÖLÜM: Forms > DeviceForm > BuildDeviceFromFields]
        // [AMAÇ: Form alanlarından Device nesnesi üretir]
        // [İÇERİK: Tür, seçili RadioButton'a göre "Laptop" veya "Smartphone" metni olarak atanır]
        private Device BuildDeviceFromFields()
        {
            return new Device
            {
                CustomerId = (int)cmbCustomer.SelectedValue!,
                DeviceType = rdoSmartphone.Checked ? Device.TypeSmartphone : Device.TypeLaptop,
                Brand = txtBrand.Text.Trim(),
                Model = txtModel.Text.Trim(),
                SerialNumber = string.IsNullOrWhiteSpace(txtSerial.Text) ? null : txtSerial.Text.Trim(),
                UnderWarranty = chkWarranty.Checked
            };
        }

        // [BÖLÜM: Forms > DeviceForm > btnAdd_Click]
        // [AMAÇ: Yeni cihazı kaydeder ve listede seçer]
        // [İÇERİK: Ön doğrulama, buton kilidi, DeviceManager.Add, listeyi yenileme, try-catch]
        private void btnAdd_Click(object? sender, EventArgs e)
        {
            if (!ValidateInputs())
                return;

            btnAdd.Enabled = false;
            try
            {
                Device device = BuildDeviceFromFields();
                int newId = _deviceManager.Add(device);
                LoadDevices(newId);
                DialogHelper.ShowInfo($"{device.DeviceType} added successfully.");
            }
            catch (BusinessException ex)
            {
                DialogHelper.ShowError(ex.Message);
            }
            catch (Exception ex)
            {
                FormHelper.ShowUnexpectedError("adding the device", ex);
            }
            finally
            {
                UpdateButtonStates();
            }
        }

        // [BÖLÜM: Forms > DeviceForm > btnUpdate_Click]
        // [AMAÇ: Seçili cihazın bilgilerini günceller]
        // [İÇERİK: Id ve CreatedAt seçili kayıttan korunur]
        private void btnUpdate_Click(object? sender, EventArgs e)
        {
            if (_selectedDevice == null)
            {
                DialogHelper.ShowWarning("Please select a device to update.");
                return;
            }
            if (!ValidateInputs())
                return;

            btnUpdate.Enabled = false;
            try
            {
                Device device = BuildDeviceFromFields();
                device.Id = _selectedDevice.Id;
                device.CreatedAt = _selectedDevice.CreatedAt;
                _deviceManager.Update(device);
                LoadDevices(device.Id);
                DialogHelper.ShowInfo("Device updated successfully.");
            }
            catch (BusinessException ex)
            {
                DialogHelper.ShowError(ex.Message);
            }
            catch (Exception ex)
            {
                FormHelper.ShowUnexpectedError("updating the device", ex);
            }
            finally
            {
                UpdateButtonStates();
            }
        }

        // [BÖLÜM: Forms > DeviceForm > btnDelete_Click]
        // [AMAÇ: Onay alarak seçili cihazı siler]
        // [İÇERİK: Servis fişi olan cihazı iş katmanı reddeder; mesajda Device.ToString() özeti kullanılır]
        private void btnDelete_Click(object? sender, EventArgs e)
        {
            if (_selectedDevice == null)
            {
                DialogHelper.ShowWarning("Please select a device to delete.");
                return;
            }
            if (!DialogHelper.Confirm($"Delete device '{_selectedDevice}'?"))
                return;

            try
            {
                _deviceManager.Delete(_selectedDevice.Id);
                ClearFields();
                LoadDevices();
                DialogHelper.ShowInfo("Device deleted.");
            }
            catch (BusinessException ex)
            {
                DialogHelper.ShowError(ex.Message);
            }
            catch (Exception ex)
            {
                FormHelper.ShowUnexpectedError("deleting the device", ex);
            }
        }

        // [BÖLÜM: Forms > DeviceForm > btnClear_Click]
        // [AMAÇ: Alanları temizleyerek yeni cihaz girişine hazırlar]
        // [İÇERİK: ClearFields çağrısı]
        private void btnClear_Click(object? sender, EventArgs e)
        {
            ClearFields();
        }

        // [BÖLÜM: Forms > DeviceForm > ClearFields]
        // [AMAÇ: Tüm alanları ve seçimi sıfırlar]
        // [İÇERİK: Varsayılan tür Laptop, garanti işaretsiz]
        private void ClearFields()
        {
            _selectedDevice = null;
            errDevice.Clear();
            txtBrand.Clear();
            txtModel.Clear();
            txtSerial.Clear();
            chkWarranty.Checked = false;
            rdoLaptop.Checked = true;
            if (cmbCustomer.Items.Count > 0)
                cmbCustomer.SelectedIndex = -1;
            dgvDevices.ClearSelection();
            UpdateButtonStates();
        }

        // [BÖLÜM: Forms > DeviceForm > UpdateButtonStates]
        // [AMAÇ: Seçim yokken Güncelle/Sil butonlarını pasif yapar]
        // [İÇERİK: Ekle her zaman aktiftir]
        private void UpdateButtonStates()
        {
            bool hasSelection = _selectedDevice != null;
            btnAdd.Enabled = true;
            btnUpdate.Enabled = hasSelection;
            btnDelete.Enabled = hasSelection;
        }
    }
}
