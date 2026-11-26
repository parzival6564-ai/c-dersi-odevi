// [DOSYA: ReportsForm.cs] [KATMAN: Forms (Arayüz)]
// [AÇIKLAMA: 3 sade rapor (Ticket List, Revenue by Month, Status Summary) - tablo, kısa özet metni, PDF ve Excel çıktısı]

using System.Data;
using TeknikServisOtomasyonu.Business;
using TeknikServisOtomasyonu.Utilities;

namespace TeknikServisOtomasyonu.Forms
{
    // [BÖLÜM: Forms > ReportsForm]
    // [AMAÇ: ReportService'in ürettiği DataTable'ları gösterir ve dışa aktarır]
    // [İÇERİK: Grafik yoktur; tablonun altında ReportService'in hazırladığı tek satırlık özet (ör. toplam gelir) yazılır]
    public partial class ReportsForm : Form
    {
        // [BÖLÜM: Forms > ReportsForm > Alanlar]
        // [AMAÇ: Rapor servisi, son üretilen tablo (dışa aktarma için) ve yükleme bayrağı]
        // [İÇERİK: _isLoading, tarih ayarlanırken raporun iki kez üretilmesini engeller]
        private readonly ReportService _reportService = new ReportService();
        private DataTable? _lastTable;
        private bool _isLoading;

        // [BÖLÜM: Forms > ReportsForm > Kurucu]
        // [AMAÇ: Designer kontrollerini yükler ve temayı uygular]
        // [İÇERİK: Tema InitializeComponent'ten sonra uygulanır]
        public ReportsForm()
        {
            InitializeComponent();
            ApplyTheme();
        }

        // [BÖLÜM: Forms > ReportsForm > ApplyTheme]
        // [AMAÇ: Grupları, butonları, grid'i ve rapor kartını sakin temaya getirir]
        // [İÇERİK: Generate mavi, PDF gül, Excel yeşil; rapor alanı yuvarlak köşeli kart]
        private void ApplyTheme()
        {
            UiTheme.ApplyForm(this);
            UiTheme.StyleGroupBox(grpRange);
            UiTheme.StyleGroupBox(grpReportType);
            UiTheme.StylePrimaryButton(btnGenerate);
            UiTheme.StyleDangerButton(btnExportPdf);
            UiTheme.StyleSuccessButton(btnExportExcel);
            UiTheme.StyleDataGridView(dgvReport);
            UiTheme.MakeCard(pnlReport);
            lblReportTitle.ForeColor = UiTheme.TextPrimary;
            lblSummary.ForeColor = UiTheme.Blend(UiTheme.Accent, Color.Black, 0.35);

            tipReport.SetToolTip(rdoRevenue, "Revenue of completed tickets, grouped by month");
            tipReport.SetToolTip(btnExportPdf, "Save the current report as a PDF document");
            tipReport.SetToolTip(btnExportExcel, "Save the current report as an Excel workbook");
        }

        // [BÖLÜM: Forms > ReportsForm > ReportsForm_Load]
        // [AMAÇ: Varsayılan tarih aralığını (5 ay önceki ayın 1'i → bugün) ayarlar ve ilk raporu üretir]
        // [İÇERİK: Böylece seed verisinin son 6 ayı görünür]
        private void ReportsForm_Load(object? sender, EventArgs e)
        {
            _isLoading = true;
            DateTime today = DateTime.Today;
            dtpFrom.Value = new DateTime(today.Year, today.Month, 1).AddMonths(-5);
            dtpTo.Value = today;
            _isLoading = false;
            GenerateReport();
        }

        // [BÖLÜM: Forms > ReportsForm > rdoReportType_CheckedChanged]
        // [AMAÇ: Rapor tipi değişince raporu otomatik yeniden üretir]
        // [İÇERİK: Yalnız işaretlenen RadioButton için çalışır (işareti kalkan için değil)]
        private void rdoReportType_CheckedChanged(object? sender, EventArgs e)
        {
            if (!_isLoading && sender is RadioButton { Checked: true })
                GenerateReport();
        }

