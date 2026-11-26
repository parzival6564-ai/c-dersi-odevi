// [DOSYA: UiTheme.cs] [KATMAN: Utilities]
// [AÇIKLAMA: Tüm formlarda ortak "Calm Blue-Grey" (sakin mavi-gri) görünüm - renk paleti, fontlar ve kontrol stillendirme metotları]

using System.Drawing.Drawing2D;
using TeknikServisOtomasyonu.Entities;

namespace TeknikServisOtomasyonu.Utilities
{
    // [BÖLÜM: Utilities > UiTheme]
    // [AMAÇ: Formların tek tip, yumuşak ve sakin (düşük kontrastlı pastel) görünmesini sağlar]
    // [İÇERİK: Renk sabitleri, fontlar, Apply/Style metotları, durum renkleri ve "hap" (pill) çizimi, KPI kartı üretimi.
    //          Designer uyumlu: formun constructor'ında InitializeComponent()'ten SONRA çağrılır]
    public static class UiTheme
    {
        // [BÖLÜM: Utilities > UiTheme > Renk paleti - yan menü]
        // [AMAÇ: Yumuşak arduvaz (slate) yan menü, üzerine gelme ve aktif öğe renkleri]
        // [İÇERİK: Aktif öğenin solunda ince pastel mavi gösterge çizgisi (SidebarIndicator) çizilir]
        public static readonly Color Sidebar = ColorTranslator.FromHtml("#3B4A5C");
        public static readonly Color SidebarHover = ColorTranslator.FromHtml("#46576B");
        public static readonly Color SidebarActive = ColorTranslator.FromHtml("#52657C");
        public static readonly Color SidebarText = ColorTranslator.FromHtml("#E6ECF2");
        public static readonly Color SidebarMuted = ColorTranslator.FromHtml("#AAB7C5");
        public static readonly Color SidebarIndicator = ColorTranslator.FromHtml("#8DB6E3");

        // [BÖLÜM: Utilities > UiTheme > Renk paleti - vurgu ve anlam renkleri]
        // [AMAÇ: Pastel birincil (mavi), başarı (yeşil), uyarı (amber) ve tehlike (gül) renkleri + hover tonları]
        // [İÇERİK: Doygunluğu düşük, göz yormayan tonlar]
        public static readonly Color Accent = ColorTranslator.FromHtml("#6C9BD2");
        public static readonly Color AccentHover = ColorTranslator.FromHtml("#5D8BC2");
        public static readonly Color Success = ColorTranslator.FromHtml("#7FB59A");
        public static readonly Color SuccessHover = ColorTranslator.FromHtml("#70A68B");
        public static readonly Color Warning = ColorTranslator.FromHtml("#E3B76B");
        public static readonly Color WarningHover = ColorTranslator.FromHtml("#D6A95C");
        public static readonly Color Danger = ColorTranslator.FromHtml("#D98C8C");
        public static readonly Color DangerHover = ColorTranslator.FromHtml("#CC7E7E");

        // [BÖLÜM: Utilities > UiTheme > Renk paleti - yüzeyler ve metin]
        // [AMAÇ: Uygulama zemini, kart yüzeyi, kenarlık ve metin renkleri]
        // [İÇERİK: Hiçbir büyük alan saf beyaz değildir; zemin açık mavi-gri, kartlar çok açık gri-beyaz]
        public static readonly Color Background = ColorTranslator.FromHtml("#E8EDF2");
        public static readonly Color Surface = ColorTranslator.FromHtml("#F7F9FB");
        public static readonly Color InputBack = ColorTranslator.FromHtml("#FBFCFD");
        public static readonly Color SurfaceAlt = ColorTranslator.FromHtml("#F0F4F7");
        public static readonly Color HeaderBack = ColorTranslator.FromHtml("#E1E8EF");
        public static readonly Color HeaderText = ColorTranslator.FromHtml("#4F5F70");
        public static readonly Color SecondaryHover = ColorTranslator.FromHtml("#E4EAF0");
        public static readonly Color TextPrimary = ColorTranslator.FromHtml("#2E3A47");
        public static readonly Color TextMuted = ColorTranslator.FromHtml("#6B7A8A");
        public static readonly Color Border = ColorTranslator.FromHtml("#D5DDE5");
        public static readonly Color SelectionBack = ColorTranslator.FromHtml("#D3E2F3");

