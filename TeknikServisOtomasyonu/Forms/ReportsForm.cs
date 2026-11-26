// [DOSYA: ReportsForm.cs] [KATMAN: Forms (Arayüz)]
// [AÇIKLAMA: Fiş listesi, aylık gelir, teknisyen performansı ve durum özeti raporları - tablo, grafik, PDF ve Excel çıktısı]

using System.Data;
using System.Globalization;
using TeknikServisOtomasyonu.Business;
using TeknikServisOtomasyonu.Entities;
using TeknikServisOtomasyonu.Utilities;

namespace TeknikServisOtomasyonu.Forms
{
    // [BÖLÜM: Forms > ReportsForm]
    // [AMAÇ: ReportService'in ürettiği DataTable'ları gösterir, uygun olanları grafikle destekler ve dışa aktarır]
    public partial class ReportsForm : Form
    {
        // [BÖLÜM: Forms > ReportsForm > Alanlar]
        // [AMAÇ: Rapor servisi ve son üretilen rapor (dışa aktarma için tablo + özet)]
        private readonly ReportService _reportService = new ReportService();
        private DataTable? _lastTable;
        private List<(string label, string value)> _lastSummary = new List<(string label, string value)>();
        private bool _isLoading;

        // [BÖLÜM: Forms > ReportsForm > Kurucu]
        // [AMAÇ: Designer kontrollerini yükler ve temayı uygular]
        public ReportsForm()
        {
            InitializeComponent();
            ApplyTheme();
        }

        // [BÖLÜM: Forms > ReportsForm > ApplyTheme]
        // [AMAÇ: Grupları, butonları, grid'i ve başlığı UiTheme ile stillendirir]
        private void ApplyTheme()
        {
            UiTheme.ApplyForm(this);
            UiTheme.StyleGroupBox(grpRange);
            UiTheme.StyleGroupBox(grpReportType);
            UiTheme.StylePrimaryButton(btnGenerate);
            UiTheme.StyleDangerButton(btnExportPdf);
            UiTheme.StyleSuccessButton(btnExportExcel);
            UiTheme.StyleDataGridView(dgvReport);
            lblReportTitle.ForeColor = UiTheme.TextPrimary;
            splReport.BackColor = UiTheme.Background;
            splReport.Panel2.BackColor = UiTheme.Surface;

            tipReport.SetToolTip(rdoRevenue, "Monthly revenue from the 'From' month up to today");
            tipReport.SetToolTip(btnExportPdf, "Save the current report as a PDF document");
            tipReport.SetToolTip(btnExportExcel, "Save the current report as an Excel workbook");
        }

        // [BÖLÜM: Forms > ReportsForm > ReportsForm_Load]
        // [AMAÇ: Varsayılan tarih aralığını (5 ay önceki ayın 1'i → bugün) ayarlar ve ilk raporu üretir]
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
        // [AMAÇ: Rapor tipi değişince raporu otomatik yeniden üretir (yalnız seçilen RadioButton için)]
        private void rdoReportType_CheckedChanged(object? sender, EventArgs e)
        {
            if (!_isLoading && sender is RadioButton { Checked: true })
                GenerateReport();
        }

        // [BÖLÜM: Forms > ReportsForm > btnGenerate_Click]
        // [AMAÇ: Seçili rapor tipini seçili tarih aralığı için üretir]
        private void btnGenerate_Click(object? sender, EventArgs e)
        {
            GenerateReport();
        }

        // [BÖLÜM: Forms > ReportsForm > GenerateReport]
        // [AMAÇ: Tarih aralığını doğrular, seçili raporu üretir, tabloyu/grafiği/özeti günceller]
        // [İÇERİK: Buton kilidi (çift tıklama engeli), ValidationHelper.DateRange, rapor tipine göre Build* metodu, try-catch]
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
                if (rdoRevenue.Checked)
                    BuildRevenueReport(from);
                else if (rdoTechnician.Checked)
                    BuildTechnicianReport(from, to);
                else if (rdoStatus.Checked)
                    BuildStatusReport(from, to);
                else
                    BuildTicketListReport(from, to);

                ShowSummaryCards();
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

