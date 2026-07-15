namespace Persada.Pmo.ManagedService.Core.Models.Entities;

public sealed class SitePermitApplicant
{
    public Guid Id { get; set; }
    public string Scope { get; set; } = default!;
    public string FullName { get; set; } = default!;
    public string Email { get; set; } = default!;
    public string PhoneNumber { get; set; } = default!;
    public string Nik { get; set; } = default!;
    public string KtpPhoto { get; set; } = default!;
    public string CompanyName { get; set; } = default!;
    public string CompanyIdCardPhoto { get; set; } = default!;
    public string PurposeVisit { get; set; } = default!;
}