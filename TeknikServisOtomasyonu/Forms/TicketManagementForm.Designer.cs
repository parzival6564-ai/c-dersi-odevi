// [DOSYA: TicketManagementForm.Designer.cs] [KATMAN: Forms (Arayüz)]
// [AÇIKLAMA: Servis fişi ekranının Designer kodu - arama kutusu, fiş listesi (DataGridView) ve sade fiş detay paneli]

#nullable disable

namespace TeknikServisOtomasyonu.Forms
{
    // [BÖLÜM: Forms > TicketManagementForm (Designer kısmı)]
    // [AMAÇ: TicketManagementForm sınıfının Visual Studio Designer tarafından yönetilen partial yarısı]
    // [İÇERİK: Kontrol alanları, Dispose ve InitializeComponent; olay/iş mantığı TicketManagementForm.cs dosyasındadır]
    partial class TicketManagementForm
    {
        // [BÖLÜM: Forms > TicketManagementForm (Designer) > Bileşen kabı]
        // [AMAÇ: ErrorProvider ve ToolTip bileşenlerinin yaşam döngüsünü yönetir]
        // [İÇERİK: Dispose sırasında birlikte serbest bırakılır]
        private System.ComponentModel.IContainer components = null;

        // [BÖLÜM: Forms > TicketManagementForm (Designer) > Dispose]
        // [AMAÇ: Form kapanırken bileşenleri serbest bırakır]
        // [İÇERİK: components kabı ve taban sınıf Dispose]
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        // [BÖLÜM: Forms > TicketManagementForm (Designer) > InitializeComponent]
        // [AMAÇ: Formdaki tüm kontrolleri oluşturur, konum/boyut/font ve olay bağlantılarını ayarlar]
        // [İÇERİK: Üstte arama kutusu, solda fiş listesi, sağda detay kutusu (müşteri → cihaz, arıza, fiyat, durum, butonlar)]
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblCount = new System.Windows.Forms.Label();
            this.dgvTickets = new System.Windows.Forms.DataGridView();
            this.colNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colReceived = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCustomer = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDevice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.grpTicket = new System.Windows.Forms.GroupBox();
            this.lblTicketTitle = new System.Windows.Forms.Label();
            this.lblCustomer = new System.Windows.Forms.Label();
            this.cmbCustomer = new System.Windows.Forms.ComboBox();
            this.lblDevice = new System.Windows.Forms.Label();
            this.cmbDevice = new System.Windows.Forms.ComboBox();
            this.lblProblem = new System.Windows.Forms.Label();
            this.txtProblem = new System.Windows.Forms.TextBox();
            this.lblPrice = new System.Windows.Forms.Label();
            this.nudPrice = new System.Windows.Forms.NumericUpDown();
            this.lblStatus = new System.Windows.Forms.Label();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.lblTechnician = new System.Windows.Forms.Label();
            this.btnNew = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnPrintReceipt = new System.Windows.Forms.Button();
            this.lblHint = new System.Windows.Forms.Label();
            this.errTicket = new System.Windows.Forms.ErrorProvider(this.components);
            this.tipTicket = new System.Windows.Forms.ToolTip(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTickets)).BeginInit();
            this.grpTicket.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPrice)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errTicket)).BeginInit();
            this.SuspendLayout();
            //
            // [BÖLÜM: Designer > Arama kutusu ve kayıt sayısı]
            //
            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtSearch.Location = new System.Drawing.Point(24, 18);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.PlaceholderText = "Search by ticket no, customer, device or problem...";
            this.txtSearch.Size = new System.Drawing.Size(380, 26);
            this.txtSearch.TabIndex = 0;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            //
            // lblCount
            //
            this.lblCount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblCount.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblCount.Location = new System.Drawing.Point(420, 20);
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new System.Drawing.Size(220, 22);
            this.lblCount.TabIndex = 1;
            this.lblCount.Text = "0 ticket(s)";
            this.lblCount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // [BÖLÜM: Designer > Fiş listesi (DataGridView: No, Received, Customer, Device, Status, Total)]
            //
            this.dgvTickets.AllowUserToAddRows = false;
            this.dgvTickets.AllowUserToDeleteRows = false;
            this.dgvTickets.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvTickets.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTickets.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colNo,
            this.colReceived,
            this.colCustomer,
            this.colDevice,
            this.colStatus,
            this.colTotal});
            this.dgvTickets.Location = new System.Drawing.Point(24, 58);
            this.dgvTickets.MultiSelect = false;
            this.dgvTickets.Name = "dgvTickets";
            this.dgvTickets.ReadOnly = true;
            this.dgvTickets.RowHeadersVisible = false;
            this.dgvTickets.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTickets.Size = new System.Drawing.Size(616, 594);
            this.dgvTickets.TabIndex = 2;
            this.dgvTickets.CellPainting += new System.Windows.Forms.DataGridViewCellPaintingEventHandler(this.dgvTickets_CellPainting);
            this.dgvTickets.SelectionChanged += new System.EventHandler(this.dgvTickets_SelectionChanged);
            //
            // colNo
            //
            this.colNo.FillWeight = 60F;
            this.colNo.HeaderText = "No";
            this.colNo.Name = "colNo";
            this.colNo.ReadOnly = true;
            //
            // colReceived
            //
            this.colReceived.FillWeight = 80F;
            this.colReceived.HeaderText = "Received";
            this.colReceived.Name = "colReceived";
            this.colReceived.ReadOnly = true;
            //
            // colCustomer
            //
            this.colCustomer.FillWeight = 110F;
            this.colCustomer.HeaderText = "Customer";
            this.colCustomer.Name = "colCustomer";
            this.colCustomer.ReadOnly = true;
            //
            // colDevice
            //
            this.colDevice.FillWeight = 120F;
            this.colDevice.HeaderText = "Device";
            this.colDevice.Name = "colDevice";
            this.colDevice.ReadOnly = true;
            //
            // colStatus
            //
            this.colStatus.FillWeight = 85F;
            this.colStatus.HeaderText = "Status";
            this.colStatus.Name = "colStatus";
            this.colStatus.ReadOnly = true;
            //
            // colTotal
            //
            this.colTotal.FillWeight = 75F;
            this.colTotal.HeaderText = "Total";
            this.colTotal.Name = "colTotal";
            this.colTotal.ReadOnly = true;
            //
            // [BÖLÜM: Designer > Fiş detay kutusu (GroupBox)]
            //
            this.grpTicket.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Right)));
            this.grpTicket.Controls.Add(this.lblTicketTitle);
            this.grpTicket.Controls.Add(this.lblCustomer);
            this.grpTicket.Controls.Add(this.cmbCustomer);
            this.grpTicket.Controls.Add(this.lblDevice);
            this.grpTicket.Controls.Add(this.cmbDevice);
            this.grpTicket.Controls.Add(this.lblProblem);
            this.grpTicket.Controls.Add(this.txtProblem);
            this.grpTicket.Controls.Add(this.lblPrice);
            this.grpTicket.Controls.Add(this.nudPrice);
            this.grpTicket.Controls.Add(this.lblStatus);
            this.grpTicket.Controls.Add(this.cmbStatus);
            this.grpTicket.Controls.Add(this.lblTechnician);
            this.grpTicket.Controls.Add(this.btnNew);
            this.grpTicket.Controls.Add(this.btnSave);
            this.grpTicket.Controls.Add(this.btnDelete);
            this.grpTicket.Controls.Add(this.btnPrintReceipt);
            this.grpTicket.Controls.Add(this.lblHint);
            this.grpTicket.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.grpTicket.Location = new System.Drawing.Point(660, 50);
            this.grpTicket.Name = "grpTicket";
            this.grpTicket.Padding = new System.Windows.Forms.Padding(16, 8, 16, 12);
            this.grpTicket.Size = new System.Drawing.Size(376, 602);
            this.grpTicket.TabIndex = 3;
            this.grpTicket.TabStop = false;
            this.grpTicket.Text = "Ticket details";
            //
            // lblTicketTitle
            //
            this.lblTicketTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F);
            this.lblTicketTitle.Location = new System.Drawing.Point(18, 28);
            this.lblTicketTitle.Name = "lblTicketTitle";
            this.lblTicketTitle.Size = new System.Drawing.Size(340, 26);
            this.lblTicketTitle.TabIndex = 0;
            this.lblTicketTitle.Text = "New ticket";
            //
            // lblCustomer
            //
            this.lblCustomer.AutoSize = true;
            this.lblCustomer.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblCustomer.Location = new System.Drawing.Point(18, 66);
            this.lblCustomer.Name = "lblCustomer";
            this.lblCustomer.Size = new System.Drawing.Size(64, 17);
            this.lblCustomer.TabIndex = 1;
            this.lblCustomer.Text = "Customer";
            //
            // cmbCustomer
            //
            this.cmbCustomer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCustomer.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.cmbCustomer.Location = new System.Drawing.Point(18, 88);
            this.cmbCustomer.Name = "cmbCustomer";
            this.cmbCustomer.Size = new System.Drawing.Size(316, 25);
            this.cmbCustomer.TabIndex = 2;
            this.cmbCustomer.SelectedIndexChanged += new System.EventHandler(this.cmbCustomer_SelectedIndexChanged);
            //
            // lblDevice
            //
            this.lblDevice.AutoSize = true;
            this.lblDevice.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblDevice.Location = new System.Drawing.Point(18, 126);
            this.lblDevice.Name = "lblDevice";
            this.lblDevice.Size = new System.Drawing.Size(47, 17);
            this.lblDevice.TabIndex = 3;
            this.lblDevice.Text = "Device";
            //
            // cmbDevice
            //
            this.cmbDevice.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDevice.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.cmbDevice.Location = new System.Drawing.Point(18, 148);
            this.cmbDevice.Name = "cmbDevice";
            this.cmbDevice.Size = new System.Drawing.Size(316, 25);
            this.cmbDevice.TabIndex = 4;
            //
            // lblProblem
            //
            this.lblProblem.AutoSize = true;
            this.lblProblem.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblProblem.Location = new System.Drawing.Point(18, 186);
            this.lblProblem.Name = "lblProblem";
            this.lblProblem.Size = new System.Drawing.Size(125, 17);
            this.lblProblem.TabIndex = 5;
            this.lblProblem.Text = "Problem Description";
            //
            // txtProblem
            //
            this.txtProblem.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txtProblem.Location = new System.Drawing.Point(18, 208);
            this.txtProblem.MaxLength = 1000;
            this.txtProblem.Multiline = true;
            this.txtProblem.Name = "txtProblem";
            this.txtProblem.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtProblem.Size = new System.Drawing.Size(316, 92);
            this.txtProblem.TabIndex = 6;
            //
            // lblPrice
            //
            this.lblPrice.AutoSize = true;
            this.lblPrice.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblPrice.Location = new System.Drawing.Point(18, 314);
            this.lblPrice.Name = "lblPrice";
            this.lblPrice.Size = new System.Drawing.Size(56, 17);
            this.lblPrice.TabIndex = 7;
            this.lblPrice.Text = "Price (₺)";
            //
            // nudPrice
            //
            this.nudPrice.DecimalPlaces = 2;
            this.nudPrice.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.nudPrice.Increment = new decimal(new int[] { 50, 0, 0, 0 });
            this.nudPrice.Location = new System.Drawing.Point(18, 336);
            this.nudPrice.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            this.nudPrice.Name = "nudPrice";
            this.nudPrice.Size = new System.Drawing.Size(148, 25);
            this.nudPrice.TabIndex = 8;
            this.nudPrice.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.nudPrice.ThousandsSeparator = true;
            //
            // lblStatus
            //
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblStatus.Location = new System.Drawing.Point(184, 314);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(43, 17);
            this.lblStatus.TabIndex = 9;
            this.lblStatus.Text = "Status";
            //
            // cmbStatus
            //
            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatus.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.cmbStatus.Location = new System.Drawing.Point(184, 336);
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.Size = new System.Drawing.Size(150, 25);
            this.cmbStatus.TabIndex = 10;
            //
            // lblTechnician
            //
            this.lblTechnician.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblTechnician.Location = new System.Drawing.Point(18, 376);
            this.lblTechnician.Name = "lblTechnician";
            this.lblTechnician.Size = new System.Drawing.Size(316, 22);
            this.lblTechnician.TabIndex = 11;
            this.lblTechnician.Text = "Technician: assigned automatically";
            //
            // btnNew
            //
            this.btnNew.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F);
            this.btnNew.Location = new System.Drawing.Point(18, 414);
            this.btnNew.Name = "btnNew";
            this.btnNew.Size = new System.Drawing.Size(98, 38);
            this.btnNew.TabIndex = 12;
            this.btnNew.Text = "New";
            this.btnNew.UseVisualStyleBackColor = true;
            this.btnNew.Click += new System.EventHandler(this.btnNew_Click);
            //
            // btnSave
            //
            this.btnSave.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F);
            this.btnSave.Location = new System.Drawing.Point(127, 414);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(98, 38);
            this.btnSave.TabIndex = 13;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            //
            // btnDelete
            //
            this.btnDelete.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F);
            this.btnDelete.Location = new System.Drawing.Point(236, 414);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(98, 38);
            this.btnDelete.TabIndex = 14;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            //
            // btnPrintReceipt
            //
            this.btnPrintReceipt.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F);
            this.btnPrintReceipt.Location = new System.Drawing.Point(18, 462);
            this.btnPrintReceipt.Name = "btnPrintReceipt";
            this.btnPrintReceipt.Size = new System.Drawing.Size(316, 38);
            this.btnPrintReceipt.TabIndex = 15;
            this.btnPrintReceipt.Text = "Print Receipt (PDF)";
            this.btnPrintReceipt.UseVisualStyleBackColor = true;
            this.btnPrintReceipt.Click += new System.EventHandler(this.btnPrintReceipt_Click);
            //
            // lblHint
            //
            this.lblHint.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblHint.Location = new System.Drawing.Point(18, 514);
            this.lblHint.Name = "lblHint";
            this.lblHint.Size = new System.Drawing.Size(316, 52);
            this.lblHint.TabIndex = 16;
            this.lblHint.Text = "Status moves one step at a time:\r\nReceived → In Repair → Completed → Delivered";
            //
            // errTicket
            //
            this.errTicket.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.errTicket.ContainerControl = this;
            //
            // [BÖLÜM: Designer > Form ayarları]
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(232, 237, 242);
            this.ClientSize = new System.Drawing.Size(1060, 675);
            this.Controls.Add(this.grpTicket);
            this.Controls.Add(this.dgvTickets);
            this.Controls.Add(this.lblCount);
            this.Controls.Add(this.txtSearch);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.MinimumSize = new System.Drawing.Size(900, 640);
            this.Name = "TicketManagementForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Service Tickets";
            this.Load += new System.EventHandler(this.TicketManagementForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTickets)).EndInit();
            this.grpTicket.ResumeLayout(false);
            this.grpTicket.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPrice)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errTicket)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        // [BÖLÜM: Forms > TicketManagementForm (Designer) > Kontrol alanları]
        // [AMAÇ: Designer'ın oluşturduğu kontrollerin alan tanımları]
        // [İÇERİK: Arama, liste, detay kutusu kontrolleri, ErrorProvider ve ToolTip]
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.DataGridView dgvTickets;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colReceived;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCustomer;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDevice;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTotal;
        private System.Windows.Forms.GroupBox grpTicket;
        private System.Windows.Forms.Label lblTicketTitle;
        private System.Windows.Forms.Label lblCustomer;
        private System.Windows.Forms.ComboBox cmbCustomer;
        private System.Windows.Forms.Label lblDevice;
        private System.Windows.Forms.ComboBox cmbDevice;
        private System.Windows.Forms.Label lblProblem;
        private System.Windows.Forms.TextBox txtProblem;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.NumericUpDown nudPrice;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.Label lblTechnician;
        private System.Windows.Forms.Button btnNew;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnPrintReceipt;
        private System.Windows.Forms.Label lblHint;
        private System.Windows.Forms.ErrorProvider errTicket;
        private System.Windows.Forms.ToolTip tipTicket;
    }
}