        // [BÖLÜM: Utilities > UiTheme > Fontlar]
        // [AMAÇ: Segoe UI tabanlı yazı hiyerarşisi (gövde, kalın, küçük, başlık, KPI değeri)]
        // [İÇERİK: Sabit nokta (pt) boyutları; DPI ölçeklemesini WinForms yapar]
        public static readonly Font FontRegular = new Font("Segoe UI", 9.75f, FontStyle.Regular);
        public static readonly Font FontBold = new Font("Segoe UI Semibold", 9.75f, FontStyle.Regular);
        public static readonly Font FontSmall = new Font("Segoe UI", 8.25f, FontStyle.Regular);
        public static readonly Font FontHeading = new Font("Segoe UI Semibold", 14f, FontStyle.Regular);
        public static readonly Font FontSection = new Font("Segoe UI Semibold", 11f, FontStyle.Regular);
        public static readonly Font FontKpiValue = new Font("Segoe UI Semibold", 17f, FontStyle.Regular);

        // [BÖLÜM: Utilities > UiTheme > ApplyForm]
        // [AMAÇ: Formun arka plan ve yazı rengini ayarlar]
        // [İÇERİK: Font Designer'da açıkça verildiği için burada değiştirilmez (DPI çift ölçekleme sorununu önler)]
        public static void ApplyForm(Form form)
        {
            if (form == null) return;
            form.BackColor = Background;
            form.ForeColor = TextPrimary;
        }

        // [BÖLÜM: Utilities > UiTheme > StylePrimaryButton]
        // [AMAÇ: Ana işlem butonu (Save, Generate) pastel mavi]
        // [İÇERİK: StyleFlatButton(Accent, AccentHover, beyaz yazı)]
        public static void StylePrimaryButton(Button button) => StyleFlatButton(button, Accent, AccentHover, Color.White);

        // [BÖLÜM: Utilities > UiTheme > StyleSuccessButton]
        // [AMAÇ: Olumlu işlem butonu yumuşak yeşil]
        // [İÇERİK: StyleFlatButton(Success, SuccessHover, beyaz yazı)]
        public static void StyleSuccessButton(Button button) => StyleFlatButton(button, Success, SuccessHover, Color.White);

        // [BÖLÜM: Utilities > UiTheme > StyleDangerButton]
        // [AMAÇ: Silme butonu yumuşak gül rengi]
        // [İÇERİK: StyleFlatButton(Danger, DangerHover, beyaz yazı)]
        public static void StyleDangerButton(Button button) => StyleFlatButton(button, Danger, DangerHover, Color.White);

        // [BÖLÜM: Utilities > UiTheme > StyleWarningButton]
        // [AMAÇ: Dikkat gerektiren işlem (ör. PDF yazdır) yumuşak amber]
        // [İÇERİK: Amber zeminde koyu metin daha okunaklıdır]
        public static void StyleWarningButton(Button button) => StyleFlatButton(button, Warning, WarningHover, TextPrimary);

        // [BÖLÜM: Utilities > UiTheme > StyleSecondaryButton]
        // [AMAÇ: Temizle/Yeni gibi ikincil butonlar: kart rengi zemin + ince kenarlık]
        // [İÇERİK: StyleFlatButton(InputBack, SecondaryHover, TextPrimary) + 1px kenarlık]
        public static void StyleSecondaryButton(Button button)
        {
            StyleFlatButton(button, InputBack, SecondaryHover, TextPrimary);
            if (button == null) return;
            button.FlatAppearance.BorderSize = 1;
            button.FlatAppearance.BorderColor = Border;
        }

        // [BÖLÜM: Utilities > UiTheme > StyleFlatButton]
        // [AMAÇ: Tüm buton stillerinin ortak çekirdeği]
        // [İÇERİK: FlatStyle.Flat, kenarlıksız, el imleci; hover rengi FlatAppearance ile (olay birikmez)]
        private static void StyleFlatButton(Button button, Color back, Color hover, Color fore)
        {
            if (button == null) return;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = hover;
            button.FlatAppearance.MouseDownBackColor = hover;
            button.BackColor = back;
            button.ForeColor = fore;
            button.Cursor = Cursors.Hand;
            button.UseVisualStyleBackColor = false;
        }

