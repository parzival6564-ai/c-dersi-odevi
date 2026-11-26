// [DOSYA: UiTheme.cs] [KATMAN: Utilities]
// [AÇIKLAMA: Tüm formlarda ortak modern/flat görünüm - renk paleti, fontlar ve kontrol stillendirme metotları]

using TeknikServisOtomasyonu.Entities;

namespace TeknikServisOtomasyonu.Utilities
{
    // [BÖLÜM: Utilities > UiTheme]
    // [AMAÇ: Formların tek tip, modern ve düz (flat) görünmesini sağlar; koyu lacivert yan menü]
    // [İÇERİK: Renk sabitleri, fontlar, Apply/Style metotları, durum/öncelik renkleri, KPI kartı üretimi.
    //          Designer uyumlu: formun constructor'ında InitializeComponent()'ten SONRA çağrılır]
    public static class UiTheme
    {
        // [BÖLÜM: UiTheme > Renk paleti - yan menü]
        // [AMAÇ: Koyu lacivert yan menü ve üzerine gelme / aktif durum renkleri]
        public static readonly Color Sidebar = Color.FromArgb(30, 42, 58);          // #1E2A3A
        public static readonly Color SidebarHover = Color.FromArgb(44, 60, 82);     // #2C3C52
        public static readonly Color SidebarActive = Color.FromArgb(45, 127, 249);  // Accent ile aynı
        public static readonly Color SidebarText = Color.FromArgb(203, 213, 225);   // #CBD5E1

        // [BÖLÜM: UiTheme > Renk paleti - vurgu ve anlam renkleri]
        // [AMAÇ: Birincil buton, başarı, uyarı, tehlike renkleri ve hover tonları]
        public static readonly Color Accent = Color.FromArgb(45, 127, 249);         // #2D7FF9
        public static readonly Color AccentHover = Color.FromArgb(26, 104, 222);    // #1A68DE
        public static readonly Color Success = Color.FromArgb(34, 160, 107);        // #22A06B
        public static readonly Color SuccessHover = Color.FromArgb(27, 133, 88);
        public static readonly Color Warning = Color.FromArgb(245, 166, 35);        // #F5A623
        public static readonly Color WarningHover = Color.FromArgb(222, 145, 20);
        public static readonly Color Danger = Color.FromArgb(229, 72, 77);          // #E5484D
        public static readonly Color DangerHover = Color.FromArgb(200, 52, 58);

        // [BÖLÜM: UiTheme > Renk paleti - yüzeyler ve metin]
        // [AMAÇ: Arka plan, kart yüzeyi, metin ve kenarlık renkleri]
        public static readonly Color Background = Color.FromArgb(244, 246, 249);    // #F4F6F9
        public static readonly Color Surface = Color.White;
        public static readonly Color SurfaceAlt = Color.FromArgb(248, 250, 252);    // grid alternatif satır
        public static readonly Color SecondaryHover = Color.FromArgb(226, 232, 240);
        public static readonly Color TextPrimary = Color.FromArgb(30, 41, 59);      // #1E293B
        public static readonly Color TextMuted = Color.FromArgb(100, 116, 139);     // #64748B
        public static readonly Color Border = Color.FromArgb(226, 232, 240);        // #E2E8F0
        public static readonly Color SelectionBack = Color.FromArgb(219, 234, 254); // açık mavi seçim

        // [BÖLÜM: UiTheme > Fontlar]
        // [AMAÇ: Segoe UI tabanlı yazı hiyerarşisi (gövde, başlık, sayfa başlığı, KPI değeri)]
        public static readonly Font FontRegular = new Font("Segoe UI", 9.75f, FontStyle.Regular);
        public static readonly Font FontBold = new Font("Segoe UI", 9.75f, FontStyle.Bold);
        public static readonly Font FontSmall = new Font("Segoe UI", 8.25f, FontStyle.Regular);
        public static readonly Font FontHeading = new Font("Segoe UI", 14f, FontStyle.Bold);
        public static readonly Font FontTitle = new Font("Segoe UI", 18f, FontStyle.Bold);
        public static readonly Font FontKpiValue = new Font("Segoe UI", 20f, FontStyle.Bold);

