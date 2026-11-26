// [DOSYA: TicketManagementForm.cs] [KATMAN: Forms (Arayüz)]
// [AÇIKLAMA: Servis fişlerinin açıldığı, durumunun değiştirildiği ve parça eklendiği ana ekran]

using TeknikServisOtomasyonu.Business;
using TeknikServisOtomasyonu.Entities;
using TeknikServisOtomasyonu.Utilities;

namespace TeknikServisOtomasyonu.Forms
{
    // [BÖLÜM: Forms > TicketManagementForm]
    // [AMAÇ: Uygulamanın çekirdek ekranı - fiş listeleme/filtreleme, oluşturma/güncelleme, durum akışı, parça kullanımı, PDF fiş]
    // [İÇERİK: Tüm iş kuralları (durum geçişleri, rol yetkileri, stok düşümü) TicketManager'dadır;
    //          form yalnız izin verilen seçenekleri gösterir ve sonuçları yansıtır]
    public partial class TicketManagementForm : Form
    {
        // [BÖLÜM: Forms > TicketManagementForm > Alanlar]
        // [AMAÇ: İş katmanı servisleri, bellekteki fiş listesi, ekranda açık olan fiş ve olay bastırma bayrağı]
        private readonly TicketManager _ticketManager = new TicketManager();
        private readonly CustomerManager _customerManager = new CustomerManager();
        private readonly DeviceManager _deviceManager = new DeviceManager();
        private readonly InventoryManager _inventoryManager = new InventoryManager();
        private List<ServiceTicket> _allTickets = new List<ServiceTicket>();
        private ServiceTicket? _currentTicket;
        private bool _isLoading;

        // [BÖLÜM: Forms > TicketManagementForm > Kurucu]
        // [AMAÇ: Designer kontrollerini yükler, temayı uygular, grid'leri elle tanımlı sütunlara bağlar]
        public TicketManagementForm()
        {
            InitializeComponent();
            ApplyTheme();
            dgvTickets.AutoGenerateColumns = false;
            dgvUsedParts.AutoGenerateColumns = false;
        }

        // [BÖLÜM: Forms > TicketManagementForm > ApplyTheme]
        // [AMAÇ: Grupları, butonları, grid'leri ve etiketleri UiTheme ile stillendirir; ipuçlarını tanımlar]
        private void ApplyTheme()
        {
            UiTheme.ApplyForm(this);
            foreach (GroupBox group in new[] { grpTicket, grpStatus, grpTotals, grpUsedParts })
                UiTheme.StyleGroupBox(group);
            foreach (TextBox textBox in new[] { txtSearch, txtProblem, txtDiagnosis })
                UiTheme.StyleTextBox(textBox);
            UiTheme.StyleSecondaryButton(btnNew);
            UiTheme.StyleSuccessButton(btnSave);
            UiTheme.StyleDangerButton(btnDelete);
            UiTheme.StylePrimaryButton(btnChangeStatus);
            UiTheme.StylePrimaryButton(btnAddPart);
            UiTheme.StyleSecondaryButton(btnRemovePart);
            UiTheme.StyleWarningButton(btnPrintReceipt);
            UiTheme.StyleDataGridView(dgvTickets);
            UiTheme.StyleDataGridView(dgvUsedParts);
            UiTheme.StyleMutedLabel(lblCount);
            UiTheme.StyleMutedLabel(lblStatusCaption);
            lblCurrentStatus.Font = new Font("Segoe UI", 10.5f, FontStyle.Bold);
            lblTotalCaption.Font = UiTheme.FontBold;
            lblTotalValue.Font = UiTheme.FontHeading;
            lblTotalValue.ForeColor = UiTheme.Accent;
            pnlTotalLine.BackColor = UiTheme.Border;
            lblLockInfo.Font = UiTheme.FontSmall;
            lblLockInfo.ForeColor = UiTheme.TextMuted;

            tipTicket.SetToolTip(cmbNextStatus, "Only the statuses allowed by the service workflow are listed");
            tipTicket.SetToolTip(dtpEstimated, "Untick the box if there is no estimated completion date");
            tipTicket.SetToolTip(btnAddPart, "Adds the part to the ticket and decreases the stock");
            tipTicket.SetToolTip(btnRemovePart, "Removes the selected part and returns it to stock");
            tipTicket.SetToolTip(btnPrintReceipt, "Save the service receipt as a PDF file");
        }

