// [DOSYA: TicketManagementForm.Designer.cs] [KATMAN: Forms (Arayüz)]
// [AÇIKLAMA: Servis fişi ekranının Designer kodu - filtre çubuğu, fiş listesi, fiş detayları, durum, maliyet ve kullanılan parçalar]

#nullable disable

namespace TeknikServisOtomasyonu.Forms
{
    // [BÖLÜM: Forms > TicketManagementForm (Designer kısmı)]
    // [AMAÇ: TicketManagementForm sınıfının Visual Studio Designer tarafından yönetilen partial yarısı]
    // [İÇERİK: Kontrol alanları, Dispose ve InitializeComponent; olay/iş mantığı TicketManagementForm.cs dosyasındadır]
    partial class TicketManagementForm
    {
        // [BÖLÜM: Designer > Bileşen kabı]
        // [AMAÇ: ErrorProvider ve ToolTip bileşenlerinin yaşam döngüsünü yönetir]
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
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblStatusFilter = new System.Windows.Forms.Label();
            this.cmbStatusFilter = new System.Windows.Forms.ComboBox();
            this.chkHideClosed = new System.Windows.Forms.CheckBox();
            this.lblCount = new System.Windows.Forms.Label();
            this.dgvTickets = new System.Windows.Forms.DataGridView();
            this.colNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colReceived = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCustomer = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDevice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTechnician = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPriority = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEstimated = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.grpTicket = new System.Windows.Forms.GroupBox();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnNew = new System.Windows.Forms.Button();
            this.txtDiagnosis = new System.Windows.Forms.TextBox();
            this.lblDiagnosis = new System.Windows.Forms.Label();
            this.txtProblem = new System.Windows.Forms.TextBox();
            this.lblProblem = new System.Windows.Forms.Label();
            this.nudLabor = new System.Windows.Forms.NumericUpDown();
            this.lblLabor = new System.Windows.Forms.Label();
            this.dtpEstimated = new System.Windows.Forms.DateTimePicker();
            this.lblEstimated = new System.Windows.Forms.Label();
            this.cmbPriority = new System.Windows.Forms.ComboBox();
            this.lblPriority = new System.Windows.Forms.Label();
            this.cmbTechnician = new System.Windows.Forms.ComboBox();
            this.lblTechnician = new System.Windows.Forms.Label();
            this.cmbDevice = new System.Windows.Forms.ComboBox();
            this.lblDevice = new System.Windows.Forms.Label();
            this.cmbCustomer = new System.Windows.Forms.ComboBox();
            this.lblCustomer = new System.Windows.Forms.Label();
            this.grpStatus = new System.Windows.Forms.GroupBox();
            this.btnChangeStatus = new System.Windows.Forms.Button();
            this.cmbNextStatus = new System.Windows.Forms.ComboBox();
            this.lblNextStatus = new System.Windows.Forms.Label();
            this.lblCurrentStatus = new System.Windows.Forms.Label();
            this.lblStatusCaption = new System.Windows.Forms.Label();
            this.grpTotals = new System.Windows.Forms.GroupBox();
            this.lblTotalValue = new System.Windows.Forms.Label();
            this.lblTotalCaption = new System.Windows.Forms.Label();
            this.pnlTotalLine = new System.Windows.Forms.Panel();
            this.lblPartsValue = new System.Windows.Forms.Label();
            this.lblPartsCaption = new System.Windows.Forms.Label();
            this.lblLaborValue = new System.Windows.Forms.Label();
            this.lblLaborCaption = new System.Windows.Forms.Label();
            this.btnPrintReceipt = new System.Windows.Forms.Button();
            this.lblLockInfo = new System.Windows.Forms.Label();
            this.grpUsedParts = new System.Windows.Forms.GroupBox();
            this.dgvUsedParts = new System.Windows.Forms.DataGridView();
            this.colPartName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPartQty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPartUnitPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPartLineTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnRemovePart = new System.Windows.Forms.Button();
            this.btnAddPart = new System.Windows.Forms.Button();
            this.nudQty = new System.Windows.Forms.NumericUpDown();
            this.lblQty = new System.Windows.Forms.Label();
            this.cmbPart = new System.Windows.Forms.ComboBox();
            this.lblPart = new System.Windows.Forms.Label();
            this.errTicket = new System.Windows.Forms.ErrorProvider(this.components);
            this.tipTicket = new System.Windows.Forms.ToolTip(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTickets)).BeginInit();
            this.grpTicket.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudLabor)).BeginInit();
            this.grpStatus.SuspendLayout();
            this.grpTotals.SuspendLayout();
            this.grpUsedParts.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsedParts)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudQty)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errTicket)).BeginInit();
            this.SuspendLayout();
            //
            // [BÖLÜM: Designer > Filtre çubuğu (arama, durum filtresi, kapalıları gizle, kayıt sayısı)]
            //
            this.txtSearch.Location = new System.Drawing.Point(16, 14);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.PlaceholderText = "Search ticket no, customer, device, problem...";
            this.txtSearch.Size = new System.Drawing.Size(300, 25);
            this.txtSearch.TabIndex = 0;
            this.txtSearch.TextChanged += new System.EventHandler(this.Filter_Changed);
            //
            // lblStatusFilter
            //
            this.lblStatusFilter.AutoSize = true;
            this.lblStatusFilter.Location = new System.Drawing.Point(332, 17);
            this.lblStatusFilter.Name = "lblStatusFilter";
            this.lblStatusFilter.Size = new System.Drawing.Size(44, 17);
            this.lblStatusFilter.TabIndex = 1;
            this.lblStatusFilter.Text = "Status";
            //
            // cmbStatusFilter
            //
            this.cmbStatusFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatusFilter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbStatusFilter.Location = new System.Drawing.Point(382, 14);
            this.cmbStatusFilter.Name = "cmbStatusFilter";
            this.cmbStatusFilter.Size = new System.Drawing.Size(170, 25);
            this.cmbStatusFilter.TabIndex = 2;
            this.cmbStatusFilter.SelectedIndexChanged += new System.EventHandler(this.Filter_Changed);
            //
            // chkHideClosed
            //
            this.chkHideClosed.AutoSize = true;
            this.chkHideClosed.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkHideClosed.Location = new System.Drawing.Point(570, 16);
            this.chkHideClosed.Name = "chkHideClosed";
            this.chkHideClosed.Size = new System.Drawing.Size(220, 21);
            this.chkHideClosed.TabIndex = 3;
            this.chkHideClosed.Text = "Hide closed (delivered / cancelled)";
            this.chkHideClosed.UseVisualStyleBackColor = true;
            this.chkHideClosed.CheckedChanged += new System.EventHandler(this.Filter_Changed);
            //
            // lblCount
            //
            this.lblCount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblCount.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblCount.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblCount.Location = new System.Drawing.Point(814, 15);
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new System.Drawing.Size(230, 22);
            this.lblCount.TabIndex = 4;
            this.lblCount.Text = "0 ticket(s)";
            this.lblCount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // [BÖLÜM: Designer > Fiş listesi (dgvTickets ve sütunları)]
            //
            this.dgvTickets.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvTickets.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colNo,
            this.colReceived,
            this.colCustomer,
            this.colDevice,
            this.colTechnician,
            this.colStatus,
            this.colPriority,
            this.colEstimated,
            this.colTotal});
            this.dgvTickets.Location = new System.Drawing.Point(16, 50);
            this.dgvTickets.Name = "dgvTickets";
            this.dgvTickets.Size = new System.Drawing.Size(1028, 196);
            this.dgvTickets.TabIndex = 5;
            this.dgvTickets.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvTickets_CellFormatting);
            this.dgvTickets.SelectionChanged += new System.EventHandler(this.dgvTickets_SelectionChanged);
            //
            // colNo
            //
            this.colNo.DataPropertyName = "Id";
            this.colNo.FillWeight = 60F;
            this.colNo.HeaderText = "No";
            this.colNo.Name = "colNo";
            //
            // colReceived
            //
            this.colReceived.DataPropertyName = "ReceivedDate";
            this.colReceived.FillWeight = 70F;
            this.colReceived.HeaderText = "Received";
            this.colReceived.Name = "colReceived";
            //
            // colCustomer
            //
            this.colCustomer.DataPropertyName = "CustomerName";
            this.colCustomer.FillWeight = 110F;
            this.colCustomer.HeaderText = "Customer";
            this.colCustomer.Name = "colCustomer";
            //
            // colDevice
            //
            this.colDevice.DataPropertyName = "DeviceInfo";
            this.colDevice.FillWeight = 150F;
            this.colDevice.HeaderText = "Device";
            this.colDevice.Name = "colDevice";
            //
            // colTechnician
            //
            this.colTechnician.DataPropertyName = "TechnicianName";
            this.colTechnician.FillWeight = 95F;
            this.colTechnician.HeaderText = "Technician";
            this.colTechnician.Name = "colTechnician";
            //
            // colStatus
            //
            this.colStatus.DataPropertyName = "Status";
            this.colStatus.FillWeight = 95F;
            this.colStatus.HeaderText = "Status";
            this.colStatus.Name = "colStatus";
            //
            // colPriority
            //
            this.colPriority.DataPropertyName = "Priority";
            this.colPriority.FillWeight = 60F;
            this.colPriority.HeaderText = "Priority";
            this.colPriority.Name = "colPriority";
            //
            // colEstimated
            //
            this.colEstimated.DataPropertyName = "EstimatedDate";
            this.colEstimated.FillWeight = 70F;
            this.colEstimated.HeaderText = "Estimated";
            this.colEstimated.Name = "colEstimated";
            //
            // colTotal
            //
            this.colTotal.DataPropertyName = "TotalCost";
            this.colTotal.FillWeight = 75F;
            this.colTotal.HeaderText = "Total";
            this.colTotal.Name = "colTotal";
            //
            // [BÖLÜM: Designer > Fiş detayları grubu (müşteri→cihaz, teknisyen, öncelik, tarih, işçilik, açıklamalar)]
            //
            this.grpTicket.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.grpTicket.Controls.Add(this.btnDelete);
            this.grpTicket.Controls.Add(this.btnSave);
            this.grpTicket.Controls.Add(this.btnNew);
            this.grpTicket.Controls.Add(this.txtDiagnosis);
            this.grpTicket.Controls.Add(this.lblDiagnosis);
            this.grpTicket.Controls.Add(this.txtProblem);
            this.grpTicket.Controls.Add(this.lblProblem);
            this.grpTicket.Controls.Add(this.nudLabor);
            this.grpTicket.Controls.Add(this.lblLabor);
            this.grpTicket.Controls.Add(this.dtpEstimated);
            this.grpTicket.Controls.Add(this.lblEstimated);
            this.grpTicket.Controls.Add(this.cmbPriority);
            this.grpTicket.Controls.Add(this.lblPriority);
            this.grpTicket.Controls.Add(this.cmbTechnician);
            this.grpTicket.Controls.Add(this.lblTechnician);
            this.grpTicket.Controls.Add(this.cmbDevice);
            this.grpTicket.Controls.Add(this.lblDevice);
            this.grpTicket.Controls.Add(this.cmbCustomer);
            this.grpTicket.Controls.Add(this.lblCustomer);
            this.grpTicket.Location = new System.Drawing.Point(16, 256);
            this.grpTicket.Name = "grpTicket";
            this.grpTicket.Size = new System.Drawing.Size(436, 417);
            this.grpTicket.TabIndex = 6;
            this.grpTicket.TabStop = false;
            this.grpTicket.Text = "Ticket Details";
            //
            // lblCustomer
            //
            this.lblCustomer.AutoSize = true;
            this.lblCustomer.Location = new System.Drawing.Point(14, 26);
            this.lblCustomer.Name = "lblCustomer";
            this.lblCustomer.Size = new System.Drawing.Size(72, 17);
            this.lblCustomer.TabIndex = 0;
            this.lblCustomer.Text = "Customer *";
            //
            // cmbCustomer
            //
            this.cmbCustomer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCustomer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbCustomer.Location = new System.Drawing.Point(14, 46);
            this.cmbCustomer.Name = "cmbCustomer";
            this.cmbCustomer.Size = new System.Drawing.Size(190, 25);
            this.cmbCustomer.TabIndex = 1;
            this.cmbCustomer.SelectedIndexChanged += new System.EventHandler(this.cmbCustomer_SelectedIndexChanged);
            //
            // lblDevice
            //
            this.lblDevice.AutoSize = true;
            this.lblDevice.Location = new System.Drawing.Point(226, 26);
            this.lblDevice.Name = "lblDevice";
            this.lblDevice.Size = new System.Drawing.Size(56, 17);
            this.lblDevice.TabIndex = 2;
            this.lblDevice.Text = "Device *";
            //
            // cmbDevice
            //
            this.cmbDevice.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDevice.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbDevice.Location = new System.Drawing.Point(226, 46);
            this.cmbDevice.Name = "cmbDevice";
            this.cmbDevice.Size = new System.Drawing.Size(190, 25);
            this.cmbDevice.TabIndex = 3;
            //
            // lblTechnician
            //
            this.lblTechnician.AutoSize = true;
            this.lblTechnician.Location = new System.Drawing.Point(14, 80);
            this.lblTechnician.Name = "lblTechnician";
            this.lblTechnician.Size = new System.Drawing.Size(71, 17);
            this.lblTechnician.TabIndex = 4;
            this.lblTechnician.Text = "Technician";
            //
            // cmbTechnician
            //
            this.cmbTechnician.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTechnician.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbTechnician.Location = new System.Drawing.Point(14, 100);
            this.cmbTechnician.Name = "cmbTechnician";
            this.cmbTechnician.Size = new System.Drawing.Size(190, 25);
            this.cmbTechnician.TabIndex = 5;
            //
            // lblPriority
            //
            this.lblPriority.AutoSize = true;
            this.lblPriority.Location = new System.Drawing.Point(226, 80);
            this.lblPriority.Name = "lblPriority";
            this.lblPriority.Size = new System.Drawing.Size(51, 17);
            this.lblPriority.TabIndex = 6;
            this.lblPriority.Text = "Priority";
            //
            // cmbPriority
            //
            this.cmbPriority.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPriority.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbPriority.Location = new System.Drawing.Point(226, 100);
            this.cmbPriority.Name = "cmbPriority";
            this.cmbPriority.Size = new System.Drawing.Size(190, 25);
            this.cmbPriority.TabIndex = 7;
            //
            // lblEstimated
            //
            this.lblEstimated.AutoSize = true;
            this.lblEstimated.Location = new System.Drawing.Point(14, 134);
            this.lblEstimated.Name = "lblEstimated";
            this.lblEstimated.Size = new System.Drawing.Size(98, 17);
            this.lblEstimated.TabIndex = 8;
            this.lblEstimated.Text = "Estimated Date";
            //
            // dtpEstimated
            //
            this.dtpEstimated.CustomFormat = "dd.MM.yyyy";
            this.dtpEstimated.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpEstimated.Location = new System.Drawing.Point(14, 154);
            this.dtpEstimated.Name = "dtpEstimated";
            this.dtpEstimated.ShowCheckBox = true;
            this.dtpEstimated.Size = new System.Drawing.Size(190, 25);
            this.dtpEstimated.TabIndex = 9;
            //
            // lblLabor
            //
            this.lblLabor.AutoSize = true;
            this.lblLabor.Location = new System.Drawing.Point(226, 134);
            this.lblLabor.Name = "lblLabor";
            this.lblLabor.Size = new System.Drawing.Size(97, 17);
            this.lblLabor.TabIndex = 10;
            this.lblLabor.Text = "Labor Cost (₺)";
            //
            // nudLabor
            //
            this.nudLabor.DecimalPlaces = 2;
            this.nudLabor.Increment = new decimal(new int[] { 50, 0, 0, 0 });
            this.nudLabor.Location = new System.Drawing.Point(226, 154);
            this.nudLabor.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            this.nudLabor.Name = "nudLabor";
            this.nudLabor.Size = new System.Drawing.Size(190, 25);
            this.nudLabor.TabIndex = 11;
            this.nudLabor.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.nudLabor.ThousandsSeparator = true;
            this.nudLabor.ValueChanged += new System.EventHandler(this.nudLabor_ValueChanged);
            //
            // lblProblem
            //
            this.lblProblem.AutoSize = true;
            this.lblProblem.Location = new System.Drawing.Point(14, 188);
            this.lblProblem.Name = "lblProblem";
            this.lblProblem.Size = new System.Drawing.Size(136, 17);
            this.lblProblem.TabIndex = 12;
            this.lblProblem.Text = "Problem Description *";
            //
            // txtProblem
            //
            this.txtProblem.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txtProblem.Location = new System.Drawing.Point(14, 208);
            this.txtProblem.MaxLength = 1000;
            this.txtProblem.Multiline = true;
            this.txtProblem.Name = "txtProblem";
            this.txtProblem.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtProblem.Size = new System.Drawing.Size(402, 56);
            this.txtProblem.TabIndex = 13;
            //
            // lblDiagnosis
            //
            this.lblDiagnosis.AutoSize = true;
            this.lblDiagnosis.Location = new System.Drawing.Point(14, 272);
            this.lblDiagnosis.Name = "lblDiagnosis";
            this.lblDiagnosis.Size = new System.Drawing.Size(65, 17);
            this.lblDiagnosis.TabIndex = 14;
            this.lblDiagnosis.Text = "Diagnosis";
            //
            // txtDiagnosis
            //
            this.txtDiagnosis.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txtDiagnosis.Location = new System.Drawing.Point(14, 292);
            this.txtDiagnosis.MaxLength = 1000;
            this.txtDiagnosis.Multiline = true;
            this.txtDiagnosis.Name = "txtDiagnosis";
            this.txtDiagnosis.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtDiagnosis.Size = new System.Drawing.Size(402, 56);
            this.txtDiagnosis.TabIndex = 15;
            //
            // btnNew
            //
            this.btnNew.Location = new System.Drawing.Point(14, 364);
            this.btnNew.Name = "btnNew";
            this.btnNew.Size = new System.Drawing.Size(100, 38);
            this.btnNew.TabIndex = 16;
            this.btnNew.Text = "New";
            this.btnNew.UseVisualStyleBackColor = true;
            this.btnNew.Click += new System.EventHandler(this.btnNew_Click);
            //
            // btnSave
            //
            this.btnSave.Location = new System.Drawing.Point(120, 364);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(100, 38);
            this.btnSave.TabIndex = 17;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            //
            // btnDelete
            //
            this.btnDelete.Location = new System.Drawing.Point(316, 364);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(100, 38);
            this.btnDelete.TabIndex = 18;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            //
            // [BÖLÜM: Designer > Durum grubu (mevcut durum ve izin verilen sonraki durumlar)]
            //
            this.grpStatus.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.grpStatus.Controls.Add(this.btnChangeStatus);
            this.grpStatus.Controls.Add(this.cmbNextStatus);
            this.grpStatus.Controls.Add(this.lblNextStatus);
            this.grpStatus.Controls.Add(this.lblCurrentStatus);
            this.grpStatus.Controls.Add(this.lblStatusCaption);
            this.grpStatus.Location = new System.Drawing.Point(460, 256);
            this.grpStatus.Name = "grpStatus";
            this.grpStatus.Size = new System.Drawing.Size(268, 190);
            this.grpStatus.TabIndex = 7;
            this.grpStatus.TabStop = false;
            this.grpStatus.Text = "Status";
            //
            // lblStatusCaption
            //
            this.lblStatusCaption.AutoSize = true;
            this.lblStatusCaption.Location = new System.Drawing.Point(14, 26);
            this.lblStatusCaption.Name = "lblStatusCaption";
            this.lblStatusCaption.Size = new System.Drawing.Size(92, 17);
            this.lblStatusCaption.TabIndex = 0;
            this.lblStatusCaption.Text = "Current status";
            //
            // lblCurrentStatus
            //
            this.lblCurrentStatus.BackColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblCurrentStatus.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblCurrentStatus.ForeColor = System.Drawing.Color.White;
            this.lblCurrentStatus.Location = new System.Drawing.Point(14, 48);
            this.lblCurrentStatus.Name = "lblCurrentStatus";
            this.lblCurrentStatus.Size = new System.Drawing.Size(240, 32);
            this.lblCurrentStatus.TabIndex = 1;
            this.lblCurrentStatus.Text = "New ticket";
            this.lblCurrentStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblNextStatus
            //
            this.lblNextStatus.AutoSize = true;
            this.lblNextStatus.Location = new System.Drawing.Point(14, 90);
            this.lblNextStatus.Name = "lblNextStatus";
            this.lblNextStatus.Size = new System.Drawing.Size(56, 17);
            this.lblNextStatus.TabIndex = 2;
            this.lblNextStatus.Text = "Move to";
            //
            // cmbNextStatus
            //
            this.cmbNextStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbNextStatus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbNextStatus.Location = new System.Drawing.Point(14, 110);
            this.cmbNextStatus.Name = "cmbNextStatus";
            this.cmbNextStatus.Size = new System.Drawing.Size(240, 25);
            this.cmbNextStatus.TabIndex = 3;
            //
            // btnChangeStatus
            //
            this.btnChangeStatus.Location = new System.Drawing.Point(14, 142);
            this.btnChangeStatus.Name = "btnChangeStatus";
            this.btnChangeStatus.Size = new System.Drawing.Size(240, 36);
            this.btnChangeStatus.TabIndex = 4;
            this.btnChangeStatus.Text = "Change Status";
            this.btnChangeStatus.UseVisualStyleBackColor = true;
            this.btnChangeStatus.Click += new System.EventHandler(this.btnChangeStatus_Click);
            //
            // [BÖLÜM: Designer > Maliyet özeti grubu (işçilik, parça, toplam)]
            //
            this.grpTotals.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.grpTotals.Controls.Add(this.lblTotalValue);
            this.grpTotals.Controls.Add(this.lblTotalCaption);
            this.grpTotals.Controls.Add(this.pnlTotalLine);
            this.grpTotals.Controls.Add(this.lblPartsValue);
            this.grpTotals.Controls.Add(this.lblPartsCaption);
            this.grpTotals.Controls.Add(this.lblLaborValue);
            this.grpTotals.Controls.Add(this.lblLaborCaption);
            this.grpTotals.Location = new System.Drawing.Point(460, 454);
            this.grpTotals.Name = "grpTotals";
            this.grpTotals.Size = new System.Drawing.Size(268, 130);
            this.grpTotals.TabIndex = 8;
            this.grpTotals.TabStop = false;
            this.grpTotals.Text = "Cost Summary";
            //
            // lblLaborCaption
            //
            this.lblLaborCaption.AutoSize = true;
            this.lblLaborCaption.Location = new System.Drawing.Point(14, 30);
            this.lblLaborCaption.Name = "lblLaborCaption";
            this.lblLaborCaption.Size = new System.Drawing.Size(40, 17);
            this.lblLaborCaption.TabIndex = 0;
            this.lblLaborCaption.Text = "Labor";
            //
            // lblLaborValue
            //
            this.lblLaborValue.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblLaborValue.Location = new System.Drawing.Point(104, 28);
            this.lblLaborValue.Name = "lblLaborValue";
            this.lblLaborValue.Size = new System.Drawing.Size(150, 22);
            this.lblLaborValue.TabIndex = 1;
            this.lblLaborValue.Text = "₺0,00";
            this.lblLaborValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // lblPartsCaption
            //
            this.lblPartsCaption.AutoSize = true;
            this.lblPartsCaption.Location = new System.Drawing.Point(14, 56);
            this.lblPartsCaption.Name = "lblPartsCaption";
            this.lblPartsCaption.Size = new System.Drawing.Size(38, 17);
            this.lblPartsCaption.TabIndex = 2;
            this.lblPartsCaption.Text = "Parts";
            //
            // lblPartsValue
            //
            this.lblPartsValue.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblPartsValue.Location = new System.Drawing.Point(104, 54);
            this.lblPartsValue.Name = "lblPartsValue";
            this.lblPartsValue.Size = new System.Drawing.Size(150, 22);
            this.lblPartsValue.TabIndex = 3;
            this.lblPartsValue.Text = "₺0,00";
            this.lblPartsValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // pnlTotalLine
            //
            this.pnlTotalLine.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.pnlTotalLine.Location = new System.Drawing.Point(14, 84);
            this.pnlTotalLine.Name = "pnlTotalLine";
            this.pnlTotalLine.Size = new System.Drawing.Size(240, 1);
            this.pnlTotalLine.TabIndex = 4;
            //
            // lblTotalCaption
            //
            this.lblTotalCaption.AutoSize = true;
            this.lblTotalCaption.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblTotalCaption.Location = new System.Drawing.Point(14, 96);
            this.lblTotalCaption.Name = "lblTotalCaption";
            this.lblTotalCaption.Size = new System.Drawing.Size(48, 17);
            this.lblTotalCaption.TabIndex = 5;
            this.lblTotalCaption.Text = "TOTAL";
            //
            // lblTotalValue
            //
            this.lblTotalValue.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTotalValue.Location = new System.Drawing.Point(84, 90);
            this.lblTotalValue.Name = "lblTotalValue";
            this.lblTotalValue.Size = new System.Drawing.Size(170, 30);
            this.lblTotalValue.TabIndex = 6;
            this.lblTotalValue.Text = "₺0,00";
            this.lblTotalValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // [BÖLÜM: Designer > Fiş yazdırma butonu ve kilit bilgisi]
            //
            this.btnPrintReceipt.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnPrintReceipt.Location = new System.Drawing.Point(460, 592);
            this.btnPrintReceipt.Name = "btnPrintReceipt";
            this.btnPrintReceipt.Size = new System.Drawing.Size(268, 40);
            this.btnPrintReceipt.TabIndex = 9;
            this.btnPrintReceipt.Text = "Print Receipt (PDF)";
            this.btnPrintReceipt.UseVisualStyleBackColor = true;
            this.btnPrintReceipt.Click += new System.EventHandler(this.btnPrintReceipt_Click);
            //
            // lblLockInfo
            //
            this.lblLockInfo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblLockInfo.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblLockInfo.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblLockInfo.Location = new System.Drawing.Point(460, 636);
            this.lblLockInfo.Name = "lblLockInfo";
            this.lblLockInfo.Size = new System.Drawing.Size(268, 38);
            this.lblLockInfo.TabIndex = 10;
            this.lblLockInfo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // [BÖLÜM: Designer > Kullanılan parçalar grubu (parça seçimi, adet, liste)]
            //
            this.grpUsedParts.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.grpUsedParts.Controls.Add(this.dgvUsedParts);
            this.grpUsedParts.Controls.Add(this.btnRemovePart);
            this.grpUsedParts.Controls.Add(this.btnAddPart);
            this.grpUsedParts.Controls.Add(this.nudQty);
            this.grpUsedParts.Controls.Add(this.lblQty);
            this.grpUsedParts.Controls.Add(this.cmbPart);
            this.grpUsedParts.Controls.Add(this.lblPart);
            this.grpUsedParts.Location = new System.Drawing.Point(736, 256);
            this.grpUsedParts.Name = "grpUsedParts";
            this.grpUsedParts.Size = new System.Drawing.Size(308, 417);
            this.grpUsedParts.TabIndex = 11;
            this.grpUsedParts.TabStop = false;
            this.grpUsedParts.Text = "Used Parts";
            //
            // lblPart
            //
            this.lblPart.AutoSize = true;
            this.lblPart.Location = new System.Drawing.Point(14, 26);
            this.lblPart.Name = "lblPart";
            this.lblPart.Size = new System.Drawing.Size(119, 17);
            this.lblPart.TabIndex = 0;
            this.lblPart.Text = "Part (current stock)";
            //
            // cmbPart
            //
            this.cmbPart.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbPart.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPart.DropDownWidth = 360;
            this.cmbPart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbPart.Location = new System.Drawing.Point(14, 46);
            this.cmbPart.Name = "cmbPart";
            this.cmbPart.Size = new System.Drawing.Size(280, 25);
            this.cmbPart.TabIndex = 1;
            //
            // lblQty
            //
            this.lblQty.AutoSize = true;
            this.lblQty.Location = new System.Drawing.Point(14, 80);
            this.lblQty.Name = "lblQty";
            this.lblQty.Size = new System.Drawing.Size(57, 17);
            this.lblQty.TabIndex = 2;
            this.lblQty.Text = "Quantity";
            //
            // nudQty
            //
            this.nudQty.Location = new System.Drawing.Point(14, 102);
            this.nudQty.Maximum = new decimal(new int[] { 999, 0, 0, 0 });
            this.nudQty.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudQty.Name = "nudQty";
            this.nudQty.Size = new System.Drawing.Size(66, 25);
            this.nudQty.TabIndex = 3;
            this.nudQty.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.nudQty.Value = new decimal(new int[] { 1, 0, 0, 0 });
            //
            // btnAddPart
            //
            this.btnAddPart.Location = new System.Drawing.Point(88, 98);
            this.btnAddPart.Name = "btnAddPart";
            this.btnAddPart.Size = new System.Drawing.Size(100, 34);
            this.btnAddPart.TabIndex = 4;
            this.btnAddPart.Text = "Add Part";
            this.btnAddPart.UseVisualStyleBackColor = true;
            this.btnAddPart.Click += new System.EventHandler(this.btnAddPart_Click);
            //
            // btnRemovePart
            //
            this.btnRemovePart.Location = new System.Drawing.Point(194, 98);
            this.btnRemovePart.Name = "btnRemovePart";
            this.btnRemovePart.Size = new System.Drawing.Size(100, 34);
            this.btnRemovePart.TabIndex = 5;
            this.btnRemovePart.Text = "Remove";
            this.btnRemovePart.UseVisualStyleBackColor = true;
            this.btnRemovePart.Click += new System.EventHandler(this.btnRemovePart_Click);
            //
            // dgvUsedParts
            //
            this.dgvUsedParts.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvUsedParts.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colPartName,
            this.colPartQty,
            this.colPartUnitPrice,
            this.colPartLineTotal});
            this.dgvUsedParts.Location = new System.Drawing.Point(14, 142);
            this.dgvUsedParts.Name = "dgvUsedParts";
            this.dgvUsedParts.Size = new System.Drawing.Size(280, 261);
            this.dgvUsedParts.TabIndex = 6;
            this.dgvUsedParts.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvUsedParts_CellFormatting);
            //
            // colPartName
            //
            this.colPartName.DataPropertyName = "PartName";
            this.colPartName.FillWeight = 140F;
            this.colPartName.HeaderText = "Part";
            this.colPartName.Name = "colPartName";
            //
            // colPartQty
            //
            this.colPartQty.DataPropertyName = "Quantity";
            this.colPartQty.FillWeight = 45F;
            this.colPartQty.HeaderText = "Qty";
            this.colPartQty.Name = "colPartQty";
            //
            // colPartUnitPrice
            //
            this.colPartUnitPrice.DataPropertyName = "UnitPrice";
            this.colPartUnitPrice.FillWeight = 80F;
            this.colPartUnitPrice.HeaderText = "Unit";
            this.colPartUnitPrice.Name = "colPartUnitPrice";
            //
            // colPartLineTotal
            //
            this.colPartLineTotal.DataPropertyName = "LineTotal";
            this.colPartLineTotal.FillWeight = 85F;
            this.colPartLineTotal.HeaderText = "Total";
            this.colPartLineTotal.Name = "colPartLineTotal";
            //
            // [BÖLÜM: Designer > Bileşenler (hata sağlayıcı)]
            //
            this.errTicket.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.errTicket.ContainerControl = this;
            //
            // [BÖLÜM: Designer > Form ayarları]
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(244, 246, 249);
            this.ClientSize = new System.Drawing.Size(1060, 685);
            this.Controls.Add(this.grpUsedParts);
            this.Controls.Add(this.lblLockInfo);
            this.Controls.Add(this.btnPrintReceipt);
            this.Controls.Add(this.grpTotals);
            this.Controls.Add(this.grpStatus);
            this.Controls.Add(this.grpTicket);
            this.Controls.Add(this.dgvTickets);
            this.Controls.Add(this.lblCount);
            this.Controls.Add(this.chkHideClosed);
            this.Controls.Add(this.cmbStatusFilter);
            this.Controls.Add(this.lblStatusFilter);
            this.Controls.Add(this.txtSearch);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.MinimumSize = new System.Drawing.Size(1000, 640);
            this.Name = "TicketManagementForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Service Tickets";
            this.Load += new System.EventHandler(this.TicketManagementForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTickets)).EndInit();
            this.grpTicket.ResumeLayout(false);
            this.grpTicket.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudLabor)).EndInit();
            this.grpStatus.ResumeLayout(false);
            this.grpStatus.PerformLayout();
            this.grpTotals.ResumeLayout(false);
            this.grpTotals.PerformLayout();
            this.grpUsedParts.ResumeLayout(false);
            this.grpUsedParts.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsedParts)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudQty)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errTicket)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        // [BÖLÜM: Designer > Kontrol alanları]
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label lblStatusFilter;
        private System.Windows.Forms.ComboBox cmbStatusFilter;
        private System.Windows.Forms.CheckBox chkHideClosed;
        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.DataGridView dgvTickets;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colReceived;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCustomer;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDevice;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTechnician;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPriority;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEstimated;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTotal;
        private System.Windows.Forms.GroupBox grpTicket;
        private System.Windows.Forms.Label lblCustomer;
        private System.Windows.Forms.ComboBox cmbCustomer;
        private System.Windows.Forms.Label lblDevice;
        private System.Windows.Forms.ComboBox cmbDevice;
        private System.Windows.Forms.Label lblTechnician;
        private System.Windows.Forms.ComboBox cmbTechnician;
        private System.Windows.Forms.Label lblPriority;
        private System.Windows.Forms.ComboBox cmbPriority;
        private System.Windows.Forms.Label lblEstimated;
        private System.Windows.Forms.DateTimePicker dtpEstimated;
        private System.Windows.Forms.Label lblLabor;
        private System.Windows.Forms.NumericUpDown nudLabor;
        private System.Windows.Forms.Label lblProblem;
        private System.Windows.Forms.TextBox txtProblem;
        private System.Windows.Forms.Label lblDiagnosis;
        private System.Windows.Forms.TextBox txtDiagnosis;
        private System.Windows.Forms.Button btnNew;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.GroupBox grpStatus;
        private System.Windows.Forms.Label lblStatusCaption;
        private System.Windows.Forms.Label lblCurrentStatus;
        private System.Windows.Forms.Label lblNextStatus;
        private System.Windows.Forms.ComboBox cmbNextStatus;
        private System.Windows.Forms.Button btnChangeStatus;
        private System.Windows.Forms.GroupBox grpTotals;
        private System.Windows.Forms.Label lblLaborCaption;
        private System.Windows.Forms.Label lblLaborValue;
        private System.Windows.Forms.Label lblPartsCaption;
        private System.Windows.Forms.Label lblPartsValue;
        private System.Windows.Forms.Panel pnlTotalLine;
        private System.Windows.Forms.Label lblTotalCaption;
        private System.Windows.Forms.Label lblTotalValue;
        private System.Windows.Forms.Button btnPrintReceipt;
        private System.Windows.Forms.Label lblLockInfo;
        private System.Windows.Forms.GroupBox grpUsedParts;
        private System.Windows.Forms.Label lblPart;
        private System.Windows.Forms.ComboBox cmbPart;
        private System.Windows.Forms.Label lblQty;
        private System.Windows.Forms.NumericUpDown nudQty;
        private System.Windows.Forms.Button btnAddPart;
        private System.Windows.Forms.Button btnRemovePart;
        private System.Windows.Forms.DataGridView dgvUsedParts;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPartName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPartQty;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPartUnitPrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPartLineTotal;
        private System.Windows.Forms.ErrorProvider errTicket;
        private System.Windows.Forms.ToolTip tipTicket;
    }
}