        // [BÖLÜM: Utilities > UiTheme > StyleSidebarButton]
        // [AMAÇ: Yan menü butonu; aktif sayfa biraz daha açık zemin + solda pastel mavi gösterge çizgisi]
        // [İÇERİK: Aktiflik Tag="active" ile işaretlenir; Paint olayı önce çıkarılıp sonra eklenir (birikmez)]
        public static void StyleSidebarButton(Button button, bool active = false)
        {
            if (button == null) return;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = active ? SidebarActive : SidebarHover;
            button.FlatAppearance.MouseDownBackColor = SidebarActive;
            button.BackColor = active ? SidebarActive : Sidebar;
            button.ForeColor = active ? Color.White : SidebarText;
            button.TextAlign = ContentAlignment.MiddleLeft;
            button.Cursor = Cursors.Hand;
            button.UseVisualStyleBackColor = false;
            button.Tag = active ? "active" : null;
            button.Paint -= SidebarButton_Paint;
            button.Paint += SidebarButton_Paint;
            button.Invalidate();
        }

        // [BÖLÜM: Utilities > UiTheme > SidebarButton_Paint]
        // [AMAÇ: Aktif yan menü butonunun sol kenarına 4px pastel mavi gösterge çizer]
        // [İÇERİK: Tag "active" değilse hiçbir şey çizmez]
        private static void SidebarButton_Paint(object? sender, PaintEventArgs e)
        {
            if (sender is Button { Tag: "active" } button)
            {
                using var brush = new SolidBrush(SidebarIndicator);
                e.Graphics.FillRectangle(brush, 0, 8, 4, button.Height - 16);
            }
        }

        // [BÖLÜM: Utilities > UiTheme > StyleDataGridView]
        // [AMAÇ: Listeleme grid'lerini sakin ve okunaklı tablo görünümüne getirir]
        // [İÇERİK: Satır başlığı yok, tam satır seçimi, salt okunur, ~34px satır yüksekliği,
        //          yumuşak tonlu başlık satırı, çok hafif zebra satırlar, pastel mavi seçim + koyu metin]
        public static void StyleDataGridView(DataGridView grid)
        {
            if (grid == null) return;
            grid.BackgroundColor = Surface;
            grid.BorderStyle = BorderStyle.None;
            grid.GridColor = Border;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.RowHeadersVisible = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.EnableHeadersVisualStyles = false;

            // [BÖLÜM: Utilities > UiTheme > StyleDataGridView > Başlık stili]
            // [AMAÇ: Siyah/lacivert yerine yumuşak mavi-gri başlık]
            // [İÇERİK: Seçim rengi de aynı tutulur ki başlık tıklanınca renk değişmesin]
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.ColumnHeadersHeight = 36;
            grid.ColumnHeadersDefaultCellStyle.BackColor = HeaderBack;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = HeaderText;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = HeaderBack;
            grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = HeaderText;
            grid.ColumnHeadersDefaultCellStyle.Font = FontBold;
            grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 0, 0);

            // [BÖLÜM: Utilities > UiTheme > StyleDataGridView > Hücre stili]
            // [AMAÇ: Rahat satır yüksekliği, pastel seçim, çok hafif zebra]
            // [İÇERİK: Seçili satır yazısı koyu kalır (okunabilirlik)]
            grid.DefaultCellStyle.BackColor = Surface;
            grid.DefaultCellStyle.ForeColor = TextPrimary;
            grid.DefaultCellStyle.Font = FontRegular;
            grid.DefaultCellStyle.SelectionBackColor = SelectionBack;
            grid.DefaultCellStyle.SelectionForeColor = TextPrimary;
            grid.DefaultCellStyle.Padding = new Padding(8, 0, 0, 0);
            grid.AlternatingRowsDefaultCellStyle.BackColor = SurfaceAlt;
            grid.RowTemplate.Height = 34;
        }

        // [BÖLÜM: Utilities > UiTheme > StyleGroupBox]
        // [AMAÇ: GroupBox'ı kart yüzeyi rengine ve yumuşak başlık rengine getirir]
        // [İÇERİK: Font/Padding değiştirilmez (Designer'daki açık fontlar korunur, yerleşim kaymaz)]
        public static void StyleGroupBox(GroupBox groupBox)
        {
            if (groupBox == null) return;
            groupBox.BackColor = Surface;
            groupBox.ForeColor = TextMuted;
            foreach (Control child in groupBox.Controls)
            {
                if (child is Label or CheckBox or RadioButton)
                    child.ForeColor = TextPrimary;
            }
        }

