// [DOSYA: Logger.cs] [KATMAN: Utilities]
// [AÇIKLAMA: logs/app.log dosyasına thread-safe şekilde bilgi/uyarı/hata kaydı yazan statik sınıf]

using System.Text;

namespace TeknikServisOtomasyonu.Utilities
{
    // [BÖLÜM: Utilities > Logger]
    // [AMAÇ: Uygulama olaylarını ve hataları dosyaya kaydeder]
    // [İÇERİK: lock ile eşzamanlı yazma koruması, Info/Warning/Error, asla exception fırlatmama]
    public static class Logger
    {
        // [BÖLÜM: Logger > Alanlar]
        // [AMAÇ: Kilit nesnesi ve log dosyası yolu]
        private static readonly object _sync = new object();

        // [BÖLÜM: Logger > LogDirectory / LogFilePath]
        // [AMAÇ: Log klasörü uygulamanın çalıştığı klasörün altındaki 'logs' klasörüdür]
        public static string LogDirectory => Path.Combine(AppContext.BaseDirectory, "logs");

        // [BÖLÜM: Utilities > Logger > LogFilePath]
        // [AMAÇ: Log kayıtlarının yazıldığı dosyanın tam yolu]
        // [İÇERİK: LogDirectory altında 'app.log']
        public static string LogFilePath => Path.Combine(LogDirectory, "app.log");

        // [BÖLÜM: Logger > Info]
        // [AMAÇ: Bilgi seviyesinde kayıt (ör. kullanıcı girişi, rapor oluşturma)]
        public static void Info(string message) => Write("INFO", message, null);

        // [BÖLÜM: Logger > Warning]
        // [AMAÇ: Uyarı seviyesinde kayıt (ör. hatalı giriş denemesi, düşük stok)]
        public static void Warning(string message) => Write("WARNING", message, null);

        // [BÖLÜM: Logger > Error]
        // [AMAÇ: Hata seviyesinde kayıt; varsa exception detayı (tip, mesaj, stack trace) eklenir]
        public static void Error(string message, Exception? ex = null) => Write("ERROR", message, ex);

        // [BÖLÜM: Logger > Write]
        // [AMAÇ: Satırı "[yyyy-MM-dd HH:mm:ss] [LEVEL] mesaj" biçiminde dosyaya ekler]
        // [İÇERİK: Klasörü oluşturur, lock içinde yazar; loglama hatası uygulamayı asla çökertmez]
        private static void Write(string level, string message, Exception? ex)
        {
            try
            {
                var sb = new StringBuilder();
                sb.Append('[').Append(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")).Append("] [")
                  .Append(level).Append("] ").Append(message);
                if (ex != null)
                {
                    sb.AppendLine().Append(ex.ToString());
                }
                sb.AppendLine();

                lock (_sync)
                {
                    Directory.CreateDirectory(LogDirectory);
                    File.AppendAllText(LogFilePath, sb.ToString(), Encoding.UTF8);
                }
            }
            catch
            {
                // [BÖLÜM: Logger > Son çare]
                // [AMAÇ: Dosyaya yazılamazsa (izin, kilit vb.) sessizce geçilir; aksi halde hata döngüsü oluşur]
            }
        }
    }
}
