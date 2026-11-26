// [DOSYA: DeviceForm.Designer.cs] [KATMAN: Forms (Arayüz)]
// [AÇIKLAMA: Cihaz ekranının Designer kodu - müşteri seçimi, cihaz tipi (Laptop/Smartphone), tipe özel alanlar ve cihaz listesi]

#nullable disable

namespace TeknikServisOtomasyonu.Forms
{
    // [BÖLÜM: Forms > DeviceForm (Designer kısmı)]
    // [AMAÇ: DeviceForm sınıfının Visual Studio Designer tarafından yönetilen partial yarısı]
    // [İÇERİK: Kontrol alanları, Dispose ve InitializeComponent; olay/iş mantığı DeviceForm.cs dosyasındadır]
    partial class DeviceForm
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
            this.grpDevice = new System.Windows.Forms.GroupBox();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.grpSmartphone = new System.Windows.Forms.GroupBox();
            this.lblImeiHint = new System.Windows.Forms.Label();
            this.txtImei = new System.Windows.Forms.TextBox();
            this.lblImei = new System.Windows.Forms.Label();
            this.grpLaptop = new System.Windows.Forms.GroupBox();
            this.nudRam = new System.Windows.Forms.NumericUpDown();
            this.lblRam = new System.Windows.Forms.Label();
            this.txtProcessor = new System.Windows.Forms.TextBox();
            this.lblProcessor = new System.Windows.Forms.Label();
            this.chkWarranty = new System.Windows.Forms.CheckBox();
            this.txtOs = new System.Windows.Forms.TextBox();
            this.lblOs = new System.Windows.Forms.Label();
            this.txtSerial = new System.Windows.Forms.TextBox();
            this.lblSerial = new System.Windows.Forms.Label();
            this.txtModel = new System.Windows.Forms.TextBox();
            this.lblModel = new System.Windows.Forms.Label();
            this.txtBrand = new System.Windows.Forms.TextBox();
            this.lblBrand = new System.Windows.Forms.Label();
            this.grpType = new System.Windows.Forms.GroupBox();
            this.rdoSmartphone = new System.Windows.Forms.RadioButton();
            this.rdoLaptop = new System.Windows.Forms.RadioButton();
            this.cmbCustomer = new System.Windows.Forms.ComboBox();
            this.lblCustomer = new System.Windows.Forms.Label();
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblCount = new System.Windows.Forms.Label();
            this.dgvDevices = new System.Windows.Forms.DataGridView();
            this.colType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCustomer = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBrand = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colModel = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSerial = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colOs = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colWarranty = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.errDevice = new System.Windows.Forms.ErrorProvider(this.components);
            this.tipDevice = new System.Windows.Forms.ToolTip(this.components);
            this.grpDevice.SuspendLayout();
            this.grpSmartphone.SuspendLayout();
            this.grpLaptop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudRam)).BeginInit();
            this.grpType.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDevices)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errDevice)).BeginInit();
            this.SuspendLayout();
            //
            // [BÖLÜM: Designer > Cihaz bilgileri grubu (grpDevice ve ortak alanlar)]
            //
            this.grpDevice.Controls.Add(this.btnClear);
            this.grpDevice.Controls.Add(this.btnDelete);
            this.grpDevice.Controls.Add(this.btnUpdate);
            this.grpDevice.Controls.Add(this.btnAdd);
            this.grpDevice.Controls.Add(this.grpSmartphone);
            this.grpDevice.Controls.Add(this.grpLaptop);
            this.grpDevice.Controls.Add(this.chkWarranty);
            this.grpDevice.Controls.Add(this.txtOs);
            this.grpDevice.Controls.Add(this.lblOs);
            this.grpDevice.Controls.Add(this.txtSerial);
            this.grpDevice.Controls.Add(this.lblSerial);
            this.grpDevice.Controls.Add(this.txtModel);
            this.grpDevice.Controls.Add(this.lblModel);
            this.grpDevice.Controls.Add(this.txtBrand);
            this.grpDevice.Controls.Add(this.lblBrand);
            this.grpDevice.Controls.Add(this.grpType);
            this.grpDevice.Controls.Add(this.cmbCustomer);
            this.grpDevice.Controls.Add(this.lblCustomer);
            this.grpDevice.Location = new System.Drawing.Point(16, 12);
            this.grpDevice.Name = "grpDevice";
            this.grpDevice.Size = new System.Drawing.Size(360, 462);
            this.grpDevice.TabIndex = 0;
            this.grpDevice.TabStop = false;
            this.grpDevice.Text = "Device Details";
            //
            // lblCustomer
            //
            this.lblCustomer.AutoSize = true;
            this.lblCustomer.Location = new System.Drawing.Point(16, 30);
            this.lblCustomer.Name = "lblCustomer";
            this.lblCustomer.Size = new System.Drawing.Size(72, 17);
            this.lblCustomer.TabIndex = 0;
            this.lblCustomer.Text = "Customer *";
            //
            // cmbCustomer
            //
            this.cmbCustomer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCustomer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbCustomer.Location = new System.Drawing.Point(16, 50);
            this.cmbCustomer.Name = "cmbCustomer";
            this.cmbCustomer.Size = new System.Drawing.Size(304, 25);
            this.cmbCustomer.TabIndex = 1;
            //
            // [BÖLÜM: Designer > Cihaz tipi seçimi (RadioButton grubu)]
            //
            this.grpType.Controls.Add(this.rdoSmartphone);
            this.grpType.Controls.Add(this.rdoLaptop);
            this.grpType.Location = new System.Drawing.Point(16, 86);
            this.grpType.Name = "grpType";
            this.grpType.Size = new System.Drawing.Size(304, 58);
            this.grpType.TabIndex = 2;
            this.grpType.TabStop = false;
            this.grpType.Text = "Device Type";
            //
            // rdoLaptop
            //
            this.rdoLaptop.AutoSize = true;
            this.rdoLaptop.Checked = true;
            this.rdoLaptop.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rdoLaptop.Location = new System.Drawing.Point(16, 25);
            this.rdoLaptop.Name = "rdoLaptop";
            this.rdoLaptop.Size = new System.Drawing.Size(65, 21);
            this.rdoLaptop.TabIndex = 0;
            this.rdoLaptop.TabStop = true;
            this.rdoLaptop.Text = "Laptop";
            this.rdoLaptop.UseVisualStyleBackColor = true;
            this.rdoLaptop.CheckedChanged += new System.EventHandler(this.rdoDeviceType_CheckedChanged);
            //
            // rdoSmartphone
            //
            this.rdoSmartphone.AutoSize = true;
            this.rdoSmartphone.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rdoSmartphone.Location = new System.Drawing.Point(130, 25);
            this.rdoSmartphone.Name = "rdoSmartphone";
            this.rdoSmartphone.Size = new System.Drawing.Size(95, 21);
            this.rdoSmartphone.TabIndex = 1;
            this.rdoSmartphone.Text = "Smartphone";
            this.rdoSmartphone.UseVisualStyleBackColor = true;
            this.rdoSmartphone.CheckedChanged += new System.EventHandler(this.rdoDeviceType_CheckedChanged);
            //
            // lblBrand
            //
            this.lblBrand.AutoSize = true;
            this.lblBrand.Location = new System.Drawing.Point(16, 154);
            this.lblBrand.Name = "lblBrand";
            this.lblBrand.Size = new System.Drawing.Size(52, 17);
            this.lblBrand.TabIndex = 3;
            this.lblBrand.Text = "Brand *";
            //
            // txtBrand
            //
            this.txtBrand.Location = new System.Drawing.Point(16, 174);
            this.txtBrand.MaxLength = 50;
            this.txtBrand.Name = "txtBrand";
            this.txtBrand.Size = new System.Drawing.Size(140, 25);
            this.txtBrand.TabIndex = 4;
            //
            // lblModel
            //
            this.lblModel.AutoSize = true;
            this.lblModel.Location = new System.Drawing.Point(180, 154);
            this.lblModel.Name = "lblModel";
            this.lblModel.Size = new System.Drawing.Size(54, 17);
            this.lblModel.TabIndex = 5;
            this.lblModel.Text = "Model *";
            //
            // txtModel
            //
            this.txtModel.Location = new System.Drawing.Point(180, 174);
            this.txtModel.MaxLength = 50;
            this.txtModel.Name = "txtModel";
            this.txtModel.Size = new System.Drawing.Size(140, 25);
            this.txtModel.TabIndex = 6;
            //
            // lblSerial
            //
            this.lblSerial.AutoSize = true;
            this.lblSerial.Location = new System.Drawing.Point(16, 210);
            this.lblSerial.Name = "lblSerial";
            this.lblSerial.Size = new System.Drawing.Size(92, 17);
            this.lblSerial.TabIndex = 7;
            this.lblSerial.Text = "Serial Number";
            //
            // txtSerial
            //
            this.txtSerial.Location = new System.Drawing.Point(16, 230);
            this.txtSerial.MaxLength = 50;
            this.txtSerial.Name = "txtSerial";
            this.txtSerial.Size = new System.Drawing.Size(140, 25);
            this.txtSerial.TabIndex = 8;
            //
            // lblOs
            //
            this.lblOs.AutoSize = true;
            this.lblOs.Location = new System.Drawing.Point(180, 210);
            this.lblOs.Name = "lblOs";
            this.lblOs.Size = new System.Drawing.Size(112, 17);
            this.lblOs.TabIndex = 9;
            this.lblOs.Text = "Operating System";
            //
            // txtOs
            //
            this.txtOs.Location = new System.Drawing.Point(180, 230);
            this.txtOs.MaxLength = 50;
            this.txtOs.Name = "txtOs";
            this.txtOs.Size = new System.Drawing.Size(140, 25);
            this.txtOs.TabIndex = 10;
            //
            // chkWarranty
            //
            this.chkWarranty.AutoSize = true;
            this.chkWarranty.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkWarranty.Location = new System.Drawing.Point(16, 266);
            this.chkWarranty.Name = "chkWarranty";
            this.chkWarranty.Size = new System.Drawing.Size(118, 21);
            this.chkWarranty.TabIndex = 11;
            this.chkWarranty.Text = "Under warranty";
            this.chkWarranty.UseVisualStyleBackColor = true;
            //
            // [BÖLÜM: Designer > Laptop'a özel alanlar (grpLaptop)]
            //
            this.grpLaptop.Controls.Add(this.nudRam);
            this.grpLaptop.Controls.Add(this.lblRam);
            this.grpLaptop.Controls.Add(this.txtProcessor);
            this.grpLaptop.Controls.Add(this.lblProcessor);
            this.grpLaptop.Location = new System.Drawing.Point(16, 298);
            this.grpLaptop.Name = "grpLaptop";
            this.grpLaptop.Size = new System.Drawing.Size(304, 98);
            this.grpLaptop.TabIndex = 12;
            this.grpLaptop.TabStop = false;
            this.grpLaptop.Text = "Laptop Details";
            //
            // lblProcessor
            //
            this.lblProcessor.AutoSize = true;
            this.lblProcessor.Location = new System.Drawing.Point(14, 26);
            this.lblProcessor.Name = "lblProcessor";
            this.lblProcessor.Size = new System.Drawing.Size(65, 17);
            this.lblProcessor.TabIndex = 0;
            this.lblProcessor.Text = "Processor";
            //
            // txtProcessor
            //
            this.txtProcessor.Location = new System.Drawing.Point(14, 48);
            this.txtProcessor.MaxLength = 50;
            this.txtProcessor.Name = "txtProcessor";
            this.txtProcessor.PlaceholderText = "e.g. Intel i7-1255U";
            this.txtProcessor.Size = new System.Drawing.Size(170, 25);
            this.txtProcessor.TabIndex = 1;
            //
            // lblRam
            //
            this.lblRam.AutoSize = true;
            this.lblRam.Location = new System.Drawing.Point(198, 26);
            this.lblRam.Name = "lblRam";
            this.lblRam.Size = new System.Drawing.Size(63, 17);
            this.lblRam.TabIndex = 2;
            this.lblRam.Text = "RAM (GB)";
            //
            // nudRam
            //
            this.nudRam.Increment = new decimal(new int[] { 4, 0, 0, 0 });
            this.nudRam.Location = new System.Drawing.Point(198, 48);
            this.nudRam.Maximum = new decimal(new int[] { 512, 0, 0, 0 });
            this.nudRam.Name = "nudRam";
            this.nudRam.Size = new System.Drawing.Size(90, 25);
            this.nudRam.TabIndex = 3;
            this.nudRam.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.nudRam.Value = new decimal(new int[] { 8, 0, 0, 0 });
            //
            // [BÖLÜM: Designer > Akıllı telefona özel alanlar (grpSmartphone)]
            //
            this.grpSmartphone.Controls.Add(this.lblImeiHint);
            this.grpSmartphone.Controls.Add(this.txtImei);
            this.grpSmartphone.Controls.Add(this.lblImei);
            this.grpSmartphone.Location = new System.Drawing.Point(16, 298);
            this.grpSmartphone.Name = "grpSmartphone";
            this.grpSmartphone.Size = new System.Drawing.Size(304, 98);
            this.grpSmartphone.TabIndex = 13;
            this.grpSmartphone.TabStop = false;
            this.grpSmartphone.Text = "Smartphone Details";
            this.grpSmartphone.Visible = false;
            //
            // lblImei
            //
            this.lblImei.AutoSize = true;
            this.lblImei.Location = new System.Drawing.Point(14, 26);
            this.lblImei.Name = "lblImei";
            this.lblImei.Size = new System.Drawing.Size(34, 17);
            this.lblImei.TabIndex = 0;
            this.lblImei.Text = "IMEI";
            //
            // txtImei
            //
            this.txtImei.Location = new System.Drawing.Point(14, 48);
            this.txtImei.MaxLength = 15;
            this.txtImei.Name = "txtImei";
            this.txtImei.PlaceholderText = "15 digits";
            this.txtImei.Size = new System.Drawing.Size(170, 25);
            this.txtImei.TabIndex = 1;
            this.txtImei.TextChanged += new System.EventHandler(this.txtImei_TextChanged);
            //
            // lblImeiHint
            //
            this.lblImeiHint.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblImeiHint.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblImeiHint.Location = new System.Drawing.Point(194, 44);
            this.lblImeiHint.Name = "lblImeiHint";
            this.lblImeiHint.Size = new System.Drawing.Size(100, 34);
            this.lblImeiHint.TabIndex = 2;
            this.lblImeiHint.Text = "Optional, Luhn checked";
            this.lblImeiHint.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // [BÖLÜM: Designer > İşlem butonları]
            //
            this.btnAdd.Location = new System.Drawing.Point(16, 410);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(70, 36);
            this.btnAdd.TabIndex = 14;
            this.btnAdd.Text = "Add";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            //
            // btnUpdate
            //
            this.btnUpdate.Location = new System.Drawing.Point(91, 410);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(80, 36);
            this.btnUpdate.TabIndex = 15;
            this.btnUpdate.Text = "Update";
            this.btnUpdate.UseVisualStyleBackColor = true;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            //
            // btnDelete
            //
            this.btnDelete.Location = new System.Drawing.Point(176, 410);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(70, 36);
            this.btnDelete.TabIndex = 16;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            //
            // btnClear
            //
            this.btnClear.Location = new System.Drawing.Point(251, 410);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(69, 36);
            this.btnClear.TabIndex = 17;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            //
            // [BÖLÜM: Designer > Arama alanı ve kayıt sayısı]
            //
            this.lblSearch.AutoSize = true;
            this.lblSearch.Location = new System.Drawing.Point(392, 18);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(48, 17);
            this.lblSearch.TabIndex = 1;
            this.lblSearch.Text = "Search";
            //
            // txtSearch
            //
            this.txtSearch.Location = new System.Drawing.Point(392, 40);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.PlaceholderText = "Brand, model, serial, IMEI or customer...";
            this.txtSearch.Size = new System.Drawing.Size(360, 25);
            this.txtSearch.TabIndex = 2;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            //
            // lblCount
            //
            this.lblCount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblCount.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblCount.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblCount.Location = new System.Drawing.Point(764, 42);
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new System.Drawing.Size(280, 22);
            this.lblCount.TabIndex = 3;
            this.lblCount.Text = "0 device(s)";
            this.lblCount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // [BÖLÜM: Designer > Cihaz listesi (dgvDevices ve sütunları)]
            //
            this.dgvDevices.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvDevices.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colType,
            this.colCustomer,
            this.colBrand,
            this.colModel,
            this.colSerial,
            this.colOs,
            this.colWarranty});
            this.dgvDevices.Location = new System.Drawing.Point(392, 76);
            this.dgvDevices.Name = "dgvDevices";
            this.dgvDevices.Size = new System.Drawing.Size(652, 593);
            this.dgvDevices.TabIndex = 4;
            this.dgvDevices.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvDevices_CellFormatting);
            this.dgvDevices.SelectionChanged += new System.EventHandler(this.dgvDevices_SelectionChanged);
            //
            // colType
            //
            this.colType.DataPropertyName = "DeviceType";
            this.colType.FillWeight = 105F;
            this.colType.HeaderText = "Type";
            this.colType.Name = "colType";
            //
            // colCustomer
            //
            this.colCustomer.DataPropertyName = "CustomerName";
            this.colCustomer.FillWeight = 120F;
            this.colCustomer.HeaderText = "Customer";
            this.colCustomer.Name = "colCustomer";
            //
            // colBrand
            //
            this.colBrand.DataPropertyName = "Brand";
            this.colBrand.FillWeight = 80F;
            this.colBrand.HeaderText = "Brand";
            this.colBrand.Name = "colBrand";
            //
            // colModel
            //
            this.colModel.DataPropertyName = "Model";
            this.colModel.FillWeight = 110F;
            this.colModel.HeaderText = "Model";
            this.colModel.Name = "colModel";
            //
            // colSerial
            //
            this.colSerial.DataPropertyName = "SerialNumber";
            this.colSerial.HeaderText = "Serial No";
            this.colSerial.Name = "colSerial";
            //
            // colOs
            //
            this.colOs.DataPropertyName = "OsName";
            this.colOs.FillWeight = 75F;
            this.colOs.HeaderText = "OS";
            this.colOs.Name = "colOs";
            //
            // colWarranty
            //
            this.colWarranty.DataPropertyName = "UnderWarranty";
            this.colWarranty.FillWeight = 80F;
            this.colWarranty.HeaderText = "Warranty";
            this.colWarranty.Name = "colWarranty";
            //
            // [BÖLÜM: Designer > Bileşenler (hata sağlayıcı)]
            //
            this.errDevice.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.errDevice.ContainerControl = this;
            //
            // [BÖLÜM: Designer > Form ayarları]
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(244, 246, 249);
            this.ClientSize = new System.Drawing.Size(1060, 685);
            this.Controls.Add(this.dgvDevices);
            this.Controls.Add(this.lblCount);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.lblSearch);
            this.Controls.Add(this.grpDevice);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.MinimumSize = new System.Drawing.Size(900, 560);
            this.Name = "DeviceForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Devices";
            this.Load += new System.EventHandler(this.DeviceForm_Load);
            this.grpDevice.ResumeLayout(false);
            this.grpDevice.PerformLayout();
            this.grpSmartphone.ResumeLayout(false);
            this.grpSmartphone.PerformLayout();
            this.grpLaptop.ResumeLayout(false);
            this.grpLaptop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudRam)).EndInit();
            this.grpType.ResumeLayout(false);
            this.grpType.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDevices)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errDevice)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        // [BÖLÜM: Designer > Kontrol alanları]
        private System.Windows.Forms.GroupBox grpDevice;
        private System.Windows.Forms.Label lblCustomer;
        private System.Windows.Forms.ComboBox cmbCustomer;
        private System.Windows.Forms.GroupBox grpType;
        private System.Windows.Forms.RadioButton rdoLaptop;
        private System.Windows.Forms.RadioButton rdoSmartphone;
        private System.Windows.Forms.Label lblBrand;
        private System.Windows.Forms.TextBox txtBrand;
        private System.Windows.Forms.Label lblModel;
        private System.Windows.Forms.TextBox txtModel;
        private System.Windows.Forms.Label lblSerial;
        private System.Windows.Forms.TextBox txtSerial;
        private System.Windows.Forms.Label lblOs;
        private System.Windows.Forms.TextBox txtOs;
        private System.Windows.Forms.CheckBox chkWarranty;
        private System.Windows.Forms.GroupBox grpLaptop;
        private System.Windows.Forms.Label lblProcessor;
        private System.Windows.Forms.TextBox txtProcessor;
        private System.Windows.Forms.Label lblRam;
        private System.Windows.Forms.NumericUpDown nudRam;
        private System.Windows.Forms.GroupBox grpSmartphone;
        private System.Windows.Forms.Label lblImei;
        private System.Windows.Forms.TextBox txtImei;
        private System.Windows.Forms.Label lblImeiHint;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.DataGridView dgvDevices;
        private System.Windows.Forms.DataGridViewTextBoxColumn colType;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCustomer;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBrand;
        private System.Windows.Forms.DataGridViewTextBoxColumn colModel;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSerial;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOs;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colWarranty;
        private System.Windows.Forms.ErrorProvider errDevice;
        private System.Windows.Forms.ToolTip tipDevice;
    }
}
