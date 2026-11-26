// [DOSYA: PdfReceiptGenerator.cs] [KATMAN: Utilities]
// [AÇIKLAMA: Servis fişini ve genel tablo raporlarını QuestPDF ile A4 PDF olarak üreten yardımcı sınıf]

using System.Data;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using TeknikServisOtomasyonu.Entities;
using IContainer = QuestPDF.Infrastructure.IContainer;

namespace TeknikServisOtomasyonu.Utilities
{
    // [BÖLÜM: Utilities > PdfReceiptGenerator]
    // [AMAÇ: Müşteriye verilecek servis fişini ve rapor ekranının PDF çıktısını üretir]
    // [İÇERİK: GenerateReceipt (fiş), GenerateTableReport (DataTable -> PDF), ortak renk/yazı sabitleri ve çizim yardımcıları]
    public static class PdfReceiptGenerator
    {
        // [BÖLÜM: PdfReceiptGenerator > Renk sabitleri]
        // [AMAÇ: PDF'te UiTheme ile uyumlu renkler (hex)]
        private const string Navy = "#1E2A3A";
        private const string AccentBlue = "#2D7FF9";
        private const string TextDark = "#1E293B";
        private const string TextMuted = "#64748B";
        private const string BorderLight = "#E2E8F0";
        private const string RowStripe = "#F8FAFC";
        private const string PanelBack = "#F4F6F9";

        // [BÖLÜM: PdfReceiptGenerator > Font ailesi]
        // [AMAÇ: ₺ sembolü ve Türkçe karakterleri (ş, ğ, ı) içeren sistem fontları; ilki yoksa sıradaki denenir]
        private static readonly string[] FontFamilies = { "Segoe UI", "Arial", "Calibri" };

        // [BÖLÜM: PdfReceiptGenerator > Statik constructor]
        // [AMAÇ: QuestPDF ayarlarını sınıf ilk kullanıldığında bir kez yapar (Program.cs'te de ayarlanır)]
        // [İÇERİK: Community lisansı; QuestPDF 2026.9+ sistem fontlarını varsayılan olarak kullanmadığı için
        //          Segoe UI/Arial'e erişim UseSystemFonts=true ile açılır]
        static PdfReceiptGenerator()
        {
            QuestPDF.Settings.License = LicenseType.Community;
            QuestPDF.Settings.UseSystemFonts = true;
        }

        // =====================================================================
        // SERVİS FİŞİ
        // =====================================================================

        // [BÖLÜM: PdfReceiptGenerator > GenerateReceipt]
        // [AMAÇ: Tek bir servis fişini A4 dikey PDF olarak üretir]
        // [İÇERİK: Üst bilgi (firma, fiş no, tarihler), müşteri/cihaz iki sütun, arıza ve teşhis,
        //          durum/öncelik, parça tablosu, toplamlar, imza alanları, sayfa numaralı alt bilgi]
        public static void GenerateReceipt(ServiceTicket ticket, Customer customer, Device device, string filePath,
                                          string companyName = "TechFix Service Center")
        {
            if (ticket == null) throw new ArgumentNullException(nameof(ticket));
            if (customer == null) throw new ArgumentNullException(nameof(customer));
            if (device == null) throw new ArgumentNullException(nameof(device));
            if (string.IsNullOrWhiteSpace(filePath)) throw new ArgumentException("File path is required.", nameof(filePath));

            EnsureDirectory(filePath);

            Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(36);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontFamily(FontFamilies).FontSize(10).FontColor(TextDark));