        // [BÖLÜM: Utilities > UiTheme > StyleInputs]
        // [AMAÇ: Bir kapsayıcıdaki tüm giriş kontrollerini (TextBox, ComboBox, NumericUpDown, DateTimePicker) tek renge getirir]
        // [İÇERİK: Özyinelemeli dolaşır; kenarlık FixedSingle, zemin InputBack]
        public static void StyleInputs(Control container)
        {
            if (container == null) return;
            foreach (Control child in container.Controls)
            {
                switch (child)
                {
                    case TextBox textBox:
                        textBox.BorderStyle = BorderStyle.FixedSingle;
                        textBox.BackColor = textBox.ReadOnly ? SurfaceAlt : InputBack;
                        textBox.ForeColor = TextPrimary;
                        break;
                    case ComboBox comboBox:
                        comboBox.FlatStyle = FlatStyle.Flat;
                        comboBox.BackColor = InputBack;
                        comboBox.ForeColor = TextPrimary;
                        break;
                    case NumericUpDown numeric:
                        numeric.BorderStyle = BorderStyle.FixedSingle;
                        numeric.BackColor = InputBack;
                        numeric.ForeColor = TextPrimary;
                        break;
                    case DateTimePicker picker:
                        picker.CalendarMonthBackground = InputBack;
                        break;
                }
                if (child.HasChildren && child is not NumericUpDown)
                    StyleInputs(child);
            }
        }

        // [BÖLÜM: Utilities > UiTheme > StyleListView]
        // [AMAÇ: ListView'i grid ile aynı sakin görünüme getirir]
        // [İÇERİK: OwnerDraw: yumuşak başlık, ~34px satır (SmallImageList hilesi), hafif zebra, pastel seçim;
        //          alt öğenin Tag'i TicketStatus ise durum "hap" (pill) olarak çizilir]
        public static void StyleListView(ListView listView)
        {
            if (listView == null) return;
            listView.View = View.Details;
            listView.FullRowSelect = true;
            listView.GridLines = false;
            listView.BorderStyle = BorderStyle.None;
            listView.BackColor = Surface;
            listView.ForeColor = TextPrimary;
            listView.HideSelection = true;
            listView.OwnerDraw = true;
            listView.SmallImageList ??= new ImageList { ImageSize = new Size(1, 34) };

            listView.DrawColumnHeader -= ListView_DrawColumnHeader;
            listView.DrawColumnHeader += ListView_DrawColumnHeader;
            listView.DrawItem -= ListView_DrawItem;
            listView.DrawItem += ListView_DrawItem;
            listView.DrawSubItem -= ListView_DrawSubItem;
            listView.DrawSubItem += ListView_DrawSubItem;
        }

        // [BÖLÜM: Utilities > UiTheme > ListView_DrawColumnHeader]
        // [AMAÇ: ListView başlığını yumuşak mavi-gri zeminde çizer]
        // [İÇERİK: Sola hizalı yarı kalın metin, sol iç boşluk 8px]
        private static void ListView_DrawColumnHeader(object? sender, DrawListViewColumnHeaderEventArgs e)
        {
            using var back = new SolidBrush(HeaderBack);
            e.Graphics.FillRectangle(back, e.Bounds);
            var textBounds = new Rectangle(e.Bounds.X + 8, e.Bounds.Y, e.Bounds.Width - 12, e.Bounds.Height);
            var flags = TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis |
                        (e.Header?.TextAlign == HorizontalAlignment.Right ? TextFormatFlags.Right : TextFormatFlags.Left);
            TextRenderer.DrawText(e.Graphics, e.Header?.Text, FontBold, textBounds, HeaderText, flags);
        }

        // [BÖLÜM: Utilities > UiTheme > ListView_DrawItem]
        // [AMAÇ: Satır çizimini alt öğe (DrawSubItem) olayına bırakır]
        // [İÇERİK: Details görünümünde her hücre DrawSubItem ile çizilir]
        private static void ListView_DrawItem(object? sender, DrawListViewItemEventArgs e)
        {
            e.DrawDefault = false;
        }

        // [BÖLÜM: Utilities > UiTheme > ListView_DrawSubItem]
        // [AMAÇ: Her hücreyi zemin (zebra/seçim), metin ve gerekiyorsa durum hapı ile çizer]
        // [İÇERİK: Alt kenarda ince ayırıcı çizgi; metin dikey ortalı]
        private static void ListView_DrawSubItem(object? sender, DrawListViewSubItemEventArgs e)
        {
            if (e.Item == null || e.SubItem == null) return;
            Color back = e.Item.Selected ? SelectionBack : (e.ItemIndex % 2 == 1 ? SurfaceAlt : Surface);
            using (var brush = new SolidBrush(back))
                e.Graphics.FillRectangle(brush, e.Bounds);
            using (var pen = new Pen(Border))
                e.Graphics.DrawLine(pen, e.Bounds.Left, e.Bounds.Bottom - 1, e.Bounds.Right, e.Bounds.Bottom - 1);

            if (e.SubItem.Tag is TicketStatus status)
            {
                DrawStatusPill(e.Graphics, e.Bounds, status);
                return;
            }

            var textBounds = new Rectangle(e.Bounds.X + 8, e.Bounds.Y, e.Bounds.Width - 14, e.Bounds.Height);
            var flags = TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis |
                        (e.Header?.TextAlign == HorizontalAlignment.Right ? TextFormatFlags.Right : TextFormatFlags.Left);
            TextRenderer.DrawText(e.Graphics, e.SubItem.Text, FontRegular, textBounds, TextPrimary, flags);
        }

