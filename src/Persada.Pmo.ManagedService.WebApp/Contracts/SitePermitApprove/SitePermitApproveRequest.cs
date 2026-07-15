namespace Persada.Pmo.ManagedService.WebApp.Contracts.SitePermitApprove;

public record SitePermitApproveRequest(
    Guid PermitId,
    Guid AssessorId);