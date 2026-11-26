// [DOSYA: DeviceForm.cs] [KATMAN: Forms (Arayüz)]
// [AÇIKLAMA: Müşteri cihazlarının (Laptop / Smartphone) eklendiği, güncellendiği ve listelendiği ekran - polimorfizm örneği]

using TeknikServisOtomasyonu.Business;
using TeknikServisOtomasyonu.Entities;
using TeknikServisOtomasyonu.Utilities;

namespace TeknikServisOtomasyonu.Forms
{
    // [BÖLÜM: Forms > DeviceForm]
    // [AMAÇ: Cihaz CRUD arayüzü; cihaz nesnesi DeviceManager.CreateDevice fabrika metoduyla üretilir]
    // [İÇERİK: Soyut Device sınıfından türeyen Laptop/Smartphone nesneleri aynı listede, aynı kodla işlenir (polimorfizm)]
    public partial class DeviceForm : Form
    {
        // [BÖLÜM: Forms > DeviceForm > Alanlar]
        // [AMAÇ: İş katmanı servisleri, bellekteki cihaz listesi, seçili cihaz ve (varsa) sabit müşteri filtresi]
        private readonly DeviceManager _deviceManager = new DeviceManager();
        private readonly CustomerManager _customerManager = new CustomerManager();
        private readonly int? _fixedCustomerId;
        private List<Device> _allDevices = new List<Device>();
        private Device? _selectedDevice;

        // [BÖLÜM: Forms > DeviceForm > Kurucu (varsayılan)]
        // [AMAÇ: Tüm müşterilerin cihazlarını gösteren ekran (ana paneldeki Devices modülü)]
        public DeviceForm() : this(null)
        {
        }

        // [BÖLÜM: Forms > DeviceForm > Kurucu (müşteri filtreli)]
        // [AMAÇ: CustomerForm'dan açıldığında yalnız seçili müşterinin cihazlarını gösterir ve müşteriyi önceden seçer]
        public DeviceForm(int? customerId)
        {
            InitializeComponent();
            _fixedCustomerId = customerId;
            ApplyTheme();
            dgvDevices.AutoGenerateColumns = false;
        }

        // [BÖLÜM: Forms > DeviceForm > ApplyTheme]
        // [AMAÇ: Grupları, butonları, metin kutularını ve grid'i UiTheme ile stillendirir]
        // [İÇERİK: Dış grup önce stillendirilir (iç grupların başlığı da kalın kalsın diye iç gruplar sonra)]
        private void ApplyTheme()
        {
            UiTheme.ApplyForm(this);
            UiTheme.StyleGroupBox(grpDevice);
            UiTheme.StyleGroupBox(grpType);
            UiTheme.StyleGroupBox(grpLaptop);
            UiTheme.StyleGroupBox(grpSmartphone);
            foreach (TextBox textBox in new[] { txtBrand, txtModel, txtSerial, txtOs, txtProcessor, txtImei, txtSearch })
                UiTheme.StyleTextBox(textBox);
            UiTheme.StyleSuccessButton(btnAdd);
            UiTheme.StylePrimaryButton(btnUpdate);
            UiTheme.StyleDangerButton(btnDelete);
            UiTheme.StyleSecondaryButton(btnClear);
            UiTheme.StyleDataGridView(dgvDevices);
            UiTheme.StyleMutedLabel(lblCount);
            UiTheme.StyleMutedLabel(lblSearch);
            lblImeiHint.Font = UiTheme.FontSmall;
            lblImeiHint.ForeColor = UiTheme.TextMuted;

            tipDevice.SetToolTip(txtImei, "15-digit IMEI; the last digit is verified with the Luhn algorithm");
            tipDevice.SetToolTip(grpType, "The device type cannot be changed after the device is saved");
        }

