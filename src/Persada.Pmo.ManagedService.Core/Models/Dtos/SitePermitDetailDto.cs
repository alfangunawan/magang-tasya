using Persada.Pmo.ManagedService.Core.Extensions;

namespace Persada.Pmo.ManagedService.Core.Models.Dtos;

public sealed class SitePermitDetailDto
{
    // site_permit
    public Guid Id { get; init; }
    public Guid ApplicantId { get; init; }
    public string PermitNumber { get; init; } = default!;
    public string PermitCategory { get; init; } = default!;
    public Guid[] ApprovalLine { get; init; } = [];
    public string SiteId { get; init; } = default!;
    public string SiteName { get; init; } = default!;
    public string Status { get; init; } = default!;
    public DateTimeOffset RequestedAt { get; init; }
    public DateTimeOffset UpdatedAt { get; init; }
    public DateTimeOffset ValidFrom { get; init; }
    public DateTimeOffset ValidTo { get; init; }

    // site_permit_applicant
    public string Scope { get; init; } = default!;
    public string FullName { get; init; } = default!;
    public string PhoneNumber { get; init; } = default!;
    public string CompanyName { get; init; } = default!;
    public string Email { get; init; } = default!;
    public string Nik { get; init; } = default!;
    public string KtpPhoto { get; init; } = default!;
    public string CompanyIdCardPhoto { get; init; } = default!;
    public string PurposeVisit { get; init; } = default!;

    public SitePermitAssessmentDto[] PermitAssessments { get; private set; } = [];
    public string QRCode { get; private set; } = default!;

    public bool IsPending()
        => Status == "pending";

    public bool IsReject()
        => Status == "rejected";

    public bool IsApproved()
        => Status == "approved";

    public bool IsCancelled()
        => Status == "cancelled";

    public bool IsValid()
        => DateTimeOffset.UtcNow < ValidTo;

    public void SetQRCode(string base64)
    {
        QRCode = base64;
    }

    public void SetPermitAssessments(IEnumerable<SitePermitAssessmentDto> permitAssessments)
    {
        PermitAssessments = permitAssessments.ToArray();
    }

    public string GetValidDate()
        => $"{ValidFrom:dd MMM yyyy} - {ValidTo:dd MMM yyyy}";

    public string GetValidDateSimplify()
        => $"{ValidFrom:dd} - {ValidTo:dd MMM yyyy}";

    public string GetRequestedAt()
        => RequestedAt.ToJakartaTimeFormatted();

    public string GetPermitStatus()
    {
        DateTimeOffset now = DateTimeOffset.UtcNow;

        bool isExpired = now > ValidTo;

        if (!isExpired)
        {
            return Status.ToLower() switch
            {
                "approved" => "Active",
                _ => Status
            };
        }

        return Status.ToLower() switch
        {
            "pending" => "Invalid",
            "approved" => "Expired",
            _ => Status
        };
    }

    public DateTimeOffset? GetLastApprovedAt()
    {
        return PermitAssessments
            .Where(x =>
                x.AssessmentResult.Equals("approved",
                    StringComparison.OrdinalIgnoreCase)
                && x.AssessedAt.HasValue)
            .MaxBy(x => x.AssessedAt)?
            .AssessedAt;
    }

    public string GetLastApprovedAtFormatted()
    {
        DateTimeOffset? lastApprovedAt = PermitAssessments
            .Where(x =>
                x.AssessmentResult.Equals("approved",
                    StringComparison.OrdinalIgnoreCase)
                && x.AssessedAt.HasValue)
            .MaxBy(x => x.AssessedAt)?
            .AssessedAt;

        return lastApprovedAt is null
            ? string.Empty
            : lastApprovedAt.Value.ToJakartaTimeFormatted("dd MMM yyyy");
    }

    public string GetPermitNumberFormatted()
    {
        DateTimeOffset? lastApprovedAt = GetLastApprovedAt();

        string month = lastApprovedAt?.ToJakartaTime().ToString("MM")
                    ?? DateTimeOffset.UtcNow.ToJakartaTime().ToString("MM");

        string year = lastApprovedAt?.ToJakartaTime().ToString("yyyy")
                    ?? DateTimeOffset.UtcNow.ToJakartaTime().ToString("yyyy");

        return $"{PermitNumber}/ST-WEAVE/{month}/{year}";
    }

    public string GetActivityType()
    {
        return PermitCategory switch
        {
            "ms_persada" => "Maintenance",
            "ms_osp" => "MS OSP",
            "ftth_pmo" => "FTTH PMO",
            "rollout_fo" => "Rollout FO",
            "rollout_cme" => "Rollout CME",
            "rollout_datacom" => "Rollout Datacom",
            "rollout_olt" => "Rollout OLT",
            _ => PermitCategory.ToTitleCase()
        };
    }
}