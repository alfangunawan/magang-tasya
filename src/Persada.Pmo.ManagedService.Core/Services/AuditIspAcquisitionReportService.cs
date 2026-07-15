using ClosedXML.Excel;
using Persada.Pmo.ManagedService.Core.Extensions;
using Persada.Pmo.ManagedService.Core.Models.Dtos;

namespace Persada.Pmo.ManagedService.Core.Services;

public sealed class AuditIspAcquisitionReportService
{
    public byte[] GenerateDeviceAuditReport(IReadOnlyList<DeviceAuditDetailDto> audits)
    {
        using XLWorkbook workbook = new XLWorkbook();

        AddOltSheet(workbook, audits.Where(device => Is(device, "olt")));
        AddPoleSheet(workbook, audits.Where(device => Is(device, "pole")));
        AddOdcSheet(workbook, audits.Where(device => Is(device, "odc")));
        AddOdpSheet(workbook, audits.Where(device => Is(device, "odp")));

        using MemoryStream stream = new();

        workbook.SaveAs(stream);

        return stream.ToArray();
    }

    private static bool Is(DeviceAuditDetailDto device, string type)
        => device.DeviceCategory.Equals(type, StringComparison.OrdinalIgnoreCase);

    private static void AddOltSheet(XLWorkbook workbook, IEnumerable<DeviceAuditDetailDto> audits)
    {
        IXLWorksheet worksheet = workbook.Worksheets.Add("OLT");

        WriteHeader(worksheet, new[]
        {
            "Audit Id",
            "ISP Name",
            "Audit Area",
            "Device Category",
            "OLT Name",
            "Latitude",
            "Longitude",
            "Brand",
            "Model",
            "Serial Number",
            "Total Port",
            "Used Port",
            "Physical Condition",
            "Operational Status",
            "Remark",
            "Created By",
            "Created At"
        });

        int row = 2;

        foreach (DeviceAuditDetailDto audit in audits)
        {
            AuditDetailDto? device = audit.GetAuditDetails();

            worksheet.Cell(row, 1).Value = audit.Id.ToString();
            worksheet.Cell(row, 2).Value = audit.IspName;
            worksheet.Cell(row, 3).Value = audit.AuditArea;

            worksheet.Cell(row, 4).Value = audit.DeviceCategory;
            worksheet.Cell(row, 5).Value = audit.DeviceName;
            worksheet.Cell(row, 6).Value = audit.Latitude;
            worksheet.Cell(row, 7).Value = audit.Longitude;

            worksheet.Cell(row, 8).Value = device?.BrandMerk;
            worksheet.Cell(row, 9).Value = device?.Model;
            worksheet.Cell(row, 10).Value = device?.SerialNumber;

            worksheet.Cell(row, 11).Value = device?.AdditionalInfo?.PonPort;
            worksheet.Cell(row, 12).Value = device?.AdditionalInfo?.PortUsed;

            worksheet.Cell(row, 13).Value = device?.PhysicalCondition;
            worksheet.Cell(row, 14).Value = device?.OperationalStatus;

            worksheet.Cell(row, 15).Value = device?.AdditionalNotes;
            worksheet.Cell(row, 16).Value = audit.CreatedByName;
            worksheet.Cell(row, 17).Value = audit.CreatedAt.ToJakartaTime().ToString("dd-MMM-yyyy HH:mm");

            row++;
        }

        worksheet.Columns().AdjustToContents();
    }

