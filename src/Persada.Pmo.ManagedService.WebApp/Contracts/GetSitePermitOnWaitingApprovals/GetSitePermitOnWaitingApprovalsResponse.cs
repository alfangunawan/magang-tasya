using Persada.Pmo.ManagedService.Core.Models.Dtos;

namespace Persada.Pmo.ManagedService.WebApp.Contracts.GetSitePermitOnWaitingApprovals;

public record GetSitePermitOnWaitingApprovalsResponse(
    IReadOnlyList<SitePermitDetailDto> PermitDetails);