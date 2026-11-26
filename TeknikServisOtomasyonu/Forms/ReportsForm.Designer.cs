// [DOSYA: ReportsForm.Designer.cs] [KATMAN: Forms (Arayüz)]
// [AÇIKLAMA: Raporlar ekranının Designer kodu - tarih aralığı, rapor tipi seçimi, özet kartları, rapor tablosu ve grafik]

#nullable disable

namespace TeknikServisOtomasyonu.Forms
{
    // [BÖLÜM: Forms > ReportsForm (Designer kısmı)]
    // [AMAÇ: ReportsForm sınıfının Visual Studio Designer tarafından yönetilen partial yarısı]
    // [İÇERİK: Kontrol alanları, Dispose ve InitializeComponent; olay/iş mantığı ReportsForm.cs dosyasındadır]
    partial class ReportsForm
    {
        // [BÖLÜM: Designer > Bileşen kabı]
        // [AMAÇ: ToolTip bileşeninin yaşam döngüsünü yönetir]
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
            this.pnlOptions = new System.Windows.Forms.Panel();
            this.btnExportExcel = new System.Windows.Forms.Button();
            this.btnExportPdf = new System.Windows.Forms.Button();
            this.btnGenerate = new System.Windows.Forms.Button();
            this.grpReportType = new System.Windows.Forms.GroupBox();
            this.rdoStatus = new System.Windows.Forms.RadioButton();
            this.rdoTechnician = new System.Windows.Forms.RadioButton();
            this.rdoRevenue = new System.Windows.Forms.RadioButton();
            this.rdoTicketList = new System.Windows.Forms.RadioButton();
            this.grpRange = new System.Windows.Forms.GroupBox();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            this.lblTo = new System.Windows.Forms.Label();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.lblFrom = new System.Windows.Forms.Label();
            this.pnlSummary = new System.Windows.Forms.Panel();
            this.flpSummary = new System.Windows.Forms.FlowLayoutPanel();
            this.lblReportTitle = new System.Windows.Forms.Label();
            this.splReport = new System.Windows.Forms.SplitContainer();
            this.dgvReport = new System.Windows.Forms.DataGridView();
            this.fpReport = new ScottPlot.WinForms.FormsPlot();
            this.tipReport = new System.Windows.Forms.ToolTip(this.components);
            this.pnlOptions.SuspendLayout();
            this.grpReportType.SuspendLayout();
            this.grpRange.SuspendLayout();
            this.pnlSummary.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splReport)).BeginInit();
            this.splReport.Panel1.SuspendLayout();
            this.splReport.Panel2.SuspendLayout();
            this.splReport.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReport)).BeginInit();
            this.SuspendLayout();
            //
            // [BÖLÜM: Designer > Seçenek paneli (tarih aralığı, rapor tipi, işlem butonları)]
            //
            this.pnlOptions.Controls.Add(this.btnExportExcel);
            this.pnlOptions.Controls.Add(this.btnExportPdf);
            this.pnlOptions.Controls.Add(this.btnGenerate);
            this.pnlOptions.Controls.Add(this.grpReportType);
            this.pnlOptions.Controls.Add(this.grpRange);
            this.pnlOptions.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlOptions.Location = new System.Drawing.Point(16, 12);
            this.pnlOptions.Name = "pnlOptions";
            this.pnlOptions.Size = new System.Drawing.Size(1028, 112);
            this.pnlOptions.TabIndex = 0;
            //
            // grpRange
            //
            this.grpRange.Controls.Add(this.dtpTo);
            this.grpRange.Controls.Add(this.lblTo);
            this.grpRange.Controls.Add(this.dtpFrom);
            this.grpRange.Controls.Add(this.lblFrom);
            this.grpRange.Location = new System.Drawing.Point(0, 0);
            this.grpRange.Name = "grpRange";
            this.grpRange.Size = new System.Drawing.Size(300, 104);
            this.grpRange.TabIndex = 0;
            this.grpRange.TabStop = false;
            this.grpRange.Text = "Date Range";
            //
            // lblFrom
            //
            this.lblFrom.AutoSize = true;
            this.lblFrom.Location = new System.Drawing.Point(16, 32);
            this.lblFrom.Name = "lblFrom";
            this.lblFrom.Size = new System.Drawing.Size(39, 17);
            this.lblFrom.TabIndex = 0;
            this.lblFrom.Text = "From";
            //
            // dtpFrom
            //
            this.dtpFrom.CustomFormat = "dd.MM.yyyy";
            this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpFrom.Location = new System.Drawing.Point(64, 28);
            this.dtpFrom.Name = "dtpFrom";
            this.dtpFrom.Size = new System.Drawing.Size(216, 25);
            this.dtpFrom.TabIndex = 1;
            //
            // lblTo
            //
            this.lblTo.AutoSize = true;
            this.lblTo.Location = new System.Drawing.Point(16, 68);
            this.lblTo.Name = "lblTo";
            this.lblTo.Size = new System.Drawing.Size(22, 17);
            this.lblTo.TabIndex = 2;
            this.lblTo.Text = "To";
            //
            // dtpTo
            //
            this.dtpTo.CustomFormat = "dd.MM.yyyy";
            this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTo.Location = new System.Drawing.Point(64, 64);
            this.dtpTo.Name = "dtpTo";
            this.dtpTo.Size = new System.Drawing.Size(216, 25);
            this.dtpTo.TabIndex = 3;
            //
            // [BÖLÜM: Designer > Rapor tipi seçimi (RadioButton grubu)]
            //
            this.grpReportType.Controls.Add(this.rdoStatus);
            this.grpReportType.Controls.Add(this.rdoTechnician);
            this.grpReportType.Controls.Add(this.rdoRevenue);
            this.grpReportType.Controls.Add(this.rdoTicketList);
            this.grpReportType.Location = new System.Drawing.Point(312, 0);
            this.grpReportType.Name = "grpReportType";
            this.grpReportType.Size = new System.Drawing.Size(430, 104);
            this.grpReportType.TabIndex = 1;
            this.grpReportType.TabStop = false;
            this.grpReportType.Text = "Report Type";
            //
            // rdoTicketList
            //
            this.rdoTicketList.AutoSize = true;
            this.rdoTicketList.Checked = true;
            this.rdoTicketList.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rdoTicketList.Location = new System.Drawing.Point(18, 30);
            this.rdoTicketList.Name = "rdoTicketList";
            this.rdoTicketList.Size = new System.Drawing.Size(84, 21);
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
            this.rdoRevenue.Location = new System.Drawing.Point(18, 64);
            this.rdoRevenue.Name = "rdoRevenue";
            this.rdoRevenue.Size = new System.Drawing.Size(132, 21);
            this.rdoRevenue.TabIndex = 1;
            this.rdoRevenue.Text = "Revenue by Month";
            this.rdoRevenue.UseVisualStyleBackColor = true;
            this.rdoRevenue.CheckedChanged += new System.EventHandler(this.rdoReportType_CheckedChanged);
            //
            // rdoTechnician
            //
            this.rdoTechnician.AutoSize = true;
            this.rdoTechnician.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rdoTechnician.Location = new System.Drawing.Point(210, 30);
            this.rdoTechnician.Name = "rdoTechnician";
            this.rdoTechnician.Size = new System.Drawing.Size(170, 21);
            this.rdoTechnician.TabIndex = 2;
            this.rdoTechnician.Text = "Technician Performance";
            this.rdoTechnician.UseVisualStyleBackColor = true;
            this.rdoTechnician.CheckedChanged += new System.EventHandler(this.rdoReportType_CheckedChanged);
            //
            // rdoStatus
            //
            this.rdoStatus.AutoSize = true;
            this.rdoStatus.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rdoStatus.Location = new System.Drawing.Point(210, 64);
            this.rdoStatus.Name = "rdoStatus";
            this.rdoStatus.Size = new System.Drawing.Size(117, 21);
            this.rdoStatus.TabIndex = 3;
            this.rdoStatus.Text = "Status Summary";
            this.rdoStatus.UseVisualStyleBackColor = true;
            this.rdoStatus.CheckedChanged += new System.EventHandler(this.rdoReportType_CheckedChanged);
            //
            // btnGenerate
            //
            this.btnGenerate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnGenerate.Location = new System.Drawing.Point(756, 8);
            this.btnGenerate.Name = "btnGenerate";
            this.btnGenerate.Size = new System.Drawing.Size(272, 42);
            this.btnGenerate.TabIndex = 2;
            this.btnGenerate.Text = "Generate Report";
            this.btnGenerate.UseVisualStyleBackColor = true;
            this.btnGenerate.Click += new System.EventHandler(this.btnGenerate_Click);
            //
            // btnExportPdf
            //
            this.btnExportPdf.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnExportPdf.Location = new System.Drawing.Point(756, 58);
            this.btnExportPdf.Name = "btnExportPdf";
            this.btnExportPdf.Size = new System.Drawing.Size(132, 40);
            this.btnExportPdf.TabIndex = 3;
            this.btnExportPdf.Text = "Export PDF";
            this.btnExportPdf.UseVisualStyleBackColor = true;
            this.btnExportPdf.Click += new System.EventHandler(this.btnExportPdf_Click);
            //
            // btnExportExcel
            //
            this.btnExportExcel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnExportExcel.Location = new System.Drawing.Point(896, 58);
            this.btnExportExcel.Name = "btnExportExcel";
            this.btnExportExcel.Size = new System.Drawing.Size(132, 40);
            this.btnExportExcel.TabIndex = 4;
            this.btnExportExcel.Text = "Export Excel";
            this.btnExportExcel.UseVisualStyleBackColor = true;
            this.btnExportExcel.Click += new System.EventHandler(this.btnExportExcel_Click);
            //
            // [BÖLÜM: Designer > Özet alanı (rapor başlığı ve özet kartları)]
            //
            this.pnlSummary.Controls.Add(this.flpSummary);
            this.pnlSummary.Controls.Add(this.lblReportTitle);
            this.pnlSummary.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSummary.Location = new System.Drawing.Point(16, 124);
            this.pnlSummary.Name = "pnlSummary";
            this.pnlSummary.Size = new System.Drawing.Size(1028, 140);
            this.pnlSummary.TabIndex = 1;
            //
            // lblReportTitle
            //
            this.lblReportTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblReportTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblReportTitle.Location = new System.Drawing.Point(0, 0);
            this.lblReportTitle.Name = "lblReportTitle";
            this.lblReportTitle.Size = new System.Drawing.Size(1028, 34);
            this.lblReportTitle.TabIndex = 0;
            this.lblReportTitle.Text = "Report";
            this.lblReportTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // flpSummary
            //
            this.flpSummary.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpSummary.Location = new System.Drawing.Point(0, 34);
            this.flpSummary.Margin = new System.Windows.Forms.Padding(0);
            this.flpSummary.Name = "flpSummary";
            this.flpSummary.Size = new System.Drawing.Size(1028, 106);
            this.flpSummary.TabIndex = 1;
            this.flpSummary.WrapContents = false;
            //
            // [BÖLÜM: Designer > Rapor tablosu ve grafik (SplitContainer)]
            //
            this.splReport.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splReport.Location = new System.Drawing.Point(16, 264);
            this.splReport.Name = "splReport";
            //
            // splReport.Panel1
            //
            this.splReport.Panel1.Controls.Add(this.dgvReport);
            //
            // splReport.Panel2
            //
            this.splReport.Panel2.BackColor = System.Drawing.Color.White;
            this.splReport.Panel2.Controls.Add(this.fpReport);
            this.splReport.Panel2.Padding = new System.Windows.Forms.Padding(8);
            this.splReport.Size = new System.Drawing.Size(1028, 409);
            this.splReport.SplitterDistance = 610;
            this.splReport.SplitterWidth = 8;
            this.splReport.TabIndex = 2;
            //
            // dgvReport
            //
            this.dgvReport.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvReport.Location = new System.Drawing.Point(0, 0);
            this.dgvReport.Name = "dgvReport";
            this.dgvReport.Size = new System.Drawing.Size(610, 419);
            this.dgvReport.TabIndex = 0;
            this.dgvReport.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvReport_CellFormatting);
            this.dgvReport.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.dgvReport_DataBindingComplete);
            //
            // fpReport
            //
            this.fpReport.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fpReport.Location = new System.Drawing.Point(8, 8);
            this.fpReport.Name = "fpReport";
            this.fpReport.Size = new System.Drawing.Size(394, 403);
            this.fpReport.TabIndex = 0;
            //
            // [BÖLÜM: Designer > Form ayarları]
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(244, 246, 249);
            this.ClientSize = new System.Drawing.Size(1060, 685);
            this.Controls.Add(this.splReport);
            this.Controls.Add(this.pnlSummary);
            this.Controls.Add(this.pnlOptions);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.MinimumSize = new System.Drawing.Size(1000, 600);
            this.Name = "ReportsForm";
            this.Padding = new System.Windows.Forms.Padding(16, 12, 16, 12);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Reports";
            this.Load += new System.EventHandler(this.ReportsForm_Load);
            this.pnlOptions.ResumeLayout(false);
            this.grpReportType.ResumeLayout(false);
            this.grpReportType.PerformLayout();
            this.grpRange.ResumeLayout(false);
            this.grpRange.PerformLayout();
            this.pnlSummary.ResumeLayout(false);
            this.splReport.Panel1.ResumeLayout(false);
            this.splReport.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splReport)).EndInit();
            this.splReport.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvReport)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        // [BÖLÜM: Designer > Kontrol alanları]
        private System.Windows.Forms.Panel pnlOptions;
        private System.Windows.Forms.GroupBox grpRange;
        private System.Windows.Forms.Label lblFrom;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.Label lblTo;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private System.Windows.Forms.GroupBox grpReportType;
        private System.Windows.Forms.RadioButton rdoTicketList;
        private System.Windows.Forms.RadioButton rdoRevenue;
        private System.Windows.Forms.RadioButton rdoTechnician;
        private System.Windows.Forms.RadioButton rdoStatus;
        private System.Windows.Forms.Button btnGenerate;
        private System.Windows.Forms.Button btnExportPdf;
        private System.Windows.Forms.Button btnExportExcel;
        private System.Windows.Forms.Panel pnlSummary;
        private System.Windows.Forms.Label lblReportTitle;
        private System.Windows.Forms.FlowLayoutPanel flpSummary;
        private System.Windows.Forms.SplitContainer splReport;
        private System.Windows.Forms.DataGridView dgvReport;
        private ScottPlot.WinForms.FormsPlot fpReport;
        private System.Windows.Forms.ToolTip tipReport;
    }
}
