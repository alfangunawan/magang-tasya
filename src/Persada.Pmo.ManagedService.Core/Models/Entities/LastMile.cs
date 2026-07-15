using System.Text.Json;
using NetTopologySuite.Geometries;

namespace Persada.Pmo.ManagedService.Core.Models.Entities;

public sealed class LastMile
{
    public Guid Id { get; set; }
    public required Guid TaskId { get; set; }
    public Guid? DeviceAuditId { get; set; }
    public string? IspSubscription { get; set; }
    public string? HomePassName { get; set; }
    public string? HomePassPhoneNumber { get; set; }
    public required Point HomePassCoordinate { get; set; } = default!;
    public string? HomePassAddress { get; set; }
    public string? HomePassNumber { get; set; }
    public required JsonElement HomePassDetail { get; set; } = default!;
    public string? Remark { get; set; }
    public required Guid CreatedBy { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}