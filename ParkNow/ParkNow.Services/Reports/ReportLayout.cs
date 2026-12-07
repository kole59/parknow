using ParkNow.Services.Formatting;
using ParkNow.Services.Pricing;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace ParkNow.Services.Reports;

/// <summary>
/// Shared look of every report: header with the app name, title, period, filters and generation time,
/// footer with page numbers, tables with a header row, summary boxes and simple bar charts.
/// Charts are drawn with QuestPDF boxes, so they need no fonts or images inside the container.
/// </summary>
public static class ReportLayout
{
    public const string Primary = "#1565C0";
    public const string Accent = "#2E7D32";
    public const string Danger = "#C62828";
    public const string Muted = "#757575";
    private const string HeaderFill = "#E3F2FD";
    private const string StripeFill = "#F7F9FC";

    static ReportLayout()
    {
        QuestPDF.Settings.License = LicenseType.Community;
    }

    public static byte[] Render(ReportHeader header, Action<ColumnDescriptor> content, bool landscape = false)
    {
        var generated = LocalTime.ToLocal(DateTime.UtcNow);
        return Document.Create(document =>
        {
            document.Page(page =>
            {
                page.Size(landscape ? PageSizes.A4.Landscape() : PageSizes.A4);
                page.Margin(32);
                page.DefaultTextStyle(t => t.FontSize(9).FontColor(Colors.Grey.Darken4));

                page.Header().PaddingBottom(12).Column(col =>
                {
                    col.Item().Row(row =>
                    {
                        row.RelativeItem().Text("PARKNOW BIH").FontSize(16).Bold().FontColor(Primary);
                        row.AutoItem().AlignBottom().Text($"Generisano: {generated:dd.MM.yyyy. HH:mm}").FontColor(Muted);
                    });
                    col.Item().PaddingTop(4).Text(header.Title).FontSize(13).SemiBold();
                    col.Item().Text($"Period: {header.Period.Label}").FontColor(Muted);
                    foreach (var filter in header.Filters)
                    {
                        col.Item().Text(filter).FontColor(Muted);
                    }

                    col.Item().PaddingTop(6).LineHorizontal(1).LineColor(Primary);
                });

                page.Content().Column(col =>
                {
                    col.Spacing(12);
                    content(col);
                });

                page.Footer().AlignCenter().Text(t =>
                {
                    t.DefaultTextStyle(s => s.FontColor(Muted));
                    t.Span("Stranica ");
                    t.CurrentPageNumber();
                    t.Span(" od ");
                    t.TotalPages();
                });
            });
        }).GeneratePdf();
    }

    /// <summary>A row of summary boxes, e.g. totals at the end of a report.</summary>
    public static void Summary(ColumnDescriptor col, params (string Label, string Value)[] items)
    {
        col.Item().Row(row =>
        {
            row.Spacing(8);
            foreach (var (label, value) in items)
            {
                row.RelativeItem().Border(1).BorderColor(Colors.Grey.Lighten2).Background(StripeFill).Padding(8).Column(c =>
                {
                    c.Item().Text(label).FontColor(Muted);
                    c.Item().Text(value).FontSize(12).Bold();
                });
            }
        });
    }

    public static void Empty(ColumnDescriptor col)
        => col.Item().PaddingVertical(20).AlignCenter().Text("Nema podataka za odabrani period i filtere.").FontColor(Muted);

    public static void SectionTitle(ColumnDescriptor col, string title)
        => col.Item().PaddingTop(4).Text(title).FontSize(11).SemiBold().FontColor(Primary);

    /// <summary>Table with relative column widths; columns marked right-aligned are numbers.</summary>
    public static void Table(ColumnDescriptor col, (string Title, float Width, bool Right)[] columns, IEnumerable<string[]> rows, string[]? footer = null)
    {
        col.Item().Table(table =>
        {
            table.ColumnsDefinition(c =>
            {
                foreach (var column in columns)
                {
                    c.RelativeColumn(column.Width);
                }
            });

            table.Header(h =>
            {
                foreach (var column in columns)
                {
                    var cell = h.Cell().Background(HeaderFill).PaddingVertical(4).PaddingHorizontal(4);
                    (column.Right ? cell.AlignRight() : cell).Text(column.Title).SemiBold();
                }
            });

            var index = 0;
            foreach (var row in rows)
            {
                string fill = index++ % 2 == 1 ? StripeFill : "#FFFFFF";
                for (var i = 0; i < columns.Length; i++)
                {
                    var cell = table.Cell().Background(fill).BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten3).PaddingVertical(3).PaddingHorizontal(4);
                    (columns[i].Right ? cell.AlignRight() : cell).Text(row[i]);
                }
            }

            if (footer != null)
            {
                for (var i = 0; i < columns.Length; i++)
                {
                    var cell = table.Cell().BorderTop(1).BorderColor(Colors.Grey.Darken1).PaddingVertical(4).PaddingHorizontal(4);
                    (columns[i].Right ? cell.AlignRight() : cell).Text(footer[i]).Bold();
                }
            }
        });
    }

    /// <summary>Horizontal bars: label, bar proportional to the largest value, value text.</summary>
    public static void HorizontalBars(ColumnDescriptor col, IReadOnlyList<(string Label, double Value, string Text)> bars, string color)
    {
        if (bars.Count == 0)
        {
            return;
        }

        var max = Math.Max(bars.Max(b => b.Value), 0.0001);
        col.Item().Column(chart =>
        {
            chart.Spacing(3);
            foreach (var (label, value, text) in bars)
            {
                chart.Item().Row(row =>
                {
                    row.ConstantItem(150).AlignMiddle().Text(label).FontSize(8);
                    row.RelativeItem().AlignMiddle().Row(bar =>
                    {
                        var share = (float)Math.Clamp(value / max, 0, 1);
                        if (share > 0)
                        {
                            bar.RelativeItem(share).Height(11).Background(color);
                        }

                        if (share < 1)
                        {
                            bar.RelativeItem(1 - share);
                        }
                    });
                    row.ConstantItem(70).AlignMiddle().AlignRight().Text(text).FontSize(8);
                });
            }
        });
    }

    /// <summary>Vertical columns (e.g. months) aligned at the bottom, values above the columns.</summary>
    public static void Columns(ColumnDescriptor col, IReadOnlyList<(string Label, double Value, string Text)> columns, string color, float height = 110)
    {
        if (columns.Count == 0)
        {
            return;
        }

        var max = Math.Max(columns.Max(c => c.Value), 0.0001);
        col.Item().Row(row =>
        {
            row.Spacing(6);
            foreach (var (label, value, text) in columns)
            {
                row.RelativeItem().Column(c =>
                {
                    var barHeight = (float)(Math.Clamp(value / max, 0, 1) * height);
                    c.Item().Height(height + 12).AlignBottom().Column(inner =>
                    {
                        inner.Item().AlignCenter().Text(text).FontSize(7);
                        if (barHeight > 0)
                        {
                            inner.Item().Height(barHeight).Background(color);
                        }
                    });
                    c.Item().PaddingTop(2).AlignCenter().Text(label).FontSize(8);
                });
            }
        });
    }

    public static string Money(decimal value) => BsFormat.Money(value);

    public static string Hours(double value) => BsFormat.Number(value, 1) + " h";
}