        // [BÖLÜM: UiTheme > ApplyForm]
        // [AMAÇ: Formun arka plan rengini ve varsayılan fontunu ayarlar (alt kontroller fontu miras alır)]
        public static void ApplyForm(Form form)
        {
            if (form == null) return;
            form.BackColor = Background;
            form.ForeColor = TextPrimary;
            form.Font = FontRegular;
        }

        // [BÖLÜM: UiTheme > Buton stilleri]
        // [AMAÇ: Anlamına göre renklendirilmiş flat butonlar]
        public static void StylePrimaryButton(Button button) => StyleFlatButton(button, Accent, AccentHover, Color.White);

        // [BÖLÜM: Utilities > UiTheme > StyleSuccessButton]
        // [AMAÇ: Kaydet/Onayla gibi olumlu işlem butonlarını yeşil stile getirir]
        // [İÇERİK: StyleFlatButton(Success, SuccessHover, beyaz yazı)]
        public static void StyleSuccessButton(Button button) => StyleFlatButton(button, Success, SuccessHover, Color.White);

        // [BÖLÜM: Utilities > UiTheme > StyleDangerButton]
        // [AMAÇ: Sil/İptal gibi tehlikeli işlem butonlarını kırmızı stile getirir]
        // [İÇERİK: StyleFlatButton(Danger, DangerHover, beyaz yazı)]
        public static void StyleDangerButton(Button button) => StyleFlatButton(button, Danger, DangerHover, Color.White);

        // [BÖLÜM: Utilities > UiTheme > StyleWarningButton]
        // [AMAÇ: Dikkat gerektiren işlem butonlarını turuncu stile getirir]
        // [İÇERİK: StyleFlatButton(Warning, WarningHover, beyaz yazı)]
        public static void StyleWarningButton(Button button) => StyleFlatButton(button, Warning, WarningHover, Color.White);

        // [BÖLÜM: Utilities > UiTheme > StyleSecondaryButton]
        // [AMAÇ: Temizle/Kapat gibi ikincil butonları sade (beyaz zemin) stile getirir]
        // [İÇERİK: StyleFlatButton(Surface, SecondaryHover, TextPrimary) + 1px kenarlık]
        public static void StyleSecondaryButton(Button button)
        {
            StyleFlatButton(button, Surface, SecondaryHover, TextPrimary);
            // [AMAÇ: İkincil buton beyaz zeminde kaybolmasın diye ince kenarlık]
            button.FlatAppearance.BorderSize = 1;
            button.FlatAppearance.BorderColor = Border;
        }

        // [BÖLÜM: UiTheme > StyleFlatButton]
        // [AMAÇ: Tüm buton stillerinin ortak çekirdeği]
        // [İÇERİK: FlatStyle.Flat, kenarlıksız, el imleci, padding; hover rengi FlatAppearance ile
        //          (MouseEnter/Leave event'i birikmez, tekrar çağrılsa da güvenli)]
        private static void StyleFlatButton(Button button, Color back, Color hover, Color fore)
        {
            if (button == null) return;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = hover;
            button.FlatAppearance.MouseDownBackColor = hover;
            button.BackColor = back;
            button.ForeColor = fore;
            button.Font = FontBold;
            button.Cursor = Cursors.Hand;
            button.Padding = new Padding(10, 4, 10, 4);
            button.UseVisualStyleBackColor = false;
            if (button.Height < 34) button.Height = 34;
        }

        // [BÖLÜM: UiTheme > StyleSidebarButton]
        // [AMAÇ: Yan menü butonu; aktif sayfa mavi, diğerleri lacivert zeminde açık gri metin]
        // [İÇERİK: Sola hizalı metin, sol iç boşluk, hover rengi; aktif değişince tekrar çağrılabilir]
        public static void StyleSidebarButton(Button button, bool active = false)
        {
            if (button == null) return;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = active ? SidebarActive : SidebarHover;
            button.FlatAppearance.MouseDownBackColor = active ? SidebarActive : SidebarHover;
            button.BackColor = active ? SidebarActive : Sidebar;
            button.ForeColor = active ? Color.White : SidebarText;
            button.Font = active ? FontBold : FontRegular;
            button.TextAlign = ContentAlignment.MiddleLeft;
            button.ImageAlign = ContentAlignment.MiddleLeft;
            button.TextImageRelation = TextImageRelation.ImageBeforeText;
            button.Padding = new Padding(18, 0, 0, 0);
            button.Cursor = Cursors.Hand;
            button.UseVisualStyleBackColor = false;
            if (button.Height < 44) button.Height = 44;
        }

