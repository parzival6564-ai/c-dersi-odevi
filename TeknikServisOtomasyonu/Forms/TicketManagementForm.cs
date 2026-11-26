// [DOSYA: TicketManagementForm.cs] [KATMAN: Forms (Arayüz)]
// [AÇIKLAMA: Servis fişi ekranı - arama, fiş listesi ve sade detay paneli (müşteri → cihaz, arıza, fiyat, durum, PDF fiş)]

using TeknikServisOtomasyonu.Business;
using TeknikServisOtomasyonu.Entities;
using TeknikServisOtomasyonu.Utilities;

namespace TeknikServisOtomasyonu.Forms
{
    // [BÖLÜM: Forms > TicketManagementForm]
    // [AMAÇ: Servis fişlerini listelemek, yeni fiş açmak, fiyat/durum güncellemek ve müşteri fişini PDF yazdırmak]
    // [İÇERİK: Teknisyen seçimi YOKTUR (TicketManager otomatik atar, yalnız salt-okunur etikette gösterilir);
    //          durum ComboBox'ında yalnız mevcut durum ve bir sonraki adım listelenir; silme yalnız Admin]
    public partial class TicketManagementForm : Form
    {
        // [BÖLÜM: Forms > TicketManagementForm > Alanlar]
        // [AMAÇ: İş katmanı yöneticileri, seçili fiş ve yükleme bayrağı]
        // [İÇERİK: _isLoading, programatik değişikliklerde olay zincirini (müşteri → cihaz) susturur]
        private readonly TicketManager _ticketManager = new TicketManager();
        private readonly CustomerManager _customerManager = new CustomerManager();
        private readonly DeviceManager _deviceManager = new DeviceManager();
        private ServiceTicket? _currentTicket;
        private bool _isLoading;

        // [BÖLÜM: Forms > TicketManagementForm > Kurucu]
        // [AMAÇ: Designer kontrollerini yükler ve temayı uygular]
        // [İÇERİK: Tema InitializeComponent'ten sonra uygulanır (Designer uyumluluğu)]
        public TicketManagementForm()
        {
            InitializeComponent();
            ApplyTheme();
        }

        // [BÖLÜM: Forms > TicketManagementForm > ApplyTheme]
        // [AMAÇ: Liste, detay kutusu, giriş kontrolleri ve butonları sakin temaya getirir]
        // [İÇERİK: Save mavi, Delete gül, Print amber, New ikincil; teknisyen ve ipucu etiketleri soluk]
        private void ApplyTheme()
        {
            UiTheme.ApplyForm(this);
            UiTheme.StyleDataGridView(dgvTickets);
            UiTheme.StyleGroupBox(grpTicket);
            UiTheme.StyleInputs(this);
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            UiTheme.StyleMutedLabel(lblCount);
            UiTheme.StyleMutedLabel(lblTechnician);
            UiTheme.StyleMutedLabel(lblHint);
            UiTheme.StyleSecondaryButton(btnNew);
            UiTheme.StylePrimaryButton(btnSave);
            UiTheme.StyleDangerButton(btnDelete);
            UiTheme.StyleWarningButton(btnPrintReceipt);
            colTotal.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colTotal.DefaultCellStyle.Padding = new Padding(0, 0, 12, 0);
            colTotal.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            colTotal.HeaderCell.Style.Padding = new Padding(0, 0, 12, 0);

            tipTicket.SetToolTip(cmbStatus, "Only the current status and the next step can be selected.");
            tipTicket.SetToolTip(lblTechnician, "Technicians are assigned automatically when a ticket is created.");
            tipTicket.SetToolTip(btnPrintReceipt, "Save the customer receipt as a PDF file");
        }

