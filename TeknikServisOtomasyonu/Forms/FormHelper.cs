// [DOSYA: FormHelper.cs] [KATMAN: Forms (Arayüz)]
// [AÇIKLAMA: Formlarda ortak kullanılan küçük yardımcılar - beklenmeyen hata gösterimi, ComboBox öğesi, grafik renkleri]

using TeknikServisOtomasyonu.Business;
using TeknikServisOtomasyonu.Entities;
using TeknikServisOtomasyonu.Utilities;

namespace TeknikServisOtomasyonu.Forms
{
    // [BÖLÜM: Forms > FormHelper]
    // [AMAÇ: Tüm formlarda tekrar eden hata gösterme, renk dönüştürme ve grafik hazırlama kodunu tek yerde toplar]
    internal static class FormHelper
    {
        // [BÖLÜM: Forms > FormHelper > ShowUnexpectedError]
        // [AMAÇ: BusinessException dışındaki hataları kullanıcıya dostça gösterir ve log dosyasına yazar]
        // [İÇERİK: Entity setter'larının fırlattığı ArgumentException zaten okunabilir mesaj taşır → uyarı olarak gösterilir;
        //          diğer tüm hatalar Logger.Error ile kaydedilir, kullanıcıya genel mesaj verilir]
        public static void ShowUnexpectedError(string action, Exception ex)
        {
            if (ex is ArgumentException)
            {
                DialogHelper.ShowWarning(ex.Message);
                return;
            }

            Logger.Error("UI error while " + action, ex);
            DialogHelper.ShowError("An unexpected error occurred while " + action + ".\n" +
                                   "Please try again. Details have been written to the log file.");
        }

        // [BÖLÜM: Forms > FormHelper > ToPlotColor]
        // [AMAÇ: System.Drawing.Color değerini ScottPlot rengine çevirir (UiTheme renkleri grafiklerde de kullanılsın)]
        public static ScottPlot.Color ToPlotColor(Color color)
        {
            return new ScottPlot.Color(color.R, color.G, color.B, color.A);
        }

        // [BÖLÜM: Forms > FormHelper > PreparePlot]
        // [AMAÇ: ScottPlot grafiğini temaya uygun sade görünüme getirir]
        // [İÇERİK: Önceki çizimleri temizler, beyaz zemin, Segoe UI yazı tipi, kenarlık rengi]
        public static void PreparePlot(ScottPlot.WinForms.FormsPlot formsPlot)
        {
            ScottPlot.Plot plot = formsPlot.Plot;
            plot.Clear();
            plot.FigureBackground.Color = ToPlotColor(UiTheme.Surface);
            plot.DataBackground.Color = ToPlotColor(UiTheme.Surface);
            plot.Font.Set("Segoe UI");
            plot.Axes.Color(ToPlotColor(UiTheme.TextMuted));
            plot.Grid.MajorLineColor = ToPlotColor(UiTheme.Border);
        }

        // [BÖLÜM: Forms > FormHelper > DrawStatusPie]
        // [AMAÇ: Durum dağılımını halka (donut) grafik olarak çizer; dilim renkleri UiTheme.GetStatusColor'dan gelir]
        // [İÇERİK: Sayısı 0 olan durumlar atlanır; hiç veri yoksa "No data" yazısı gösterilir]
        public static void DrawStatusPie(ScottPlot.WinForms.FormsPlot formsPlot, IEnumerable<StatusCount> counts)
        {
            PreparePlot(formsPlot);
            ScottPlot.Plot plot = formsPlot.Plot;
            var slices = new List<ScottPlot.PieSlice>();
            foreach (StatusCount item in counts.Where(c => c.Count > 0))
            {
                slices.Add(new ScottPlot.PieSlice
                {
                    Value = item.Count,
                    FillColor = ToPlotColor(UiTheme.GetStatusColor(item.Status)),
                    LegendText = $"{TicketManager.GetStatusDisplayName(item.Status)} ({item.Count})"
                });
            }

            if (slices.Count == 0)
            {
                ShowNoData(plot);
            }
            else
            {
                ScottPlot.Plottables.Pie pie = plot.Add.Pie(slices);
                pie.DonutFraction = 0.55;
                pie.LineColor = ToPlotColor(UiTheme.Surface);
                plot.Axes.Frameless();
                plot.HideGrid();
                plot.ShowLegend(ScottPlot.Edge.Right);
                plot.Legend.FontName = "Segoe UI";
                plot.Legend.FontSize = 13;
                plot.Legend.OutlineColor = ToPlotColor(UiTheme.Surface);
            }
            formsPlot.Refresh();
        }