        // [BÖLÜM: UiTheme > StyleDataGridView]
        // [AMAÇ: Listeleme grid'lerini modern tablo görünümüne getirir]
        // [İÇERİK: Satır başlığı yok, tam satır seçimi, salt okunur, tekli seçim, alternatif satır rengi,
        //          koyu başlık, EnableHeadersVisualStyles=false, sütunlar Fill modunda]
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

            // [BÖLÜM: StyleDataGridView > Başlık stili]
            // [AMAÇ: Lacivert zemin, beyaz kalın yazı, sabit yükseklik]
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.ColumnHeadersHeight = 38;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Sidebar;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Sidebar;
            grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = FontBold;
            grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 0, 0, 0);

            // [BÖLÜM: StyleDataGridView > Hücre stili]
            // [AMAÇ: Okunaklı satır yüksekliği, açık mavi seçim, zebra satırlar]
            grid.DefaultCellStyle.BackColor = Surface;
            grid.DefaultCellStyle.ForeColor = TextPrimary;
            grid.DefaultCellStyle.Font = FontRegular;
            grid.DefaultCellStyle.SelectionBackColor = SelectionBack;
            grid.DefaultCellStyle.SelectionForeColor = TextPrimary;
            grid.DefaultCellStyle.Padding = new Padding(6, 0, 0, 0);
            grid.AlternatingRowsDefaultCellStyle.BackColor = SurfaceAlt;
            grid.RowTemplate.Height = 32;
        }

        // [BÖLÜM: UiTheme > StyleGroupBox]
        // [AMAÇ: GroupBox başlığını kalın ve koyu metinle gösterir]
        public static void StyleGroupBox(GroupBox groupBox)
        {
            if (groupBox == null) return;
            groupBox.BackColor = Surface;
            groupBox.ForeColor = TextPrimary;
            groupBox.Font = FontBold;
            // [NOT: Padding burada DEĞİŞTİRİLMEZ - GroupBox'ın DisplayRectangle'ı değişince Anchor'lı
            //       çocuk kontroller (özellikle AutoSize Label'lar) kayıyor ve alttaki kutuların üstüne biniyordu]
            // [AMAÇ: Başlık kalın olsun ama içteki kontroller normal fontta kalsın]
            foreach (Control child in groupBox.Controls)
                child.Font = FontRegular;
        }

        // [BÖLÜM: UiTheme > StyleTextBox]
        // [AMAÇ: Düz kenarlı, beyaz zeminli metin kutusu]
        public static void StyleTextBox(TextBox textBox)
        {
            if (textBox == null) return;
            textBox.BorderStyle = BorderStyle.FixedSingle;
            textBox.BackColor = Surface;
            textBox.ForeColor = TextPrimary;
            textBox.Font = FontRegular;
        }

        // [BÖLÜM: UiTheme > StyleListView]
        // [AMAÇ: ListView'i ayrıntı (Details) modunda, tam satır seçimli ve kenarlıksız gösterir]
        public static void StyleListView(ListView listView)
        {
            if (listView == null) return;
            listView.View = View.Details;
            listView.FullRowSelect = true;
            listView.GridLines = false;
            listView.BorderStyle = BorderStyle.None;
            listView.BackColor = Surface;
            listView.ForeColor = TextPrimary;
            listView.Font = FontRegular;
            listView.HideSelection = false;
        }

        // [BÖLÜM: UiTheme > StyleSidebarPanel]
        // [AMAÇ: Yan menü panelinin zemin rengini ayarlar]
        public static void StyleSidebarPanel(Panel panel)
        {
            if (panel == null) return;
            panel.BackColor = Sidebar;
            panel.ForeColor = SidebarText;
        }

        // [BÖLÜM: UiTheme > StyleHeadingLabel / StyleMutedLabel]
        // [AMAÇ: Sayfa başlığı ve açıklama etiketleri için hazır stiller]
        public static void StyleHeadingLabel(Label label)
        {
            if (label == null) return;
            label.Font = FontHeading;
            label.ForeColor = TextPrimary;
        }

        // [BÖLÜM: Utilities > UiTheme > StyleMutedLabel]
        // [AMAÇ: Açıklama/alt başlık etiketlerini soluk renkte gösterir]
        // [İÇERİK: Null etiket güvenli şekilde atlanır; FontRegular + TextMuted]
        public static void StyleMutedLabel(Label label)
        {
            if (label == null) return;
            label.Font = FontRegular;
            label.ForeColor = TextMuted;
        }

        // [BÖLÜM: UiTheme > GetStatusColor]
        // [AMAÇ: Fiş durumuna göre renk döndürür; grid hücre boyama ve grafik renkleri için]
        public static Color GetStatusColor(TicketStatus status)
        {
            return status switch
            {
                TicketStatus.Received => Color.FromArgb(100, 116, 139),        // gri - yeni kayıt
                TicketStatus.Diagnosing => Color.FromArgb(139, 92, 246),       // mor - inceleniyor
                TicketStatus.WaitingForParts => Warning,                       // amber - parça bekliyor
                TicketStatus.InRepair => Accent,                               // mavi - tamirde
                TicketStatus.Completed => Success,                             // yeşil - tamamlandı
                TicketStatus.Delivered => Color.FromArgb(20, 120, 90),         // koyu yeşil - teslim edildi
                TicketStatus.Cancelled => Danger,                              // kırmızı - iptal
                _ => TextMuted
            };
        }

        // [BÖLÜM: UiTheme > GetPriorityColor]
        // [AMAÇ: Öncelik seviyesine göre renk döndürür (Low -> gri ... Urgent -> kırmızı)]
        public static Color GetPriorityColor(TicketPriority priority)
        {
            return priority switch
            {
                TicketPriority.Low => TextMuted,
                TicketPriority.Normal => Accent,
                TicketPriority.High => Warning,
                TicketPriority.Urgent => Danger,
                _ => TextMuted
            };
        }

        // [BÖLÜM: UiTheme > CreateKpiCard]
        // [AMAÇ: Dashboard için başlık + büyük değer gösteren beyaz kart (Panel) üretir]
        // [İÇERİK: Solda renkli vurgu şeridi, üstte soluk başlık, altta büyük değer.
        //          Değer etiketi Name="lblValue" ile bulunup sonradan güncellenebilir:
        //          ((Label)card.Controls["lblValue"]).Text = "42";]
        public static Panel CreateKpiCard(string title, string value, Color accent)
        {
            var card = new Panel
            {
                Size = new Size(220, 100),
                BackColor = Surface,
                Margin = new Padding(8),
                Padding = new Padding(16, 12, 12, 12)
            };

            // [BÖLÜM: CreateKpiCard > Vurgu şeridi]
            // [AMAÇ: Kartın sol kenarında anlam rengini taşıyan ince şerit]
            var stripe = new Panel { Dock = DockStyle.Left, Width = 4, BackColor = accent, Name = "pnlAccent" };

            // [BÖLÜM: CreateKpiCard > Değer ve başlık etiketleri]
            // [AMAÇ: Dock sırası: önce Fill (değer), sonra Top (başlık) eklenir ki başlık üstte kalsın]
            var lblValue = new Label
            {
                Name = "lblValue",
                Text = value,
                Dock = DockStyle.Fill,
                Font = FontKpiValue,
                ForeColor = TextPrimary,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(8, 0, 0, 0)
            };
            var lblTitle = new Label
            {
                Name = "lblTitle",
                Text = title,
                Dock = DockStyle.Top,
                Height = 24,
                Font = FontRegular,
                ForeColor = TextMuted,
                Padding = new Padding(8, 0, 0, 0)
            };

            card.Controls.Add(lblValue);
            card.Controls.Add(lblTitle);
            card.Controls.Add(stripe);

            // [BÖLÜM: CreateKpiCard > İnce kenarlık]
            // [AMAÇ: Beyaz kartın açık zeminden ayrışması için 1px kenarlık çizer]
            card.Paint += (_, e) =>
            {
                using var pen = new Pen(Border);
                e.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
            };
            return card;
        }
    }
}