        // [BÖLÜM: Forms > ReportsForm > BuildTicketListReport]
        // [AMAÇ: Tarih aralığındaki fişlerin tablosunu gösterir (geniş tablo olduğu için grafik paneli gizlenir)]
        private void BuildTicketListReport(DateTime from, DateTime to)
        {
            List<ServiceTicket> tickets = _reportService.GetTicketsInRange(from, to);
            ShowTable(_reportService.BuildTicketReportTable(from, to), showChart: false);

            int open = tickets.Count(t => FormHelper.IsOpenStatus(t.Status));
            decimal total = tickets.Sum(t => t.TotalCost);
            _lastSummary = new List<(string, string)>
            {
                ("Tickets", tickets.Count.ToString()),
                ("Open", open.ToString()),
                ("Total Amount", Formatters.FormatCurrency(total)),
                ("Avg. per Ticket", Formatters.FormatCurrency(tickets.Count == 0 ? 0 : total / tickets.Count))
            };
        }

        // [BÖLÜM: Forms > ReportsForm > BuildRevenueReport]
        // [AMAÇ: Başlangıç ayından bugüne aylık gelir tablosu + çubuk grafik]
        // [İÇERİK: Ay sayısı = başlangıç ayı ile bu ay arasındaki fark + 1 (1..60 aralığına sınırlanır)]
        private void BuildRevenueReport(DateTime from)
        {
            DateTime today = DateTime.Today;
            int months = (today.Year - from.Year) * 12 + today.Month - from.Month + 1;
            months = Math.Clamp(months, 1, ReportService.MaxMonths);

            List<MonthlyRevenue> revenues = _reportService.GetMonthlyRevenue(months);
            ShowTable(_reportService.BuildRevenueTable(months), showChart: true);
            FormHelper.DrawBarChart(fpReport,
                revenues.Select(r => new DateTime(r.Year, r.Month, 1).ToString("MMM yy", CultureInfo.InvariantCulture)).ToList(),
                revenues.Select(r => (double)r.Total).ToList(), UiTheme.Accent, ShortMoney);

            decimal total = revenues.Sum(r => r.Total);
            MonthlyRevenue? best = revenues.OrderByDescending(r => r.Total).FirstOrDefault();
            _lastSummary = new List<(string, string)>
            {
                ("Total Revenue", Formatters.FormatCurrency(total)),
                ("Completed Tickets", revenues.Sum(r => r.TicketCount).ToString()),
                ("Avg. per Month", Formatters.FormatCurrency(revenues.Count == 0 ? 0 : total / revenues.Count)),
                ("Best Month", best == null || best.Total == 0 ? "-" : new DateTime(best.Year, best.Month, 1).ToString("MMMM yyyy", CultureInfo.InvariantCulture))
            };
        }

        // [BÖLÜM: Forms > ReportsForm > BuildTechnicianReport]
        // [AMAÇ: Teknisyen performans tablosu + teknisyen başına gelir çubuk grafiği]
        private void BuildTechnicianReport(DateTime from, DateTime to)
        {
            List<TechnicianPerformance> rows = _reportService.GetTechnicianPerformance(from, to);
            ShowTable(_reportService.BuildTechnicianPerformanceTable(from, to), showChart: true);
            FormHelper.DrawBarChart(fpReport, rows.Select(r => r.TechnicianName).ToList(),
                rows.Select(r => (double)r.Revenue).ToList(), UiTheme.Success, ShortMoney);

            _lastSummary = new List<(string, string)>
            {
                ("Technicians", rows.Count.ToString()),
                ("Completed", rows.Sum(r => r.CompletedCount).ToString()),
                ("Revenue", Formatters.FormatCurrency(rows.Sum(r => r.Revenue))),
                ("Avg. Repair Days", rows.Count == 0 ? "-" : rows.Average(r => r.AverageRepairDays).ToString("0.0", CultureInfo.InvariantCulture))
            };
        }

        // [BÖLÜM: Forms > ReportsForm > BuildStatusReport]
        // [AMAÇ: Durum özeti tablosu + durum dağılımı halka grafiği]
        private void BuildStatusReport(DateTime from, DateTime to)
        {
            List<StatusCount> counts = _reportService.GetStatusDistribution(from, to);
            ShowTable(_reportService.BuildStatusSummaryTable(from, to), showChart: true);
            FormHelper.DrawStatusPie(fpReport, counts);

            // [BÖLÜM: ReportsForm > Durum özeti > CountOf (yerel fonksiyon)]
            // [AMAÇ: Verilen durum(lar)daki fiş sayılarını toplar]
            // [İÇERİK: params dizi ile birden çok durum (örn. Completed + Delivered) tek çağrıda sayılır]
            int CountOf(params TicketStatus[] statuses) => counts.Where(c => statuses.Contains(c.Status)).Sum(c => c.Count);
            int total = counts.Sum(c => c.Count);
            _lastSummary = new List<(string, string)>
            {
                ("Total Tickets", total.ToString()),
                ("Open", counts.Where(c => FormHelper.IsOpenStatus(c.Status)).Sum(c => c.Count).ToString()),
                ("Completed / Delivered", CountOf(TicketStatus.Completed, TicketStatus.Delivered).ToString()),
                ("Cancelled", CountOf(TicketStatus.Cancelled).ToString())
            };
        }

