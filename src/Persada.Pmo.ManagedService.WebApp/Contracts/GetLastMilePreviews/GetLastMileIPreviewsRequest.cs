namespace Persada.Pmo.ManagedService.WebApp.Contracts.GetLastMilePreviews;

public record GetLastMileIPreviewsRequest(
    Guid TaskId,
    Guid? AuditId);