        // [BÖLÜM: Forms > ReportsForm > btnGenerate_Click]
        // [AMAÇ: Seçili rapor tipini seçili tarih aralığı için üretir]
        // [İÇERİK: GenerateReport çağrısı]
        private void btnGenerate_Click(object? sender, EventArgs e)
        {
            GenerateReport();
        }

        // [BÖLÜM: Forms > ReportsForm > GenerateReport]
        // [AMAÇ: Tarih aralığını doğrular, seçili raporu üretir, tablo/başlık/özeti günceller]
        // [İÇERİK: Rapor tipine göre ReportService.Build...Table; başlık ve özet tablonun ExtendedProperties'inden okunur]
        private void GenerateReport()
        {
            DateTime from = dtpFrom.Value.Date;
            DateTime to = dtpTo.Value.Date;
            string? rangeError = ValidationHelper.DateRange(from, to);
            if (rangeError != null)
            {
                DialogHelper.ShowWarning(rangeError);
                return;
            }

            btnGenerate.Enabled = false;
            Cursor = Cursors.WaitCursor;
            try
            {
                DataTable table = rdoRevenue.Checked ? _reportService.BuildRevenueTable(from, to)
                                : rdoStatus.Checked ? _reportService.BuildStatusSummaryTable(from, to)
                                : _reportService.BuildTicketReportTable(from, to);
                _lastTable = table;
                dgvReport.DataSource = null;
                dgvReport.DataSource = table;
                lblReportTitle.Text = GetTitle(table);
                lblSummary.Text = table.ExtendedProperties[ReportService.SummaryProperty] as string ?? string.Empty;
            }
            catch (BusinessException ex)
            {
                DialogHelper.ShowError(ex.Message);
            }
            catch (Exception ex)
            {
                FormHelper.ShowUnexpectedError("generating the report", ex);
            }
            finally
            {
                Cursor = Cursors.Default;
                btnGenerate.Enabled = true;
            }
        }

        // [BÖLÜM: Forms > ReportsForm > GetTitle]
        // [AMAÇ: Rapor tablosunun başlığını döndürür]
        // [İÇERİK: Başlık yoksa tablo adı kullanılır]
        private static string GetTitle(DataTable table)
        {
            return table.ExtendedProperties[ReportService.TitleProperty] as string ?? table.TableName;
        }

        // [BÖLÜM: Forms > ReportsForm > dgvReport_DataBindingComplete]
        // [AMAÇ: Sayısal/para sütunlarını sağa hizalar, sıralamayı kapatır ve seçimi kaldırır]
        // [İÇERİK: Sütun başlığına göre karar verilir]
        private void dgvReport_DataBindingComplete(object? sender, DataGridViewBindingCompleteEventArgs e)
        {
            string[] numericHints = { "Total", "Revenue", "Tickets", "Count", "Percentage" };
            foreach (DataGridViewColumn column in dgvReport.Columns)
            {
                bool numeric = numericHints.Any(h => column.HeaderText.Contains(h, StringComparison.OrdinalIgnoreCase));
                column.DefaultCellStyle.Alignment = numeric ? DataGridViewContentAlignment.MiddleRight
                                                            : DataGridViewContentAlignment.MiddleLeft;
                column.DefaultCellStyle.Padding = numeric ? new Padding(0, 0, 14, 0) : new Padding(8, 0, 0, 0);
                column.HeaderCell.Style.Alignment = column.DefaultCellStyle.Alignment;
                column.HeaderCell.Style.Padding = column.DefaultCellStyle.Padding;
                column.SortMode = DataGridViewColumnSortMode.NotSortable;
            }
            dgvReport.ClearSelection();
        }

