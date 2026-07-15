namespace Persada.Pmo.ManagedService.Core.Models.Entities;

public sealed class Cluster
{
    public required string Id { get; set; } = default!;
    public required string Name { get; set; } = default!;
    public required string Region { get; set; } = default!;
}