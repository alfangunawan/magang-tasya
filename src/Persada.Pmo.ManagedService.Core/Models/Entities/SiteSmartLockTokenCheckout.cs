namespace Persada.Pmo.ManagedService.Core.Models.Entities;

public sealed class SiteSmartLockTokenCheckout
{
    public Guid? PermitId { get; set; }

    public Guid Id { get; set; }
    public required string FullName { get; set; }
    public required string PhoneNumber { get; set; }
    public required string CompanyName { get; set; }
    public required string Email { get; set; }
    public required string KtpPhoto { get; set; }
    public required string Nik { get; set; }
    public required string OnSiteSelfiePhoto { get; set; }
    public required string PurposeVisit { get; set; }
    public required string SiteId { get; set; }
    public string CheckoutNumber { get; set; } = default!;
    public string Status { get; set; } = "pending";
    public DateTimeOffset RequestedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public DateTimeOffset CheckoutDateFor { get; set; }
    public DateTimeOffset? CheckoutDateAt { get; set; }
    // public string[] CheckoutEvidence { get; set; } = [];
    // public DateTimeOffset? CheckoutEvidenceSubmittedAt { get; set; }
}