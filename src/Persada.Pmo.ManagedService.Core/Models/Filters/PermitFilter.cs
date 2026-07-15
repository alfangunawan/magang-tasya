namespace Persada.Pmo.ManagedService.Core.Models.Filters;

public record PermitFilter(
    string? ApplicantName,
    string? ApplicantEmail,
    string? PermitNumber,
    string? PermitCategory,
    string[] PermitStatus,
    Guid? LimitByAssessorId = null);