// [DOSYA: ReportsForm.Designer.cs] [KATMAN: Forms (Arayüz)]
// [AÇIKLAMA: Raporlar ekranının Designer kodu - tarih aralığı, 3 rapor tipi, Generate/Export butonları, rapor tablosu ve özet metni]

#nullable disable

namespace TeknikServisOtomasyonu.Forms
{
    // [BÖLÜM: Forms > ReportsForm (Designer kısmı)]
    // [AMAÇ: ReportsForm sınıfının Visual Studio Designer tarafından yönetilen partial yarısı]
    // [İÇERİK: Kontrol alanları, Dispose ve InitializeComponent; olay/iş mantığı ReportsForm.cs dosyasındadır]
    partial class ReportsForm
    {
        // [BÖLÜM: Forms > ReportsForm (Designer) > Bileşen kabı]
        // [AMAÇ: ToolTip bileşeninin yaşam döngüsünü yönetir]
        // [İÇERİK: Dispose sırasında serbest bırakılır]
        private System.ComponentModel.IContainer components = null;

        // [BÖLÜM: Forms > ReportsForm (Designer) > Dispose]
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

        // [BÖLÜM: Forms > ReportsForm (Designer) > InitializeComponent]
        // [AMAÇ: Formdaki tüm kontrolleri oluşturur, konum/boyut/font ve olay bağlantılarını ayarlar]
        // [İÇERİK: Üstte seçenek şeridi (tarih aralığı + rapor tipi + butonlar), altta rapor kartı (başlık, tablo, özet)]
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.grpRange = new System.Windows.Forms.GroupBox();
            this.lblFrom = new System.Windows.Forms.Label();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.lblTo = new System.Windows.Forms.Label();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            this.grpReportType = new System.Windows.Forms.GroupBox();
            this.rdoTicketList = new System.Windows.Forms.RadioButton();
            this.rdoRevenue = new System.Windows.Forms.RadioButton();
            this.rdoStatus = new System.Windows.Forms.RadioButton();
            this.btnGenerate = new System.Windows.Forms.Button();
            this.btnExportPdf = new System.Windows.Forms.Button();
            this.btnExportExcel = new System.Windows.Forms.Button();
            this.pnlReport = new System.Windows.Forms.Panel();
            this.dgvReport = new System.Windows.Forms.DataGridView();
            this.lblSummary = new System.Windows.Forms.Label();
            this.lblReportTitle = new System.Windows.Forms.Label();
            this.tipReport = new System.Windows.Forms.ToolTip(this.components);
            this.grpRange.SuspendLayout();
            this.grpReportType.SuspendLayout();
            this.pnlReport.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReport)).BeginInit();
            this.SuspendLayout();
            //
            // [BÖLÜM: Designer > Tarih aralığı (GroupBox + DateTimePicker)]
            //
            this.grpRange.Controls.Add(this.lblFrom);
            this.grpRange.Controls.Add(this.dtpFrom);
            this.grpRange.Controls.Add(this.lblTo);
            this.grpRange.Controls.Add(this.dtpTo);
            this.grpRange.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.grpRange.Location = new System.Drawing.Point(24, 12);
            this.grpRange.Name = "grpRange";
            this.grpRange.Size = new System.Drawing.Size(290, 84);
            this.grpRange.TabIndex = 0;
            this.grpRange.TabStop = false;
            this.grpRange.Text = "Date range";
            //
            // lblFrom
            //
            this.lblFrom.AutoSize = true;
            this.lblFrom.Location = new System.Drawing.Point(14, 26);
            this.lblFrom.Name = "lblFrom";
            this.lblFrom.Size = new System.Drawing.Size(38, 17);
            this.lblFrom.TabIndex = 0;
            this.lblFrom.Text = "From";
            //
            // dtpFrom
            //
            this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFrom.Location = new System.Drawing.Point(14, 46);
            this.dtpFrom.Name = "dtpFrom";
            this.dtpFrom.Size = new System.Drawing.Size(124, 25);
            this.dtpFrom.TabIndex = 1;
            //
            // lblTo
            //
            this.lblTo.AutoSize = true;
            this.lblTo.Location = new System.Drawing.Point(150, 26);
            this.lblTo.Name = "lblTo";
            this.lblTo.Size = new System.Drawing.Size(22, 17);
            this.lblTo.TabIndex = 2;
            this.lblTo.Text = "To";
            //
            // dtpTo
            //
            this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpTo.Location = new System.Drawing.Point(150, 46);
            this.dtpTo.Name = "dtpTo";
            this.dtpTo.Size = new System.Drawing.Size(124, 25);
            this.dtpTo.TabIndex = 3;
            //
            // [BÖLÜM: Designer > Rapor tipi (GroupBox + 3 RadioButton)]
            //
            this.grpReportType.Controls.Add(this.rdoTicketList);
            this.grpReportType.Controls.Add(this.rdoRevenue);
            this.grpReportType.Controls.Add(this.rdoStatus);
            this.grpReportType.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.grpReportType.Location = new System.Drawing.Point(328, 12);
            this.grpReportType.Name = "grpReportType";
            this.grpReportType.Size = new System.Drawing.Size(400, 84);
            this.grpReportType.TabIndex = 1;
            this.grpReportType.TabStop = false;
            this.grpReportType.Text = "Report type";
            //
            // rdoTicketList
            //
            this.rdoTicketList.AutoSize = true;
            this.rdoTicketList.Checked = true;
            this.rdoTicketList.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rdoTicketList.Location = new System.Drawing.Point(14, 40);
            this.rdoTicketList.Name = "rdoTicketList";
            this.rdoTicketList.Size = new System.Drawing.Size(83, 21);
            this.rdoTicketList.TabIndex = 0;
            this.rdoTicketList.TabStop = true;
            this.rdoTicketList.Text = "Ticket List";
            this.rdoTicketList.UseVisualStyleBackColor = true;
            this.rdoTicketList.CheckedChanged += new System.EventHandler(this.rdoReportType_CheckedChanged);
            //
            // rdoRevenue
            //
            this.rdoRevenue.AutoSize = true;
            this.rdoRevenue.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rdoRevenue.Location = new System.Drawing.Point(122, 40);
            this.rdoRevenue.Name = "rdoRevenue";
            this.rdoRevenue.Size = new System.Drawing.Size(128, 21);
            this.rdoRevenue.TabIndex = 1;
            this.rdoRevenue.Text = "Revenue by Month";
            this.rdoRevenue.UseVisualStyleBackColor = true;
            this.rdoRevenue.CheckedChanged += new System.EventHandler(this.rdoReportType_CheckedChanged);
            //
            // rdoStatus
            //
            this.rdoStatus.AutoSize = true;
            this.rdoStatus.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rdoStatus.Location = new System.Drawing.Point(262, 40);
            this.rdoStatus.Name = "rdoStatus";
            this.rdoStatus.Size = new System.Drawing.Size(110, 21);
            this.rdoStatus.TabIndex = 2;
            this.rdoStatus.Text = "Status Summary";
            this.rdoStatus.UseVisualStyleBackColor = true;
            this.rdoStatus.CheckedChanged += new System.EventHandler(this.rdoReportType_CheckedChanged);
            //
            // [BÖLÜM: Designer > İşlem butonları (Generate / PDF / Excel)]
            //
            this.btnGenerate.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F);
            this.btnGenerate.Location = new System.Drawing.Point(744, 40);
            this.btnGenerate.Name = "btnGenerate";
            this.btnGenerate.Size = new System.Drawing.Size(92, 38);
            this.btnGenerate.TabIndex = 2;
            this.btnGenerate.Text = "Generate";
            this.btnGenerate.UseVisualStyleBackColor = true;
            this.btnGenerate.Click += new System.EventHandler(this.btnGenerate_Click);
            //
            // btnExportPdf
            //
            this.btnExportPdf.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F);
            this.btnExportPdf.Location = new System.Drawing.Point(844, 40);
            this.btnExportPdf.Name = "btnExportPdf";
            this.btnExportPdf.Size = new System.Drawing.Size(92, 38);
            this.btnExportPdf.TabIndex = 3;
            this.btnExportPdf.Text = "Export PDF";
            this.btnExportPdf.UseVisualStyleBackColor = true;
            this.btnExportPdf.Click += new System.EventHandler(this.btnExportPdf_Click);
            //
            // btnExportExcel
            //
            this.btnExportExcel.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F);
            this.btnExportExcel.Location = new System.Drawing.Point(944, 40);
            this.btnExportExcel.Name = "btnExportExcel";
            this.btnExportExcel.Size = new System.Drawing.Size(92, 38);
            this.btnExportExcel.TabIndex = 4;
            this.btnExportExcel.Text = "Export Excel";
            this.btnExportExcel.UseVisualStyleBackColor = true;
            this.btnExportExcel.Click += new System.EventHandler(this.btnExportExcel_Click);
            //
            // [BÖLÜM: Designer > Rapor kartı (başlık + tablo + özet)]
            //
            this.pnlReport.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlReport.Controls.Add(this.dgvReport);
            this.pnlReport.Controls.Add(this.lblSummary);
            this.pnlReport.Controls.Add(this.lblReportTitle);
            this.pnlReport.Location = new System.Drawing.Point(24, 112);
            this.pnlReport.Name = "pnlReport";
            this.pnlReport.Padding = new System.Windows.Forms.Padding(18, 12, 18, 12);
            this.pnlReport.Size = new System.Drawing.Size(1012, 540);
            this.pnlReport.TabIndex = 5;
            //
            // lblReportTitle
            //
            this.lblReportTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblReportTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 11F);
            this.lblReportTitle.Location = new System.Drawing.Point(18, 12);
            this.lblReportTitle.Name = "lblReportTitle";
            this.lblReportTitle.Size = new System.Drawing.Size(976, 36);
            this.lblReportTitle.TabIndex = 0;
            this.lblReportTitle.Text = "Report";
            this.lblReportTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblSummary
            //
            this.lblSummary.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblSummary.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.lblSummary.Location = new System.Drawing.Point(18, 492);
            this.lblSummary.Name = "lblSummary";
            this.lblSummary.Size = new System.Drawing.Size(976, 36);
            this.lblSummary.TabIndex = 2;
            this.lblSummary.Text = "Summary";
            this.lblSummary.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // dgvReport
            //
            this.dgvReport.AllowUserToAddRows = false;
            this.dgvReport.AllowUserToDeleteRows = false;
            this.dgvReport.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvReport.Location = new System.Drawing.Point(18, 48);
            this.dgvReport.Name = "dgvReport";
            this.dgvReport.ReadOnly = true;
            this.dgvReport.RowHeadersVisible = false;
            this.dgvReport.Size = new System.Drawing.Size(976, 444);
            this.dgvReport.TabIndex = 1;
            this.dgvReport.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvReport_CellFormatting);
            this.dgvReport.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.dgvReport_DataBindingComplete);
            //
            // [BÖLÜM: Designer > Form ayarları]
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(232, 237, 242);
            this.ClientSize = new System.Drawing.Size(1060, 675);
            this.Controls.Add(this.pnlReport);
            this.Controls.Add(this.btnExportExcel);
            this.Controls.Add(this.btnExportPdf);
            this.Controls.Add(this.btnGenerate);
            this.Controls.Add(this.grpReportType);
            this.Controls.Add(this.grpRange);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.MinimumSize = new System.Drawing.Size(1060, 560);
            this.Name = "ReportsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Reports";
            this.Load += new System.EventHandler(this.ReportsForm_Load);
            this.grpRange.ResumeLayout(false);
            this.grpRange.PerformLayout();
            this.grpReportType.ResumeLayout(false);
            this.grpReportType.PerformLayout();
            this.pnlReport.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvReport)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        // [BÖLÜM: Forms > ReportsForm (Designer) > Kontrol alanları]
        // [AMAÇ: Designer'ın oluşturduğu kontrollerin alan tanımları]
        // [İÇERİK: Tarih aralığı, rapor tipi, butonlar, rapor kartı ve ToolTip]
        private System.Windows.Forms.GroupBox grpRange;
        private System.Windows.Forms.Label lblFrom;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.Label lblTo;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private System.Windows.Forms.GroupBox grpReportType;
        private System.Windows.Forms.RadioButton rdoTicketList;
        private System.Windows.Forms.RadioButton rdoRevenue;
        private System.Windows.Forms.RadioButton rdoStatus;
        private System.Windows.Forms.Button btnGenerate;
        private System.Windows.Forms.Button btnExportPdf;
        private System.Windows.Forms.Button btnExportExcel;
        private System.Windows.Forms.Panel pnlReport;
        private System.Windows.Forms.Label lblReportTitle;
        private System.Windows.Forms.DataGridView dgvReport;
        private System.Windows.Forms.Label lblSummary;
        private System.Windows.Forms.ToolTip tipReport;
    }
}
