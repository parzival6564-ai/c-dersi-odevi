// [DOSYA: FormHelper.cs] [KATMAN: Forms (Arayüz)]
// [AÇIKLAMA: Formlarda ortak kullanılan küçük yardımcılar - beklenmeyen hata gösterimi, ComboBox öğesi, durum hücresi çizimi]

using TeknikServisOtomasyonu.Entities;
using TeknikServisOtomasyonu.Utilities;

namespace TeknikServisOtomasyonu.Forms
{
    // [BÖLÜM: Forms > FormHelper]
    // [AMAÇ: Tüm formlarda tekrar eden hata gösterme, durum hapı çizimi ve kontrol kilitleme kodunu tek yerde toplar]
    // [İÇERİK: ShowUnexpectedError, IsOpenStatus, PaintStatusCell, SetControlsEnabled + ComboItem yardımcı sınıfı]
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

        // [BÖLÜM: Forms > FormHelper > IsOpenStatus]
        // [AMAÇ: Fişin hâlâ üzerinde çalışılıyor olup olmadığını döndürür (dashboard "Open Tickets" ile aynı tanım)]
        // [İÇERİK: Received ve InRepair açık; Completed ve Delivered kapalı sayılır]
        public static bool IsOpenStatus(TicketStatus status)
        {
            return status == TicketStatus.Received || status == TicketStatus.InRepair;
        }

        // [BÖLÜM: Forms > FormHelper > PaintStatusCell]
        // [AMAÇ: DataGridView'deki durum hücresini yumuşak renkli "hap" (pill) olarak çizer]
        // [İÇERİK: CellPainting olayından çağrılır; hücrenin Tag/Value değeri TicketStatus olmalıdır.
        //          Zemin (seçim/zebra) önce normal çizilir, ardından UiTheme.DrawStatusPill ile hap eklenir]
        public static void PaintStatusCell(DataGridView grid, DataGridViewCellPaintingEventArgs e, string statusColumnName)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || grid.Columns[e.ColumnIndex].Name != statusColumnName)
                return;
            if (grid.Rows[e.RowIndex].Cells[e.ColumnIndex].Tag is not TicketStatus status)
                return;

            e.PaintBackground(e.CellBounds, true);
            UiTheme.DrawStatusPill(e.Graphics!, e.CellBounds, status);
            e.Handled = true;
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
