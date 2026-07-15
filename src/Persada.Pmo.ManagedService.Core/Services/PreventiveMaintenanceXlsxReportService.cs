using ClosedXML.Excel;
using Persada.Pmo.ManagedService.Core.Extensions;
using Persada.Pmo.ManagedService.Core.Helpers;
using Persada.Pmo.ManagedService.Core.Models.Dtos;

namespace Persada.Pmo.ManagedService.Core.Services;

public sealed class PreventiveMaintenanceXlsxReportService
{
    private const string ImageUrl = "https://s3-jak01.storageraya.com/prod-managed-service";

    public byte[] GenerateMatrixReport(IReadOnlyList<PmPerTaskDto> pmPerTask, Dictionary<string, PmChecklistDto[]> pmChecklists)
    {
        using XLWorkbook workbook = new XLWorkbook();
        var worksheet = workbook.Worksheets.Add("PM_MATRIX");

        // ===== FIXED COLUMNS =====
        string[] fixedHeaders = new[]
        {
            "Task Id",
            "Assigned By",
            "Assigned At",
            "Submitted At",
            "Progress",
            "Task Status",
            "Site Id",
            "Site Name",
            "Region",
            "Cluster",
            "PM Form",
            "Submitted By (FM)"
        };

        int fixedColCount = fixedHeaders.Length;

        // ===== BUILD COLUMN SCHEMA =====
        var columns = pmPerTask
            .SelectMany(pm => pm.PmSections)
            .SelectMany(section => section.GetMaintenanceDetails().Flatten()
                .Select(detail => new
                {
                    Section = section.ScopeSection,
                    Step = detail.Step
                }))
            .Distinct()
            .OrderBy(x => x.Section)
            .ThenBy(x => int.TryParse(x.Step, out int step) ? step : int.MaxValue)
            .ToList();

        var grouped = columns
            .GroupBy(x => x.Section)
            .ToList();

        // ===== HEADER (ROWS 1–3) =====

        // Fixed headers (vertical merge)
        for (int i = 0; i < fixedHeaders.Length; i++)
        {
            worksheet.Cell(1, i + 1).Value = fixedHeaders[i];
            worksheet.Range(1, i + 1, 3, i + 1).Merge();
        }

        var sectionHeaderColors = new[]
        {
            "#1E3A5F",
            "#355E3B",
            "#5B4B8A"
        };

        var sectionBodyColors = new[]
        {
            "#EAF2FB",
            "#EDF7ED",
            "#F4F0FA" 
        };

        int sectionIndex = 0;

        int col = fixedColCount + 1;

        foreach (var sectionGroup in grouped)
        {
            int sectionStartCol = col;

            foreach (var step in sectionGroup)
            {
                // Row 2: Step (merge across 4 columns)
                worksheet.Cell(2, col).Value = step.Step;
                worksheet.Range(2, col, 2, col + 3).Merge();

                // Row 3: Step details
                worksheet.Cell(3, col).Value = "Available";
                worksheet.Cell(3, col + 1).Value = "Report 1";
                worksheet.Cell(3, col + 2).Value = "Report 2";
                worksheet.Cell(3, col + 3).Value = "Report 3";

                col += 4;
            }

            int sectionEndCol = col - 1;

            int colorIndex = sectionIndex % sectionHeaderColors.Length;

            // Section Header
            var sectionHeaderRange =
                worksheet.Range(1, sectionStartCol, 1, sectionEndCol);

            sectionHeaderRange.Merge();
            sectionHeaderRange.Value = sectionGroup.Key;

            sectionHeaderRange.Style.Fill.BackgroundColor =
                XLColor.FromHtml(sectionHeaderColors[colorIndex]);

            sectionHeaderRange.Style.Font.FontColor =
                XLColor.White;

            // Step + Available + Report
            worksheet.Range(
                    2,
                    sectionStartCol,
                    3,
                    sectionEndCol)
                .Style.Fill.BackgroundColor =
                XLColor.FromHtml(sectionBodyColors[colorIndex]);

            // Border pemisah section
            worksheet.Range(
                    1,
                    sectionStartCol,
                    3,
                    sectionEndCol)
                .Style.Border.RightBorder =
                XLBorderStyleValues.Medium;

            worksheet.Range(
                    1,
                    sectionStartCol,
                    3,
                    sectionEndCol)
                .Style.Border.RightBorderColor =
                XLColor.FromHtml("#94A3B8");

            sectionIndex++;
        }

        // ===== DATA =====
        int row = 4;

        foreach (var pm in pmPerTask)
        {
            var task = pm.Task;
            int taskCycle = PmProgressResolver.ResolvePmTaskCycle(task);

            var reportMap = new Dictionary<(string Section, string Step, int Slot), string>();
            var availabilityMap = new Dictionary<(string Section, string Step), bool>();
            var createdByMap = new Dictionary<(string Section, string Step), string>();

            foreach (var section in pm.PmSections)
            {
                foreach (var detail in section.GetMaintenanceDetails().Flatten())
                {
                    if (detail.MaintenanceCycle > taskCycle)
                        continue;

                    // Availability
                    availabilityMap[(section.ScopeSection, detail.Step)] = detail.IsAvailable;

                    // Created By (FM)
                    createdByMap[(section.ScopeSection, detail.Step)] = section.CreatedByFullName;

                    // Reports
                    IReadOnlyList<MaintenanceReportDto> reports = detail.Reports;

                    if (reports.Count == 1)
                        reportMap[(section.ScopeSection, detail.Step, 0)] = TransformReportValue(reports[0]);
                    else if (reports.Count > 1)
                    {
                        MaintenanceReportDto? report1 = null; // non-image
                        MaintenanceReportDto? report2 = null; // image
                        MaintenanceReportDto? report3 = null;

                        foreach (MaintenanceReportDto report in reports)
                        {
                            if (report.IsImage)
                                report2 ??= report;
                            else
                                report1 ??= report;
                        }

                        List<MaintenanceReportDto> remaining = reports
                            .Where(r => r != report1 && r != report2)
                            .ToList();

                        if (report1 == null && remaining.Count > 0)
                        {
                            report1 = remaining[0];
                            remaining.RemoveAt(0);
                        }

                        if (report2 == null && remaining.Count > 0)
                        {
                            report2 = remaining[0];
                            remaining.RemoveAt(0);
                        }

                        if (remaining.Count > 0)
                        {
                            report3 = remaining[0];
                        }

                        if (report1 != null)
                            reportMap[(section.ScopeSection, detail.Step, 0)] = TransformReportValue(report1);

                        if (report2 != null)
                            reportMap[(section.ScopeSection, detail.Step, 1)] = TransformReportValue(report2);

                        if (report3 != null)
                            reportMap[(section.ScopeSection, detail.Step, 2)] = TransformReportValue(report3);
                    }
                }
            }

            int cell = 1;

            // ===== FIXED COLUMNS =====
            cell = WriteCell(worksheet, row, cell, task.Id.ToString());
            cell = WriteCell(worksheet, row, cell, task.AssignedByFullName);
            cell = WriteDateCell(worksheet, row, cell, task.CreatedAt);
            cell = WriteDateCell(worksheet, row, cell, task.GetEarliestSubmissionAt());
            cell = WriteCell(worksheet, row, cell, PmProgressResolver.ResolvePmTaskProgress(pmChecklists, task));
            cell = WriteCell(worksheet, row, cell, task.Status);
            cell = WriteCell(worksheet, row, cell, task.SiteId);
            cell = WriteCell(worksheet, row, cell, task.SiteName);
            cell = WriteCell(worksheet, row, cell, task.Region);
            cell = WriteCell(worksheet, row, cell, task.ClusterName);
            cell = WriteCell(worksheet, row, cell, $"{taskCycle}M");
            cell = WriteCell(worksheet, row, cell, pm.PmSections.FirstOrDefault()?.CreatedByFullName);

            // ===== DYNAMIC COLUMNS =====
            foreach (var colDef in columns)
            {
                // Availability
                worksheet.Cell(row, cell++).Value =
                    availabilityMap.TryGetValue((colDef.Section, colDef.Step), out var available)
                        ? (available ? "Exist" : "N/A")
                        : "";

                // Reports
                worksheet.Cell(row, cell++).Value =
                    reportMap.TryGetValue((colDef.Section, colDef.Step, 0), out var v1) ? v1 : "";

                worksheet.Cell(row, cell++).Value =
                    reportMap.TryGetValue((colDef.Section, colDef.Step, 1), out var v2) ? v2 : "";

                worksheet.Cell(row, cell++).Value =
                    reportMap.TryGetValue((colDef.Section, colDef.Step, 2), out var v3) ? v3 : "";
            }

            row++;
        }

        ApplyMatrixReportStyle(
            worksheet,
            fixedColCount,
            row - 1,
            col - 1);

        using MemoryStream ms = new MemoryStream();
        workbook.SaveAs(ms);

        return ms.ToArray();
    }