        // [BÖLÜM: Forms > TicketManagementForm > TicketManagementForm_Load]
        // [AMAÇ: Müşteri listesini ve fişleri yükler, formu "yeni fiş" modunda açar]
        // [İÇERİK: Delete butonu yalnız Admin'e görünür]
        private void TicketManagementForm_Load(object? sender, EventArgs e)
        {
            try
            {
                btnDelete.Visible = Session.IsAdmin;
                LoadCustomers();
                LoadTickets();
                if (dgvTickets.Rows.Count == 0)
                    ClearForm();
            }
            catch (BusinessException ex)
            {
                DialogHelper.ShowError(ex.Message);
            }
            catch (Exception ex)
            {
                FormHelper.ShowUnexpectedError("loading service tickets", ex);
            }
        }

        // [BÖLÜM: Forms > TicketManagementForm > LoadCustomers]
        // [AMAÇ: Müşteri ComboBox'ını doldurur]
        // [İÇERİK: Customer nesneleri doğrudan eklenir; görünen metin Customer.ToString() override'ından gelir]
        private void LoadCustomers()
        {
            _isLoading = true;
            cmbCustomer.Items.Clear();
            foreach (Customer customer in _customerManager.GetAll())
                cmbCustomer.Items.Add(customer);
            _isLoading = false;
        }

        // [BÖLÜM: Forms > TicketManagementForm > LoadTickets]
        // [AMAÇ: Arama metnine göre fişleri grid'e doldurur ve istenen fişi seçer]
        // [İÇERİK: Satır Tag = ServiceTicket; durum hücresi Tag = TicketStatus (hap çizimi için)]
        private void LoadTickets(int? selectTicketId = null)
        {
            List<ServiceTicket> tickets = _ticketManager.Search(txtSearch.Text);
            _isLoading = true;
            dgvTickets.Rows.Clear();
            foreach (ServiceTicket t in tickets)
            {
                int index = dgvTickets.Rows.Add(Formatters.FormatTicketNo(t.Id), Formatters.FormatDate(t.ReceivedDate),
                    t.CustomerName, t.DeviceInfo, TicketManager.GetStatusDisplayName(t.Status),
                    Formatters.FormatCurrency(t.TotalCost));
                DataGridViewRow row = dgvTickets.Rows[index];
                row.Tag = t;
                row.Cells[colStatus.Index].Tag = t.Status;
            }
            dgvTickets.ClearSelection();
            _isLoading = false;

            int open = tickets.Count(t => FormHelper.IsOpenStatus(t.Status));
            lblCount.Text = $"{tickets.Count} ticket(s)  ·  {open} open";

            DataGridViewRow? target = dgvTickets.Rows.Cast<DataGridViewRow>()
                .FirstOrDefault(r => r.Tag is ServiceTicket t && t.Id == selectTicketId)
                ?? (dgvTickets.Rows.Count > 0 && selectTicketId == null ? dgvTickets.Rows[0] : null);
            if (target != null)
            {
                target.Selected = true;
                dgvTickets.CurrentCell = target.Cells[0];
                ShowTicket((ServiceTicket)target.Tag!);
            }
        }

        // [BÖLÜM: Forms > TicketManagementForm > SelectTicket]
        // [AMAÇ: Dashboard'dan çift tıklanan fişi listede seçili gösterir]
        // [İÇERİK: Arama temizlenir, liste yeniden yüklenir ve fiş seçilir]
        public void SelectTicket(int ticketId)
        {
            try
            {
                _isLoading = true;
                txtSearch.Clear();
                _isLoading = false;
                LoadTickets(ticketId);
            }
            catch (BusinessException ex)
            {
                DialogHelper.ShowError(ex.Message);
            }
        }

