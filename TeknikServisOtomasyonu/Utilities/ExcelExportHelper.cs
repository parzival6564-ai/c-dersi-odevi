// [DOSYA: ExcelExportHelper.cs] [KATMAN: Utilities]
// [AÇIKLAMA: DataTable / DataGridView verisini ClosedXML ile biçimlendirilmiş .xlsx dosyasına aktaran yardımcı sınıf]

using System.Data;
using System.Reflection;
using ClosedXML.Excel;

namespace TeknikServisOtomasyonu.Utilities
{
    // [BÖLÜM: Utilities > ExcelExportHelper]
    // [AMAÇ: Rapor ve listeleri Excel'e aktarır]
    // [İÇERİK: ExportDataTable, ExportDataGridView, ToDataTable<T> (reflection ile liste -> tablo)]
    public static class ExcelExportHelper
    {
        // [BÖLÜM: ExcelExportHelper > Biçim sabitleri]
        // [AMAÇ: Excel sayı/tarih formatları ve başlık rengi]
        private const string MoneyFormat = "#,##0.00 \"₺\"";
        private const string IntegerFormat = "#,##0";
        private const string DateFormat = "dd.mm.yyyy hh:mm";
        private static readonly XLColor HeaderFill = XLColor.FromHtml("#1E2A3A");

        // [BÖLÜM: ExcelExportHelper > ExportDataTable]
        // [AMAÇ: DataTable'ı başlık satırı, kalın+renkli sütun başlıkları ve filtrelerle Excel'e yazar]
        // [İÇERİK: Opsiyonel başlık satırı, InsertTable yerine hücre hücre yazım, auto-filter,
        //          ondalık sütunlara para formatı, sabitlenmiş başlık, otomatik sütun genişliği]
        public static void ExportDataTable(DataTable data, string filePath, string sheetName = "Report", string? title = null)
        {
            if (data == null) throw new ArgumentNullException(nameof(data));
            if (string.IsNullOrWhiteSpace(filePath)) throw new ArgumentException("File path is required.", nameof(filePath));

            using var workbook = new XLWorkbook();
            var sheet = workbook.Worksheets.Add(SafeSheetName(sheetName));
            int colCount = Math.Max(1, data.Columns.Count);
            int row = 1;

            // [BÖLÜM: ExportDataTable > Başlık satırı]
            // [AMAÇ: Rapor adı ve oluşturulma tarihi (birleştirilmiş hücrelerde)]
            if (!string.IsNullOrWhiteSpace(title))
            {
                var titleRange = sheet.Range(row, 1, row, colCount);
                titleRange.Merge();
                titleRange.FirstCell().Value = title;
                titleRange.Style.Font.Bold = true;
                titleRange.Style.Font.FontSize = 14;
                row++;

                var dateRange = sheet.Range(row, 1, row, colCount);
                dateRange.Merge();
                dateRange.FirstCell().Value = "Generated: " + Formatters.FormatDateTime(DateTime.Now);
                dateRange.Style.Font.Italic = true;
                dateRange.Style.Font.FontColor = XLColor.Gray;
                row += 2;
            }

            int headerRow = row;

            // [BÖLÜM: ExportDataTable > Sütun başlıkları]
            // [AMAÇ: Koyu lacivert zemin, beyaz kalın yazı]
            for (int c = 0; c < data.Columns.Count; c++)
            {
                var cell = sheet.Cell(headerRow, c + 1);
                cell.Value = data.Columns[c].Caption;
                cell.Style.Font.Bold = true;
                cell.Style.Font.FontColor = XLColor.White;
                cell.Style.Fill.BackgroundColor = HeaderFill;
                cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            }

            // [BÖLÜM: ExportDataTable > Veri satırları]
            // [AMAÇ: Her hücreyi tipine uygun şekilde (sayı, tarih, metin) yazar]
            for (int r = 0; r < data.Rows.Count; r++)
            {
                for (int c = 0; c < data.Columns.Count; c++)
                {
                    SetCellValue(sheet.Cell(headerRow + 1 + r, c + 1), data.Rows[r][c]);
                }
            }

            // [BÖLÜM: ExportDataTable > Sütun formatları]
            // [AMAÇ: decimal/double -> para formatı, tam sayı -> binlik ayırıcı, DateTime -> tarih formatı]
            int lastRow = headerRow + Math.Max(1, data.Rows.Count);
            for (int c = 0; c < data.Columns.Count; c++)
            {
                Type type = Nullable.GetUnderlyingType(data.Columns[c].DataType) ?? data.Columns[c].DataType;
                var range = sheet.Range(headerRow + 1, c + 1, lastRow, c + 1);
                if (type == typeof(decimal) || type == typeof(double) || type == typeof(float))
                    range.Style.NumberFormat.Format = MoneyFormat;
                else if (type == typeof(int) || type == typeof(long) || type == typeof(short))
                    range.Style.NumberFormat.Format = IntegerFormat;
                else if (type == typeof(DateTime))
                    range.Style.DateFormat.Format = DateFormat;
            }

            // [BÖLÜM: ExportDataTable > Filtre, sabitleme, genişlik]
            // [AMAÇ: Kullanıcı Excel'de hemen filtreleyebilsin, kaydırırken başlık görünür kalsın]
            if (data.Columns.Count > 0)
            {
                sheet.Range(headerRow, 1, lastRow, data.Columns.Count).SetAutoFilter();
                sheet.SheetView.FreezeRows(headerRow);
                sheet.Columns(1, data.Columns.Count).AdjustToContents(headerRow, lastRow);
                foreach (var column in sheet.Columns(1, data.Columns.Count))
                {
                    if (column.Width > 60) column.Width = 60;
                    if (column.Width < 10) column.Width = 10;
                }
            }

            EnsureDirectory(filePath);
            workbook.SaveAs(filePath);
            Logger.Info($"Excel exported: {filePath} ({data.Rows.Count} rows)");
        }

