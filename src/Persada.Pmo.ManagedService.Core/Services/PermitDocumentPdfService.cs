using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Persada.Pmo.ManagedService.Core.Extensions;
using Persada.Pmo.ManagedService.Core.Models.Dtos;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace Persada.Pmo.ManagedService.Core.Services;

public sealed class PermitDocumentPdfService
{
    private readonly ILogger<PermitDocumentPdfService> _logger;
    private readonly IConfiguration _configuration;
    private readonly QRCodeService _qRCodeService;

    public PermitDocumentPdfService(ILogger<PermitDocumentPdfService> logger,
        IConfiguration configuration,
        QRCodeService qRCodeService)
    {
        _logger = logger;
        _configuration = configuration;
        _qRCodeService = qRCodeService;
    }

    public async Task<byte[]> GeneratePermitPdfAsync(
        SitePermitDetailDto permitDetailDto)
    {
        QuestPDF.Settings.License = LicenseType.Community;
        QuestPDF.Settings.EnableDebugging = true;

        PermitPdfDocument document = new PermitPdfDocument(
            permitDetailDto,
            _qRCodeService.GeneratePermitQRCodeBytes(permitDetailDto.Id));

        return document.GeneratePdf();
    }
}

public sealed class PermitPdfDocument : IDocument
{
    private readonly SitePermitDetailDto _SitePermitDetail;
    private readonly byte[] _qrCodeBytes;

    public PermitPdfDocument(
        SitePermitDetailDto sitePermitDetail,
        byte[] qrCodeBytes)
    {
        _SitePermitDetail = sitePermitDetail;
        _qrCodeBytes = qrCodeBytes;
    }

    public DocumentMetadata GetMetadata() => DocumentMetadata.Default;

    public void Compose(IDocumentContainer container)
    {
        container.Page(page =>
        {
            page.Size(PageSizes.A4);

            page.MarginLeft(38);
            page.MarginRight(38);
            page.MarginTop(20);
            page.MarginBottom(20);

            page.DefaultTextStyle(x =>
                x.FontFamily("Times New Roman")
                .FontSize(11));

            page.Background().Element(ComposeWatermark);

            page.Header()
                .Element(ComposeHeader);

            page.Content()
                .Column(column =>
                {
                    column.Item().Element(ComposeDetailBody);
                    column.Item().PaddingTop(20).Element(ComposeParagraph);
                });
        });
    }

    private void ComposeHeader(IContainer container)
    {
        byte[]? logo = GetLogoBytes("weave-logo.png");

        container.Column(column =>
        {
            if (logo is not null)
            {
                column.Item()
                    .Width(120)
                    .Image(logo)
                    .FitWidth();
            }

            column.Item()
                .PaddingTop(10)
                .AlignCenter()
                .Text(text =>
                {
                    text.Span("SURAT TUGAS")
                        .Bold()
                        .FontSize(16);
                });

            column.Item()
                .PaddingTop(2)
                .AlignCenter()
                .Text(text =>
                {
                    text.Span(_SitePermitDetail.GetPermitNumberFormatted())
                        .FontSize(12);
                });
        });
    }