        // [BÖLÜM: Forms > TicketManagementForm > TicketManagementForm_Load]
        // [AMAÇ: Filtre ve seçim listelerini doldurur, fişleri yükler ve formu yeni fiş moduna getirir]
        private void TicketManagementForm_Load(object? sender, EventArgs e)
        {
            try
            {
                _isLoading = true;
                FillStaticCombos();
                LoadTechnicians();
                LoadCustomers();
                LoadParts();
                _isLoading = false;
                LoadTickets();
                StartNewTicket();
            }
            catch (BusinessException ex)
            {
                DialogHelper.ShowError(ex.Message);
            }
            catch (Exception ex)
            {
                FormHelper.ShowUnexpectedError("loading tickets", ex);
            }
            finally
            {
                _isLoading = false;
            }
        }

        // =====================================================================
        // Liste doldurma
        // =====================================================================

        // [BÖLÜM: Forms > TicketManagementForm > FillStaticCombos]
        // [AMAÇ: Durum filtresi ("All" + tüm durumlar) ve öncelik ComboBox'larını enum değerlerinden doldurur]
        private void FillStaticCombos()
        {
            cmbStatusFilter.Items.Clear();
            cmbStatusFilter.Items.Add(new ComboItem("All statuses", null));
            foreach (TicketStatus status in Enum.GetValues<TicketStatus>())
                cmbStatusFilter.Items.Add(new ComboItem(TicketManager.GetStatusDisplayName(status), status));
            cmbStatusFilter.SelectedIndex = 0;

            cmbPriority.Items.Clear();
            foreach (TicketPriority priority in Enum.GetValues<TicketPriority>())
                cmbPriority.Items.Add(new ComboItem(priority.ToString(), priority));
        }

        // [BÖLÜM: Forms > TicketManagementForm > LoadTechnicians]
        // [AMAÇ: Teknisyen ComboBox'ını rol bazlı doldurur]
        // [İÇERİK: Admin: "(Unassigned)" + aktif teknisyenler; Teknisyen: yalnız kendisi ve kilitli (fiş otomatik ona atanır)]
        private void LoadTechnicians()
        {
            cmbTechnician.Items.Clear();
            User user = Session.RequireLogin();
            if (Session.IsAdmin)
            {
                cmbTechnician.Items.Add(new ComboItem("(Unassigned)", null));
                foreach (User technician in _ticketManager.GetAssignableTechnicians())
                    cmbTechnician.Items.Add(new ComboItem(technician.FullName, technician.Id));
            }
            else
            {
                cmbTechnician.Items.Add(new ComboItem(user.FullName, user.Id));
            }
            cmbTechnician.SelectedIndex = 0;
        }

        // [BÖLÜM: Forms > TicketManagementForm > LoadCustomers]
        // [AMAÇ: Müşteri ComboBox'ını doldurur (cihaz listesi müşteri seçimine bağlı - kademeli seçim)]
        private void LoadCustomers()
        {
            cmbCustomer.DisplayMember = nameof(Customer.FullName);
            cmbCustomer.ValueMember = nameof(Customer.Id);
            cmbCustomer.DataSource = _customerManager.GetAll();
            cmbCustomer.SelectedIndex = -1;
        }

        // [BÖLÜM: Forms > TicketManagementForm > LoadDevicesForCustomer]
        // [AMAÇ: Seçilen müşterinin cihazlarını cihaz ComboBox'ına doldurur; müşteri yoksa listeyi boşaltır]
        private void LoadDevicesForCustomer(int? customerId)
        {
            cmbDevice.DataSource = null;
            cmbDevice.Items.Clear();
            if (!customerId.HasValue)
                return;

            List<Device> devices = _deviceManager.GetByCustomer(customerId.Value);
            cmbDevice.DisplayMember = nameof(Device.Model);
            cmbDevice.ValueMember = nameof(Device.Id);
            cmbDevice.DataSource = devices;
            cmbDevice.Format -= cmbDevice_Format;
            cmbDevice.Format += cmbDevice_Format;
            cmbDevice.SelectedIndex = devices.Count == 1 ? 0 : -1;
        }

        // [BÖLÜM: Forms > TicketManagementForm > cmbDevice_Format]
        // [AMAÇ: Cihaz ComboBox'ında her cihazın kendi (polimorfik) GetSummary() metnini gösterir]
        private void cmbDevice_Format(object? sender, ListControlConvertEventArgs e)
        {
            if (e.ListItem is Device device)
                e.Value = device.GetSummary();
        }

        // [BÖLÜM: Forms > TicketManagementForm > LoadParts]
        // [AMAÇ: Parça ComboBox'ını güncel stok bilgisiyle doldurur (Part.ToString → "KOD - Ad (Stock: n)")]
        private void LoadParts()
        {
            int? selectedPartId = (cmbPart.SelectedItem as Part)?.Id;
            List<Part> parts = _inventoryManager.GetAll();
            cmbPart.DataSource = parts;
            Part? previous = parts.FirstOrDefault(p => p.Id == selectedPartId);
            if (previous != null)
                cmbPart.SelectedItem = previous;
        }