                    page.Header().Element(c => ComposeReceiptHeader(c, ticket, companyName));
                    page.Content().PaddingVertical(14).Element(c => ComposeReceiptContent(c, ticket, customer, device));
                    page.Footer().Element(c => ComposeFooter(c,
                        "Warranty: Repaired items are covered by a 90-day service warranty for the same fault. " +
                        "Devices not collected within 90 days of completion are not the responsibility of the service center."));
                });
            }).GeneratePdf(filePath);

            Logger.Info($"Receipt PDF generated for ticket {Formatters.FormatTicketNo(ticket.Id)}: {filePath}");
        }

        // [BÖLÜM: GenerateReceipt > ComposeReceiptHeader]
        // [AMAÇ: Solda firma adı + "Service Receipt", sağda fiş numarası ve tarihler; altta mavi çizgi]
        private static void ComposeReceiptHeader(IContainer container, ServiceTicket ticket, string companyName)
        {
            container.BorderBottom(2).BorderColor(AccentBlue).PaddingBottom(10).Row(row =>
            {
                row.RelativeItem().Column(col =>
                {
                    col.Item().Text(companyName).FontSize(20).Bold().FontColor(Navy);
                    col.Item().Text("Service Receipt").FontSize(12).FontColor(TextMuted);
                });

                row.ConstantItem(200).AlignRight().Column(col =>
                {
                    col.Item().AlignRight().Text(Formatters.FormatTicketNo(ticket.Id)).FontSize(18).Bold().FontColor(AccentBlue);
                    col.Item().AlignRight().Text(t =>
                    {
                        t.Span("Received: ").FontColor(TextMuted);
                        t.Span(Formatters.FormatDateTime(ticket.ReceivedDate));
                    });
                    col.Item().AlignRight().Text(t =>
                    {
                        t.Span("Estimated: ").FontColor(TextMuted);
                        t.Span(Formatters.FormatDate(ticket.EstimatedDate));
                    });
                    if (ticket.CompletedDate.HasValue)
                    {
                        col.Item().AlignRight().Text(t =>
                        {
                            t.Span("Completed: ").FontColor(TextMuted);
                            t.Span(Formatters.FormatDate(ticket.CompletedDate));
                        });
                    }
                });
            });
        }

        // [BÖLÜM: GenerateReceipt > ComposeReceiptContent]
        // [AMAÇ: Fişin gövdesini yukarıdan aşağıya sırayla dizer]
        private static void ComposeReceiptContent(IContainer container, ServiceTicket ticket, Customer customer, Device device)
        {
            container.Column(col =>
            {
                col.Spacing(12);

                // [BÖLÜM: ComposeReceiptContent > Müşteri / Cihaz iki sütun]
                // [AMAÇ: Solda müşteri, sağda cihaz bilgisi kartları]
                col.Item().Row(row =>
                {
                    row.RelativeItem().Element(c => ComposeInfoCard(c, "CUSTOMER", BuildCustomerLines(customer)));
                    row.ConstantItem(12);
                    row.RelativeItem().Element(c => ComposeInfoCard(c, "DEVICE", BuildDeviceLines(device)));
                });

                // [BÖLÜM: ComposeReceiptContent > Durum ve öncelik]
                // [AMAÇ: Fişin güncel durumu, önceliği ve sorumlu teknisyeni tek satırda]
                col.Item().Background(PanelBack).Padding(8).Row(row =>
                {
                    row.RelativeItem().Text(t =>
                    {
                        t.Span("Status: ").FontColor(TextMuted);
                        t.Span(SplitPascalCase(ticket.Status.ToString())).Bold();
                    });
                    row.RelativeItem().Text(t =>
                    {
                        t.Span("Priority: ").FontColor(TextMuted);
                        t.Span(ticket.Priority.ToString()).Bold();
                    });
                    row.RelativeItem().AlignRight().Text(t =>
                    {
                        t.Span("Technician: ").FontColor(TextMuted);
                        t.Span(string.IsNullOrWhiteSpace(ticket.TechnicianName) ? "Unassigned" : ticket.TechnicianName).Bold();
                    });
                });

                // [BÖLÜM: ComposeReceiptContent > Arıza ve teşhis]
                // [AMAÇ: Müşterinin bildirdiği sorun ve teknisyenin teşhisi]
                col.Item().Element(c => ComposeTextBlock(c, "PROBLEM DESCRIPTION", ticket.ProblemDescription));
                col.Item().Element(c => ComposeTextBlock(c, "DIAGNOSIS",
                    string.IsNullOrWhiteSpace(ticket.Diagnosis) ? "Diagnosis pending." : ticket.Diagnosis!));

                // [BÖLÜM: ComposeReceiptContent > Parça tablosu ve toplamlar]
                col.Item().Element(c => ComposePartsTable(c, ticket.UsedParts));
                col.Item().Element(c => ComposeTotals(c, ticket));

                // [BÖLÜM: ComposeReceiptContent > İmza alanları]
                // [AMAÇ: Müşteri ve teknisyen için imza çizgileri; sayfa bölünmesinde birlikte kalır]
                col.Item().PaddingTop(30).ShowEntire().Row(row =>
                {
                    row.RelativeItem().Element(c => ComposeSignature(c, "Customer Signature", customer.FullName));
                    row.ConstantItem(60);
                    row.RelativeItem().Element(c => ComposeSignature(c, "Technician Signature", ticket.TechnicianName));
                });
            });
        }

        // [BÖLÜM: GenerateReceipt > BuildCustomerLines]
        // [AMAÇ: Müşteri kartında gösterilecek etiket-değer çiftlerini hazırlar]
        private static List<(string label, string value)> BuildCustomerLines(Customer customer)
        {
            return new List<(string, string)>
            {
                ("Name", customer.FullName),
                ("Phone", customer.Phone),
                ("Email", string.IsNullOrWhiteSpace(customer.Email) ? "-" : customer.Email!),
                ("Address", string.IsNullOrWhiteSpace(customer.Address) ? "-" : customer.Address!)
            };
        }

        // [BÖLÜM: GenerateReceipt > BuildDeviceLines]
        // [AMAÇ: Cihaz kartı satırlarını polimorfik olarak hazırlar]
        // [İÇERİK: Ortak alanlar + tip kontrolü (pattern matching): Laptop -> işlemci/RAM, Smartphone -> IMEI]
        private static List<(string label, string value)> BuildDeviceLines(Device device)
        {
            var lines = new List<(string, string)>
            {
                ("Type", device.GetDeviceType()),
                ("Brand / Model", $"{device.Brand} {device.Model}"),
                ("Serial No", string.IsNullOrWhiteSpace(device.SerialNumber) ? "-" : device.SerialNumber!)
            };

            // [BÖLÜM: BuildDeviceLines > Türe özel alanlar]
            // [AMAÇ: Alt sınıfa özel özellikleri ekler (polimorfizm gösterimi)]
            switch (device)
            {
                case Laptop laptop:
                    lines.Add(("Processor", string.IsNullOrWhiteSpace(laptop.Processor) ? "-" : laptop.Processor!));
                    lines.Add(("RAM", laptop.RamGb > 0 ? $"{laptop.RamGb} GB" : "-"));
                    break;
                case Smartphone phone:
                    lines.Add(("IMEI", string.IsNullOrWhiteSpace(phone.Imei) ? "-" : phone.Imei!));
                    break;
            }

            if (!string.IsNullOrWhiteSpace(device.OsName)) lines.Add(("OS", device.OsName!));
            lines.Add(("Warranty", device.UnderWarranty ? "Under warranty" : "Out of warranty"));
            return lines;
        }

        // [BÖLÜM: GenerateReceipt > ComposeInfoCard]
        // [AMAÇ: Başlıklı, kenarlıklı bilgi kartı (etiket solda soluk, değer sağda koyu)]
        private static void ComposeInfoCard(IContainer container, string title, List<(string label, string value)> lines)
        {
            container.Border(1).BorderColor(BorderLight).Padding(10).Column(col =>
            {
                col.Spacing(3);
                col.Item().PaddingBottom(4).Text(title).FontSize(9).Bold().FontColor(AccentBlue).LetterSpacing(0.05f);
                foreach (var (label, value) in lines)
                {
                    col.Item().Row(row =>
                    {
                        row.ConstantItem(85).Text(label).FontColor(TextMuted);
                        row.RelativeItem().Text(value);
                    });
                }
            });
        }

        // [BÖLÜM: GenerateReceipt > ComposeTextBlock]
        // [AMAÇ: Başlık + paragraf (arıza açıklaması, teşhis)]
        private static void ComposeTextBlock(IContainer container, string title, string text)
        {
            container.Column(col =>
            {
                col.Item().Text(title).FontSize(9).Bold().FontColor(AccentBlue).LetterSpacing(0.05f);
                col.Item().PaddingTop(3).BorderLeft(3).BorderColor(BorderLight).PaddingLeft(8).Text(text);
            });
        }

        // [BÖLÜM: GenerateReceipt > ComposePartsTable]
        // [AMAÇ: Kullanılan parçalar tablosunu çizer]
        // [İÇERİK: QuestPDF Table, sütun tanımları (Part, Code, Qty, Unit Price, Line Total), satır satır parça ekleme,
        //          parça yoksa bilgilendirme satırı]
        private static void ComposePartsTable(IContainer container, List<UsedPart> parts)
        {
            container.Column(col =>
            {
                col.Item().PaddingBottom(4).Text("USED PARTS").FontSize(9).Bold().FontColor(AccentBlue).LetterSpacing(0.05f);

                if (parts == null || parts.Count == 0)
                {
                    col.Item().Border(1).BorderColor(BorderLight).Padding(8)
                       .Text("No parts were used for this service.").Italic().FontColor(TextMuted);
                    return;
                }

                col.Item().Table(table =>
                {
                    // [BÖLÜM: ComposePartsTable > Sütun tanımları]
                    table.ColumnsDefinition(columns =>
                    {
                        columns.RelativeColumn(4);   // Part
                        columns.RelativeColumn(2.5f); // Code
                        columns.ConstantColumn(40);  // Qty
                        columns.RelativeColumn(2);   // Unit Price
                        columns.RelativeColumn(2);   // Line Total
                    });

                    // [BÖLÜM: ComposePartsTable > Başlık satırı]
                    table.Header(header =>
                    {
                        HeaderCell(header.Cell()).Text("Part");
                        HeaderCell(header.Cell()).Text("Code");
                        HeaderCell(header.Cell()).AlignRight().Text("Qty");
                        HeaderCell(header.Cell()).AlignRight().Text("Unit Price");
                        HeaderCell(header.Cell()).AlignRight().Text("Line Total");
                    });

                    // [BÖLÜM: ComposePartsTable > Parça satırları]
                    // [AMAÇ: Zebra (alternatif renkli) satırlar]
                    for (int i = 0; i < parts.Count; i++)
                    {
                        var p = parts[i];
                        string back = i % 2 == 0 ? "#FFFFFF" : RowStripe;
                        BodyCell(table.Cell(), back).Text(p.PartName);
                        BodyCell(table.Cell(), back).Text(p.PartCode).FontColor(TextMuted);
                        BodyCell(table.Cell(), back).AlignRight().Text(p.Quantity.ToString());
                        BodyCell(table.Cell(), back).AlignRight().Text(Formatters.FormatCurrency(p.UnitPrice));
                        BodyCell(table.Cell(), back).AlignRight().Text(Formatters.FormatCurrency(p.LineTotal));
                    }
                });
            });
        }

        // [BÖLÜM: GenerateReceipt > ComposeTotals]
        // [AMAÇ: İşçilik, parça toplamı ve GENEL TOPLAM kutusu (sağa hizalı)]
        private static void ComposeTotals(IContainer container, ServiceTicket ticket)
        {
            container.AlignRight().Width(240).Column(col =>
            {
                col.Item().Element(c => TotalLine(c, "Labor", ticket.LaborCost, false));
                col.Item().Element(c => TotalLine(c, "Parts Total", ticket.PartsTotal, false));
                col.Item().PaddingTop(4).Background(Navy).Padding(8).Row(row =>
                {
                    row.RelativeItem().Text("GRAND TOTAL").Bold().FontColor(Colors.White);
                    row.RelativeItem().AlignRight().Text(Formatters.FormatCurrency(ticket.TotalCost))
                       .FontSize(12).Bold().FontColor(Colors.White);
                });
            });
        }

        // [BÖLÜM: ComposeTotals > TotalLine]
        // [AMAÇ: Toplamlar bloğundaki tek satır (etiket + tutar)]
        private static void TotalLine(IContainer container, string label, decimal amount, bool bold)
        {
            container.BorderBottom(1).BorderColor(BorderLight).PaddingVertical(4).PaddingHorizontal(8).Row(row =>
            {
                row.RelativeItem().Text(label).FontColor(TextMuted);
                var amountText = row.RelativeItem().AlignRight().Text(Formatters.FormatCurrency(amount));
                if (bold) amountText.Bold();
            });
        }

        // [BÖLÜM: GenerateReceipt > ComposeSignature]
        // [AMAÇ: İmza çizgisi ve altında rol + isim]
        private static void ComposeSignature(IContainer container, string role, string? name)
        {
            container.Column(col =>
            {
                col.Item().Height(36);
                col.Item().BorderTop(1).BorderColor(TextMuted).PaddingTop(4).Text(role).FontSize(9).FontColor(TextMuted);
                col.Item().Text(string.IsNullOrWhiteSpace(name) ? " " : name!).FontSize(9);
            });
        }

        // =====================================================================
        // GENEL TABLO RAPORU
        // =====================================================================

        // [BÖLÜM: PdfReceiptGenerator > GenerateTableReport]
        // [AMAÇ: Herhangi bir DataTable'ı başlıklı, özet bloklu ve zebra satırlı PDF rapora çevirir]
        // [İÇERİK: 6'dan fazla sütunda yatay (landscape) sayfa, başlık + oluşturma tarihi,
        //          opsiyonel özet (etiket-değer) kutuları, tekrar eden tablo başlığı, sayfa numaraları]
        public static void GenerateTableReport(string title, string? subtitle, DataTable data, string filePath,
                                               IEnumerable<(string label, string value)>? summary = null)
        {
            if (data == null) throw new ArgumentNullException(nameof(data));
            if (string.IsNullOrWhiteSpace(filePath)) throw new ArgumentException("File path is required.", nameof(filePath));

            EnsureDirectory(filePath);
            bool landscape = data.Columns.Count > 6;
            var summaryItems = summary?.ToList() ?? new List<(string label, string value)>();

            Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(landscape ? PageSizes.A4.Landscape() : PageSizes.A4);
                    page.Margin(30);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontFamily(FontFamilies).FontSize(9).FontColor(TextDark));

                    // [BÖLÜM: GenerateTableReport > Üst bilgi]
                    // [AMAÇ: Rapor başlığı, alt başlık ve oluşturulma tarihi]
                    page.Header().BorderBottom(2).BorderColor(AccentBlue).PaddingBottom(8).Row(row =>
                    {
                        row.RelativeItem().Column(col =>
                        {
                            col.Item().Text(title).FontSize(16).Bold().FontColor(Navy);
                            if (!string.IsNullOrWhiteSpace(subtitle))
                                col.Item().Text(subtitle!).FontSize(10).FontColor(TextMuted);
                        });
                        row.ConstantItem(180).AlignRight().AlignBottom()
                           .Text("Generated: " + Formatters.FormatDateTime(DateTime.Now)).FontColor(TextMuted);
                    });

                    page.Content().PaddingVertical(12).Column(col =>
                    {
                        col.Spacing(12);

                        // [BÖLÜM: GenerateTableReport > Özet blokları]
                        // [AMAÇ: Toplam gelir, fiş sayısı gibi değerleri yan yana kutular halinde gösterir]
                        if (summaryItems.Count > 0)
                        {
                            col.Item().Row(row =>
                            {
                                row.Spacing(8);
                                foreach (var (label, value) in summaryItems)
                                {
                                    row.RelativeItem().Background(PanelBack).BorderLeft(3).BorderColor(AccentBlue)
                                       .Padding(8).Column(c =>
                                       {
                                           c.Item().Text(label).FontSize(8).FontColor(TextMuted);
                                           c.Item().Text(value).FontSize(12).Bold();
                                       });
                                }
                            });
                        }

                        col.Item().Element(c => ComposeDataTable(c, data));
                    });

                    page.Footer().Element(c => ComposeFooter(c, null));
                });
            }).GeneratePdf(filePath);

            Logger.Info($"Table report PDF generated: {title} -> {filePath} ({data.Rows.Count} rows)");
        }

        // [BÖLÜM: GenerateTableReport > ComposeDataTable]
        // [AMAÇ: DataTable sütun/satırlarını QuestPDF tablosuna dönüştürür]
        // [İÇERİK: Eşit oranlı sütunlar, sayısal sütunlar sağa hizalı, decimal -> ₺ formatı, DateTime -> tarih formatı]
        private static void ComposeDataTable(IContainer container, DataTable data)
        {
            if (data.Columns.Count == 0 || data.Rows.Count == 0)
            {
                container.Border(1).BorderColor(BorderLight).Padding(10)
                         .Text("No records found for the selected criteria.").Italic().FontColor(TextMuted);
                return;
            }

            container.Table(table =>
            {
                table.ColumnsDefinition(columns =>
                {
                    foreach (DataColumn _ in data.Columns) columns.RelativeColumn();
                });

                // [BÖLÜM: ComposeDataTable > Başlık]
                // [AMAÇ: Her sayfada tekrar eden lacivert başlık satırı]
                table.Header(header =>
                {
                    foreach (DataColumn column in data.Columns)
                    {
                        var cell = HeaderCell(header.Cell());
                        if (IsNumeric(column.DataType)) cell = cell.AlignRight();
                        cell.Text(column.Caption);
                    }
                });

                // [BÖLÜM: ComposeDataTable > Satırlar]
                for (int r = 0; r < data.Rows.Count; r++)
                {
                    string back = r % 2 == 0 ? "#FFFFFF" : RowStripe;
                    foreach (DataColumn column in data.Columns)
                    {
                        var cell = BodyCell(table.Cell(), back);
                        if (IsNumeric(column.DataType)) cell = cell.AlignRight();
                        cell.Text(FormatValue(data.Rows[r][column]));
                    }
                }
            });
        }

        // =====================================================================
        // ORTAK YARDIMCILAR
        // =====================================================================

        // [BÖLÜM: PdfReceiptGenerator > ComposeFooter]
        // [AMAÇ: Alt bilgi: opsiyonel not (garanti metni) + "Page X / Y"]
        private static void ComposeFooter(IContainer container, string? note)
        {
            container.BorderTop(1).BorderColor(BorderLight).PaddingTop(6).Column(col =>
            {
                if (!string.IsNullOrWhiteSpace(note))
                    col.Item().Text(note!).FontSize(7.5f).FontColor(TextMuted);

                col.Item().AlignCenter().Text(t =>
                {
                    t.DefaultTextStyle(s => s.FontSize(8).FontColor(TextMuted));
                    t.Span("Page ");
                    t.CurrentPageNumber();
                    t.Span(" / ");
                    t.TotalPages();
                });
            });
        }

        // [BÖLÜM: PdfReceiptGenerator > HeaderCell / BodyCell]
        // [AMAÇ: Tablo başlık ve gövde hücrelerinin ortak stili]
        private static IContainer HeaderCell(IContainer container)
        {
            return container.Background(Navy).PaddingVertical(6).PaddingHorizontal(6)
                            .DefaultTextStyle(x => x.Bold().FontColor(Colors.White));
        }

        // [BÖLÜM: Utilities > PdfReceiptGenerator > BodyCell]
        // [AMAÇ: PDF tablo gövde hücresinin ortak stili]
        // [İÇERİK: Verilen arka plan (zebra satır), alt kenarlık ve iç boşluk uygular]
        private static IContainer BodyCell(IContainer container, string background)
        {
            return container.Background(background).BorderBottom(1).BorderColor(BorderLight)
                            .PaddingVertical(5).PaddingHorizontal(6);
        }

        // [BÖLÜM: PdfReceiptGenerator > FormatValue]
        // [AMAÇ: Hücre değerini tipine göre metne çevirir (para, tarih, evet/hayır)]
        private static string FormatValue(object? value)
        {
            return value switch
            {
                null => string.Empty,
                DBNull => string.Empty,
                decimal d => Formatters.FormatCurrency(d),
                double db => db.ToString("N2", Formatters.TurkishCulture),
                float f => f.ToString("N2", Formatters.TurkishCulture),
                DateTime dt => dt.TimeOfDay == TimeSpan.Zero ? Formatters.FormatDate(dt) : Formatters.FormatDateTime(dt),
                bool b => b ? "Yes" : "No",
                IFormattable n => n.ToString(null, Formatters.TurkishCulture),
                _ => value.ToString() ?? string.Empty
            };
        }

        // [BÖLÜM: PdfReceiptGenerator > IsNumeric]
        // [AMAÇ: Sayısal sütunları sağa hizalamak için tip kontrolü]
        private static bool IsNumeric(Type type)
        {
            Type t = Nullable.GetUnderlyingType(type) ?? type;
            return t == typeof(decimal) || t == typeof(double) || t == typeof(float)
                   || t == typeof(int) || t == typeof(long) || t == typeof(short);
        }

        // [BÖLÜM: PdfReceiptGenerator > SplitPascalCase]
        // [AMAÇ: "WaitingForParts" -> "Waiting For Parts" (enum adlarını okunur hale getirir)]
        private static string SplitPascalCase(string text)
        {
            var sb = new System.Text.StringBuilder();
            for (int i = 0; i < text.Length; i++)
            {
                if (i > 0 && char.IsUpper(text[i]) && !char.IsUpper(text[i - 1])) sb.Append(' ');
                sb.Append(text[i]);
            }
            return sb.ToString();
        }

        // [BÖLÜM: PdfReceiptGenerator > EnsureDirectory]
        // [AMAÇ: Hedef klasör yoksa oluşturur]
        private static void EnsureDirectory(string filePath)
        {
            string? dir = Path.GetDirectoryName(Path.GetFullPath(filePath));
            if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
        }
    }
}
