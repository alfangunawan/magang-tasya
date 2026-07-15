using System.Text.Json;

namespace Persada.Pmo.ManagedService.Core.Models.Dtos;

public sealed class LastMileDetailDto
{
    // last mile
    public Guid Id { get; set; }
    public string? IspSubscription { get; set; }
    public string? HomePassName { get; set; }
    public string? HomePassPhoneNumber { get; set; }
    public double HomePassLatitude { get; init; }
    public double HomePassLongitude { get; init; }
    public string? HomePassAddress { get; set; }
    public string? HomePassNumber { get; set; }
    public JsonElement HomePassDetail { get; set; } = default!;
    public string? Remark { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public string CreatedByName { get; set; } = default!;

    // device audit
    public Guid DeviceAuditId { get; set; }
    public string? DeviceCategory { get; set; }
    public string? DeviceName { get; set; }
    public double DeviceLatitude { get; init; }
    public double DeviceLongitude { get; init; }

    // task
    public string? IspName { get; set; }
    public string? IspAreaName { get; set; }
    public double IspAreaLatitude { get; init; }
    public double IspAreaLongitude { get; init; }
}