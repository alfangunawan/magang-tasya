using Persada.Pmo.ManagedService.Core.Extensions;

namespace Persada.Pmo.ManagedService.Core.Models.Dtos;

public sealed class SitePermitAssessmentDto
{
    public Guid PermitId { get; set; }
    public string PermitNumber { get; set; } = default!;
    public string AssessmentResult { get; set; } = default!;
    public DateTimeOffset? AssessedAt { get; set; } = default!;
    public Guid AssessorId { get; set; } = default!;
    public string AssessorName { get; set; } = default!;

    public string GetAssessedAtFormatted()
    {
        return AssessedAt is null
            ? string.Empty
            : AssessedAt.Value.ToJakartaTimeFormatted();
    }
}