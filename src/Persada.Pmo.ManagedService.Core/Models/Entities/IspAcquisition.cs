namespace Persada.Pmo.ManagedService.Core.Models.Entities;

public sealed class IspAcquisition
{
    public Guid Id { get; set; }
    public required string IspName { get; set; } = default!;
    public string? ContactName { get; set; }
    public string? ContactPhone { get; set; }
    public string? ContactEmail { get; set; }
    public string? ContactAddress { get; set; }
    public bool IsActive { get; set; } = true;
}