        // [BÖLÜM: Forms > ReportsForm > ShowTable]
        // [AMAÇ: DataTable'ı grid'e bağlar, başlığı ExtendedProperties["Title"]'dan alır, grafik panelini açar/kapatır]
        private void ShowTable(DataTable table, bool showChart)
        {
            _lastTable = table;
            dgvReport.DataSource = null;
            dgvReport.DataSource = table;
            lblReportTitle.Text = GetTitle(table);
            splReport.Panel2Collapsed = !showChart;
        }

        // [BÖLÜM: Forms > ReportsForm > GetTitle]
        // [AMAÇ: Rapor tablosunun başlığını döndürür (yoksa tablo adı)]
        private static string GetTitle(DataTable table)
        {
            return table.ExtendedProperties[ReportService.TitleProperty] as string ?? table.TableName;
        }

        // [BÖLÜM: Forms > ReportsForm > ShortMoney]
        // [AMAÇ: Grafik çubuk etiketleri için kuruşsuz kısa tutar ("₺12.450")]
        private static string ShortMoney(double value)
        {
            return "₺" + value.ToString("N0", Formatters.TurkishCulture);
        }

        // [BÖLÜM: Forms > ReportsForm > ShowSummaryCards]
        // [AMAÇ: Son raporun özet değerlerini UiTheme.CreateKpiCard ile renkli kartlar olarak gösterir]
        private void ShowSummaryCards()
        {
            foreach (Control old in flpSummary.Controls.Cast<Control>().ToList())
                old.Dispose();
            flpSummary.Controls.Clear();

            Color[] accents = { UiTheme.Accent, UiTheme.Success, Color.FromArgb(139, 92, 246), UiTheme.Warning };
            int width = (flpSummary.ClientSize.Width - _lastSummary.Count * 16) / Math.Max(1, _lastSummary.Count);
            for (int i = 0; i < _lastSummary.Count; i++)
            {
                Panel card = UiTheme.CreateKpiCard(_lastSummary[i].label, _lastSummary[i].value, accents[i % accents.Length]);
                card.Size = new Size(Math.Max(160, width), LogicalToDeviceUnits(92));
                card.Margin = new Padding(0, 4, 16, 4);
                flpSummary.Controls.Add(card);
            }
        }

        // [BÖLÜM: Forms > ReportsForm > dgvReport_DataBindingComplete]
        // [AMAÇ: Sayısal/para sütunlarını sağa hizalar, satır seçimini kaldırır]
        private void dgvReport_DataBindingComplete(object? sender, DataGridViewBindingCompleteEventArgs e)
        {
            string[] numericHints = { "Cost", "Total", "Revenue", "Tickets", "Count", "Assigned", "Completed", "Open", "Rate", "Days", "Percentage" };
            foreach (DataGridViewColumn column in dgvReport.Columns)
            {
                bool numeric = numericHints.Any(h => column.HeaderText.Contains(h, StringComparison.OrdinalIgnoreCase));
                column.DefaultCellStyle.Alignment = numeric ? DataGridViewContentAlignment.MiddleRight
                                                            : DataGridViewContentAlignment.MiddleLeft;
                column.SortMode = DataGridViewColumnSortMode.NotSortable;
            }
            dgvReport.ClearSelection();
        }

        // [BÖLÜM: Forms > ReportsForm > dgvReport_CellFormatting]
        // [AMAÇ: En alttaki "TOTAL" satırını kalın ve farklı zeminle vurgular]
        private void dgvReport_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.CellStyle == null)
                return;
            if (Equals(dgvReport.Rows[e.RowIndex].Cells[0].Value, "TOTAL"))
            {
                e.CellStyle.Font = UiTheme.FontBold;
                e.CellStyle.BackColor = UiTheme.SelectionBack;
            }
        }

        // [BÖLÜM: Forms > ReportsForm > btnExportPdf_Click]
        // [AMAÇ: Son raporu özet kutularıyla birlikte PDF olarak kaydeder ve açmayı önerir]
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
                PdfReceiptGenerator.GenerateTableReport(GetTitle(_lastTable), subtitle, _lastTable, path, _lastSummary);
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
        private static void OfferToOpen(string path)
        {
            if (DialogHelper.Confirm("The file was saved.\nDo you want to open it now?"))
                DialogHelper.OpenFile(path);
        }
    }
}