        // [BÖLÜM: Forms > FormHelper > DrawBarChart]
        // [AMAÇ: Etiketli dikey çubuk grafik çizer (aylık gelir, teknisyen performansı)]
        // [İÇERİK: Her çubuğa X ekseninde metin etiketi, isteğe bağlı değer etiketi; Y ekseni 0'dan başlar]
        public static void DrawBarChart(ScottPlot.WinForms.FormsPlot formsPlot, IList<string> labels, IList<double> values,
                                        Color barColor, Func<double, string>? valueFormatter = null)
        {
            PreparePlot(formsPlot);
            ScottPlot.Plot plot = formsPlot.Plot;
            if (values.Count == 0)
            {
                ShowNoData(plot);
                formsPlot.Refresh();
                return;
            }

            var bars = new List<ScottPlot.Bar>();
            var positions = new double[values.Count];
            for (int i = 0; i < values.Count; i++)
            {
                positions[i] = i;
                bars.Add(new ScottPlot.Bar
                {
                    Position = i,
                    Value = values[i],
                    FillColor = ToPlotColor(barColor),
                    LineWidth = 0,
                    Size = 0.6,
                    Label = valueFormatter == null ? string.Empty : valueFormatter(values[i])
                });
            }

            ScottPlot.Plottables.BarPlot barPlot = plot.Add.Bars(bars);
            barPlot.ValueLabelStyle.FontSize = 11;
            barPlot.ValueLabelStyle.ForeColor = ToPlotColor(UiTheme.TextPrimary);
            plot.Axes.Bottom.SetTicks(positions, labels.ToArray());
            plot.Axes.Bottom.MajorTickStyle.Length = 0;
            plot.Axes.Margins(bottom: 0, top: 0.18);
            plot.Grid.XAxisStyle.MajorLineStyle.Width = 0;
            plot.HideLegend();
            formsPlot.Refresh();
        }

        // [BÖLÜM: Forms > FormHelper > ShowNoData]
        // [AMAÇ: Grafikte gösterilecek veri yoksa ortada bilgilendirme metni yazar]
        private static void ShowNoData(ScottPlot.Plot plot)
        {
            plot.Axes.Frameless();
            plot.HideGrid();
            ScottPlot.Plottables.Text text = plot.Add.Text("No data for the selected period", 0, 0);
            text.LabelFontSize = 14;
            text.LabelFontColor = ToPlotColor(UiTheme.TextMuted);
            text.LabelAlignment = ScottPlot.Alignment.MiddleCenter;
            plot.Axes.SetLimits(-1, 1, -1, 1);
        }

        // [BÖLÜM: Forms > FormHelper > IsOpenStatus]
        // [AMAÇ: Fişin hâlâ üzerinde çalışılıyor olup olmadığını döndürür (gösterge paneli "Open Tickets" ile aynı tanım)]
        // [İÇERİK: Completed (teslim bekliyor), Delivered ve Cancelled açık sayılmaz]
        public static bool IsOpenStatus(TicketStatus status)
        {
            return status != TicketStatus.Completed && status != TicketStatus.Delivered && status != TicketStatus.Cancelled;
        }

        // [BÖLÜM: Forms > FormHelper > SetControlsEnabled]
        // [AMAÇ: Verilen kontrollerin hepsini tek seferde etkin/pasif yapar (rol ve fiş durumu kilitleri için)]
        public static void SetControlsEnabled(bool enabled, params Control[] controls)
        {
            foreach (Control control in controls)
                control.Enabled = enabled;
        }
    }

    // [BÖLÜM: Forms > ComboItem]
    // [AMAÇ: ComboBox'larda görünen metin ile arka plandaki değeri (Id, enum) birlikte taşır]
    // [İÇERİK: ToString() → görünen metin; Value → seçilen kaydın anahtarı]
    internal sealed class ComboItem
    {
        // [BÖLÜM: Forms > ComboItem > Text]
        // [AMAÇ: ComboBox'ta görünen metin]
        // [İÇERİK: Salt okunur; ToString() bu değeri döndürür]
        public string Text { get; }

        // [BÖLÜM: Forms > ComboItem > Value]
        // [AMAÇ: Seçilen öğenin arka plandaki değeri (Id veya enum)]
        // [İÇERİK: Salt okunur; formlar SelectedItem'dan bu değeri okur]
        public object? Value { get; }

        // [BÖLÜM: Forms > ComboItem > Kurucu]
        // [AMAÇ: Metin ve değer çiftini oluşturur]
        public ComboItem(string text, object? value)
        {
            Text = text;
            Value = value;
        }

        // [BÖLÜM: Forms > ComboItem > ToString]
        // [AMAÇ: ComboBox'ın listede göstereceği metni döndürür]
        public override string ToString() => Text;
    }
}
