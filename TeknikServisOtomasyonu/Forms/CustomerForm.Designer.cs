// [DOSYA: CustomerForm.Designer.cs] [KATMAN: Forms (Arayüz)]
// [AÇIKLAMA: Müşteri ekranının Designer kodu - müşteri bilgi grubu, arama, müşteri listesi ve müşterinin cihazları]

#nullable disable

namespace TeknikServisOtomasyonu.Forms
{
    // [BÖLÜM: Forms > CustomerForm (Designer kısmı)]
    // [AMAÇ: CustomerForm sınıfının Visual Studio Designer tarafından yönetilen partial yarısı]
    // [İÇERİK: Kontrol alanları, Dispose ve InitializeComponent; olay/iş mantığı CustomerForm.cs dosyasındadır]
    partial class CustomerForm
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
            this.grpCustomer = new System.Windows.Forms.GroupBox();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.txtAddress = new System.Windows.Forms.TextBox();
            this.lblAddress = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.lblPhone = new System.Windows.Forms.Label();
            this.txtFullName = new System.Windows.Forms.TextBox();
            this.lblFullName = new System.Windows.Forms.Label();
            this.lblHint = new System.Windows.Forms.Label();
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblCount = new System.Windows.Forms.Label();
            this.dgvCustomers = new System.Windows.Forms.DataGridView();
            this.colFullName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPhone = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEmail = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblDevicesTitle = new System.Windows.Forms.Label();
            this.dgvCustomerDevices = new System.Windows.Forms.DataGridView();
            this.colDevType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDevBrand = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDevModel = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.errCustomer = new System.Windows.Forms.ErrorProvider(this.components);
            this.tipCustomer = new System.Windows.Forms.ToolTip(this.components);
            this.grpCustomer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCustomers)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCustomerDevices)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errCustomer)).BeginInit();
            this.SuspendLayout();
            //
            // [BÖLÜM: Designer > Müşteri bilgileri grubu (grpCustomer ve alanları)]
            //
            this.grpCustomer.Controls.Add(this.btnClear);
            this.grpCustomer.Controls.Add(this.btnDelete);
            this.grpCustomer.Controls.Add(this.btnUpdate);
            this.grpCustomer.Controls.Add(this.btnAdd);
            this.grpCustomer.Controls.Add(this.txtAddress);
            this.grpCustomer.Controls.Add(this.lblAddress);
            this.grpCustomer.Controls.Add(this.txtEmail);
            this.grpCustomer.Controls.Add(this.lblEmail);
            this.grpCustomer.Controls.Add(this.txtPhone);
            this.grpCustomer.Controls.Add(this.lblPhone);
            this.grpCustomer.Controls.Add(this.txtFullName);
            this.grpCustomer.Controls.Add(this.lblFullName);
            this.grpCustomer.Location = new System.Drawing.Point(24, 12);
            this.grpCustomer.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.grpCustomer.Name = "grpCustomer";
            this.grpCustomer.Size = new System.Drawing.Size(340, 362);
            this.grpCustomer.TabIndex = 0;
            this.grpCustomer.TabStop = false;
            this.grpCustomer.Text = "Customer Details";
            //
            // lblFullName
            //
            this.lblFullName.AutoSize = true;
            this.lblFullName.Location = new System.Drawing.Point(16, 32);
            this.lblFullName.Name = "lblFullName";
            this.lblFullName.Size = new System.Drawing.Size(76, 17);
            this.lblFullName.TabIndex = 0;
            this.lblFullName.Text = "Full Name *";
            //
            // txtFullName
            //
            this.txtFullName.Location = new System.Drawing.Point(16, 52);
            this.txtFullName.MaxLength = 100;
            this.txtFullName.Name = "txtFullName";
            this.txtFullName.Size = new System.Drawing.Size(294, 25);
            this.txtFullName.TabIndex = 1;
            //
            // lblPhone
            //
            this.lblPhone.AutoSize = true;
            this.lblPhone.Location = new System.Drawing.Point(16, 88);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.Size = new System.Drawing.Size(53, 17);
            this.lblPhone.TabIndex = 2;
            this.lblPhone.Text = "Phone *";
            //
            // txtPhone
            //
            this.txtPhone.Location = new System.Drawing.Point(16, 108);
            this.txtPhone.MaxLength = 20;
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.PlaceholderText = "05xx xxx xx xx";
            this.txtPhone.Size = new System.Drawing.Size(294, 25);
            this.txtPhone.TabIndex = 3;
            //
            // lblEmail
            //
            this.lblEmail.AutoSize = true;
            this.lblEmail.Location = new System.Drawing.Point(16, 144);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(39, 17);
            this.lblEmail.TabIndex = 4;
            this.lblEmail.Text = "Email";
            //
            // txtEmail
            //
            this.txtEmail.Location = new System.Drawing.Point(16, 164);
            this.txtEmail.MaxLength = 100;
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.PlaceholderText = "name@example.com";
            this.txtEmail.Size = new System.Drawing.Size(294, 25);
            this.txtEmail.TabIndex = 5;
            //
            // lblAddress
            //
            this.lblAddress.AutoSize = true;
            this.lblAddress.Location = new System.Drawing.Point(16, 200);
            this.lblAddress.Name = "lblAddress";
            this.lblAddress.Size = new System.Drawing.Size(56, 17);
            this.lblAddress.TabIndex = 6;
            this.lblAddress.Text = "Address";
            //
            // txtAddress
            //
            this.txtAddress.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txtAddress.Location = new System.Drawing.Point(16, 220);
            this.txtAddress.MaxLength = 250;
            this.txtAddress.Multiline = true;
            this.txtAddress.Name = "txtAddress";
            this.txtAddress.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtAddress.Size = new System.Drawing.Size(294, 70);
            this.txtAddress.TabIndex = 7;
            //
            // btnAdd
            //
            this.btnAdd.Location = new System.Drawing.Point(16, 308);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(70, 38);
            this.btnAdd.TabIndex = 8;
            this.btnAdd.Text = "Add";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            //
            // btnUpdate
            //
            this.btnUpdate.Location = new System.Drawing.Point(91, 308);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(80, 38);
            this.btnUpdate.TabIndex = 9;
            this.btnUpdate.Text = "Update";
            this.btnUpdate.UseVisualStyleBackColor = true;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            //
            // btnDelete
            //
            this.btnDelete.Location = new System.Drawing.Point(176, 308);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(70, 38);
            this.btnDelete.TabIndex = 10;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            //
            // btnClear
            //
            this.btnClear.Location = new System.Drawing.Point(251, 308);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(59, 38);
            this.btnClear.TabIndex = 11;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            //
            // lblHint
            //
            this.lblHint.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblHint.Location = new System.Drawing.Point(24, 386);
            this.lblHint.Name = "lblHint";
            this.lblHint.Size = new System.Drawing.Size(340, 60);
            this.lblHint.TabIndex = 1;
            this.lblHint.Text = "Select a customer in the list to edit it. Fields marked with * are required.";
            //
            // [BÖLÜM: Designer > Arama alanı ve kayıt sayısı]
            //
            this.lblSearch.AutoSize = true;
            this.lblSearch.Location = new System.Drawing.Point(384, 18);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(48, 17);
            this.lblSearch.TabIndex = 2;
            this.lblSearch.Text = "Search";
            //
            // txtSearch
            //
            this.txtSearch.Location = new System.Drawing.Point(384, 40);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.PlaceholderText = "Name, phone or email...";
            this.txtSearch.Size = new System.Drawing.Size(380, 25);
            this.txtSearch.TabIndex = 3;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            //
            // lblCount
            //
            this.lblCount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblCount.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblCount.Location = new System.Drawing.Point(784, 42);
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new System.Drawing.Size(260, 22);
            this.lblCount.TabIndex = 4;
            this.lblCount.Text = "0 customer(s)";
            this.lblCount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // [BÖLÜM: Designer > Müşteri listesi (dgvCustomers ve sütunları)]
            //
            this.dgvCustomers.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvCustomers.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colFullName,
            this.colPhone,
            this.colEmail});
            this.dgvCustomers.Location = new System.Drawing.Point(384, 76);
            this.dgvCustomers.Name = "dgvCustomers";
            this.dgvCustomers.Size = new System.Drawing.Size(660, 368);
            this.dgvCustomers.TabIndex = 5;
            this.dgvCustomers.SelectionChanged += new System.EventHandler(this.dgvCustomers_SelectionChanged);
            //
            // colFullName
            //
            this.colFullName.DataPropertyName = "FullName";
            this.colFullName.FillWeight = 130F;
            this.colFullName.HeaderText = "Full Name";
            this.colFullName.Name = "colFullName";
            //
            // colPhone
            //
            this.colPhone.DataPropertyName = "Phone";
            this.colPhone.FillWeight = 90F;
            this.colPhone.HeaderText = "Phone";
            this.colPhone.Name = "colPhone";
            //
            // colEmail
            //
            this.colEmail.DataPropertyName = "Email";
            this.colEmail.FillWeight = 130F;
            this.colEmail.HeaderText = "Email";
            this.colEmail.Name = "colEmail";
            //
            // [BÖLÜM: Designer > Seçili müşterinin cihazları (alt liste)]
            //
            this.lblDevicesTitle.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblDevicesTitle.AutoSize = true;
            this.lblDevicesTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F);
            this.lblDevicesTitle.Location = new System.Drawing.Point(384, 456);
            this.lblDevicesTitle.Name = "lblDevicesTitle";
            this.lblDevicesTitle.Size = new System.Drawing.Size(207, 17);
            this.lblDevicesTitle.TabIndex = 6;
            this.lblDevicesTitle.Text = "Devices of the selected customer";
            //
            // dgvCustomerDevices
            //
            this.dgvCustomerDevices.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvCustomerDevices.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colDevType,
            this.colDevBrand,
            this.colDevModel});
            this.dgvCustomerDevices.Location = new System.Drawing.Point(384, 480);
            this.dgvCustomerDevices.Name = "dgvCustomerDevices";
            this.dgvCustomerDevices.Size = new System.Drawing.Size(660, 189);
            this.dgvCustomerDevices.TabIndex = 7;
            this.dgvCustomerDevices.TabStop = false;
            //
            // colDevType
            //
            this.colDevType.DataPropertyName = "DeviceType";
            this.colDevType.FillWeight = 80F;
            this.colDevType.HeaderText = "Type";
            this.colDevType.Name = "colDevType";
            //
            // colDevBrand
            //
            this.colDevBrand.DataPropertyName = "Brand";
            this.colDevBrand.HeaderText = "Brand";
            this.colDevBrand.Name = "colDevBrand";
            //
            // colDevModel
            //
            this.colDevModel.DataPropertyName = "Model";
            this.colDevModel.FillWeight = 120F;
            this.colDevModel.HeaderText = "Model";
            this.colDevModel.Name = "colDevModel";
            //
            // [BÖLÜM: Designer > Bileşenler (hata sağlayıcı)]
            //
            this.errCustomer.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.errCustomer.ContainerControl = this;
            //
            // [BÖLÜM: Designer > Form ayarları]
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(232, 237, 242);
            this.ClientSize = new System.Drawing.Size(1060, 685);
            this.Controls.Add(this.dgvCustomerDevices);
            this.Controls.Add(this.lblDevicesTitle);
            this.Controls.Add(this.dgvCustomers);
            this.Controls.Add(this.lblCount);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.lblSearch);
            this.Controls.Add(this.lblHint);
            this.Controls.Add(this.grpCustomer);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.MinimumSize = new System.Drawing.Size(900, 560);
            this.Name = "CustomerForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Customers";
            this.Load += new System.EventHandler(this.CustomerForm_Load);
            this.grpCustomer.ResumeLayout(false);
            this.grpCustomer.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCustomers)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCustomerDevices)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errCustomer)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        // [BÖLÜM: Designer > Kontrol alanları]
        private System.Windows.Forms.GroupBox grpCustomer;
        private System.Windows.Forms.Label lblFullName;
        private System.Windows.Forms.TextBox txtFullName;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblAddress;
        private System.Windows.Forms.TextBox txtAddress;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Label lblHint;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.DataGridView dgvCustomers;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFullName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPhone;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEmail;
        private System.Windows.Forms.Label lblDevicesTitle;
        private System.Windows.Forms.DataGridView dgvCustomerDevices;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDevType;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDevBrand;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDevModel;
        private System.Windows.Forms.ErrorProvider errCustomer;
        private System.Windows.Forms.ToolTip tipCustomer;
    }
}
