namespace Persada.Pmo.ManagedService.WebApp.Contracts.SitePermitReject;

public record SitePermitRejectRequest(
    Guid PermitId,
    Guid AssessorId);