namespace Persada.Pmo.ManagedService.Core.Models.Filters;

public enum IsDeletedOption
{
    All = 0,
    Active = 1,
    Deleted = 2
}

public record PmChecklistFilter(
    string? ScopeSection,
    int? MaintenanceCycle,
    string? StepName = null,
    string? StepReferenceName = null,
    string? MaintenanceScope = null,
    int? DisplayOrder = null,
    string[]? ReportTypes = null,
    IsDeletedOption IsDeleted = IsDeletedOption.Active);