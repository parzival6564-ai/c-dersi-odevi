// [DOSYA: PartsForm.Designer.cs] [KATMAN: Forms (Arayüz)]
// [AÇIKLAMA: Parça ve stok ekranının Designer kodu - parça bilgileri, stok ekleme, düşük stok uyarısı ve parça listesi]

#nullable disable

namespace TeknikServisOtomasyonu.Forms
{
    // [BÖLÜM: Forms > PartsForm (Designer kısmı)]
    // [AMAÇ: PartsForm sınıfının Visual Studio Designer tarafından yönetilen partial yarısı]
    // [İÇERİK: Kontrol alanları, Dispose ve InitializeComponent; olay/iş mantığı PartsForm.cs dosyasındadır]
    partial class PartsForm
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
            this.grpPart = new System.Windows.Forms.GroupBox();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.nudPrice = new System.Windows.Forms.NumericUpDown();
            this.lblPrice = new System.Windows.Forms.Label();
            this.nudMinStock = new System.Windows.Forms.NumericUpDown();
            this.lblMinStock = new System.Windows.Forms.Label();
            this.nudStock = new System.Windows.Forms.NumericUpDown();
            this.lblStock = new System.Windows.Forms.Label();
            this.txtCode = new System.Windows.Forms.TextBox();
            this.lblCode = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblName = new System.Windows.Forms.Label();
            this.grpRestock = new System.Windows.Forms.GroupBox();
            this.btnRestock = new System.Windows.Forms.Button();
            this.nudRestock = new System.Windows.Forms.NumericUpDown();
            this.lblRestockQty = new System.Windows.Forms.Label();
            this.lblLowStockWarning = new System.Windows.Forms.Label();
            this.lblReadOnlyInfo = new System.Windows.Forms.Label();
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.chkLowStockOnly = new System.Windows.Forms.CheckBox();
            this.lblCount = new System.Windows.Forms.Label();
            this.dgvParts = new System.Windows.Forms.DataGridView();
            this.colCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStock = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMinStock = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colState = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.errPart = new System.Windows.Forms.ErrorProvider(this.components);
            this.tipPart = new System.Windows.Forms.ToolTip(this.components);
            this.grpPart.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPrice)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMinStock)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudStock)).BeginInit();
            this.grpRestock.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudRestock)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvParts)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errPart)).BeginInit();
            this.SuspendLayout();
            //
            // [BÖLÜM: Designer > Parça bilgileri grubu (grpPart ve alanları)]
            //
            this.grpPart.Controls.Add(this.btnClear);
            this.grpPart.Controls.Add(this.btnDelete);
            this.grpPart.Controls.Add(this.btnUpdate);
            this.grpPart.Controls.Add(this.btnAdd);
            this.grpPart.Controls.Add(this.nudPrice);
            this.grpPart.Controls.Add(this.lblPrice);
            this.grpPart.Controls.Add(this.nudMinStock);
            this.grpPart.Controls.Add(this.lblMinStock);
            this.grpPart.Controls.Add(this.nudStock);
            this.grpPart.Controls.Add(this.lblStock);
            this.grpPart.Controls.Add(this.txtCode);
            this.grpPart.Controls.Add(this.lblCode);
            this.grpPart.Controls.Add(this.txtName);
            this.grpPart.Controls.Add(this.lblName);
            this.grpPart.Location = new System.Drawing.Point(16, 12);
            this.grpPart.Name = "grpPart";
            this.grpPart.Size = new System.Drawing.Size(340, 262);
            this.grpPart.TabIndex = 0;
            this.grpPart.TabStop = false;
            this.grpPart.Text = "Part Details";
            //
            // lblName
            //
            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(16, 30);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(77, 17);
            this.lblName.TabIndex = 0;
            this.lblName.Text = "Part Name *";
            //
            // txtName
            //
            this.txtName.Location = new System.Drawing.Point(16, 50);
            this.txtName.MaxLength = 100;
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(294, 25);
            this.txtName.TabIndex = 1;
            //
            // lblCode
            //
            this.lblCode.AutoSize = true;
            this.lblCode.Location = new System.Drawing.Point(16, 86);
            this.lblCode.Name = "lblCode";
            this.lblCode.Size = new System.Drawing.Size(74, 17);
            this.lblCode.TabIndex = 2;
            this.lblCode.Text = "Part Code *";
            //
            // txtCode
            //
            this.txtCode.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtCode.Location = new System.Drawing.Point(16, 106);
            this.txtCode.MaxLength = 50;
            this.txtCode.Name = "txtCode";
            this.txtCode.PlaceholderText = "e.g. SSD-512-NVME";
            this.txtCode.Size = new System.Drawing.Size(294, 25);
            this.txtCode.TabIndex = 3;
            //
            // lblStock
            //
            this.lblStock.AutoSize = true;
            this.lblStock.Location = new System.Drawing.Point(16, 142);
            this.lblStock.Name = "lblStock";
            this.lblStock.Size = new System.Drawing.Size(40, 17);
            this.lblStock.TabIndex = 4;
            this.lblStock.Text = "Stock";
            //
            // nudStock
            //
            this.nudStock.Location = new System.Drawing.Point(16, 162);
            this.nudStock.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            this.nudStock.Name = "nudStock";
            this.nudStock.Size = new System.Drawing.Size(86, 25);
            this.nudStock.TabIndex = 5;
            this.nudStock.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            //
            // lblMinStock
            //
            this.lblMinStock.AutoSize = true;
            this.lblMinStock.Location = new System.Drawing.Point(112, 142);
            this.lblMinStock.Name = "lblMinStock";
            this.lblMinStock.Size = new System.Drawing.Size(67, 17);
            this.lblMinStock.TabIndex = 6;
            this.lblMinStock.Text = "Min. Stock";
            //
            // nudMinStock
            //
            this.nudMinStock.Location = new System.Drawing.Point(112, 162);
            this.nudMinStock.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            this.nudMinStock.Name = "nudMinStock";
            this.nudMinStock.Size = new System.Drawing.Size(86, 25);
            this.nudMinStock.TabIndex = 7;
            this.nudMinStock.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            //
            // lblPrice
            //
            this.lblPrice.AutoSize = true;
            this.lblPrice.Location = new System.Drawing.Point(208, 142);
            this.lblPrice.Name = "lblPrice";
            this.lblPrice.Size = new System.Drawing.Size(96, 17);
            this.lblPrice.TabIndex = 8;
            this.lblPrice.Text = "Unit Price (₺) *";
            //
            // nudPrice
            //
            this.nudPrice.DecimalPlaces = 2;
            this.nudPrice.Location = new System.Drawing.Point(208, 162);
            this.nudPrice.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            this.nudPrice.Name = "nudPrice";
            this.nudPrice.Size = new System.Drawing.Size(102, 25);
            this.nudPrice.TabIndex = 9;
            this.nudPrice.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.nudPrice.ThousandsSeparator = true;
            //
            // btnAdd
            //
            this.btnAdd.Location = new System.Drawing.Point(16, 208);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(70, 36);
            this.btnAdd.TabIndex = 10;
            this.btnAdd.Text = "Add";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            //
            // btnUpdate
            //
            this.btnUpdate.Location = new System.Drawing.Point(91, 208);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(80, 36);
            this.btnUpdate.TabIndex = 11;
            this.btnUpdate.Text = "Update";
            this.btnUpdate.UseVisualStyleBackColor = true;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            //
            // btnDelete
            //
            this.btnDelete.Location = new System.Drawing.Point(176, 208);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(70, 36);
            this.btnDelete.TabIndex = 12;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            //
            // btnClear
            //
            this.btnClear.Location = new System.Drawing.Point(251, 208);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(70, 36);
            this.btnClear.TabIndex = 13;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            //
            // [BÖLÜM: Designer > Stok ekleme grubu (grpRestock)]
            //
            this.grpRestock.Controls.Add(this.btnRestock);
            this.grpRestock.Controls.Add(this.nudRestock);
            this.grpRestock.Controls.Add(this.lblRestockQty);
            this.grpRestock.Location = new System.Drawing.Point(16, 284);
            this.grpRestock.Name = "grpRestock";
            this.grpRestock.Size = new System.Drawing.Size(340, 100);
            this.grpRestock.TabIndex = 1;
            this.grpRestock.TabStop = false;
            this.grpRestock.Text = "Restock Selected Part";
            //
            // lblRestockQty
            //
            this.lblRestockQty.AutoSize = true;
            this.lblRestockQty.Location = new System.Drawing.Point(16, 30);
            this.lblRestockQty.Name = "lblRestockQty";
            this.lblRestockQty.Size = new System.Drawing.Size(100, 17);
            this.lblRestockQty.TabIndex = 0;
            this.lblRestockQty.Text = "Quantity to add";
            //
            // nudRestock
            //
            this.nudRestock.Location = new System.Drawing.Point(16, 54);
            this.nudRestock.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            this.nudRestock.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudRestock.Name = "nudRestock";
            this.nudRestock.Size = new System.Drawing.Size(100, 25);
            this.nudRestock.TabIndex = 1;
            this.nudRestock.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.nudRestock.Value = new decimal(new int[] { 10, 0, 0, 0 });
            //
            // btnRestock
            //
            this.btnRestock.Location = new System.Drawing.Point(126, 49);
            this.btnRestock.Name = "btnRestock";
            this.btnRestock.Size = new System.Drawing.Size(195, 36);
            this.btnRestock.TabIndex = 2;
            this.btnRestock.Text = "Add to Stock";
            this.btnRestock.UseVisualStyleBackColor = true;
            this.btnRestock.Click += new System.EventHandler(this.btnRestock_Click);
            //
            // [BÖLÜM: Designer > Uyarı ve bilgi etiketleri]
            //
            this.lblLowStockWarning.BackColor = System.Drawing.Color.FromArgb(255, 247, 230);
            this.lblLowStockWarning.ForeColor = System.Drawing.Color.FromArgb(146, 90, 0);
            this.lblLowStockWarning.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblLowStockWarning.Location = new System.Drawing.Point(16, 396);
            this.lblLowStockWarning.Name = "lblLowStockWarning";
            this.lblLowStockWarning.Padding = new System.Windows.Forms.Padding(10);
            this.lblLowStockWarning.Size = new System.Drawing.Size(340, 120);
            this.lblLowStockWarning.TabIndex = 2;
            this.lblLowStockWarning.Text = "Stock warning";
            //
            // lblReadOnlyInfo
            //
            this.lblReadOnlyInfo.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblReadOnlyInfo.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblReadOnlyInfo.Location = new System.Drawing.Point(16, 556);
            this.lblReadOnlyInfo.Name = "lblReadOnlyInfo";
            this.lblReadOnlyInfo.Size = new System.Drawing.Size(340, 44);
            this.lblReadOnlyInfo.TabIndex = 3;
            this.lblReadOnlyInfo.Text = "Read-only view: only administrators can change parts and stock.";
            this.lblReadOnlyInfo.Visible = false;
            //
            // [BÖLÜM: Designer > Arama, düşük stok filtresi ve kayıt sayısı]
            //
            this.lblSearch.AutoSize = true;
            this.lblSearch.Location = new System.Drawing.Point(372, 18);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(48, 17);
            this.lblSearch.TabIndex = 4;
            this.lblSearch.Text = "Search";
            //
            // txtSearch
            //
            this.txtSearch.Location = new System.Drawing.Point(372, 40);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.PlaceholderText = "Part name or code...";
            this.txtSearch.Size = new System.Drawing.Size(300, 25);
            this.txtSearch.TabIndex = 5;
            this.txtSearch.TextChanged += new System.EventHandler(this.Filter_Changed);
            //
            // chkLowStockOnly
            //
            this.chkLowStockOnly.AutoSize = true;
            this.chkLowStockOnly.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkLowStockOnly.Location = new System.Drawing.Point(690, 42);
            this.chkLowStockOnly.Name = "chkLowStockOnly";
            this.chkLowStockOnly.Size = new System.Drawing.Size(115, 21);
            this.chkLowStockOnly.TabIndex = 6;
            this.chkLowStockOnly.Text = "Low stock only";
            this.chkLowStockOnly.UseVisualStyleBackColor = true;
            this.chkLowStockOnly.CheckedChanged += new System.EventHandler(this.Filter_Changed);
            //
            // lblCount
            //
            this.lblCount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblCount.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblCount.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblCount.Location = new System.Drawing.Point(824, 42);
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new System.Drawing.Size(220, 22);
            this.lblCount.TabIndex = 7;
            this.lblCount.Text = "0 part(s)";
            this.lblCount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // [BÖLÜM: Designer > Parça listesi (dgvParts ve sütunları)]
            //
            this.dgvParts.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvParts.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colCode,
            this.colName,
            this.colStock,
            this.colMinStock,
            this.colPrice,
            this.colState});
            this.dgvParts.Location = new System.Drawing.Point(372, 76);
            this.dgvParts.Name = "dgvParts";
            this.dgvParts.Size = new System.Drawing.Size(672, 593);
            this.dgvParts.TabIndex = 8;
            this.dgvParts.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvParts_CellFormatting);
            this.dgvParts.SelectionChanged += new System.EventHandler(this.dgvParts_SelectionChanged);
            //
            // colCode
            //
            this.colCode.DataPropertyName = "PartCode";
            this.colCode.FillWeight = 110F;
            this.colCode.HeaderText = "Part Code";
            this.colCode.Name = "colCode";
            //
            // colName
            //
            this.colName.DataPropertyName = "Name";
            this.colName.FillWeight = 170F;
            this.colName.HeaderText = "Part Name";
            this.colName.Name = "colName";
            //
            // colStock
            //
            this.colStock.DataPropertyName = "StockQuantity";
            this.colStock.FillWeight = 55F;
            this.colStock.HeaderText = "Stock";
            this.colStock.Name = "colStock";
            //
            // colMinStock
            //
            this.colMinStock.DataPropertyName = "MinStock";
            this.colMinStock.FillWeight = 55F;
            this.colMinStock.HeaderText = "Min.";
            this.colMinStock.Name = "colMinStock";
            //
            // colPrice
            //
            this.colPrice.DataPropertyName = "UnitPrice";
            this.colPrice.FillWeight = 85F;
            this.colPrice.HeaderText = "Unit Price";
            this.colPrice.Name = "colPrice";
            //
            // colState
            //
            this.colState.DataPropertyName = "IsLowStock";
            this.colState.FillWeight = 70F;
            this.colState.HeaderText = "State";
            this.colState.Name = "colState";
            //
            // [BÖLÜM: Designer > Bileşenler (hata sağlayıcı)]
            //
            this.errPart.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.errPart.ContainerControl = this;
            //
            // [BÖLÜM: Designer > Form ayarları]
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(244, 246, 249);
            this.ClientSize = new System.Drawing.Size(1060, 685);
            this.Controls.Add(this.dgvParts);
            this.Controls.Add(this.lblCount);
            this.Controls.Add(this.chkLowStockOnly);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.lblSearch);
            this.Controls.Add(this.lblReadOnlyInfo);
            this.Controls.Add(this.lblLowStockWarning);
            this.Controls.Add(this.grpRestock);
            this.Controls.Add(this.grpPart);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.MinimumSize = new System.Drawing.Size(900, 560);
            this.Name = "PartsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Parts & Stock";
            this.Load += new System.EventHandler(this.PartsForm_Load);
            this.grpPart.ResumeLayout(false);
            this.grpPart.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPrice)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMinStock)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudStock)).EndInit();
            this.grpRestock.ResumeLayout(false);
            this.grpRestock.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudRestock)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvParts)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errPart)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        // [BÖLÜM: Designer > Kontrol alanları]
        private System.Windows.Forms.GroupBox grpPart;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblCode;
        private System.Windows.Forms.TextBox txtCode;
        private System.Windows.Forms.Label lblStock;
        private System.Windows.Forms.NumericUpDown nudStock;
        private System.Windows.Forms.Label lblMinStock;
        private System.Windows.Forms.NumericUpDown nudMinStock;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.NumericUpDown nudPrice;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.GroupBox grpRestock;
        private System.Windows.Forms.Label lblRestockQty;
        private System.Windows.Forms.NumericUpDown nudRestock;
        private System.Windows.Forms.Button btnRestock;
        private System.Windows.Forms.Label lblLowStockWarning;
        private System.Windows.Forms.Label lblReadOnlyInfo;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.CheckBox chkLowStockOnly;
        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.DataGridView dgvParts;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStock;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMinStock;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn colState;
        private System.Windows.Forms.ErrorProvider errPart;
        private System.Windows.Forms.ToolTip tipPart;
    }
}