    public byte[] GeneratePunchlistReport(
        IReadOnlyList<PmPerTaskDto> pmPerTask,
        Dictionary<string, PmChecklistDto[]> pmChecklists)
    {
        using XLWorkbook workbook = new XLWorkbook();
        var worksheet = workbook.Worksheets.Add("PM_PUNCHLIST");

        // ===== FIXED COLUMNS =====
        string[] fixedHeaders = new[]
        {
            "Task Id",
            "Site Id",
            "Site Name",
            "Assigned By",
            "Assigned At",
            "Submitted At",
            "Progress",
            "Task Status",
            "Region",
            "Cluster",
            "PM Form",
            "Submitted By (FM)"
        };

        int col = 1;

        // Header row
        foreach (string header in fixedHeaders)
        {
            worksheet.Cell(1, col++).Value = header;
        }

        // ===== BUILD PM SECTION LIST =====
        List<string> sections = pmPerTask
            .SelectMany(pm => pm.PmSections)
            .Select(s => s.ScopeSection)
            .Distinct()
            .OrderBy(x => x)
            .ToList();

        // Dynamic headers
        foreach (string section in sections)
        {
            worksheet.Cell(1, col++).Value = $"{section} (PUNCHLIST)";
        }

        // ===== DATA =====
        int row = 2;

        foreach (PmPerTaskDto pm in pmPerTask)
        {
            TaskDetailDto task = pm.Task;
            int taskCycle = PmProgressResolver.ResolvePmTaskCycle(task);

            // Section -> Report1
            Dictionary<string, string> punchlistMap = new Dictionary<string, string>();

            foreach (PmSectionDto section in pm.PmSections)
            {
                foreach (MaintenanceDetailDto detail in section.GetMaintenanceDetails())
                {
                    if (detail.MaintenanceCycle > taskCycle)
                        continue;

                    if (detail.Step != "PUNCHLIST / FINDING")
                        continue;

                    IReadOnlyList<MaintenanceReportDto> reports = detail.Reports;

                    if (reports == null || reports.Count == 0)
                        continue;

                    // Only take Report 1 (first item)
                    punchlistMap[section.ScopeSection] =
                        TransformReportValue(reports[0]);
                }
            }

            int cell = 1;

            // ===== FIXED COLUMNS =====
            cell = WriteCell(worksheet, row, cell, task.Id.ToString());
            cell = WriteCell(worksheet, row, cell, task.SiteId);
            cell = WriteCell(worksheet, row, cell, task.SiteName);
            cell = WriteCell(worksheet, row, cell, task.AssignedByFullName);
            cell = WriteDateCell(worksheet, row, cell, task.CreatedAt);
            cell = WriteDateCell(worksheet, row, cell, task.GetEarliestSubmissionAt());
            cell = WriteCell(worksheet, row, cell, PmProgressResolver.ResolvePmTaskProgress(pmChecklists, task));
            cell = WriteCell(worksheet, row, cell, task.Status);
            cell = WriteCell(worksheet, row, cell, task.Region);
            cell = WriteCell(worksheet, row, cell, task.ClusterName);
            cell = WriteCell(worksheet, row, cell, $"{taskCycle}M");
            cell = WriteCell(worksheet, row, cell, pm.PmSections.FirstOrDefault()?.CreatedByFullName);

            // ===== PUNCHLIST VALUES =====
            foreach (string section in sections)
            {
                worksheet.Cell(row, cell++).Value =
                    punchlistMap.TryGetValue(section, out string? value) ? value : "";
            }

            row++;
        }

        int totalColumns = col - 1;
        int lastRow = row - 1;

        // Header
        var headerRange = worksheet.Range(1, 1, 1, totalColumns);

        headerRange.Style.Font.Bold = true;
        headerRange.Style.Font.FontColor = XLColor.White;
        headerRange.Style.Fill.BackgroundColor = XLColor.SteelBlue;
        headerRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        headerRange.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

        // Border seluruh tabel
        var tableRange = worksheet.Range(1, 1, lastRow, totalColumns);

        tableRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
        tableRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin;

        // Wrap text
        tableRange.Style.Alignment.WrapText = true;
        tableRange.Style.Alignment.Vertical = XLAlignmentVerticalValues.Top;

        // Freeze header + fixed columns
        worksheet.SheetView.Freeze(1, 3);

        // Auto filter
        headerRange.SetAutoFilter();

        // Auto size
        worksheet.Columns().AdjustToContents();

        // Task Id lebih kecil
        worksheet.Column(1).Width = 12;

        // Site Id & Site Name opsional
        worksheet.Column(2).Width = 15;
        worksheet.Column(3).Width = 30;
        
        worksheet.Rows().AdjustToContents();

        // Batasi lebar kolom
        foreach (IXLColumn column in worksheet.ColumnsUsed())
        {
            if (column.Width > 50)
                column.Width = 50;
        }

        using MemoryStream ms = new MemoryStream();
        workbook.SaveAs(ms);

        return ms.ToArray();
    }

