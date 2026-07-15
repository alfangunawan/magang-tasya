using System.Text.Json;
using SimplyValidate = AliasTopan.SimplyValidate.DataAnnotations;

namespace Persada.Pmo.ManagedService.WebApp.Contracts.SubmitDeviceAudit;

public record SubmitDeviceAuditRequest
{
    [SimplyValidate.NotEmptyGuid]
    public Guid TaskId { get; init; }

    [SimplyValidate.NotEmptyGuid]
    public Guid IspAcquisitionAreaId { get; init; }

    [SimplyValidate.NotEmptyString]
    public string DeviceCategory { get; init; } = default!;

    public string DeviceName { get; init; } = default!;
    public JsonElement AuditDetails { get; init; }

    [SimplyValidate.NotZero]
    public double Latitude { get; init; }

    [SimplyValidate.NotZero]
    public double Longitude { get; init; }

    [SimplyValidate.NotEmptyGuid]
    public Guid CreatedBy { get; init; }
    public Guid[] DependencyIds { get; init; } = [];
}