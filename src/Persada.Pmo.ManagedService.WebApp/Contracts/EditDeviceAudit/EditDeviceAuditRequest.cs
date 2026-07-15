using System.Text.Json;

namespace Persada.Pmo.ManagedService.WebApp.Contracts.EditDeviceAudit;

public record EditDeviceAuditRequest(
    Guid AuditId,
    Guid TaskId,
    Guid IspAcquisitionAreaId,
    string DeviceCategory,
    string DeviceName,
    JsonElement AuditDetails,
    double Latitude,
    double Longitude,
    Guid CreatedBy,
    Guid[] DependencyIds);