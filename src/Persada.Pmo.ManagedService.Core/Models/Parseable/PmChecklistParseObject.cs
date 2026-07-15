using CsvHelper.Configuration;

namespace Persada.Pmo.ManagedService.Core.Models.Parseable;

public sealed class PmChecklistParseObject
{
    public string Section { get; set; } = default!;
    public string StepLabel { get; set; } = default!;
    public int MaintenanceCycle { get; set; }
    public string ReportType1 { get; set; } = default!;
    public string? ReportType2 { get; set; }
    public string? ReportType3 { get; set; }
}

public sealed class PmChecklistParseObjectMap : ClassMap<PmChecklistParseObject>
{
    public PmChecklistParseObjectMap()
    {
        Map(m => m.Section).Name("Section");
        Map(m => m.StepLabel).Name("Step Label");
        Map(m => m.MaintenanceCycle).Name("Maintenance Cycle");
        Map(m => m.ReportType1).Name("Report Type 1");
        Map(m => m.ReportType2).Name("Report Type 2");
        Map(m => m.ReportType3).Name("Report Type 3");
    }
}