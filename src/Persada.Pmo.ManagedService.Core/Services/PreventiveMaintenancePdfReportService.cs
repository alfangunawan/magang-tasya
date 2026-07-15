using QuestPDF.Fluent;
using QuestPDF.Infrastructure;
using Persada.Pmo.ManagedService.Core.Models.Dtos;
using Persada.Pmo.ManagedService.Core.Extensions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Persada.Pmo.ManagedService.Core.Services;

//TODO: cleanup and simplification
public sealed class PreventiveMaintenancePdfReportService
{
    private readonly ILogger<PreventiveMaintenancePdfReportService> _logger;
    private readonly IConfiguration _configuration;
    private readonly HttpClient _http;

    private const string ImageBaseUrl = "https://s3-jak01.storageraya.com/prod-managed-service";

    public PreventiveMaintenancePdfReportService(ILogger<PreventiveMaintenancePdfReportService> logger,
        IConfiguration configuration,
        HttpClient http)
    {
        _logger = logger;
        _configuration = configuration;
        _http = http;
    }

    public async Task<byte[]> GeneratePmPdfReportAsync(
        TaskDetailDto taskDetail,
        IReadOnlyList<PmSectionDto> pmSections)
    {
        _logger.LogInformation("[PDF] Generating PM PDF report");

        var imageMap = await PreloadImagesAsync(pmSections);

        _logger.LogInformation($"[PDF] Images preloaded: {imageMap.Count}");

        var document = new PmPdfReportDocument(
            taskDetail,
            pmSections,
            imageMap,
            _configuration);

        var pdf = document.GeneratePdf();

        _logger.LogInformation("[PDF] PDF generation completed");

        return pdf;
    }

    public async Task<Dictionary<string, Image?>> PreloadImagesAsync(IReadOnlyList<PmSectionDto> sections)
    {
        List<string> values = sections
            .SelectMany(s => s.GetMaintenanceDetails().Flatten())
            .Where(d => d.IsStepAvailable())
            .SelectMany(d => d.Reports)
            .Where(r => (r.IsImage || r.IsArrayImage) && r.HasValue)
            .SelectMany(r =>
            {
                if (r.IsArrayImage)
                    return r.Value.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

                return new[] { r.Value };
            })
            .Distinct()
            .ToList();

        SemaphoreSlim httpSemaphore = new SemaphoreSlim(5);

        var tasks = values.Select(async value =>
        {
            string url = NormalizeToUrl(value);
            byte[]? raw;

            await httpSemaphore.WaitAsync();
            try
            {
                raw = await _http.GetByteArrayAsync(url);
            }
            catch
            {
                return (value, (Image?)null);
            }
            finally
            {
                httpSemaphore.Release();
            }

            if (raw == null || raw.Length == 0 || raw[0] == '<')
                return (value, (Image?)null);

            try
            {
                var image = Image.FromBinaryData(raw);
                return (value, image);
            }
            catch
            {
                return (value, (Image?)null);
            }
        });

        var results = await Task.WhenAll(tasks);

        return results.ToDictionary(x => x.Item1, x => x.Item2);
    }

    private static string NormalizeToUrl(string value)
    {
        if (value.StartsWith("http", StringComparison.OrdinalIgnoreCase))
            return value;

        return $"{ImageBaseUrl}/{value}";
    }
}

public sealed class PmPdfReportDocument : IDocument
{
    private readonly TaskDetailDto _taskDetail;
    private readonly IReadOnlyList<PmSectionDto> _pmSections;
    private readonly IReadOnlyDictionary<string, Image?> _images;
    private readonly IConfiguration? _configuration;

    public PmPdfReportDocument(
        TaskDetailDto taskDetail,
        IReadOnlyList<PmSectionDto> pmSections,
        IReadOnlyDictionary<string, Image?> images,
        IConfiguration? configuration = null)
    {
        _taskDetail = taskDetail;
        _pmSections = pmSections
            .OrderBy(x => x.ScopeSection)
            .ToList();
        _images = images;
        _configuration = configuration;
    }

    public DocumentMetadata GetMetadata() => DocumentMetadata.Default;