    public byte[] GeneratePmChecklistMaster(IReadOnlyList<PmChecklistDto> checklists)
    {
        using XLWorkbook workbook = new();

        IXLWorksheet worksheet = workbook.Worksheets.Add("PM Checklist");

        worksheet.Cell(1, 1).Value = "PM CHECKLIST MASTER";
        worksheet.Range(1, 1, 1, 9).Merge();

        worksheet.Cell(1, 1).Style.Font.Bold = true;
        worksheet.Cell(1, 1).Style.Font.FontSize = 16;
        worksheet.Cell(1, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        worksheet.Cell(1, 1).Style.Fill.BackgroundColor = XLColor.LightBlue;

        string[] headers =
        [
            "No",
            "Section",
            "Step",
            "Parent Step",
            "Scope",
            "Cycle",
            "Report Type 1",
            "Report Type 2",
            "Report Type 3",
            "Display Order",
            "Active"
        ];

        for (int i = 0; i < headers.Length; i++)
        {
            IXLCell cell = worksheet.Cell(3, i + 1);

            cell.Value = headers[i];
            cell.Style.Font.Bold = true;
            cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#DCE6F1");
            cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            cell.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
        }

        int row = 4;

        List<IGrouping<string, PmChecklistDto>> groupedChecklist = checklists
            .OrderBy(x => x.ScopeSection)
            .ThenBy(x => x.DisplayOrder)
            .GroupBy(x => x.ScopeSection)
            .ToList();

        foreach (IGrouping<string, PmChecklistDto> group in groupedChecklist)
        {
            int startRow = row;

            bool isSectionDeleted = group.All(x => x.IsDeleted);

            foreach (PmChecklistDto item in group)
            {
                worksheet.Cell(row, 1).Value = row - 3;
                worksheet.Cell(row, 2).Value = item.ScopeSection;
                worksheet.Cell(row, 3).Value = item.Step;
                worksheet.Cell(row, 4).Value = item.StepReferenceName;
                worksheet.Cell(row, 5).Value = item.GetMaintenanceScopes();
                worksheet.Cell(row, 6).Value = item.MaintenanceCycle;
                worksheet.Cell(row, 7).Value = item.ReportType1;
                worksheet.Cell(row, 8).Value = item.ReportType2;
                worksheet.Cell(row, 9).Value = item.ReportType3;
                worksheet.Cell(row, 10).Value = item.DisplayOrder;
                worksheet.Cell(row, 11).Value = item.IsDeleted ? "Inactive" : "Active";

                for (int col = 1; col <= 9; col++)
                {
                    IXLCell cell = worksheet.Cell(row, col);

                    cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    cell.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                    if (item.IsDeleted)
                    {
                        cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#FEE2E2");
                        cell.Style.Font.FontColor = XLColor.FromHtml("#B91C1C");
                    }
                }

                row++;
            }

            int endRow = row - 1;

            if (startRow != endRow)
            {
                worksheet.Range(startRow, 2, endRow, 2).Merge();
            }

            IXLCell mergedCell = worksheet.Cell(startRow, 2);

            mergedCell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            mergedCell.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
            mergedCell.Style.Font.Bold = true;

            if (isSectionDeleted)
            {
                mergedCell.Style.Fill.BackgroundColor = XLColor.FromHtml("#FCA5A5");
                mergedCell.Style.Font.FontColor = XLColor.FromHtml("#7F1D1D");
            }
            else
            {
                mergedCell.Style.Fill.BackgroundColor = XLColor.White;
                mergedCell.Style.Font.FontColor = XLColor.Black;
            }
        }

        worksheet.Columns().AdjustToContents();

        worksheet.SheetView.FreezeRows(3);

        using MemoryStream stream = new();

        workbook.SaveAs(stream);

        return stream.ToArray();
    }

    // ===== HELPERS =====

    private static void ApplyMatrixReportStyle(
        IXLWorksheet worksheet,
        int fixedColCount,
        int lastRow,
        int lastCol)
    {
        // ===== DEFAULT FONT =====
        worksheet.Style.Font.FontName = "Segoe UI";
        worksheet.Style.Font.FontSize = 10;

        // ===== HEADER =====
        var headerRange = worksheet.Range(1, 1, 3, lastCol);

        headerRange.Style.Font.Bold = true;
        headerRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        headerRange.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
        headerRange.Style.Alignment.WrapText = true;

        // Fixed Header
        worksheet.Range(1, 1, 3, fixedColCount).Style.Fill.BackgroundColor =
            XLColor.FromHtml("#1F2937");

        worksheet.Range(1, 1, 3, fixedColCount).Style.Font.FontColor =
            XLColor.White;

        // Section Header
        worksheet.Range(1, fixedColCount + 1, 1, lastCol).Style.Font.FontColor =
            XLColor.White;

        // ===== ROW HEIGHT =====
        worksheet.Row(1).Height = 28;
        worksheet.Row(2).Height = 24;
        worksheet.Row(3).Height = 22;

        // ===== BORDER =====
        var usedRange = worksheet.Range(1, 1, lastRow, lastCol);

        usedRange.Style.Border.InsideBorder = XLBorderStyleValues.Hair;
        usedRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;

        usedRange.Style.Border.InsideBorderColor =
            XLColor.FromHtml("#D1D5DB");

        // ===== ZEBRA ROW =====
        for (int row = 4; row <= lastRow; row++)
        {
            if ((row - 4) % 2 == 0)
            {
                worksheet.Range(row, 1, row, lastCol)
                    .Style.Fill.BackgroundColor =
                    XLColor.FromHtml("#FAFAFA");
            }
        }

        // ===== TASK STATUS =====
        const int taskStatusColumn = 6;

        for (int row = 4; row <= lastRow; row++)
        {
            var cell = worksheet.Cell(row, taskStatusColumn);

            switch (cell.GetString().Trim().ToLowerInvariant())
            {
                case "completed":
                case "done":
                    cell.Style.Fill.BackgroundColor =
                        XLColor.FromHtml("#DCFCE7");
                    break;

                case "pending":
                case "waiting":
                    cell.Style.Fill.BackgroundColor =
                        XLColor.FromHtml("#FEF3C7");
                    break;

                case "rejected":
                case "failed":
                    cell.Style.Fill.BackgroundColor =
                        XLColor.FromHtml("#FEE2E2");
                    break;
            }
        }

        // ===== AVAILABILITY COLOR =====
        for (int row = 4; row <= lastRow; row++)
        {
            for (int col = fixedColCount + 1; col <= lastCol; col += 4)
            {
                var cell = worksheet.Cell(row, col);

                switch (cell.GetString())
                {
                    case "Exist":
                        cell.Style.Fill.BackgroundColor =
                            XLColor.FromHtml("#DCFCE7");

                        cell.Style.Font.FontColor =
                            XLColor.FromHtml("#166534");
                        break;

                    case "N/A":
                        cell.Style.Fill.BackgroundColor =
                            XLColor.FromHtml("#F3F4F6");

                        cell.Style.Font.FontColor =
                            XLColor.FromHtml("#6B7280");
                        break;
                }
            }
        }

        // ===== FIXED COLUMN HIGHLIGHT =====
        worksheet.Range(
            4,
            1,
            lastRow,
            fixedColCount)
            .Style.Fill.BackgroundColor =
            XLColor.FromHtml("#FCFCFC");

        // ===== FREEZE =====
        worksheet.SheetView.Freeze(3, 8);

        // ===== FILTER =====
        worksheet.Range(3, 1, lastRow, lastCol)
            .SetAutoFilter();

        // ===== COLUMN WIDTH =====
        worksheet.Columns().AdjustToContents();

        for (int col = 1; col <= fixedColCount; col++)
        {
            if (worksheet.Column(col).Width > 30)
                worksheet.Column(col).Width = 30;
        }

        // Report columns
        for (int col = fixedColCount + 1; col <= lastCol; col++)
        {
            if (worksheet.Column(col).Width > 20)
                worksheet.Column(col).Width = 20;
        }
    }


    private static int WriteCell(IXLWorksheet ws, int row, int col, string? value)
    {
        ws.Cell(row, col).Value = value ?? "";
        return col + 1;
    }

    private static int WriteDateCell(IXLWorksheet ws, int row, int col, DateTimeOffset? value)
    {
        var cell = ws.Cell(row, col);

        if (value.HasValue)
        {
            DateTimeOffset utc7 = value.Value.ToJakartaTime();
            cell.Value = utc7.DateTime;
            cell.Style.DateFormat.Format = "yyyy/MM/dd";
        }
        else
            cell.Value = "";

        return col + 1;
    }

    private static string TransformReportValue(MaintenanceReportDto report)
    {
        if (string.IsNullOrWhiteSpace(report.Value))
            return "";

        return report.Type switch
        {
            "photo" => BuildSingleImageUrl(report.Value),
            "array_photo" => BuildMultipleImageUrls(report.Value),
            _ => report.Value // text, ok/nok, numbers, etc.
        };
    }

    private static string BuildSingleImageUrl(string fileName)
    {
        return $"{ImageUrl}/{fileName}";
    }

    private static string BuildMultipleImageUrls(string value)
    {
        string[] files = value
            .Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        IEnumerable<string> urls = files
            .Select(file => $"{ImageUrl}/{file}");

        // join back into single cell (Excel-friendly)
        return string.Join("; ", urls);
    }

    private static bool IsIncluded(int stepCycle, int taskCycle)
        => stepCycle <= taskCycle;

    private static string GetReportValue(MaintenanceDetailDto detail, int index)
    {
        if (detail.Reports == null || detail.Reports.Count <= index)
            return "";

        return detail.Reports[index]?.Value ?? "";
    }

    public byte[] GenerateFlatPmReport(IReadOnlyList<PmPerTaskDto> pmPerTask)
    {
        using XLWorkbook workbook = new XLWorkbook();
        IXLWorksheet worksheet = workbook.Worksheets.Add("PM_RAW");

        // ===== HEADER =====
        string[] headers = new[]
        {
            "Task Id",
            "Assigned By",
            "Assigned At",
            "Site Id",
            "Site Name",
            "Region",
            "Cluster",
            "Maintenance Cycle",
            "Section",
            "Step",
            "Is Available",
            "Report 1",
            "Report 2",
            "Report 3",
            "Created By (FM)"
        };

        for (int col = 0; col < headers.Length; col++)
            worksheet.Cell(1, col + 1).Value = headers[col];

        worksheet.Range(1, 1, 1, headers.Length).Style.Font.Bold = true;

        int row = 2;

        foreach (PmPerTaskDto pm in pmPerTask)
        {
            TaskDetailDto task = pm.Task;
            int maintenanceCycle = PmProgressResolver.ResolvePmTaskCycle(task);

            foreach (PmSectionDto section in pm.PmSections)
            {
                IReadOnlyList<MaintenanceDetailDto> details = section.GetMaintenanceDetails();

                foreach (MaintenanceDetailDto detail in details)
                {
                    worksheet.Cell(row, 1).Value = task.Id.ToString();
                    worksheet.Cell(row, 2).Value = task.AssignedByFullName;
                    worksheet.Cell(row, 3).Value = task.CreatedAt.ToJakartaTimeFormatted("YYYY/MM/DD");

                    worksheet.Cell(row, 4).Value = task.SiteId;
                    worksheet.Cell(row, 5).Value = task.SiteName;
                    worksheet.Cell(row, 6).Value = task.Region;
                    worksheet.Cell(row, 7).Value = task.ClusterName;
                    worksheet.Cell(row, 8).Value = $"{maintenanceCycle}M";

                    worksheet.Cell(row, 9).Value = section.ScopeSection;
                    worksheet.Cell(row, 10).Value = detail.Step;
                    worksheet.Cell(row, 11).Value = detail.IsAvailable ? "Exist" : "N/A";

                    worksheet.Cell(row, 12).Value = GetReportValue(detail, 0);
                    worksheet.Cell(row, 13).Value = GetReportValue(detail, 1);
                    worksheet.Cell(row, 14).Value = GetReportValue(detail, 2);

                    worksheet.Cell(row, 15).Value = section.CreatedByFullName;

                    row++;
                }
            }
        }

        worksheet.Columns().AdjustToContents();
        worksheet.SheetView.FreezeRows(1);

        if (row > 2)
        {
            IXLTable table = worksheet.Range(1, 1, row - 1, headers.Length).CreateTable();
            table.Theme = XLTableTheme.TableStyleMedium2;
        }

        using MemoryStream memoryStream = new MemoryStream();
        workbook.SaveAs(memoryStream);

        return memoryStream.ToArray();
    }

    public byte[] GeneratePmReport(TaskDetailDto task, IReadOnlyList<PmSectionDto> pmSections)
    {
        using XLWorkbook workbook = new XLWorkbook();
        IXLWorksheet worksheet = workbook.Worksheets.Add("PM Report");

        int row = 1;

        // ===== HEADER (Task Info) =====
        var infoRange = worksheet.Range(1, 1, 6, 2);

        infoRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
        infoRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin;

        for (int r = 1; r <= 6; r++)
        {
            worksheet.Cell(r, 1).Style.Font.Bold = true;
            worksheet.Cell(r, 1).Style.Fill.BackgroundColor = XLColor.LightGray;
        }

        worksheet.Column(1).Width = 20;
        worksheet.Column(2).Width = 40;

        worksheet.Cell(row, 1).Value = "Task ID";
        worksheet.Cell(row, 2).Value = task.Id.ToString();
        row++;

        worksheet.Cell(row, 1).Value = "Title";
        worksheet.Cell(row, 2).Value = task.Title;
        row++;

        worksheet.Cell(row, 1).Value = "Site";
        worksheet.Cell(row, 2).Value = task.SiteName;
        row++;

        worksheet.Cell(row, 1).Value = "Region";
        worksheet.Cell(row, 2).Value = task.Region;
        row++;

        worksheet.Cell(row, 1).Value = "Due Date";
        worksheet.Cell(row, 2).Value = task.DueDate.ToString("yyyy-MM-dd");
        row++;

        worksheet.Cell(row, 1).Value = "Status";
        worksheet.Cell(row, 2).Value = task.Status;
        row++;

        row += 1;

        // ===== TABLE HEADER =====
        int headerRow = row;

        worksheet.Cell(headerRow, 1).Value = "Section";
        worksheet.Cell(headerRow, 2).Value = "Step";
        worksheet.Cell(headerRow, 3).Value = "Available";
        worksheet.Cell(headerRow, 4).Value = "Cycle";
        worksheet.Cell(headerRow, 5).Value = "Report Type";
        worksheet.Cell(headerRow, 6).Value = "Report Value";
        worksheet.Cell(headerRow, 7).Value = "Created By";
        worksheet.Cell(headerRow, 8).Value = "Approval Status";

        var headerRange = worksheet.Range(headerRow, 1, headerRow, 8);

        headerRange.Style.Font.Bold = true;
        headerRange.Style.Font.FontColor = XLColor.White;
        headerRange.Style.Fill.BackgroundColor = XLColor.SteelBlue;
        headerRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        headerRange.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

        row++;

        int sectionIndex = 0;

        // ===== DATA =====
        foreach (PmSectionDto section in pmSections)
        {
            IReadOnlyList<MaintenanceDetailFlatDto> details =
                section.GetMaintenanceDetails().Flatten();

            int sectionStartRow = row;

            foreach (var detail in details)
            {
                int stepStartRow = row;

                if (detail.Reports.Count == 0)
                {
                    worksheet.Cell(row, 1).Value = section.ScopeSection;
                    worksheet.Cell(row, 2).Value = detail.Step;
                    worksheet.Cell(row, 3).Value = detail.IsAvailable ? "Available" : "N/A";
                    worksheet.Cell(row, 4).Value = $"{detail.MaintenanceCycle}M";
                    worksheet.Cell(row, 7).Value = section.CreatedByFullName;
                    worksheet.Cell(row, 8).Value = section.ApprovalStatus;

                    row++;
                }
                else
                {
                    foreach (MaintenanceReportDto report in detail.Reports)
                    {
                        worksheet.Cell(row, 1).Value = section.ScopeSection;
                        worksheet.Cell(row, 2).Value = detail.Step;
                        worksheet.Cell(row, 3).Value = detail.IsAvailable ? "Available" : "N/A";
                        worksheet.Cell(row, 4).Value = $"{detail.MaintenanceCycle}M";
                        worksheet.Cell(row, 5).Value = report.Type;
                        worksheet.Cell(row, 6).Value = TransformReportValue(report);
                        worksheet.Cell(row, 7).Value = section.CreatedByFullName;
                        worksheet.Cell(row, 8).Value = section.ApprovalStatus;

                        row++;
                    }
                }

                int stepEndRow = row - 1;

                if (stepEndRow > stepStartRow)
                {
                    worksheet.Range(stepStartRow, 2, stepEndRow, 2)
                        .Merge()
                        .Style.Alignment.SetVertical(XLAlignmentVerticalValues.Center);

                    worksheet.Range(stepStartRow, 3, stepEndRow, 3)
                        .Merge();

                    worksheet.Range(stepStartRow, 4, stepEndRow, 4)
                        .Merge();
                }
            }

            int sectionEndRow = row - 1;

            if (sectionEndRow > sectionStartRow)
            {
                worksheet.Range(sectionStartRow, 1, sectionEndRow, 1).Merge();
                worksheet.Range(sectionStartRow, 7, sectionEndRow, 7).Merge();
                worksheet.Range(sectionStartRow, 8, sectionEndRow, 8).Merge();
            }

            XLColor backgroundColor = sectionIndex % 2 == 0
                ? XLColor.White
                : XLColor.FromHtml("#E1EAF3");

            worksheet.Range(sectionStartRow, 1, sectionEndRow, 8)
                .Style.Fill.BackgroundColor = backgroundColor;

            sectionIndex++;
        }

        // ===== FORMATTING =====
        worksheet.Columns().AdjustToContents();

        foreach (IXLColumn column in worksheet.ColumnsUsed())
        {
            column.Width += 5;
        }

        worksheet.Column(1).Width = Math.Max(worksheet.Column(1).Width, 25);
        worksheet.Column(2).Width = Math.Max(worksheet.Column(2).Width, 40);
        worksheet.Column(3).Width = Math.Max(worksheet.Column(3).Width, 15);
        worksheet.Column(4).Width = Math.Max(worksheet.Column(4).Width, 15);
        worksheet.Column(5).Width = Math.Max(worksheet.Column(5).Width, 25);
        worksheet.Column(6).Width = Math.Max(worksheet.Column(6).Width, 40);
        worksheet.Column(7).Width = Math.Max(worksheet.Column(7).Width, 25);
        worksheet.Column(8).Width = Math.Max(worksheet.Column(8).Width, 20);

        // Optional: freeze header
        worksheet.SheetView.Freeze(headerRow, 0);

        int lastRow = row - 1;

        var tableRange = worksheet.Range(headerRow, 1, lastRow, 8);

        tableRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
        tableRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin;

        tableRange.Style.Alignment.Vertical =
            XLAlignmentVerticalValues.Center;

        tableRange.Style.Alignment.WrapText = false;

        headerRange.SetAutoFilter();

        for (int r = headerRow + 1; r <= lastRow; r++)
        {
            string status = worksheet.Cell(r, 8).GetString();

            if (status.Equals("approved", StringComparison.OrdinalIgnoreCase))
            {
                worksheet.Cell(r, 8).Style.Fill.BackgroundColor =
                    XLColor.LightGreen;
            }
            else if (status.Equals("rejected", StringComparison.OrdinalIgnoreCase))
            {
                worksheet.Cell(r, 8).Style.Fill.BackgroundColor =
                    XLColor.LightPink;
            }
            else
            {
                worksheet.Cell(r, 8).Style.Fill.BackgroundColor =
                    XLColor.LightYellow;
            }
        }

        // ===== EXPORT =====
        using MemoryStream stream = new MemoryStream();

        workbook.SaveAs(stream);
        return stream.ToArray();
    }
}