        // [BÖLÜM: ExcelExportHelper > ExportDataGridView]
        // [AMAÇ: Ekrandaki DataGridView'i yalnız görünür sütunlarıyla ve başlık metinleriyle Excel'e aktarır]
        // [İÇERİK: Grid -> DataTable dönüşümü (DisplayIndex sırasıyla), ardından ExportDataTable çağrısı]
        public static void ExportDataGridView(DataGridView grid, string filePath, string sheetName = "Data")
        {
            if (grid == null) throw new ArgumentNullException(nameof(grid));

            var columns = grid.Columns.Cast<DataGridViewColumn>()
                              .Where(col => col.Visible)
                              .OrderBy(col => col.DisplayIndex)
                              .ToList();

            var table = new DataTable(sheetName);

            // [BÖLÜM: ExportDataGridView > Sütunlar]
            // [AMAÇ: Sütun tipini ValueType'tan alır (yoksa string); aynı başlık iki kez gelirse benzersizleştirir]
            foreach (var col in columns)
            {
                Type type = Nullable.GetUnderlyingType(col.ValueType ?? typeof(string)) ?? col.ValueType ?? typeof(string);
                if (!IsSimpleType(type)) type = typeof(string);
                string name = string.IsNullOrWhiteSpace(col.HeaderText) ? col.Name : col.HeaderText;
                string unique = name;
                int n = 2;
                while (table.Columns.Contains(unique)) unique = name + " " + n++;
                table.Columns.Add(unique, type);
            }

            // [BÖLÜM: ExportDataGridView > Satırlar]
            // [AMAÇ: Yeni kayıt satırını (IsNewRow) atlayarak hücre değerlerini kopyalar]
            foreach (DataGridViewRow gridRow in grid.Rows)
            {
                if (gridRow.IsNewRow) continue;
                var values = new object[columns.Count];
                for (int i = 0; i < columns.Count; i++)
                {
                    object? value = gridRow.Cells[columns[i].Index].Value;
                    Type target = table.Columns[i].DataType;
                    if (value == null || value == DBNull.Value)
                        values[i] = DBNull.Value;
                    else if (target == typeof(string))
                        values[i] = value.ToString() ?? string.Empty;
                    else if (target.IsInstanceOfType(value))
                        values[i] = value;
                    else
                        values[i] = TryConvert(value, target);
                }
                table.Rows.Add(values);
            }

            ExportDataTable(table, filePath, sheetName);
        }

