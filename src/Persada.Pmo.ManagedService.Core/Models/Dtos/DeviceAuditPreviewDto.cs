namespace Persada.Pmo.ManagedService.Core.Models.Dtos;

public sealed class DeviceAuditPreviewDto
{
    public Guid Id { get; set; }
    public string DeviceCategory { get; set; } = default!;
    public string DeviceName { get; set; } = default!;
    public double Latitude { get; init; }
    public double Longitude { get; init; }
}