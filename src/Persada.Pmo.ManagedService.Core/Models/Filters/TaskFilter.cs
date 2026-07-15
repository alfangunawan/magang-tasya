namespace Persada.Pmo.ManagedService.Core.Models.Filters;

public record TaskFilter(
    string[] TaskTypes,
    string? IdTask = null,
    string? Status = null,
    string? Priority = null,
    DateRangeFilter? CreatedAtRange = null,
    Guid[]? AssignedTo = null,
    Guid? DelegatedSpvTo = null,

    //PM Filter
    string? SiteId = null,
    string? SiteName = null,

    //Audit ISP Filter
    string? IspName = null,
    Guid[]? AuditAreaIds = null,
    string? AuditArea = null);