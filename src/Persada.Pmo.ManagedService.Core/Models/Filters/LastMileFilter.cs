namespace Persada.Pmo.ManagedService.Core.Models.Filters;

public record LastMileFilter(
    Guid TaskId,
    Guid? DeviceAuditId);