    public void Compose(IDocumentContainer container)
    {
        container.Page(page =>
        {
            page.Margin(40);
            page.PageColor("#FFFFFF");

            page.Header().Element(ComposeHeader);

            page.Content().PaddingVertical(10).Column(column =>
            {
                column.Spacing(20);

                column.Item().Element(ComposeTaskInfo);

                column.Item().Text($"PM Sections ({_pmSections.Count})")
                    .FontSize(16f).Bold();

                for (int i = 0; i < _pmSections.Count; i++)
                {
                    int idx = i;

                    // setiap PM Section halaman baru
                    if (i > 0)
                    {
                        column.Item().PageBreak();
                    }

                    column.Item().Element(c =>
                        ComposePmSection(c, _pmSections[idx], idx + 1));
                }
            });

            page.Footer().Element(ComposeFooter);
        });
    }

    // =========================
    // HEADER
    // =========================
    private void ComposeHeader(IContainer container)
    {
        container.Column(column =>
        {
            column.Item().AlignCenter()
                .Text("Preventive Maintenance Report")
                .FontSize(22f).Bold();

            column.Item().AlignCenter()
                .Text($"Site: {_taskDetail.SiteName} ({_taskDetail.SiteId})")
                .FontSize(11f);

            column.Item().PaddingTop(5)
                .BorderBottom(1)
                .BorderColor("#CCCCCC");
        });
    }

    // =========================
    // FOOTER
    // =========================
    private void ComposeFooter(IContainer container)
    {
        container.PaddingTop(5)
            .BorderTop(1)
            .BorderColor("#CCCCCC")
            .PaddingTop(8)
            .Row(row =>
            {
                row.RelativeItem().Text(
                    $"Generated: {DateTimeOffset.Now.ToJakartaTime():dd/MM/yyyy HH:mm}")
                    .FontSize(9f).FontColor("#666666");

                row.ConstantItem(100).AlignRight().Text(x =>
                {
                    x.Span("Page ").FontSize(9f);
                    x.CurrentPageNumber().FontSize(9f);
                    x.Span("/").FontSize(9f);
                    x.TotalPages().FontSize(9f);
                });
            });
    }

    // =========================
    // TASK INFO
    // =========================
    private void ComposeTaskInfo(IContainer container)
    {
        container.Border(1)
            .BorderColor("#DDDDDD")
            .Padding(10)
            .Row(row =>
            {
                row.RelativeItem().Column(left =>
                {
                    left.Spacing(4);

                    AddItem(left, "Title", _taskDetail.Title);
                    AddItem(left, "Priority", _taskDetail.Priority);
                    AddItem(left, "Status", _taskDetail.Status);
                    AddItem(left, "Cycle", _taskDetail.GetFormatCycle());
                });

                row.ConstantItem(60);

                row.RelativeItem().Column(right =>
                {
                    right.Spacing(4);

                    AddItem(right, "Due Date", _taskDetail.DueDate.ToString("dd MMM yyyy"));
                    AddItem(right, "Assigned By", _taskDetail.AssignedByFullName ?? "-");
                    AddItem(right, "Assigned At", _taskDetail.CreatedAt.ToJakartaTimeFormatted());
                });
            });
    }

    private static void AddItem(ColumnDescriptor column, string label, string value)
    {
        column.Item().Row(r =>
        {
            r.ConstantItem(80)
                .Text(label)
                .SemiBold()
                .FontSize(10f);

            r.RelativeItem()
                .Text(value)
                .FontSize(10f);
        });
    }

