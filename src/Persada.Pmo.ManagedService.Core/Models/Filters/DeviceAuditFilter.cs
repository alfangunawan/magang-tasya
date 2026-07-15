namespace Persada.Pmo.ManagedService.Core.Models.Filters;

public record DeviceAuditFilter(
    DateTime? CreatedAt,
    string? AreaName,
    string? IspName,
    bool RfidFilter);