        // [BÖLÜM: Utilities > UiTheme > StyleSidebarPanel]
        // [AMAÇ: Yan menü panelinin zemin rengini ayarlar]
        // [İÇERİK: Sidebar + SidebarText]
        public static void StyleSidebarPanel(Panel panel)
        {
            if (panel == null) return;
            panel.BackColor = Sidebar;
            panel.ForeColor = SidebarText;
        }

        // [BÖLÜM: Utilities > UiTheme > StyleHeadingLabel]
        // [AMAÇ: Sayfa başlığı rengi]
        // [İÇERİK: Font Designer'da açıkça tanımlıdır]
        public static void StyleHeadingLabel(Label label)
        {
            if (label == null) return;
            label.ForeColor = TextPrimary;
        }

        // [BÖLÜM: Utilities > UiTheme > StyleMutedLabel]
        // [AMAÇ: Açıklama/alt başlık etiketlerini soluk renkte gösterir]
        // [İÇERİK: Null etiket güvenli şekilde atlanır]
        public static void StyleMutedLabel(Label label)
        {
            if (label == null) return;
            label.ForeColor = TextMuted;
        }

        // [BÖLÜM: Utilities > UiTheme > MakeCard]
        // [AMAÇ: Bir Panel'i yuvarlak köşeli, ince kenarlıklı "kart" görünümüne getirir]
        // [İÇERİK: Zemin Surface; Paint'te köşeler üst kapsayıcının rengiyle doldurulup 10px yarıçaplı kenarlık çizilir]
        public static void MakeCard(Panel panel)
        {
            if (panel == null) return;
            panel.BackColor = Surface;
            panel.Paint -= Card_Paint;
            panel.Paint += Card_Paint;
            panel.Resize -= Card_Resize;
            panel.Resize += Card_Resize;
        }

        // [BÖLÜM: Utilities > UiTheme > Card_Resize]
        // [AMAÇ: Kart boyutu değişince kenarlığın yeniden çizilmesini sağlar]
        // [İÇERİK: Invalidate çağrısı]
        private static void Card_Resize(object? sender, EventArgs e)
        {
            (sender as Control)?.Invalidate();
        }

        // [BÖLÜM: Utilities > UiTheme > Card_Paint]
        // [AMAÇ: Yuvarlak köşe ve yumuşak kenarlık çizimi]
        // [İÇERİK: AntiAlias; köşe dışı alanlar Parent.BackColor ile boyanır]
        private static void Card_Paint(object? sender, PaintEventArgs e)
        {
            if (sender is not Control card) return;
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var rect = new Rectangle(0, 0, card.Width - 1, card.Height - 1);
            using GraphicsPath path = RoundedRect(rect, 10);
            using (var outside = new Region(new Rectangle(0, 0, card.Width, card.Height)))
            {
                outside.Exclude(path);
                using var parentBrush = new SolidBrush(card.Parent?.BackColor ?? Background);
                g.FillRegion(parentBrush, outside);
            }
            using var pen = new Pen(Border);
            g.DrawPath(pen, path);
        }

