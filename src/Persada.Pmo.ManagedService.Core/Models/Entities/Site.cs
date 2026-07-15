using NetTopologySuite.Geometries;
namespace Persada.Pmo.ManagedService.Core.Models.Entities;

public sealed class Site
{
    public required string Id { get; set; } = default!;
    public required string Name { get; set; } = default!;
    public required string SiteCategory { get; set; } = default!;
    public string? SiteType { get; set; } = default!;
    public required string Status { get; set; } = default!;

    public string? TlpId { get; set; }
    public string? TlpName { get; set; }

    public string? DaopKai { get; set; } = default!;
    public string? Address { get; set; } = default!;

    public required Point ExactCoordinate { get; set; } = default!;

    public string ClusterId { get; set; } = default!;
}