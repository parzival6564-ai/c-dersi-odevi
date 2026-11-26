// [DOSYA: DeviceForm.Designer.cs] [KATMAN: Forms (Arayüz)]
// [AÇIKLAMA: Cihaz ekranının Designer kodu - müşteri seçimi, cihaz türü (Laptop/Smartphone RadioButton), marka/model/seri no, garanti ve cihaz listesi]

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
            this.chkWarranty = new System.Windows.Forms.CheckBox();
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
            this.colWarranty = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.errDevice = new System.Windows.Forms.ErrorProvider(this.components);
            this.tipDevice = new System.Windows.Forms.ToolTip(this.components);
            this.grpDevice.SuspendLayout();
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
            this.grpDevice.Controls.Add(this.chkWarranty);
            this.grpDevice.Controls.Add(this.txtSerial);
            this.grpDevice.Controls.Add(this.lblSerial);
            this.grpDevice.Controls.Add(this.txtModel);
            this.grpDevice.Controls.Add(this.lblModel);
            this.grpDevice.Controls.Add(this.txtBrand);
            this.grpDevice.Controls.Add(this.lblBrand);
            this.grpDevice.Controls.Add(this.grpType);
            this.grpDevice.Controls.Add(this.cmbCustomer);
            this.grpDevice.Controls.Add(this.lblCustomer);
            this.grpDevice.Location = new System.Drawing.Point(24, 12);
            this.grpDevice.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.grpDevice.Name = "grpDevice";
            this.grpDevice.Size = new System.Drawing.Size(340, 362);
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
            this.txtSerial.Size = new System.Drawing.Size(304, 25);
            this.txtSerial.TabIndex = 8;
            //
            // chkWarranty
            //
            this.chkWarranty.AutoSize = true;
            this.chkWarranty.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkWarranty.Location = new System.Drawing.Point(16, 268);
            this.chkWarranty.Name = "chkWarranty";
            this.chkWarranty.Size = new System.Drawing.Size(118, 21);
            this.chkWarranty.TabIndex = 11;
            this.chkWarranty.Text = "Under warranty";
            this.chkWarranty.UseVisualStyleBackColor = true;
            //
            // [BÖLÜM: Designer > İşlem butonları]
            //
            this.btnAdd.Location = new System.Drawing.Point(16, 306);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(70, 38);
            this.btnAdd.TabIndex = 14;
            this.btnAdd.Text = "Add";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            //
            // btnUpdate
            //
            this.btnUpdate.Location = new System.Drawing.Point(91, 306);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(80, 38);
            this.btnUpdate.TabIndex = 15;
            this.btnUpdate.Text = "Update";
            this.btnUpdate.UseVisualStyleBackColor = true;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            //
            // btnDelete
            //
            this.btnDelete.Location = new System.Drawing.Point(176, 306);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(70, 38);
            this.btnDelete.TabIndex = 16;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            //
            // btnClear
            //
            this.btnClear.Location = new System.Drawing.Point(251, 306);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(69, 38);
            this.btnClear.TabIndex = 17;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            //
            // [BÖLÜM: Designer > Arama alanı ve kayıt sayısı]
            //
            this.lblSearch.AutoSize = true;
            this.lblSearch.Location = new System.Drawing.Point(384, 18);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(48, 17);
            this.lblSearch.TabIndex = 1;
            this.lblSearch.Text = "Search";
            //
            // txtSearch
            //
            this.txtSearch.Location = new System.Drawing.Point(384, 40);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.PlaceholderText = "Type, brand, model, serial or customer...";
            this.txtSearch.Size = new System.Drawing.Size(360, 25);
            this.txtSearch.TabIndex = 2;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            //
            // lblCount
            //
            this.lblCount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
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
            this.colWarranty});
            this.dgvDevices.Location = new System.Drawing.Point(384, 76);
            this.dgvDevices.Name = "dgvDevices";
            this.dgvDevices.Size = new System.Drawing.Size(660, 593);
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
            this.BackColor = System.Drawing.Color.FromArgb(232, 237, 242);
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
        private System.Windows.Forms.CheckBox chkWarranty;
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
        private System.Windows.Forms.DataGridViewCheckBoxColumn colWarranty;
        private System.Windows.Forms.ErrorProvider errDevice;
        private System.Windows.Forms.ToolTip tipDevice;
    }
}
