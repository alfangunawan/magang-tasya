using Persada.Pmo.ManagedService.Core.Models.Entities;

namespace Persada.Pmo.ManagedService.Core.Models.Dtos;

public sealed class SitePermitApprovalSchemaDetailDto
{
    public Guid Id { get; set; }
    public string PermitCategory { get; set; } = default!;
    public Guid[] ApprovalLineId { get; set; } = [];
    public UserAccount[] ApprovalLine { get; set; } = [];

    public string GetApprovalLineNames()
    {
        return string.Join(", ",
            ApprovalLine.Select(x => x.FullName));
    }
}
