using System.Text.Json;
using NetTopologySuite.Geometries;

namespace Persada.Pmo.ManagedService.Core.Models.Entities;

public sealed class IspAcquisitionDeviceAudit
{
    public Guid Id { get; set; }
    public required Guid TaskId { get; set; }
    public required Guid IspAcquisitionAreaId { get; set; } = default!;
    public required string DeviceCategory { get; set; } = default!;
    public required string DeviceName { get; set; } = default!;
    public required JsonElement AuditDetails { get; set; } = default!;
    public required Point ExactCoordinate { get; set; } = default!;
    public required Guid CreatedBy { get; set; }
    public DateTimeOffset CreatedAt { get; set; }

    public Guid[] DependencyIds { get; set; } = [];
}