    private void ComposeDetailBody(IContainer container)
    {
        container.Column((Action<ColumnDescriptor>)(column =>
        {
            column.Spacing(4);

            column.Item()
                .PaddingVertical(8)
                .Text((Action<TextDescriptor>)(text =>
                {
                    text.Span(
                        $"Dengan perjanjian kerja sama antara PT. Integrasi Jaringan Ekosistem (Weave) dengan PT. {_SitePermitDetail.CompanyName.RemoveCompanyPrefix()} tentang pekerjaan {StringExtensions.ToTitleCase(_SitePermitDetail.GetActivityType())}, dengan ini kami memberi izin akses kepada nama di bawah ini :");
                }));

            column.Item().Table(table =>
            {
                table.ColumnsDefinition(columns =>
                {
                    columns.RelativeColumn(2);
                    columns.RelativeColumn(2);
                    columns.RelativeColumn(2);
                    columns.RelativeColumn(2);
                });

                table.Header(header =>
                {
                    header.Cell().Border(1).AlignMiddle().AlignCenter().Padding(4).Text(text =>
                    {
                        text.Span("Nama").Bold().FontSize(11);
                    });

                    header.Cell().Border(1).AlignMiddle().AlignCenter().Padding(4).Text(text =>
                    {
                        text.Span("No. HP").Bold().FontSize(11);
                    });

                    header.Cell().Border(1).AlignMiddle().AlignCenter().Padding(4).Text(text =>
                    {
                        text.Span("KTP").Bold().FontSize(11);
                    });

                    header.Cell().Border(1).AlignMiddle().AlignCenter().Padding(4).Text(text =>
                    {
                        text.Span("Company").Bold().FontSize(11);
                    });
                });

                table.Cell().Border(1).AlignMiddle().AlignCenter().Padding(4).Text(_SitePermitDetail.FullName);
                table.Cell().Border(1).AlignMiddle().AlignCenter().Padding(4).Text(_SitePermitDetail.PhoneNumber);
                table.Cell().Border(1).AlignMiddle().AlignCenter().Padding(4).Text(_SitePermitDetail.Nik);
                table.Cell().Border(1).AlignMiddle().AlignCenter().Padding(4).Text(_SitePermitDetail.CompanyName);
            });

            column.Item()
                .PaddingTop(8)
                .Text("Site yang diizinkan sebagai berikut:");

            column.Item().Table((Action<TableDescriptor>)(table =>
            {
                table.ColumnsDefinition(columns =>
                {
                    columns.RelativeColumn(2);
                    columns.RelativeColumn(2);
                    columns.RelativeColumn(2);
                    columns.RelativeColumn(2);
                });

                table.Header(header =>
                {
                    header.Cell().Border(1).AlignMiddle().AlignCenter().Padding(4).Text(text =>
                    {
                        text.Span("Site Id").Bold().FontSize(11);
                    });

                    header.Cell().Border(1).AlignMiddle().AlignCenter().Padding(4).Text(text =>
                    {
                        text.Span("Site Name").Bold().FontSize(11);
                    });

                    header.Cell().Border(1).AlignMiddle().AlignCenter().Padding(4).Text(text =>
                    {
                        text.Span("Periode").Bold().FontSize(11);
                    });

                    header.Cell().Border(1).AlignMiddle().AlignCenter().Padding(4).Text(text =>
                    {
                        text.Span("Activity").Bold().FontSize(11);
                    });
                });

                table.Cell().Border(1).AlignMiddle().AlignCenter().Padding(4).Text(_SitePermitDetail.SiteId);

                table.Cell().Border(1).AlignMiddle().AlignCenter().Padding(4).Text(_SitePermitDetail.SiteName);
                table.Cell().Border(1).AlignMiddle().AlignCenter().Padding(4).Text(_SitePermitDetail.GetValidDateSimplify());
                table.Cell().Border(1).AlignMiddle().AlignCenter().Padding(4).Text(StringExtensions.ToTitleCase(_SitePermitDetail.GetActivityType()));
            }));
        }));
    }