        // [BÖLÜM: Utilities > UiTheme > RoundedRect]
        // [AMAÇ: Yuvarlak köşeli dikdörtgen yolu (GraphicsPath) üretir]
        // [İÇERİK: Kart ve durum hapı çiziminde ortak kullanılır]
        public static GraphicsPath RoundedRect(Rectangle rect, int radius)
        {
            int d = Math.Min(radius * 2, Math.Min(rect.Width, rect.Height));
            var path = new GraphicsPath();
            if (d <= 0)
            {
                path.AddRectangle(rect);
                return path;
            }
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        // [BÖLÜM: Utilities > UiTheme > GetStatusColor]
        // [AMAÇ: Fiş durumuna göre pastel renk döndürür]
        // [İÇERİK: Received gri-mavi, InRepair pastel mavi, Completed yumuşak yeşil, Delivered yumuşak teal]
        public static Color GetStatusColor(TicketStatus status)
        {
            return status switch
            {
                TicketStatus.Received => ColorTranslator.FromHtml("#9AA8B8"),
                TicketStatus.InRepair => ColorTranslator.FromHtml("#6C9BD2"),
                TicketStatus.Completed => ColorTranslator.FromHtml("#7FB59A"),
                TicketStatus.Delivered => ColorTranslator.FromHtml("#7AAFB0"),
                _ => TextMuted
            };
        }

        // [BÖLÜM: Utilities > UiTheme > Blend]
        // [AMAÇ: İki rengi verilen oranda karıştırır]
        // [İÇERİK: amount = 0 → a, amount = 1 → b; hap zemini (açık ton) ve hap yazısı (koyu ton) için]
        public static Color Blend(Color a, Color b, double amount)
        {
            int Mix(int x, int y) => (int)Math.Round(x + (y - x) * amount);
            return Color.FromArgb(Mix(a.R, b.R), Mix(a.G, b.G), Mix(a.B, b.B));
        }

        // [BÖLÜM: Utilities > UiTheme > DrawStatusPill]
        // [AMAÇ: Hücre içinde durum adını yumuşak renkli yuvarlak "hap" olarak çizer]
        // [İÇERİK: Zemin = durum renginin çok açık tonu, yazı = aynı rengin koyu tonu (yeterli kontrast);
        //          DataGridView CellPainting ve ListView DrawSubItem tarafından kullanılır]
        public static void DrawStatusPill(Graphics g, Rectangle cell, TicketStatus status)
        {
            Color baseColor = GetStatusColor(status);
            Color back = Blend(baseColor, Color.White, 0.70);
            Color fore = Blend(baseColor, Color.Black, 0.50);
            string text = status == TicketStatus.InRepair ? "In Repair" : status.ToString();

            Size textSize = TextRenderer.MeasureText(g, text, FontSmall);
            int height = Math.Min(cell.Height - 10, textSize.Height + 6);
            var pill = new Rectangle(cell.X + 8, cell.Y + (cell.Height - height) / 2, textSize.Width + 16, height);

            var oldMode = g.SmoothingMode;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (GraphicsPath path = RoundedRect(pill, height / 2))
            using (var brush = new SolidBrush(back))
                g.FillPath(brush, path);
            g.SmoothingMode = oldMode;
            TextRenderer.DrawText(g, text, FontSmall, pill, fore,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        }

        // [BÖLÜM: Utilities > UiTheme > CreateKpiCard]
        // [AMAÇ: Dashboard için başlık + büyük değer gösteren yuvarlak köşeli kart (Panel) üretir]
        // [İÇERİK: Üstte küçük renkli nokta + soluk başlık, altta büyük değer.
        //          Değer etiketi Name="lblValue" ile bulunup sonradan güncellenebilir]
        public static Panel CreateKpiCard(string title, string value, Color accent)
        {
            var card = new Panel
            {
                Size = new Size(200, 108),
                Margin = new Padding(0, 0, 16, 0),
                Padding = new Padding(18, 14, 14, 12)
            };
            MakeCard(card);

            var lblValue = new Label
            {
                Name = "lblValue",
                Text = value,
                Dock = DockStyle.Fill,
                Font = FontKpiValue,
                ForeColor = TextPrimary,
                TextAlign = ContentAlignment.MiddleLeft,
                AutoEllipsis = true
            };
            var lblTitle = new Label
            {
                Name = "lblTitle",
                Text = "      " + title,
                Dock = DockStyle.Top,
                Height = 24,
                Font = FontRegular,
                ForeColor = TextMuted,
                AutoEllipsis = true
            };

            // [BÖLÜM: Utilities > UiTheme > CreateKpiCard > Renk noktası]
            // [AMAÇ: Başlığın solunda kartın anlam rengini taşıyan küçük yuvarlak]
            // [İÇERİK: Paint ile çizilir; başlık metni boşlukla sağa itilmiştir]
            lblTitle.Paint += (_, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using var brush = new SolidBrush(accent);
                int size = 10;
                e.Graphics.FillEllipse(brush, 1, (lblTitle.Height - size) / 2, size, size);
            };

            card.Controls.Add(lblValue);
            card.Controls.Add(lblTitle);
            return card;
        }
    }
}
