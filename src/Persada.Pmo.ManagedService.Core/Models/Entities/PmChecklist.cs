namespace Persada.Pmo.ManagedService.Core.Models.Entities;

public sealed class PmChecklist
{
    public Guid Id { get; set; }
    public string ScopeSection { get; set; } = default!;
    public string Step { get; set; } = default!;
    public string[] MaintenanceScopes
    {
        get;
        set => field = value
            .Distinct()
            .ToArray();
    } = [];
    public int MaintenanceCycle { get; set; }
    public string ReportType1 { get; set; } = default!;
    public string? ReportType2 { get; set; } = default!;
    public string? ReportType3 { get; set; } = default!;
    public int DisplayOrder { get; set; }
    public bool IsDeleted { get; set; }
    public Guid? StepReferenceId { get; set; }
    public string? AdditionalInfo { get; set; }

    public string GetMaintenanceScopes()
    {
        return string.Join(",", MaintenanceScopes);
    }
}