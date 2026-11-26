// [DOSYA: DialogHelper.cs] [KATMAN: Utilities]
// [AÇIKLAMA: Mesaj kutuları, onay penceresi, dosya kaydetme diyaloğu ve dosya açma için ortak yardımcı]

using System.Diagnostics;

namespace TeknikServisOtomasyonu.Utilities
{
    // [BÖLÜM: Utilities > DialogHelper]
    // [AMAÇ: Formlarda tekrar eden MessageBox / SaveFileDialog kodunu tek yerde toplar]
    // [İÇERİK: ShowError, ShowInfo, ShowWarning, Confirm, AskSavePath, OpenFile]
    public static class DialogHelper
    {
        // [BÖLÜM: DialogHelper > Başlıklar]
        // [AMAÇ: Mesaj kutusu başlıklarının tek yerden yönetilmesi]
        private const string ErrorCaption = "Error";
        private const string InfoCaption = "Information";
        private const string WarningCaption = "Warning";
        private const string ConfirmCaption = "Confirm";

        // [BÖLÜM: DialogHelper > ShowError]
        // [AMAÇ: Kırmızı hata ikonu ile mesaj gösterir]
        public static void ShowError(string message)
        {
            MessageBox.Show(message, ErrorCaption, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        // [BÖLÜM: DialogHelper > ShowInfo]
        // [AMAÇ: Bilgi ikonu ile mesaj gösterir (ör. "Kayıt eklendi")]
        public static void ShowInfo(string message)
        {
            MessageBox.Show(message, InfoCaption, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // [BÖLÜM: DialogHelper > ShowWarning]
        // [AMAÇ: Uyarı ikonu ile mesaj gösterir (ör. doğrulama hataları)]
        public static void ShowWarning(string message)
        {
            MessageBox.Show(message, WarningCaption, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        // [BÖLÜM: DialogHelper > Confirm]
        // [AMAÇ: Evet/Hayır sorusu sorar; kullanıcı "Yes" derse true döner (ör. silme onayı)]
        public static bool Confirm(string message)
        {
            return MessageBox.Show(message, ConfirmCaption, MessageBoxButtons.YesNo,
                       MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes;
        }

        // [BÖLÜM: DialogHelper > AskSavePath]
        // [AMAÇ: Kaydetme diyaloğu açar; seçilen yolu, iptal edilirse null döndürür]
        // [İÇERİK: filter örneği: "PDF files (*.pdf)|*.pdf" veya "Excel files (*.xlsx)|*.xlsx"]
        public static string? AskSavePath(string defaultFileName, string filter)
        {
            using var dialog = new SaveFileDialog
            {
                FileName = defaultFileName,
                Filter = filter,
                OverwritePrompt = true,
                AddExtension = true,
                InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)
            };
            return dialog.ShowDialog() == DialogResult.OK ? dialog.FileName : null;
        }

        // [BÖLÜM: DialogHelper > OpenFile]
        // [AMAÇ: Üretilen PDF/Excel dosyasını varsayılan programla açar]
        // [İÇERİK: UseShellExecute=true; açılamazsa loglanır ve kullanıcıya uyarı gösterilir]
        public static void OpenFile(string path)
        {
            try
            {
                Process.Start(new ProcessStartInfo(path) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                Logger.Error("Could not open file: " + path, ex);
                ShowWarning("The file was saved but could not be opened automatically:\n" + path);
            }
        }
    }
}
