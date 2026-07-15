namespace Persada.Pmo.ManagedService.WebApp.Contracts.ReviewPm;

public record ReviewPmRequest(Guid PmId, bool IsApproved, string Remark);