        // [BÖLÜM: Forms > ReportsForm > dgvReport_CellFormatting]
        // [AMAÇ: En alttaki "TOTAL" satırını yarı kalın ve hafif farklı zeminle vurgular]
        // [İÇERİK: İlk hücre değeri "TOTAL" olan satıra uygulanır]
        private void dgvReport_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.CellStyle == null)
                return;
            if (Equals(dgvReport.Rows[e.RowIndex].Cells[0].Value, "TOTAL"))
            {
                e.CellStyle.Font = UiTheme.FontBold;
                e.CellStyle.BackColor = UiTheme.HeaderBack;
            }
        }

        // [BÖLÜM: Forms > ReportsForm > btnExportPdf_Click]
        // [AMAÇ: Son raporu özet satırıyla birlikte PDF olarak kaydeder ve açmayı önerir]
        // [İÇERİK: PdfReceiptGenerator.GenerateTableReport]
        private void btnExportPdf_Click(object? sender, EventArgs e)
        {
            if (_lastTable == null)
            {
                DialogHelper.ShowWarning("Please generate a report first.");
                return;
            }

            string? path = DialogHelper.AskSavePath($"{_lastTable.TableName.Replace(' ', '_')}_{DateTime.Now:yyyyMMdd}.pdf",
                "PDF files (*.pdf)|*.pdf");
            if (path == null)
                return;

            btnExportPdf.Enabled = false;
            Cursor = Cursors.WaitCursor;
            try
            {
                string subtitle = $"Generated by {Session.CurrentUser?.FullName ?? "-"} on {Formatters.FormatDateTime(DateTime.Now)}";
                var summary = new List<(string label, string value)> { ("Summary", lblSummary.Text) };
                PdfReceiptGenerator.GenerateTableReport(GetTitle(_lastTable), subtitle, _lastTable, path, summary);
                Logger.Info("Report exported to PDF: " + path);
                OfferToOpen(path);
            }
            catch (BusinessException ex)
            {
                DialogHelper.ShowError(ex.Message);
            }
            catch (Exception ex)
            {
                FormHelper.ShowUnexpectedError("exporting the report to PDF", ex);
            }
            finally
            {
                Cursor = Cursors.Default;
                btnExportPdf.Enabled = true;
            }
        }

        // [BÖLÜM: Forms > ReportsForm > btnExportExcel_Click]
        // [AMAÇ: Son raporu başlıklı bir Excel çalışma kitabı olarak kaydeder ve açmayı önerir]
        // [İÇERİK: ExcelExportHelper.ExportDataTable]
        private void btnExportExcel_Click(object? sender, EventArgs e)
        {
            if (_lastTable == null)
            {
                DialogHelper.ShowWarning("Please generate a report first.");
                return;
            }

            string? path = DialogHelper.AskSavePath($"{_lastTable.TableName.Replace(' ', '_')}_{DateTime.Now:yyyyMMdd}.xlsx",
                "Excel files (*.xlsx)|*.xlsx");
            if (path == null)
                return;

            btnExportExcel.Enabled = false;
            Cursor = Cursors.WaitCursor;
            try
            {
                ExcelExportHelper.ExportDataTable(_lastTable, path, _lastTable.TableName, GetTitle(_lastTable));
                Logger.Info("Report exported to Excel: " + path);
                OfferToOpen(path);
            }
            catch (BusinessException ex)
            {
                DialogHelper.ShowError(ex.Message);
            }
            catch (Exception ex)
            {
                FormHelper.ShowUnexpectedError("exporting the report to Excel", ex);
            }
            finally
            {
                Cursor = Cursors.Default;
                btnExportExcel.Enabled = true;
            }
        }

        // [BÖLÜM: Forms > ReportsForm > OfferToOpen]
        // [AMAÇ: Kaydedilen dosyayı açmak isteyip istemediğini sorar]
        // [İÇERİK: DialogHelper.Confirm + OpenFile]
        private static void OfferToOpen(string path)
        {
            if (DialogHelper.Confirm("The file was saved.\nDo you want to open it now?"))
                DialogHelper.OpenFile(path);
        }
    }
}