        // [BÖLÜM: Forms > TicketManagementForm > ShowTicket]
        // [AMAÇ: Seçili fişin bilgilerini detay paneline aktarır]
        // [İÇERİK: Cihazdan müşteri bulunur (müşteri → cihaz zinciri), durum seçenekleri bir sonraki adımla sınırlanır,
        //          teslim edilmiş fiş salt okunur gösterilir]
        private void ShowTicket(ServiceTicket ticket)
        {
            _isLoading = true;
            try
            {
                errTicket.Clear();
                _currentTicket = ticket;
                Device device = _deviceManager.GetById(ticket.DeviceId);
                SelectCustomer(device.CustomerId);
                LoadDevices(device.CustomerId, ticket.DeviceId);

                txtProblem.Text = ticket.ProblemDescription;
                nudPrice.Value = Math.Min(nudPrice.Maximum, ticket.LaborCost);
                FillStatusCombo(ticket.Status);

                lblTicketTitle.Text = $"Ticket {Formatters.FormatTicketNo(ticket.Id)}  ·  {Formatters.FormatDate(ticket.ReceivedDate)}";
                lblTechnician.Text = "Technician: " +
                    (string.IsNullOrWhiteSpace(ticket.TechnicianName) ? "not assigned" : ticket.TechnicianName);

                bool editable = !TicketManager.IsFinalStatus(ticket.Status);
                FormHelper.SetControlsEnabled(editable, cmbCustomer, cmbDevice, txtProblem, nudPrice, cmbStatus, btnSave);
                btnDelete.Enabled = Session.IsAdmin;
                btnPrintReceipt.Enabled = true;
                lblHint.Text = editable
                    ? "Status moves one step at a time:\r\nReceived → In Repair → Completed → Delivered"
                    : "This ticket was delivered to the customer and can no longer be changed.";
            }
            finally
            {
                _isLoading = false;
            }
        }

        // [BÖLÜM: Forms > TicketManagementForm > ClearForm]
        // [AMAÇ: Formu "yeni fiş" moduna alır]
        // [İÇERİK: Durum yalnız "Received" (kilitli), teknisyen otomatik atanacak bilgisi, Print/Delete pasif]
        private void ClearForm()
        {
            _isLoading = true;
            _currentTicket = null;
            errTicket.Clear();
            dgvTickets.ClearSelection();
            cmbCustomer.SelectedIndex = -1;
            cmbDevice.Items.Clear();
            txtProblem.Clear();
            nudPrice.Value = 0;
            FillStatusCombo(TicketStatus.Received);
            cmbStatus.Enabled = false;
            lblTicketTitle.Text = "New ticket";
            lblTechnician.Text = Session.IsAdmin
                ? "Technician: assigned automatically (random)"
                : $"Technician: {Session.CurrentUser?.FullName} (you)";
            FormHelper.SetControlsEnabled(true, cmbCustomer, cmbDevice, txtProblem, nudPrice, btnSave);
            btnDelete.Enabled = false;
            btnPrintReceipt.Enabled = false;
            lblHint.Text = "New tickets start as Received.\r\nPick the customer first, then the device.";
            _isLoading = false;
        }

        // [BÖLÜM: Forms > TicketManagementForm > FillStatusCombo]
        // [AMAÇ: Durum ComboBox'ını yalnız geçerli seçeneklerle doldurur]
        // [İÇERİK: TicketManager.GetSelectableStatuses → mevcut durum + bir sonraki adım; ilk öğe (mevcut) seçilir]
        private void FillStatusCombo(TicketStatus current)
        {
            cmbStatus.Items.Clear();
            foreach (TicketStatus status in TicketManager.GetSelectableStatuses(current))
                cmbStatus.Items.Add(new ComboItem(TicketManager.GetStatusDisplayName(status), status));
            cmbStatus.SelectedIndex = 0;
        }

        // [BÖLÜM: Forms > TicketManagementForm > SelectCustomer]
        // [AMAÇ: Müşteri ComboBox'ında Id'si verilen müşteriyi seçer]
        // [İÇERİK: Bulunamazsa seçim temizlenir]
        private void SelectCustomer(int customerId)
        {
            cmbCustomer.SelectedItem = cmbCustomer.Items.Cast<Customer>().FirstOrDefault(c => c.Id == customerId);
        }

