// [DOSYA: AboutForm.cs] [KATMAN: Forms (Arayüz)]
// [AÇIKLAMA: Uygulama, sürüm, ders ve kullanılan teknolojiler hakkında bilgi penceresi]

using TeknikServisOtomasyonu.Utilities;

namespace TeknikServisOtomasyonu.Forms
{
    // [BÖLÜM: Forms > AboutForm]
    // [AMAÇ: Help > About menüsünden açılan küçük bilgi penceresi]
    public partial class AboutForm : Form
    {
        // [BÖLÜM: Forms > AboutForm > Kurucu]
        // [AMAÇ: Designer kontrollerini yükler ve temayı uygular]
        public AboutForm()
        {
            InitializeComponent();
            UiTheme.ApplyForm(this);
            BackColor = UiTheme.Surface;
            pnlTop.BackColor = UiTheme.Sidebar;
            lblLogo.BackColor = UiTheme.Accent;
            UiTheme.StyleMutedLabel(lblTeam);
            UiTheme.StyleGroupBox(grpTech);
            UiTheme.StylePrimaryButton(btnClose);
        }

        // [BÖLÜM: Forms > AboutForm > AboutForm_Load]
        // [AMAÇ: Sürüm numarasını derleme bilgisinden (Application.ProductVersion) okur]
        private void AboutForm_Load(object? sender, EventArgs e)
        {
            string version = Application.ProductVersion.Split('+')[0];
            lblVersion.Text = "Version " + version;
        }
    }
}