        // [BÖLÜM: ExcelExportHelper > ToDataTable<T>]
        // [AMAÇ: Herhangi bir nesne listesini (ör. List<Customer>) DataTable'a çevirir]
        // [İÇERİK: Reflection ile public, okunabilir ve basit tipteki (string, sayı, tarih, bool, enum) özellikler sütun olur]
        public static DataTable ToDataTable<T>(IEnumerable<T> items)
        {
            var table = new DataTable(typeof(T).Name);
            var props = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance)
                                 .Where(p => p.CanRead && p.GetIndexParameters().Length == 0 && IsSimpleType(p.PropertyType))
                                 .ToList();

            // [BÖLÜM: ToDataTable > Sütunlar]
            // [AMAÇ: Enum'lar metin olarak, nullable tipler alt tipleriyle eklenir]
            foreach (var prop in props)
            {
                Type type = Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType;
                if (type.IsEnum) type = typeof(string);
                table.Columns.Add(prop.Name, type);
            }

            // [BÖLÜM: ToDataTable > Satırlar]
            // [AMAÇ: Her nesnenin özellik değerlerini satır olarak ekler]
            if (items != null)
            {
                foreach (var item in items)
                {
                    if (item == null) continue;
                    var values = new object[props.Count];
                    for (int i = 0; i < props.Count; i++)
                    {
                        object? value = props[i].GetValue(item);
                        if (value == null) values[i] = DBNull.Value;
                        else if (value is Enum) values[i] = value.ToString()!;
                        else values[i] = value;
                    }
                    table.Rows.Add(values);
                }
            }
            return table;
        }

        // [BÖLÜM: ExcelExportHelper > SetCellValue]
        // [AMAÇ: object değeri ClosedXML'in XLCellValue tipine güvenli şekilde atar]
        private static void SetCellValue(IXLCell cell, object? value)
        {
            switch (value)
            {
                case null:
                case DBNull:
                    cell.Value = Blank.Value;
                    break;
                case decimal d: cell.Value = d; break;
                case double db: cell.Value = db; break;
                case float f: cell.Value = f; break;
                case int i: cell.Value = i; break;
                case long l: cell.Value = l; break;
                case short s: cell.Value = s; break;
                case bool b: cell.Value = b ? "Yes" : "No"; break;
                case DateTime dt: cell.Value = dt; break;
                default: cell.Value = value.ToString(); break;
            }
        }

        // [BÖLÜM: ExcelExportHelper > IsSimpleType]
        // [AMAÇ: Excel'e yazılabilecek basit tipleri belirler (koleksiyon ve nesne referansları hariç)]
        private static bool IsSimpleType(Type type)
        {
            Type t = Nullable.GetUnderlyingType(type) ?? type;
            return t.IsPrimitive || t.IsEnum || t == typeof(string) || t == typeof(decimal)
                   || t == typeof(DateTime) || t == typeof(TimeSpan) || t == typeof(Guid);
        }

        // [BÖLÜM: ExcelExportHelper > TryConvert]
        // [AMAÇ: Hücre değerini hedef tipe çevirir; çevrilemezse hücre boş bırakılır]
        private static object TryConvert(object value, Type target)
        {
            try
            {
                return Convert.ChangeType(value, target);
            }
            catch
            {
                return DBNull.Value;
            }
        }

        // [BÖLÜM: ExcelExportHelper > SafeSheetName]
        // [AMAÇ: Excel sayfa adı kurallarına uyar (en fazla 31 karakter, yasak karakterler yok)]
        private static string SafeSheetName(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return "Sheet1";
            foreach (char ch in new[] { ':', '\\', '/', '?', '*', '[', ']' })
                name = name.Replace(ch, '_');
            return name.Length > 31 ? name.Substring(0, 31) : name;
        }

        // [BÖLÜM: ExcelExportHelper > EnsureDirectory]
        // [AMAÇ: Hedef klasör yoksa oluşturur]
        private static void EnsureDirectory(string filePath)
        {
            string? dir = Path.GetDirectoryName(Path.GetFullPath(filePath));
            if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
        }
    }
}