        // [BÖLÜM: Forms > TicketManagementForm > LoadTickets]
        // [AMAÇ: Kullanıcının görebileceği fişleri yükler (Admin tümü, teknisyen kendi fişleri) ve filtreyi uygular]
        private void LoadTickets(int? selectId = null)
        {
            _allTickets = _ticketManager.GetTicketsForCurrentUser();
            ApplyFilter(selectId);
        }

        // [BÖLÜM: Forms > TicketManagementForm > ApplyFilter]
        // [AMAÇ: Arama metni, durum filtresi ve "Hide closed" seçeneğine göre listeyi bellekte filtreler]
        // [İÇERİK: Yeni fişler üstte (Id azalan); filtre sonrası istenen fiş seçilir, seçilen fiş detaya yüklenir]
        private void ApplyFilter(int? selectId = null)
        {
            string term = txtSearch.Text.Trim();
            TicketStatus? statusFilter = (cmbStatusFilter.SelectedItem as ComboItem)?.Value as TicketStatus?;

            IEnumerable<ServiceTicket> query = _allTickets;
            if (statusFilter.HasValue)
                query = query.Where(t => t.Status == statusFilter.Value);
            if (chkHideClosed.Checked)
                query = query.Where(t => !TicketManager.IsFinalStatus(t.Status));
            if (term.Length > 0)
                query = query.Where(t => Formatters.FormatTicketNo(t.Id).Contains(term, StringComparison.OrdinalIgnoreCase)
                                         || t.Id.ToString() == term.TrimStart('#')
                                         || Contains(t.CustomerName, term) || Contains(t.DeviceInfo, term)
                                         || Contains(t.TechnicianName, term) || Contains(t.ProblemDescription, term));

            List<ServiceTicket> filtered = query.OrderByDescending(t => t.Id).ToList();

            _isLoading = true;
            dgvTickets.DataSource = null;
            dgvTickets.DataSource = filtered;
            dgvTickets.ClearSelection();
            _isLoading = false;

            int open = filtered.Count(t => FormHelper.IsOpenStatus(t.Status));
            lblCount.Text = $"{filtered.Count} ticket(s)  ·  {open} open";

            if (selectId.HasValue)
                SelectRow(selectId.Value);
        }

        // [BÖLÜM: Forms > TicketManagementForm > Contains]
        // [AMAÇ: Boş olabilen metinde büyük/küçük harf duyarsız arama]
        private static bool Contains(string? source, string term)
        {
            return source != null && source.Contains(term, StringComparison.CurrentCultureIgnoreCase);
        }

        // [BÖLÜM: Forms > TicketManagementForm > SelectRow]
        // [AMAÇ: Verilen fişin satırını seçer; SelectionChanged olayı fişi detaya yükler]
        private void SelectRow(int ticketId)
        {
            foreach (DataGridViewRow row in dgvTickets.Rows)
            {
                if (row.DataBoundItem is ServiceTicket ticket && ticket.Id == ticketId)
                {
                    dgvTickets.CurrentCell = row.Cells[0];
                    row.Selected = true;
                    return;
                }
            }
        }

        // [BÖLÜM: Forms > TicketManagementForm > SelectTicket]
        // [AMAÇ: Dışarıdan (ana paneldeki son fişler listesi) belirli bir fişi açmak için filtreleri sıfırlayıp seçer]
        public void SelectTicket(int ticketId)
        {
            _isLoading = true;
            txtSearch.Clear();
            cmbStatusFilter.SelectedIndex = 0;
            chkHideClosed.Checked = false;
            _isLoading = false;
            ApplyFilter(ticketId);
        }

        // [BÖLÜM: Forms > TicketManagementForm > Filter_Changed]
        // [AMAÇ: Arama kutusu, durum filtresi veya "Hide closed" değişince listeyi yeniden filtreler]
        private void Filter_Changed(object? sender, EventArgs e)
        {
            if (_isLoading)
                return;
            try
            {
                ApplyFilter(_currentTicket?.Id);
            }
            catch (Exception ex)
            {
                FormHelper.ShowUnexpectedError("filtering tickets", ex);
            }
        }

        // [BÖLÜM: Forms > TicketManagementForm > dgvTickets_CellFormatting]
        // [AMAÇ: Fiş listesinde numara, tarih ve tutarı biçimlendirir; Durum hücresini durum rengine, önceliği öncelik rengine boyar]
        private void dgvTickets_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.CellStyle == null || e.Value == null)
                return;