        // [BÖLÜM: Forms > DeviceForm > DeviceForm_Load]
        // [AMAÇ: Müşteri listesini ve cihazları yükler, formu yeni kayıt moduna getirir]
        private void DeviceForm_Load(object? sender, EventArgs e)
        {
            try
            {
                LoadCustomers();
                LoadDevices();
                ClearFields();
                if (_fixedCustomerId.HasValue)
                {
                    Text = "Devices of " + (cmbCustomer.SelectedItem as Customer)?.FullName;
                    cmbCustomer.Enabled = false;
                }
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
        // [AMAÇ: Müşteri ComboBox'ını doldurur (DisplayMember = ad, ValueMember = Id)]
        private void LoadCustomers()
        {
            cmbCustomer.DisplayMember = nameof(Customer.FullName);
            cmbCustomer.ValueMember = nameof(Customer.Id);
            cmbCustomer.DataSource = _customerManager.GetAll();
        }

        // [BÖLÜM: Forms > DeviceForm > LoadDevices]
        // [AMAÇ: Cihazları veritabanından çeker (filtreli açılışta yalnız o müşterinin) ve arama filtresini uygular]
        private void LoadDevices(int? selectId = null)
        {
            _allDevices = _fixedCustomerId.HasValue
                ? _deviceManager.GetByCustomer(_fixedCustomerId.Value)
                : _deviceManager.GetAll();
            ApplyFilter(selectId);
        }

        // [BÖLÜM: Forms > DeviceForm > ApplyFilter]
        // [AMAÇ: Arama metnine göre cihaz listesini bellekte filtreler ve kayıt sayısını yazar]
        private void ApplyFilter(int? selectId = null)
        {
            string term = txtSearch.Text.Trim();
            List<Device> filtered = string.IsNullOrEmpty(term)
                ? _allDevices
                : _allDevices.Where(d => Contains(d.Brand, term) || Contains(d.Model, term) || Contains(d.SerialNumber, term)
                                         || Contains(d.CustomerName, term) || Contains(d.DeviceType, term)
                                         || (d is Smartphone phone && Contains(phone.Imei, term))).ToList();

            dgvDevices.DataSource = null;
            dgvDevices.DataSource = filtered;
            int laptops = filtered.OfType<Laptop>().Count();
            lblCount.Text = $"{filtered.Count} device(s)  ·  {laptops} laptop, {filtered.Count - laptops} smartphone";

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
        private static bool Contains(string? source, string term)
        {
            return source != null && source.Contains(term, StringComparison.CurrentCultureIgnoreCase);
        }

        // [BÖLÜM: Forms > DeviceForm > txtSearch_TextChanged]
        // [AMAÇ: Yazdıkça listeyi canlı filtreler]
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
        // [AMAÇ: Tip sütununu renklendirir (Laptop mavi, Smartphone mor) - liste tek bakışta okunur]
        private void dgvDevices_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || dgvDevices.Columns[e.ColumnIndex] != colType || e.CellStyle == null)
                return;

            bool isLaptop = Equals(e.Value, DeviceManager.LaptopType);
            e.CellStyle.ForeColor = isLaptop ? UiTheme.Accent : Color.FromArgb(139, 92, 246);
            e.CellStyle.Font = UiTheme.FontBold;
        }

        // [BÖLÜM: Forms > DeviceForm > dgvDevices_SelectionChanged]
        // [AMAÇ: Seçilen cihazı forma doldurur; tipe özel alanlar "is" kalıbıyla (polimorfik tip kontrolü) okunur]
        private void dgvDevices_SelectionChanged(object? sender, EventArgs e)
        {
            try
            {
                if (dgvDevices.SelectedRows.Count == 0 || dgvDevices.SelectedRows[0].DataBoundItem is not Device device)
                    return;

                _selectedDevice = device;
                errDevice.Clear();
                cmbCustomer.SelectedValue = device.CustomerId;
                txtBrand.Text = device.Brand;
                txtModel.Text = device.Model;
                txtSerial.Text = device.SerialNumber ?? string.Empty;
                txtOs.Text = device.OsName ?? string.Empty;
                chkWarranty.Checked = device.UnderWarranty;

                // [BÖLÜM: dgvDevices_SelectionChanged > Tipe özel alanlar]
                // [AMAÇ: Device referansı gerçekte Laptop mı Smartphone mu - çalışma zamanında belirlenir]
                if (device is Laptop laptop)
                {
                    rdoLaptop.Checked = true;
                    txtProcessor.Text = laptop.Processor ?? string.Empty;
                    nudRam.Value = Math.Min(nudRam.Maximum, laptop.RamGb);
                    txtImei.Clear();
                }
                else if (device is Smartphone phone)
                {
                    rdoSmartphone.Checked = true;
                    txtImei.Text = phone.Imei ?? string.Empty;
                    txtProcessor.Clear();
                }

                grpType.Enabled = false;
                UpdateButtonStates();
            }
            catch (Exception ex)
            {
                FormHelper.ShowUnexpectedError("loading the device", ex);
            }
        }

        // [BÖLÜM: Forms > DeviceForm > rdoDeviceType_CheckedChanged]
        // [AMAÇ: Seçilen cihaz tipine göre Laptop veya Smartphone alan grubunu gösterir]
        private void rdoDeviceType_CheckedChanged(object? sender, EventArgs e)
        {
            grpLaptop.Visible = rdoLaptop.Checked;
            grpSmartphone.Visible = rdoSmartphone.Checked;
        }

        // [BÖLÜM: Forms > DeviceForm > txtImei_TextChanged]
        // [AMAÇ: IMEI yazılırken anlık Luhn kontrolü yapar ve sonucu renkli ipucu olarak gösterir]
        private void txtImei_TextChanged(object? sender, EventArgs e)
        {
            string imei = txtImei.Text.Trim();
            if (imei.Length == 0)
            {
                lblImeiHint.Text = "Optional, Luhn checked";
                lblImeiHint.ForeColor = UiTheme.TextMuted;
            }
            else if (ValidationHelper.IsValidImei(imei))
            {
                lblImeiHint.Text = "✔ Valid IMEI";
                lblImeiHint.ForeColor = UiTheme.Success;
            }
            else
            {
                lblImeiHint.Text = imei.Length < 15 ? $"{imei.Length}/15 digits" : "✖ Invalid check digit";
                lblImeiHint.ForeColor = UiTheme.Danger;
            }
        }

        // [BÖLÜM: Forms > DeviceForm > ValidateInputs]
        // [AMAÇ: Kaydetmeden önce alanları kontrol eder ve hataları ErrorProvider ile gösterir]
        // [İÇERİK: Müşteri seçimi, marka/model zorunlu, uzunluk sınırları, Smartphone için IMEI (Luhn) kontrolü]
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
                (txtSerial, ValidationHelper.MaxLength(txtSerial.Text, ValidationHelper.MaxShortTextLength, "Serial number")),
                (txtOs, ValidationHelper.MaxLength(txtOs.Text, ValidationHelper.MaxShortTextLength, "Operating system"))
            };
            if (rdoSmartphone.Checked && !string.IsNullOrWhiteSpace(txtImei.Text) && !ValidationHelper.IsValidImei(txtImei.Text))
                checks.Add((txtImei, "IMEI must be 15 digits with a valid check digit (Luhn)."));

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
        // [AMAÇ: Form alanlarından doğru alt sınıfta cihaz nesnesi üretir - POLİMORFİZM]
        // [İÇERİK: DeviceManager.CreateDevice(tip) fabrika metodu soyut Device tipinde Laptop veya Smartphone döndürür.
        //          Ortak alanlar (Brand, Model...) tip fark etmeksizin aynı Device referansı üzerinden atanır;
        //          yalnız tipe özel alanlar için "is" kalıbıyla alt sınıfa dönüştürülür. Listede GetDeviceType()
        //          ve GetSummary() gibi sanal (override edilmiş) metotlar her nesnenin kendi sürümünü çalıştırır]
        private Device BuildDeviceFromFields()
        {
            string type = rdoLaptop.Checked ? DeviceManager.LaptopType : DeviceManager.SmartphoneType;
            Device device = DeviceManager.CreateDevice(type);

            device.CustomerId = (int)cmbCustomer.SelectedValue!;
            device.Brand = txtBrand.Text.Trim();
            device.Model = txtModel.Text.Trim();
            device.SerialNumber = string.IsNullOrWhiteSpace(txtSerial.Text) ? null : txtSerial.Text.Trim();
            device.OsName = string.IsNullOrWhiteSpace(txtOs.Text) ? null : txtOs.Text.Trim();
            device.UnderWarranty = chkWarranty.Checked;

            if (device is Laptop laptop)
            {
                laptop.Processor = string.IsNullOrWhiteSpace(txtProcessor.Text) ? null : txtProcessor.Text.Trim();
                laptop.RamGb = (int)nudRam.Value;
            }
            else if (device is Smartphone phone)
            {
                phone.Imei = string.IsNullOrWhiteSpace(txtImei.Text) ? null : txtImei.Text.Trim();
            }
            return device;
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
                DialogHelper.ShowInfo($"{device.GetDeviceType()} added successfully.");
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
        // [AMAÇ: Seçili cihazın bilgilerini günceller (cihaz tipi değiştirilemez)]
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
        // [AMAÇ: Onay alarak seçili cihazı siler (servis fişi olan cihazı iş katmanı reddeder)]
        private void btnDelete_Click(object? sender, EventArgs e)
        {
            if (_selectedDevice == null)
            {
                DialogHelper.ShowWarning("Please select a device to delete.");
                return;
            }
            if (!DialogHelper.Confirm($"Delete device '{_selectedDevice.GetSummary()}'?"))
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
        private void btnClear_Click(object? sender, EventArgs e)
        {
            ClearFields();
        }

        // [BÖLÜM: Forms > DeviceForm > ClearFields]
        // [AMAÇ: Tüm alanları ve seçimi sıfırlar; tip seçimini tekrar açar; sabit müşteri varsa onu seçer]
        private void ClearFields()
        {
            _selectedDevice = null;
            errDevice.Clear();
            txtBrand.Clear();
            txtModel.Clear();
            txtSerial.Clear();
            txtOs.Clear();
            txtProcessor.Clear();
            txtImei.Clear();
            nudRam.Value = 8;
            chkWarranty.Checked = false;
            rdoLaptop.Checked = true;
            grpType.Enabled = true;
            if (_fixedCustomerId.HasValue)
                cmbCustomer.SelectedValue = _fixedCustomerId.Value;
            else if (cmbCustomer.Items.Count > 0)
                cmbCustomer.SelectedIndex = -1;
            dgvDevices.ClearSelection();
            UpdateButtonStates();
        }

        // [BÖLÜM: Forms > DeviceForm > UpdateButtonStates]
        // [AMAÇ: Seçim yokken Güncelle/Sil butonlarını pasif yapar]
        private void UpdateButtonStates()
        {
            bool hasSelection = _selectedDevice != null;
            btnAdd.Enabled = true;
            btnUpdate.Enabled = hasSelection;
            btnDelete.Enabled = hasSelection;
        }
    }
}
