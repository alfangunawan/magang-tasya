namespace Persada.Pmo.ManagedService.Core.Models.Entities;

public sealed class SitePermit
{
    public Guid Id { get; set; }
    public Guid ApplicantId { get; set; }
    public string PermitNumber { get; set; } = default!;
    public string PermitCategory { get; set; } = default!;
    public Guid[] ApprovalLine { get; set; } = [];
    public string SiteId { get; set; } = default!;
    public string Status { get; set; } = "pending";
    public DateTimeOffset RequestedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public DateTimeOffset ValidFrom { get; set; }
    public DateTimeOffset ValidTo { get; set; }
}