        // [BÖLÜM: Forms > TicketManagementForm > LoadDevices]
        // [AMAÇ: Seçilen müşterinin cihazlarını cihaz ComboBox'ına doldurur (zincirleme ComboBox)]
        // [İÇERİK: Device nesneleri eklenir; görünen metin Device.ToString() override'ı → "[Laptop] Lenovo ThinkPad T14"]
        private void LoadDevices(int customerId, int? selectDeviceId = null)
        {
            cmbDevice.Items.Clear();
            foreach (Device device in _deviceManager.GetByCustomer(customerId))
                cmbDevice.Items.Add(device);

            Device? selected = cmbDevice.Items.Cast<Device>().FirstOrDefault(d => d.Id == selectDeviceId);
            if (selected != null)
                cmbDevice.SelectedItem = selected;
            else if (cmbDevice.Items.Count == 1)
                cmbDevice.SelectedIndex = 0;
        }

        // [BÖLÜM: Forms > TicketManagementForm > cmbCustomer_SelectedIndexChanged]
        // [AMAÇ: Müşteri değişince cihaz listesini o müşterinin cihazlarıyla yeniler]
        // [İÇERİK: Programatik değişikliklerde (_isLoading) çalışmaz]
        private void cmbCustomer_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_isLoading)
                return;
            try
            {
                cmbDevice.Items.Clear();
                if (cmbCustomer.SelectedItem is Customer customer)
                    LoadDevices(customer.Id);
            }
            catch (BusinessException ex)
            {
                DialogHelper.ShowError(ex.Message);
            }
        }

        // [BÖLÜM: Forms > TicketManagementForm > dgvTickets_SelectionChanged]
        // [AMAÇ: Listede seçilen fişi detay paneline yükler]
        // [İÇERİK: Yükleme sırasında tetiklenen olaylar yok sayılır]
        private void dgvTickets_SelectionChanged(object? sender, EventArgs e)
        {
            if (_isLoading || dgvTickets.SelectedRows.Count == 0)
                return;
            try
            {
                if (dgvTickets.SelectedRows[0].Tag is ServiceTicket ticket)
                    ShowTicket(ticket);
            }
            catch (BusinessException ex)
            {
                DialogHelper.ShowError(ex.Message);
            }
            catch (Exception ex)
            {
                FormHelper.ShowUnexpectedError("showing the ticket", ex);
            }
        }

        // [BÖLÜM: Forms > TicketManagementForm > dgvTickets_CellPainting]
        // [AMAÇ: Durum sütununu yumuşak renkli hap olarak çizer]
        // [İÇERİK: Çizim FormHelper.PaintStatusCell → UiTheme.DrawStatusPill]
        private void dgvTickets_CellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
        {
            FormHelper.PaintStatusCell(dgvTickets, e, colStatus.Name);
        }

        // [BÖLÜM: Forms > TicketManagementForm > txtSearch_TextChanged]
        // [AMAÇ: Yazdıkça listeyi süzer]
        // [İÇERİK: Arama TicketManager.Search ile (rol filtresi dahil) yapılır]
        private void txtSearch_TextChanged(object? sender, EventArgs e)
        {
            if (_isLoading)
                return;
            try
            {
                LoadTickets(_currentTicket?.Id);
            }
            catch (BusinessException ex)
            {
                DialogHelper.ShowError(ex.Message);
            }
        }

        // [BÖLÜM: Forms > TicketManagementForm > btnNew_Click]
        // [AMAÇ: Formu yeni fiş girişine hazırlar]
        // [İÇERİK: ClearForm + müşteri ComboBox'ına odak]
        private void btnNew_Click(object? sender, EventArgs e)
        {
            ClearForm();
            cmbCustomer.Focus();
        }

        // [BÖLÜM: Forms > TicketManagementForm > ValidateInputs]
        // [AMAÇ: Kaydetmeden önce alanları ErrorProvider ile işaretler]
        // [İÇERİK: Müşteri, cihaz seçili olmalı; arıza açıklaması en az 5 karakter]
        private bool ValidateInputs()
        {
            errTicket.Clear();
            bool ok = true;
            if (cmbCustomer.SelectedItem == null)
            {
                errTicket.SetError(cmbCustomer, "Please select a customer.");
                ok = false;
            }
            if (cmbDevice.SelectedItem == null)
            {
                errTicket.SetError(cmbDevice, "Please select a device.");
                ok = false;
            }
            string? problemError = ValidationHelper.Required(txtProblem.Text, "Problem description")
                                   ?? ValidationHelper.MinLength(txtProblem.Text, ValidationHelper.MinProblemDescriptionLength, "Problem description");
            if (problemError != null)
            {
                errTicket.SetError(txtProblem, problemError);
                ok = false;
            }
            return ok;
        }

        // [BÖLÜM: Forms > TicketManagementForm > btnSave_Click]
        // [AMAÇ: Yeni fişi oluşturur veya seçili fişi günceller]
        // [İÇERİK: Yeni → TicketManager.CreateTicket (teknisyen otomatik atanır);
        //          mevcut → UpdateTicket (cihaz, açıklama, fiyat, durum); sonra liste yenilenip fiş seçili kalır]
        private void btnSave_Click(object? sender, EventArgs e)
        {
            if (!ValidateInputs())
                return;
            try
            {
                var device = (Device)cmbDevice.SelectedItem!;
                ServiceTicket saved;
                if (_currentTicket == null)
                {
                    saved = _ticketManager.CreateTicket(device.Id, txtProblem.Text, nudPrice.Value);
                    DialogHelper.ShowInfo($"Ticket {Formatters.FormatTicketNo(saved.Id)} was created and assigned to " +
                                          $"{(string.IsNullOrWhiteSpace(saved.TechnicianName) ? "no technician" : saved.TechnicianName)}.");
                }
                else
                {
                    var status = (TicketStatus)((ComboItem)cmbStatus.SelectedItem!).Value!;
                    saved = _ticketManager.UpdateTicket(new ServiceTicket
                    {
                        Id = _currentTicket.Id,
                        DeviceId = device.Id,
                        ProblemDescription = txtProblem.Text,
                        LaborCost = nudPrice.Value,
                        Status = status
                    });
                }
                LoadTickets(saved.Id);
            }
            catch (BusinessException ex)
            {
                DialogHelper.ShowError(ex.Message);
            }
            catch (Exception ex)
            {
                FormHelper.ShowUnexpectedError("saving the ticket", ex);
            }
        }

        // [BÖLÜM: Forms > TicketManagementForm > btnDelete_Click]
        // [AMAÇ: Seçili fişi onay alarak siler (yalnız Admin)]
        // [İÇERİK: Yetki kontrolü iş katmanında da yapılır (Session.RequireAdmin)]
        private void btnDelete_Click(object? sender, EventArgs e)
        {
            if (_currentTicket == null)
                return;
            if (!DialogHelper.Confirm($"Delete ticket {Formatters.FormatTicketNo(_currentTicket.Id)}?\nThis cannot be undone."))
                return;
            try
            {
                _ticketManager.DeleteTicket(_currentTicket.Id);
                _currentTicket = null;
                LoadTickets();
                if (dgvTickets.Rows.Count == 0)
                    ClearForm();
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

        // [BÖLÜM: Forms > TicketManagementForm > btnPrintReceipt_Click]
        // [AMAÇ: Seçili fişin servis makbuzunu PDF olarak kaydeder ve açmayı önerir]
        // [İÇERİK: DialogHelper.AskSavePath → fiş, cihaz ve müşteri yüklenir → PdfReceiptGenerator.GenerateReceipt]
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