    private static void AddPoleSheet(XLWorkbook workbook, IEnumerable<DeviceAuditDetailDto> audits)
    {
        IXLWorksheet worksheet = workbook.Worksheets.Add("POLE");

        WriteHeader(worksheet, new[]
        {
            "Audit Id",
            "ISP Name",
            "Audit Area",
            "Device Category",
            "Pole Name",
            "Latitude",
            "Longitude",
            "Pole Owner",
            "Pole Height",
            "Physical Condition",
            "Operational Status",
            "Remark",
            "Created By",
            "Created At"
        });

        int row = 2;

        foreach (DeviceAuditDetailDto audit in audits)
        {
            AuditDetailDto? device = audit.GetAuditDetails();

            worksheet.Cell(row, 1).Value = audit.Id.ToString();
            worksheet.Cell(row, 2).Value = audit.IspName;
            worksheet.Cell(row, 3).Value = audit.AuditArea;

            worksheet.Cell(row, 4).Value = audit.DeviceCategory;
            worksheet.Cell(row, 5).Value = audit.DeviceName;
            worksheet.Cell(row, 6).Value = audit.Latitude;
            worksheet.Cell(row, 7).Value = audit.Longitude;

            worksheet.Cell(row, 8).Value = device?.AdditionalInfo?.PoleOwner;
            worksheet.Cell(row, 9).Value = device?.AdditionalInfo?.PoleHeight;

            worksheet.Cell(row, 10).Value = device?.PhysicalCondition;
            worksheet.Cell(row, 11).Value = device?.OperationalStatus;
            worksheet.Cell(row, 12).Value = device?.AdditionalNotes;

            worksheet.Cell(row, 13).Value = audit.CreatedByName;
            worksheet.Cell(row, 14).Value = audit.CreatedAt.ToJakartaTime().ToString("dd-MMM-yyyy HH:mm");

            row++;
        }

        worksheet.Columns().AdjustToContents();
    }

    private static void AddOdcSheet(XLWorkbook workbook, IEnumerable<DeviceAuditDetailDto> audits)
    {
        IXLWorksheet worksheet = workbook.Worksheets.Add("ODC");

        WriteHeader(worksheet, new[]
        {
            "Audit Id",
            "ISP Name",
            "Audit Area",
            "Device Category",
            "ODC Name",
            "Uplink OLT",
            "Latitude",
            "Longitude",
            "Pole",
            "Pole Owner",
            "Pole Height",
            "Brand",
            "Model",
            "Serial Number",
            "RFID",
            "Splitter Ratio",
            "Used Port",
            "Physical Condition",
            "Operational Status",
            "Remark",
            "Created By",
            "Created At"
        });

        int row = 2;

        foreach (DeviceAuditDetailDto audit in audits)
        {
            AuditDetailDto? device = audit.GetAuditDetails();
            DeviceAuditDetailDto? pole = ResolvePole(audit);
            DeviceAuditDetailDto? olt = RevolveUplinkOlt(audit);
            AuditDetailDto? poleDetail = pole?.GetAuditDetails();

            worksheet.Cell(row, 1).Value = audit.Id.ToString();
            worksheet.Cell(row, 2).Value = audit.IspName;
            worksheet.Cell(row, 3).Value = audit.AuditArea;

            worksheet.Cell(row, 4).Value = audit.DeviceCategory;
            worksheet.Cell(row, 5).Value = audit.DeviceName;
            worksheet.Cell(row, 6).Value = olt?.DeviceName;

            worksheet.Cell(row, 7).Value = audit.Latitude;
            worksheet.Cell(row, 8).Value = audit.Longitude;

            worksheet.Cell(row, 9).Value = pole?.DeviceName;
            worksheet.Cell(row, 10).Value = poleDetail?.AdditionalInfo?.PoleOwner;
            worksheet.Cell(row, 11).Value = poleDetail?.AdditionalInfo?.PoleHeight;

            worksheet.Cell(row, 12).Value = device?.BrandMerk;
            worksheet.Cell(row, 13).Value = device?.Model;
            worksheet.Cell(row, 14).Value = device?.SerialNumber;

            worksheet.Cell(row, 15).Value = device?.AdditionalInfo?.RfidNumber;
            worksheet.Cell(row, 16).Value = device?.AdditionalInfo?.SplitterRatio;
            worksheet.Cell(row, 17).Value = device?.AdditionalInfo?.PortUsed;

            worksheet.Cell(row, 18).Value = device?.PhysicalCondition;
            worksheet.Cell(row, 19).Value = device?.OperationalStatus;
            worksheet.Cell(row, 20).Value = device?.AdditionalNotes;

            worksheet.Cell(row, 21).Value = audit.CreatedByName;
            worksheet.Cell(row, 22).Value = audit.CreatedAt.ToJakartaTime().ToString("dd-MMM-yyyy HH:mm");

            row++;
        }

        worksheet.Columns().AdjustToContents();
    }