    private void ComposeParagraph(IContainer container)
    {
        container.Column(column =>
        {
            column.Item()
                .Text(text =>
                {
                    text.Span("Hal-hal yang perlu diperhatikan :")
                        .FontSize(11);
                });

            column.Item()
                .PaddingTop(8)
                .PaddingLeft(24)
                .Text(text =>
                {
                    text.Span("1. ").Bold();
                    text.Span("AKSES").Bold();
                });

            column.Item()
                .PaddingLeft(37)
                .DefaultTextStyle(x => x.LineHeight(1.3f))
                .Text("Sebagaimana tertera seperti di atas, hak terbatas untuk masuk dan melakukan pekerjaan pada area yang sudah ditentukan dalam site tanpa memberikan kompensasi apa pun kepada pemilik lahan dan kepada siapa pun.");

            column.Item()
                .PaddingTop(8)
                .PaddingLeft(24)
                .Text(text =>
                {
                    text.Span("2. ").Bold();
                    text.Span("KEBERSIHAN dan KESOPANAN").Bold();
                });

            column.Item()
                .PaddingLeft(37)
                .DefaultTextStyle(x => x.LineHeight(1.3f))
                .Text("Selama pekerjaan berlangsung, PIC di atas diwajibkan menjaga kesopanan lingkungan sekitarnya, merapikan dan membersihkan kembali site setelah pelaksanaan kegiatan selesai.");

            column.Item()
                .PaddingTop(8)
                .PaddingLeft(24)
                .Text(text =>
                {
                    text.Span("3. ").Bold();
                    text.Span("KESELAMATAN KERJA").Bold();
                });

            column.Item()
                .PaddingLeft(37)
                .DefaultTextStyle(x => x.LineHeight(1.3f))
                .Text("Dalam pelaksanaan, Kontraktor/Rekanan WEAVE harus memperhatikan unsur keselamatan dengan cara menggunakan perlengkapan keselamatan kerja, yang berdasarkan Peraturan Menteri Ketenagakerjaan Indonesia Nomor 09 Tahun 2016 tentang Keselamatan dan Kesehatan Kerja dan peraturan perundangan-undangan lainnya yang berlaku. Setiap kerugian dan biaya yang timbul atas pelaksanaan pekerjaan oleh pihak Kontraktor/Rekanan akan menjadi tanggung jawab sepenuhnya dari pihak Kontraktor/Rekanan.");

            column.Item()
                .PaddingTop(8)
                .PaddingLeft(24)
                .Text(text =>
                {
                    text.Span("4. ").Bold();
                    text.Span("CHECK IN / CHECK OUT").Bold();
                });

            column.Item()
                .PaddingLeft(37)
                .DefaultTextStyle(x => x.LineHeight(1.3f))
                .Text("Setiap Team harus menghubungi Helpdesk Permit dan melakukan koordinasi dengan melakukan Check In/Check Out kondisi sebelum dan setelah pelaksanaan kerja dengan upload foto sebelum dan setelah pelaksanaan kerja.");

            column.Item()
                .PaddingLeft(37)
                .DefaultTextStyle(x => x.LineHeight(1.3f))
                .Text(text =>
                {
                    text.Span("Jika tidak melakukan ");
                    text.Span("Check Out").Bold();
                    text.Span(" maka segala bentuk kehilangan di Site sepenuhnya akan ditanggung oleh Kontraktor/Rekanan.");
                });

            byte[]? logo = GetLogoBytes("weave-logo.png");
            // byte[]? signature = GetSignatureBytes();

            column.Item()
                .PaddingTop(10)
                .Text($"Jakarta, {_SitePermitDetail.GetLastApprovedAtFormatted()}");

            column.Item()
                .PaddingTop(2)
                .Text("PT. Integrasi Jaringan Ekosistem");

            column.Item()
                .Height(100)
                .Row(row =>
                {
                    row.RelativeItem()
                        .AlignBottom()
                        .Element(container =>
                        {
                            if (logo is not null)
                            {
                                container
                                    .Width(100)
                                    .Image(logo)
                                    .FitWidth();
                            }
                        });

                    row.RelativeItem()
                        .AlignBottom()
                        .AlignRight()
                        .Element(container =>
                        {
                            if (_qrCodeBytes is not null)
                            {
                                container
                                    .Width(100)
                                    .Image(_qrCodeBytes)
                                    .FitWidth();
                            }
                        });
                });

            column.Item()
                .PaddingTop(5)
                .Text("Network Operation Management");
        });
    }

    private void ComposeWatermark(IContainer container)
    {
        var logo = GetLogoBytes("weave-logo-transparent.png");

        if (logo is null)
            return;

        container.AlignCenter().AlignMiddle().Element(x =>
        {
            x.Width(400)
            .Image(logo)
            .FitWidth();
        });
    }

    private byte[]? GetLogoBytes(string filename)
    {
        string path = Path.Combine(
            Directory.GetCurrentDirectory(),
            "wwwroot",
            "images",
            filename);

        return File.Exists(path)
            ? File.ReadAllBytes(path)
            : null;
    }

    //TODO: to be obsolete
    private byte[]? GetSignatureBytes()
    {
        string path = Path.Combine(
            Directory.GetCurrentDirectory(),
            "wwwroot",
            "images",
            "signature.png");

        return File.Exists(path)
            ? File.ReadAllBytes(path)
            : null;
    }
}