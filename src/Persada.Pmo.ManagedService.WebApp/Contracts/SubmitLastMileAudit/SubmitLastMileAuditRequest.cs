using System.Text.Json;

namespace Persada.Pmo.ManagedService.WebApp.Contracts.SubmitLastMileAudit;

public record SubmitLastMileAuditRequest(
    Guid TaskId,
    Guid? DeviceAuditId,
    string? InternetServiceProvider,
    string? HomeOwnerName,
    string? HomeOwnerPhoneNumber,
    double Latitude,
    double Longitude,
    string? HomeAddress,
    string HomeNumber,
    JsonElement HomeDetail,
    string Remark,
    Guid CreatedBy);