            DataGridViewColumn column = dgvTickets.Columns[e.ColumnIndex];
            if (column == colNo && e.Value is int id)
            {
                e.Value = Formatters.FormatTicketNo(id);
                e.FormattingApplied = true;
            }
            else if ((column == colReceived || column == colEstimated) && e.Value is DateTime date)
            {
                e.Value = Formatters.FormatDate(date);
                e.FormattingApplied = true;
            }
            else if (column == colTotal && e.Value is decimal total)
            {
                e.Value = Formatters.FormatCurrency(total);
                e.CellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                e.FormattingApplied = true;
            }
            else if (column == colStatus && e.Value is TicketStatus status)
            {
                Color color = UiTheme.GetStatusColor(status);
                e.Value = TicketManager.GetStatusDisplayName(status);
                e.CellStyle.BackColor = color;
                e.CellStyle.ForeColor = Color.White;
                e.CellStyle.SelectionBackColor = color;
                e.CellStyle.SelectionForeColor = Color.White;
                e.CellStyle.Font = UiTheme.FontBold;
                e.FormattingApplied = true;
            }
            else if (column == colPriority && e.Value is TicketPriority priority)
            {
                e.CellStyle.ForeColor = UiTheme.GetPriorityColor(priority);
                e.CellStyle.SelectionForeColor = UiTheme.GetPriorityColor(priority);
                e.CellStyle.Font = UiTheme.FontBold;
            }
        }

        // [BÖLÜM: Forms > TicketManagementForm > dgvUsedParts_CellFormatting]
        // [AMAÇ: Kullanılan parça listesinde birim fiyat ve satır toplamını ₺ biçiminde gösterir]
        private void dgvUsedParts_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.CellStyle == null || e.Value is not decimal amount)
                return;

            e.Value = Formatters.FormatCurrency(amount);
            e.CellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            e.FormattingApplied = true;
        }

        // =====================================================================
        // Fiş seçimi ve gösterimi
        // =====================================================================

        // [BÖLÜM: Forms > TicketManagementForm > dgvTickets_SelectionChanged]
        // [AMAÇ: Seçilen fişi kullanılan parçalarıyla birlikte (TicketManager.GetById) detay alanına yükler]
        private void dgvTickets_SelectionChanged(object? sender, EventArgs e)
        {
            if (_isLoading)
                return;
            try
            {
                if (dgvTickets.SelectedRows.Count == 0 || dgvTickets.SelectedRows[0].DataBoundItem is not ServiceTicket row)
                    return;
                if (_currentTicket?.Id == row.Id)
                    return;

                ShowTicket(_ticketManager.GetById(row.Id));
            }
            catch (BusinessException ex)
            {
                DialogHelper.ShowError(ex.Message);
            }
            catch (Exception ex)
            {
                FormHelper.ShowUnexpectedError("loading the ticket", ex);
            }
        }

        // [BÖLÜM: Forms > TicketManagementForm > ShowTicket]
        // [AMAÇ: Fişin tüm bilgilerini detay, durum, parça ve maliyet alanlarına yazar; düzenleme kilitlerini uygular]
        // [İÇERİK: Cihazın müşterisi bulunup kademeli ComboBox'lar seçilir; tahmini tarih yoksa DateTimePicker işareti kaldırılır]
        private void ShowTicket(ServiceTicket ticket)
        {
            _isLoading = true;
            try
            {
                _currentTicket = ticket;
                errTicket.Clear();
                grpTicket.Text = $"Ticket {Formatters.FormatTicketNo(ticket.Id)}  ·  received {Formatters.FormatDateTime(ticket.ReceivedDate)}";

                Device device = _deviceManager.GetById(ticket.DeviceId);
                cmbCustomer.SelectedValue = device.CustomerId;
                LoadDevicesForCustomer(device.CustomerId);
                cmbDevice.SelectedValue = device.Id;

                SelectComboValue(cmbTechnician, ticket.TechnicianId);
                SelectComboValue(cmbPriority, ticket.Priority);
                if (ticket.EstimatedDate.HasValue)
                {
                    dtpEstimated.Value = ticket.EstimatedDate.Value;
                    dtpEstimated.Checked = true;
                }
                else
                {
                    dtpEstimated.Value = DateTime.Today;
                    dtpEstimated.Checked = false;
                }
                nudLabor.Value = Math.Min(nudLabor.Maximum, ticket.LaborCost);
                txtProblem.Text = ticket.ProblemDescription;
                txtDiagnosis.Text = ticket.Diagnosis ?? string.Empty;

                ShowStatus(ticket.Status);
                dgvUsedParts.DataSource = null;
                dgvUsedParts.DataSource = ticket.UsedParts;
                UpdateTotals();
                ApplyEditState();
            }
            finally
            {
                _isLoading = false;
            }
        }

        // [BÖLÜM: Forms > TicketManagementForm > SelectComboValue]
        // [AMAÇ: ComboItem listesinde değeri eşleşen öğeyi seçer (teknisyen Id, öncelik enum)]
        private static void SelectComboValue(ComboBox comboBox, object? value)
        {
            for (int i = 0; i < comboBox.Items.Count; i++)
            {
                if (comboBox.Items[i] is ComboItem item && Equals(item.Value, value))
                {
                    comboBox.SelectedIndex = i;
                    return;
                }
            }
            comboBox.SelectedIndex = comboBox.Items.Count > 0 ? 0 : -1;
        }

        // [BÖLÜM: Forms > TicketManagementForm > ShowStatus]
        // [AMAÇ: Mevcut durumu renkli etikette gösterir; "Move to" listesini YALNIZ izin verilen sonraki durumlarla doldurur]
        // [İÇERİK: TicketManager.GetAllowedNextStatuses durum makinesini uygular (ör. Received → Diagnosing / Cancelled)]
        private void ShowStatus(TicketStatus status)
        {
            lblCurrentStatus.Text = TicketManager.GetStatusDisplayName(status);
            lblCurrentStatus.BackColor = UiTheme.GetStatusColor(status);

            cmbNextStatus.Items.Clear();
            foreach (TicketStatus next in TicketManager.GetAllowedNextStatuses(status))
                cmbNextStatus.Items.Add(new ComboItem(TicketManager.GetStatusDisplayName(next), next));
            if (cmbNextStatus.Items.Count > 0)
                cmbNextStatus.SelectedIndex = 0;
        }

        // [BÖLÜM: Forms > TicketManagementForm > UpdateTotals]
        // [AMAÇ: İşçilik, parça ve genel toplamı Formatters.FormatCurrency ile ₺ biçiminde gösterir]
        // [İÇERİK: İşçilik değeri NumericUpDown'dan alınır, böylece kaydetmeden önce de toplam güncel görünür]
        private void UpdateTotals()
        {
            decimal labor = nudLabor.Value;
            decimal parts = _currentTicket?.PartsTotal ?? 0m;
            lblLaborValue.Text = Formatters.FormatCurrency(labor);
            lblPartsValue.Text = Formatters.FormatCurrency(parts);
            lblTotalValue.Text = Formatters.FormatCurrency(labor + parts);
        }

        // [BÖLÜM: Forms > TicketManagementForm > nudLabor_ValueChanged]
        // [AMAÇ: İşçilik değiştikçe toplamı anında günceller]
        private void nudLabor_ValueChanged(object? sender, EventArgs e)
        {
            UpdateTotals();
        }

        // [BÖLÜM: Forms > TicketManagementForm > ApplyEditState]
        // [AMAÇ: Rol ve fiş durumuna göre kontrolleri açar/kapatır]
        // [İÇERİK: Yeni fişte müşteri/cihaz seçilebilir; kayıtlı fişte cihaz değişmez. TicketManager.CanCurrentUserEdit
        //          false ise (teslim/iptal edilmiş ya da başka teknisyenin fişi) tüm düzenleme kilitlenir.
        //          Teknisyen ComboBox'ı ve Delete butonu yalnız Admin içindir]
        private void ApplyEditState()
        {
            bool isNew = _currentTicket == null;
            bool canEdit = isNew || TicketManager.CanCurrentUserEdit(_currentTicket!);

            cmbCustomer.Enabled = isNew;
            cmbDevice.Enabled = isNew;
            cmbTechnician.Enabled = Session.IsAdmin && canEdit;
            FormHelper.SetControlsEnabled(canEdit, cmbPriority, dtpEstimated, nudLabor);
            txtProblem.ReadOnly = !canEdit;
            txtDiagnosis.ReadOnly = !canEdit;
            btnSave.Enabled = canEdit;
            btnSave.Text = isNew ? "Create" : "Save";
            btnDelete.Visible = Session.IsAdmin;
            btnDelete.Enabled = !isNew && Session.IsAdmin;

            bool statusEditable = !isNew && canEdit && cmbNextStatus.Items.Count > 0;
            FormHelper.SetControlsEnabled(statusEditable, cmbNextStatus, btnChangeStatus);
            FormHelper.SetControlsEnabled(!isNew && canEdit, cmbPart, nudQty, btnAddPart, btnRemovePart);
            btnPrintReceipt.Enabled = !isNew;

            if (isNew)
                lblLockInfo.Text = "Fill in the details and click Create to open a new ticket.";
            else if (TicketManager.IsFinalStatus(_currentTicket!.Status))
                lblLockInfo.Text = $"🔒 This ticket is {TicketManager.GetStatusDisplayName(_currentTicket.Status).ToLowerInvariant()} and can no longer be edited.";
            else if (!canEdit)
                lblLockInfo.Text = "🔒 This ticket is assigned to another technician (read-only).";
            else
                lblLockInfo.Text = "Changes to the fields are stored when you click Save.";
        }

        // [BÖLÜM: Forms > TicketManagementForm > StartNewTicket]
        // [AMAÇ: Formu boş, yeni fiş girişine hazır hale getirir]
        private void StartNewTicket()
        {
            _isLoading = true;
            try
            {
                _currentTicket = null;
                errTicket.Clear();
                grpTicket.Text = "New Ticket";
                cmbCustomer.SelectedIndex = -1;
                LoadDevicesForCustomer(null);
                cmbTechnician.SelectedIndex = cmbTechnician.Items.Count > 0 ? 0 : -1;
                SelectComboValue(cmbPriority, TicketPriority.Normal);
                dtpEstimated.Value = DateTime.Today.AddDays(3);
                dtpEstimated.Checked = false;
                nudLabor.Value = 0;
                txtProblem.Clear();
                txtDiagnosis.Clear();
                lblCurrentStatus.Text = "New ticket";
                lblCurrentStatus.BackColor = UiTheme.TextMuted;
                cmbNextStatus.Items.Clear();
                dgvUsedParts.DataSource = null;
                dgvTickets.ClearSelection();
                UpdateTotals();
                ApplyEditState();
            }
            finally
            {
                _isLoading = false;
            }
        }

        // [BÖLÜM: Forms > TicketManagementForm > cmbCustomer_SelectedIndexChanged]
        // [AMAÇ: Kademeli seçim - müşteri değişince yalnız o müşterinin cihazlarını listeler]
        private void cmbCustomer_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_isLoading)
                return;
            try
            {
                LoadDevicesForCustomer((cmbCustomer.SelectedItem as Customer)?.Id);
            }
            catch (BusinessException ex)
            {
                DialogHelper.ShowError(ex.Message);
            }
            catch (Exception ex)
            {
                FormHelper.ShowUnexpectedError("loading the devices of the customer", ex);
            }
        }

        // =====================================================================
        // Fiş işlemleri (yeni / kaydet / sil)
        // =====================================================================

        // [BÖLÜM: Forms > TicketManagementForm > btnNew_Click]
        // [AMAÇ: Yeni fiş girişini başlatır]
        private void btnNew_Click(object? sender, EventArgs e)
        {
            StartNewTicket();
            cmbCustomer.Focus();
        }

        // [BÖLÜM: Forms > TicketManagementForm > ValidateInputs]
        // [AMAÇ: Kaydetmeden önce zorunlu alanları kontrol eder ve hataları ErrorProvider ile gösterir]
        // [İÇERİK: Cihaz seçimi (yeni fişte), arıza açıklaması zorunlu ve en az 5 karakter, tahmini tarih geçmişte olamaz]
        private bool ValidateInputs()
        {
            errTicket.Clear();
            var checks = new List<(Control control, string? error)>
            {
                (txtProblem, ValidationHelper.Required(txtProblem.Text, "Problem description")
                             ?? ValidationHelper.MinLength(txtProblem.Text, ValidationHelper.MinProblemDescriptionLength, "Problem description"))
            };
            if (_currentTicket == null)
            {
                checks.Insert(0, (cmbCustomer, cmbCustomer.SelectedItem is Customer ? null : "Please select a customer."));
                checks.Insert(1, (cmbDevice, cmbDevice.SelectedItem is Device ? null : "Please select a device."));
                checks.Add((dtpEstimated, dtpEstimated.Checked && dtpEstimated.Value.Date < DateTime.Today
                    ? "Estimated date cannot be in the past." : null));
            }

            Control? firstInvalid = null;
            foreach (var (control, error) in checks)
            {
                if (error == null) continue;
                errTicket.SetError(control, error);
                firstInvalid ??= control;
            }

            firstInvalid?.Focus();
            return firstInvalid == null;
        }

        // [BÖLÜM: Forms > TicketManagementForm > btnSave_Click]
        // [AMAÇ: Yeni fiş açar (CreateTicket) veya mevcut fişi günceller (UpdateTicket)]
        // [İÇERİK: Ön doğrulama, buton kilidi (çift tıklama engeli); yeni fişte teşhis girildiyse ardından kaydedilir;
        //          teknisyen rolünde fiş otomatik olarak kullanıcının kendisine atanır (iş katmanı kuralı)]
        private void btnSave_Click(object? sender, EventArgs e)
        {
            if (!ValidateInputs())
                return;

            btnSave.Enabled = false;
            try
            {
                int? technicianId = (cmbTechnician.SelectedItem as ComboItem)?.Value as int?;
                var priority = (TicketPriority)((cmbPriority.SelectedItem as ComboItem)?.Value ?? TicketPriority.Normal);
                DateTime? estimated = dtpEstimated.Checked ? dtpEstimated.Value.Date : null;
                int ticketId;

                if (_currentTicket == null)
                {
                    var device = (Device)cmbDevice.SelectedItem!;
                    ServiceTicket created = _ticketManager.CreateTicket(device.Id, txtProblem.Text.Trim(), priority,
                        nudLabor.Value, estimated, technicianId);
                    ticketId = created.Id;
                    if (!string.IsNullOrWhiteSpace(txtDiagnosis.Text))
                    {
                        created.Diagnosis = txtDiagnosis.Text.Trim();
                        _ticketManager.UpdateTicket(created);
                    }
                    DialogHelper.ShowInfo($"Ticket {Formatters.FormatTicketNo(ticketId)} was created.");
                }
                else
                {
                    ServiceTicket ticket = _ticketManager.GetById(_currentTicket.Id);
                    ticket.ProblemDescription = txtProblem.Text.Trim();
                    ticket.Diagnosis = string.IsNullOrWhiteSpace(txtDiagnosis.Text) ? null : txtDiagnosis.Text.Trim();
                    ticket.Priority = priority;
                    ticket.LaborCost = nudLabor.Value;
                    ticket.EstimatedDate = estimated;
                    if (Session.IsAdmin)
                        ticket.TechnicianId = technicianId;
                    _ticketManager.UpdateTicket(ticket);
                    ticketId = ticket.Id;
                    DialogHelper.ShowInfo($"Ticket {Formatters.FormatTicketNo(ticketId)} was saved.");
                }

                ReloadAndSelect(ticketId);
            }
            catch (BusinessException ex)
            {
                DialogHelper.ShowError(ex.Message);
            }
            catch (Exception ex)
            {
                FormHelper.ShowUnexpectedError("saving the ticket", ex);
            }
            finally
            {
                ApplyEditState();
            }
        }

        // [BÖLÜM: Forms > TicketManagementForm > ReloadAndSelect]
        // [AMAÇ: Listeyi yeniden yükler ve verilen fişi güncel haliyle detayda gösterir]
        private void ReloadAndSelect(int ticketId)
        {
            _currentTicket = null;
            LoadTickets(ticketId);
            if (_currentTicket == null)
                ShowTicket(_ticketManager.GetById(ticketId));
        }

        // [BÖLÜM: Forms > TicketManagementForm > btnDelete_Click]
        // [AMAÇ: Onay alarak fişi siler (yalnız Admin); kullanılan parçalar iş katmanında stoğa iade edilir]
        private void btnDelete_Click(object? sender, EventArgs e)
        {
            if (_currentTicket == null)
                return;
            if (!DialogHelper.Confirm($"Delete ticket {Formatters.FormatTicketNo(_currentTicket.Id)}?\n" +
                                      "Used parts will be returned to stock. This action cannot be undone."))
                return;

            try
            {
                _ticketManager.DeleteTicket(_currentTicket.Id);
                StartNewTicket();
                LoadTickets();
                LoadParts();
                DialogHelper.ShowInfo("Ticket deleted.");
            }
            catch (BusinessException ex)
            {
                DialogHelper.ShowError(ex.Message);
            }
            catch (Exception ex)
            {
                FormHelper.ShowUnexpectedError("deleting the ticket", ex);
            }
        }

        // =====================================================================
        // Durum değişikliği
        // =====================================================================

        // [BÖLÜM: Forms > TicketManagementForm > btnChangeStatus_Click]
        // [AMAÇ: Seçilen sonraki duruma geçer; teşhis kutusundaki metin aynı işlemde kaydedilir]
        // [İÇERİK: Teslim/iptal geri alınamaz → onay istenir; Completed için teşhis zorunluluğunu iş katmanı denetler]
        private void btnChangeStatus_Click(object? sender, EventArgs e)
        {
            if (_currentTicket == null || cmbNextStatus.SelectedItem is not ComboItem { Value: TicketStatus next })
                return;

            if (TicketManager.IsFinalStatus(next) &&
                !DialogHelper.Confirm($"Mark the ticket as '{TicketManager.GetStatusDisplayName(next)}'?\n" +
                                      "After this the ticket can no longer be edited."))
                return;

            btnChangeStatus.Enabled = false;
            try
            {
                ServiceTicket updated = _ticketManager.ChangeStatus(_currentTicket.Id, next, txtDiagnosis.Text);
                ReloadAndSelect(updated.Id);
            }
            catch (BusinessException ex)
            {
                DialogHelper.ShowError(ex.Message);
            }
            catch (Exception ex)
            {
                FormHelper.ShowUnexpectedError("changing the status", ex);
            }
            finally
            {
                ApplyEditState();
            }
        }

        // =====================================================================
        // Parça işlemleri
        // =====================================================================

        // [BÖLÜM: Forms > TicketManagementForm > btnAddPart_Click]
        // [AMAÇ: Seçilen parçayı fişe ekler ve stoktan düşer]
        // [İÇERİK: Adet kontrolü, TicketManager.AddUsedPart çağrısı, toplamları ve stok listesini yenileme, try-catch]
        private void btnAddPart_Click(object? sender, EventArgs e)
        {
            if (_currentTicket == null)
                return;
            if (cmbPart.SelectedItem is not Part part)
            {
                errTicket.SetError(cmbPart, "Please select a part.");
                return;
            }

            int quantity = (int)nudQty.Value;
            if (quantity > part.StockQuantity)
            {
                DialogHelper.ShowWarning($"Not enough stock for '{part.Name}'. Available: {part.StockQuantity}.");
                return;
            }

            errTicket.SetError(cmbPart, string.Empty);
            btnAddPart.Enabled = false;
            try
            {
                _ticketManager.AddUsedPart(_currentTicket.Id, part.Id, quantity);
                LoadParts();
                nudQty.Value = 1;
                ReloadAndSelect(_currentTicket.Id);
            }
            catch (BusinessException ex)
            {
                DialogHelper.ShowError(ex.Message);
            }
            catch (Exception ex)
            {
                FormHelper.ShowUnexpectedError("adding the part", ex);
            }
            finally
            {
                ApplyEditState();
            }
        }

        // [BÖLÜM: Forms > TicketManagementForm > btnRemovePart_Click]
        // [AMAÇ: Seçili kullanılan parçayı fişten çıkarır ve stoğa iade eder]
        private void btnRemovePart_Click(object? sender, EventArgs e)
        {
            if (_currentTicket == null)
                return;
            if (dgvUsedParts.CurrentRow?.DataBoundItem is not UsedPart usedPart)
            {
                DialogHelper.ShowWarning("Please select a used part in the list.");
                return;
            }
            if (!DialogHelper.Confirm($"Remove {usedPart.Quantity} × '{usedPart.PartName}' from the ticket?\nThe quantity will be returned to stock."))
                return;

            try
            {
                int ticketId = _currentTicket.Id;
                _ticketManager.RemoveUsedPart(usedPart.Id);
                LoadParts();
                ReloadAndSelect(ticketId);
            }
            catch (BusinessException ex)
            {
                DialogHelper.ShowError(ex.Message);
            }
            catch (Exception ex)
            {
                FormHelper.ShowUnexpectedError("removing the part", ex);
            }
        }

        // =====================================================================
        // PDF servis fişi
        // =====================================================================

        // [BÖLÜM: Forms > TicketManagementForm > btnPrintReceipt_Click]
        // [AMAÇ: Seçili fişin servis makbuzunu PDF olarak kaydeder ve açmayı önerir]
        // [İÇERİK: DialogHelper.AskSavePath → fiş (parçalarıyla), cihaz ve müşteri yüklenir → PdfReceiptGenerator.GenerateReceipt]
        private void btnPrintReceipt_Click(object? sender, EventArgs e)
        {
            if (_currentTicket == null)
                return;

            string? path = DialogHelper.AskSavePath($"Receipt_{Formatters.FormatTicketNo(_currentTicket.Id).TrimStart('#')}.pdf",
                "PDF files (*.pdf)|*.pdf");
            if (path == null)
                return;

            btnPrintReceipt.Enabled = false;
            Cursor = Cursors.WaitCursor;
            try
            {
                ServiceTicket ticket = _ticketManager.GetById(_currentTicket.Id);
                Device device = _deviceManager.GetById(ticket.DeviceId);
                Customer customer = _customerManager.GetById(device.CustomerId);
                PdfReceiptGenerator.GenerateReceipt(ticket, customer, device, path);
                Logger.Info($"Receipt generated for ticket {ticket.Id}: {path}");
                if (DialogHelper.Confirm("The receipt was saved.\nDo you want to open it now?"))
                    DialogHelper.OpenFile(path);
            }
            catch (BusinessException ex)
            {
                DialogHelper.ShowError(ex.Message);
            }
            catch (Exception ex)
            {
                FormHelper.ShowUnexpectedError("creating the receipt", ex);
            }
            finally
            {
                Cursor = Cursors.Default;
                btnPrintReceipt.Enabled = true;
            }
        }
    }
}