    // =========================
    // SECTION
    // =========================
    private void ComposePmSection(IContainer container, PmSectionDto section, int index)
    {
        IReadOnlyList<MaintenanceDetailFlatDto> details = section
            .GetMaintenanceDetails()
            .Flatten();

        container
            .Border(1)
            .BorderColor("#D9D9D9")
            .Padding(8)
            .Column(column =>
            {
                column.Spacing(6);

                column.Item()
                    .Background("#F7F7F7")
                    .Border(1)
                    .BorderColor("#E5E5E5")
                    .PaddingVertical(5)
                    .PaddingHorizontal(8)
                    .Row(row =>
                    {
                        row.RelativeItem()
                            .Text($"SECTION {index} - {section.ScopeSection}")
                            .SemiBold()
                            .FontSize(11);

                        row.ConstantItem(120)
                            .AlignRight()
                            .Text(section.ApprovalStatus)
                            .SemiBold()
                            .FontSize(9)
                            .FontColor("#555555");
                    });

                column.Item()
                    .PaddingHorizontal(4)
                    .Text(text =>
                    {
                        text.DefaultTextStyle(TextStyle.Default
                            .FontSize(8)
                            .FontColor("#666666"));

                        text.Span("Submitted By: ").SemiBold();
                        text.Span(section.CreatedByFullName);
                        text.Span(" | ");
                        text.Span("Date: ").SemiBold();
                        text.Span(section.CreatedAt.ToJakartaTimeFormatted());
                    });

                if (!string.IsNullOrWhiteSpace(section.ApprovalRemark))
                {
                    column.Item()
                        .BorderLeft(2)
                        .BorderColor("#CFCFCF")
                        .PaddingLeft(6)
                        .Text(section.ApprovalRemark)
                        .Italic()
                        .FontSize(8)
                        .FontColor("#666666");
                }

                if (details.Count == 0)
                {
                    column.Item()
                        .Border(1)
                        .BorderColor("#E5E5E5")
                        .Padding(6)
                        .AlignCenter()
                        .Text("No maintenance details")
                        .Italic()
                        .FontSize(8)
                        .FontColor("#999999");

                    return;
                }

                for (int i = 0; i < details.Count; i += 2)
                {
                    var first = details[i];

                    var second = i + 1 < details.Count
                        ? details[i + 1]
                        : null;

                    column.Item().Row(row =>
                    {
                        row.Spacing(8);

                        row.RelativeItem()
                            .Element(c => ComposeDetailCard(c, first));

                        if (second != null)
                        {
                            row.RelativeItem()
                                .Element(c => ComposeDetailCard(c, second));
                        }
                        else
                        {
                            row.RelativeItem();
                        }
                    });
                }
            });
    }

    private void ComposeDetailCard(IContainer container, MaintenanceDetailFlatDto detail)
    {
        container
            .Border(1)
            .BorderColor("#E3E3E3")
            .Padding(4)
            .Column(column =>
            {
                column.Spacing(3);

                // HEADER
                column.Item()
                    .Background("#F8F8F8")
                    .Border(1)
                    .BorderColor("#EEEEEE")
                    .PaddingVertical(3)
                    .PaddingHorizontal(4)
                    .Text(detail.Step)
                    .SemiBold()
                    .FontSize(8);

                if (!detail.IsStepAvailable())
                {
                    column.Item()
                        .PaddingTop(8)
                        .AlignCenter()
                        .Text("Not Available")
                        .Italic()
                        .FontSize(7)
                        .FontColor("#999999");

                    return;
                }

                int idx = 1;

                foreach (var report in detail.Reports.Where(x => x.HasValue))
                {
                    column.Item()
                        .Element(c =>
                            ComposeReportBlock(c, idx++, report));
                }
            });
    }

    private void ComposeReportBlock(
        IContainer container,
        int index,
        MaintenanceReportDto report)
    {
        string value = report.Value;

        container
            .BorderBottom(0.5f)
            .BorderColor("#EEEEEE")
            .PaddingBottom(4)
            .Column(column =>
            {
                column.Spacing(3);

                if (report.IsArrayImage)
                {
                    column.Item()
                        .Element(c =>
                            ComposeImageGrid(c, Split(value)));

                    return;
                }

                if (report.IsImage)
                {
                    column.Item()
                        .Element(c =>
                            ComposeImageGrid(c, new[] { value }));

                    return;
                }

                // ARRAY TEXT
                if (report.IsArrayText)
                {
                    foreach (var item in Split(value))
                    {
                        column.Item()
                            .PaddingLeft(6)
                            .Text($"• {item}")
                            .FontSize(8);
                    }

                    return;
                }

                // TEXT VALUE
                column.Item()
                    .PaddingLeft(6)
                    .Text(value)
                    .FontSize(8);
            });
    }

