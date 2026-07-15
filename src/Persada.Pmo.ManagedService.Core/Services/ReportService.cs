using ClosedXML.Excel;
using Persada.Pmo.ManagedService.Core.Extensions;
using Persada.Pmo.ManagedService.Core.Models.Dtos;

namespace Persada.Pmo.ManagedService.Core.Services;

public sealed class ReportService
{
    public byte[] GenerateDeviceAuditReport(IReadOnlyList<DeviceAuditDetailDto> audits)
    {
        using XLWorkbook workbook = new XLWorkbook();
        IXLWorksheet worksheet = workbook.Worksheets.Add("Device Audits");

        worksheet.Cell(1, 1).Value = "Audit Id";
        worksheet.Cell(1, 2).Value = "Device Category";
        worksheet.Cell(1, 3).Value = "Device Name";
        worksheet.Cell(1, 4).Value = "Latitude";
        worksheet.Cell(1, 5).Value = "Longitude";
        worksheet.Cell(1, 6).Value = "Pole Owner";
        worksheet.Cell(1, 7).Value = "Pole Height";
        worksheet.Cell(1, 8).Value = "Port";
        worksheet.Cell(1, 9).Value = "Port Used";
        worksheet.Cell(1, 10).Value = "Physical Condition";
        worksheet.Cell(1, 11).Value = "Operational Status";
        worksheet.Cell(1, 12).Value = "Created By";
        worksheet.Cell(1, 13).Value = "Created At";
        worksheet.Cell(1, 14).Value = "ISP";
        worksheet.Cell(1, 15).Value = "Area Name";

        worksheet.Row(1).Style.Font.Bold = true;

        int row = 2;

        foreach (DeviceAuditDetailDto audit in audits)
        {
            AuditDetailDto? deviceDetails = audit.GetAuditDetails();

            DeviceAuditDetailDto? pole =
                audit.DeviceCategory.Equals("pole", StringComparison.OrdinalIgnoreCase)
                    ? audit
                    : audit.DeviceDependencies.Length > 0
                        ? audit.DeviceDependencies[0].Dependency
                        : null;

            AuditDetailDto? poleDetail = pole?.GetAuditDetails();

            worksheet.Cell(row, 1).Value = audit.Id.ToString();
            worksheet.Cell(row, 2).Value = audit.DeviceCategory;
            worksheet.Cell(row, 3).Value = audit.DeviceName;
            worksheet.Cell(row, 4).Value = audit.Latitude;
            worksheet.Cell(row, 5).Value = audit.Longitude;

            worksheet.Cell(row, 6).Value = poleDetail?.AdditionalInfo?.PoleOwner ?? "";
            worksheet.Cell(row, 7).Value = poleDetail?.AdditionalInfo?.PoleHeight ?? "";

            worksheet.Cell(row, 8).Value = deviceDetails?.AdditionalInfo?.PonPort ?? "";
            worksheet.Cell(row, 9).Value = deviceDetails?.AdditionalInfo?.PortUsed ?? "";

            worksheet.Cell(row, 10).Value = deviceDetails?.PhysicalCondition ?? "";
            worksheet.Cell(row, 11).Value = deviceDetails?.OperationalStatus ?? "";

            worksheet.Cell(row, 12).Value = audit.CreatedByName;
            worksheet.Cell(row, 13).Value = audit.CreatedAt.ToJakartaTime().ToString("dd-MMM-yyyy HH:mm");

            worksheet.Cell(row, 14).Value = audit.IspName;
            worksheet.Cell(row, 15).Value = audit.AuditArea;

            row++;
        }

        worksheet.Columns().AdjustToContents();

        using MemoryStream stream = new MemoryStream();
        workbook.SaveAs(stream);

        return stream.ToArray();
    }

    private static string FormatDependencies(DeviceAuditDependencyRowDto[] deps)
    {
        if (deps == null || deps.Length == 0)
            return "";

        return string.Join("; ", deps.Select(d =>
        {
            DeviceAuditDetailDto dep = d.Dependency;

            return $"{dep.DeviceCategory} - {dep.DeviceName} ({dep.Latitude},{dep.Longitude})";
        }));
    }
}