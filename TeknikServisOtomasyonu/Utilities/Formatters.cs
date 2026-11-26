// [DOSYA: Formatters.cs] [KATMAN: Utilities]
// [AÇIKLAMA: Para birimi (Türk lirası) ve tarih biçimlendirme yardımcıları - PDF, Excel ve formlarda ortak kullanılır]

using System.Globalization;

namespace TeknikServisOtomasyonu.Utilities
{
    // [BÖLÜM: Utilities > Formatters]
    // [AMAÇ: Uygulama genelinde tutarlı para ve tarih gösterimi sağlar]
    // [İÇERİK: tr-TR kültürü, FormatCurrency, FormatDate, FormatDateTime]
    public static class Formatters
    {
        // [BÖLÜM: Formatters > Kültür]
        // [AMAÇ: Türk lirası sembolü (₺) ve binlik/ondalık ayırıcıları (1.250,00) için tr-TR kültürü]
        public static readonly CultureInfo TurkishCulture = CultureInfo.GetCultureInfo("tr-TR");

        // [BÖLÜM: Formatters > Tarih kalıpları]
        // [AMAÇ: Tarih gösteriminde tek bir standart kullanmak]
        public const string DateFormat = "dd.MM.yyyy";
        public const string DateTimeFormat = "dd.MM.yyyy HH:mm";

        // [BÖLÜM: Formatters > FormatCurrency]
        // [AMAÇ: Tutarı "₺1.250,00" biçiminde döndürür]
        // [İÇERİK: Sembol başa sabitlenir; negatif tutarlarda eksi işareti sembolden önce gelir]
        public static string FormatCurrency(decimal amount)
        {
            string number = Math.Abs(amount).ToString("N2", TurkishCulture);
            return (amount < 0 ? "-" : string.Empty) + "₺" + number;
        }

        // [BÖLÜM: Formatters > FormatDate]
        // [AMAÇ: Tarihi "26.11.2026" biçiminde döndürür; null ise "-" döner]
        public static string FormatDate(DateTime? date)
        {
            return date.HasValue ? date.Value.ToString(DateFormat, TurkishCulture) : "-";
        }

        // [BÖLÜM: Formatters > FormatDateTime]
        // [AMAÇ: Tarih + saati "26.11.2026 14:30" biçiminde döndürür; null ise "-" döner]
        public static string FormatDateTime(DateTime? date)
        {
            return date.HasValue ? date.Value.ToString(DateTimeFormat, TurkishCulture) : "-";
        }

        // [BÖLÜM: Formatters > FormatTicketNo]
        // [AMAÇ: Fiş numarasını "#00012" biçiminde döndürür]
        public static string FormatTicketNo(int id) => "#" + id.ToString("D5");
    }
}