    private void ComposeImageGrid(
        IContainer container,
        IReadOnlyList<string> paths)
    {
        const int columns = 2;

        container.Table(table =>
        {
            table.ColumnsDefinition(c =>
            {
                for (int i = 0; i < columns; i++)
                    c.RelativeColumn();
            });

            foreach (var path in paths)
            {
                table.Cell()
                    .ColumnSpan(2)
                    .Padding(1)
                    .Border(1)
                    .BorderColor("#DDDDDD")
                    .Background("#FAFAFA")
                    .Height(140)
                    .Element(cell =>
                    {
                        if (_images.TryGetValue(path, out var image) &&
                            image != null)
                        {
                            cell.Padding(2)
                                .AlignCenter()
                                .AlignMiddle()
                                .Image(image)
                                .FitArea();
                        }
                        else
                        {
                            cell.AlignCenter()
                                .AlignMiddle()
                                .Text("Image Error")
                                .FontSize(6)
                                .FontColor("#999999");
                        }
                    });
            }
        });
    }

    // =========================
    // DETAILS
    // =========================
    private void ComposeDetails1(IContainer container, IReadOnlyList<MaintenanceDetailFlatDto> details)
    {
        container.Column(column =>
        {
            column.Spacing(12);

            foreach (var detail in details)
            {
                column.Item().Element(c => ComposeDetailCard(c, detail));
            }
        });
    }

    // =========================
    // DETAIL CARD
    // =========================
    private void ComposeDetailCard1(IContainer container, MaintenanceDetailFlatDto detail)
    {
        container.Border(1)
            .BorderColor("#EEEEEE")
            .Padding(10)
            .Column(column =>
            {
                column.Spacing(6);

                column.Item().Row(row =>
                {
                    row.RelativeItem().Text(detail.Step)
                        .SemiBold().FontSize(11f);

                    // display 1M, 3M, or 6M checklist
                    // row.ConstantItem(80)
                    //     .AlignRight()
                    //     .Text($"{detail.MaintenanceCycle}M")
                    //     .FontSize(9f).FontColor("#666666");
                });

                if (!detail.IsStepAvailable())
                {
                    column.Item().Text("Not Available")
                        .Italic().FontColor("#888888");
                    return;
                }

                int idx = 1;

                foreach (var report in detail.Reports)
                {
                    int localIdx = idx++;
                    column.Item().Element(c =>
                        ComposeReportBlock(c, localIdx, report));
                }
            });
    }

    // =========================
    // REPORT BLOCK
    // =========================
    private void ComposeReportBlock1(IContainer container, int index, MaintenanceReportDto report)
    {
        if (!report.HasValue)
            return;

        string value = report.Value;

        container.Column(column =>
        {
            column.Spacing(4);

            column.Item().Text($"{index}. {report.Type}")
                .FontSize(10f).SemiBold();

            // ARRAY IMAGE
            if (report.IsArrayImage)
            {
                var paths = Split(value);
                column.Item().Element(c => ComposeImageGrid(c, paths));
                return;
            }

            // ARRAY TEXT
            if (report.IsArrayText)
            {
                foreach (var item in Split(value))
                {
                    column.Item().Text($"• {item}").FontSize(10f);
                }
                return;
            }

            // SINGLE IMAGE
            if (report.IsImage)
            {
                column.Item().Element(c =>
                    ComposeImageGrid(c, new[] { value }));
                return;
            }

            // TEXT
            column.Item().Text(value).FontSize(10f);
        });
    }

    // =========================
    // IMAGE GRID
    // =========================
    private void ComposeImageGrid1(IContainer container, IReadOnlyList<string> paths)
    {
        const int columns = 3;

        container.Table(table =>
        {
            table.ColumnsDefinition(c =>
            {
                for (int i = 0; i < columns; i++)
                    c.RelativeColumn();
            });

            foreach (var path in paths)
            {
                table.Cell()
                    .Padding(2)
                    .AspectRatio(1)
                    .Border(1)
                    .BorderColor("#EEEEEE")
                    .Element(cell =>
                    {
                        if (_images.TryGetValue(path, out var image) && image != null)
                        {
                            cell.Image(image).FitArea();
                        }
                        else
                        {
                            cell.AlignCenter().AlignMiddle().Text("Error").FontSize(9f);
                        }
                    });
            }
        });
    }

    // =========================
    // HELPERS
    // =========================
    private static IReadOnlyList<string> Split(string value)
    {
        return value.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
    }
}