    private static void AddOdpSheet(XLWorkbook workbook, IEnumerable<DeviceAuditDetailDto> audits)
    {
        IXLWorksheet worksheet = workbook.Worksheets.Add("ODP");

        WriteHeader(worksheet, new[]
        {
            "Audit Id",
            "ISP Name",
            "Audit Area",
            "Device Category",
            "ODP Name",
            "Uplink ODC",
            "Latitude",
            "Longitude",
            "Pole",
            "Pole Owner",
            "Pole Height",
            "Brand",
            "Model",
            "Serial Number",
            "RFID",
            "Splitter Ratio",
            "Used Port",
            "Physical Condition",
            "Operational Status",
            "Remark",
            "Created By",
            "Created At"
        });

        int row = 2;

        foreach (DeviceAuditDetailDto audit in audits)
        {
            AuditDetailDto? device = audit.GetAuditDetails();
            DeviceAuditDetailDto? pole = ResolvePole(audit);
            DeviceAuditDetailDto? odc = RevolveUplinkOdc(audit);
            AuditDetailDto? poleDetail = pole?.GetAuditDetails();

            worksheet.Cell(row, 1).Value = audit.Id.ToString();
            worksheet.Cell(row, 2).Value = audit.IspName;
            worksheet.Cell(row, 3).Value = audit.AuditArea;

            worksheet.Cell(row, 4).Value = audit.DeviceCategory;
            worksheet.Cell(row, 5).Value = audit.DeviceName;
            worksheet.Cell(row, 6).Value = odc?.DeviceName;
            worksheet.Cell(row, 7).Value = audit.Latitude;
            worksheet.Cell(row, 8).Value = audit.Longitude;

            worksheet.Cell(row, 9).Value = pole?.DeviceName;
            worksheet.Cell(row, 10).Value = poleDetail?.AdditionalInfo?.PoleOwner;
            worksheet.Cell(row, 11).Value = poleDetail?.AdditionalInfo?.PoleHeight;

            worksheet.Cell(row, 12).Value = device?.BrandMerk;
            worksheet.Cell(row, 13).Value = device?.Model;
            worksheet.Cell(row, 14).Value = device?.SerialNumber;

            worksheet.Cell(row, 15).Value = device?.AdditionalInfo?.RfidNumber;
            worksheet.Cell(row, 16).Value = device?.AdditionalInfo?.SplitterRatio;
            worksheet.Cell(row, 17).Value = device?.AdditionalInfo?.PortUsed;

            worksheet.Cell(row, 18).Value = device?.PhysicalCondition;
            worksheet.Cell(row, 19).Value = device?.OperationalStatus;
            worksheet.Cell(row, 20).Value = device?.AdditionalNotes;

            worksheet.Cell(row, 21).Value = audit.CreatedByName;
            worksheet.Cell(row, 22).Value = audit.CreatedAt.ToJakartaTime().ToString("dd-MMM-yyyy HH:mm");

            row++;
        }

        worksheet.Columns().AdjustToContents();
    }

    private static void WriteHeader(IXLWorksheet worksheet, string[] headers)
    {
        for (int i = 0; i < headers.Length; i++)
            worksheet.Cell(1, i + 1).Value = headers[i];

        worksheet.Row(1).Style.Font.Bold = true;
    }

    private static DeviceAuditDetailDto? ResolvePole(DeviceAuditDetailDto audit)
    {
        if (audit.DeviceCategory.Equals("pole", StringComparison.OrdinalIgnoreCase))
            return audit;

        return audit.DeviceDependencies
            .Select(device => device.Dependency)
            .FirstOrDefault(device =>
                device.DeviceCategory.Equals("pole", StringComparison.OrdinalIgnoreCase));
    }

    private static DeviceAuditDetailDto? RevolveUplinkOlt(DeviceAuditDetailDto audit)
    {
        if (audit.DeviceCategory.Equals("olt", StringComparison.OrdinalIgnoreCase))
            return audit;

        return audit.DeviceDependencies
            .Select(device => device.Dependency)
            .FirstOrDefault(device =>
                device.DeviceCategory.Equals("olt", StringComparison.OrdinalIgnoreCase));
    }

    private static DeviceAuditDetailDto? RevolveUplinkOdc(DeviceAuditDetailDto audit)
    {
        if (audit.DeviceCategory.Equals("odc", StringComparison.OrdinalIgnoreCase))
            return audit;

        return audit.DeviceDependencies
            .Select(device => device.Dependency)
            .FirstOrDefault(device =>
                device.DeviceCategory.Equals("odc", StringComparison.OrdinalIgnoreCase));
    }
}