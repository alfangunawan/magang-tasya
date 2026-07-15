namespace Persada.Pmo.ManagedService.Core.Models.Dtos;

public sealed class LastMilePreviewDto
{
    public Guid Id { get; set; }
    public string? HomePassName { get; set; }
    public string? HomePassAddress { get; set; }
    public double Latitude { get; init; }
    public double Longitude { get; init; }
}