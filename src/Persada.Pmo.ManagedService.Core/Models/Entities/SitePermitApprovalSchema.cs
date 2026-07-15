namespace Persada.Pmo.ManagedService.Core.Models.Entities;

public sealed class SitePermitApprovalSchema
{
    public Guid Id { get; set; }
    public string PermitCategory { get; set; } = default!;
    public Guid[] ApprovalLine { get; set; } = [];
}