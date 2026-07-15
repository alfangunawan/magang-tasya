namespace Persada.Pmo.ManagedService.Core.Models.Dtos;

public sealed class SitePermitPreviewDto
{
    public Guid Id { get; set; }
    public string ApplicantEmail { get; set; } = default!;
    public string PermitNumber { get; set; } = default!;
    public string PermitCategory { get; set; } = default!;
    public string Status { get; set; } = default!;
}