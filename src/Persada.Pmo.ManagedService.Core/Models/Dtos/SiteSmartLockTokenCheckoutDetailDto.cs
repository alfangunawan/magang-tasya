using System.Text.Json;
using Minio.DataModel;
using Persada.Pmo.ManagedService.Core.Extensions;

namespace Persada.Pmo.ManagedService.Core.Models.Dtos;

public sealed class SiteSmartLockTokenCheckoutDetailDto
{
    public string? PermitNumber { get; init; } = default!;

    public Guid Id { get; init; } = default!;
    public string FullName { get; init; } = default!;
    public string PhoneNumber { get; init; } = default!;
    public string CompanyName { get; init; } = default!;
    public string Email { get; init; } = default!;
    public string KtpPhoto { get; init; } = default!;
    public string Nik { get; init; } = default!;
    public string OnSiteSelfiePhoto { get; init; } = default!;
    public string PurposeVisit { get; init; } = default!;
    public string SiteId { get; init; } = default!;
    public string SiteName { get; init; } = default!;
    public string SiteCategory { get; init; } = default!;
    public string SiteType { get; init; } = default!;
    public double Latitude { get; init; }
    public double Longitude { get; init; }
    public string ClusterName { get; init; } = default!;
    public string ClusterRegion { get; init; } = default!;
    public string CheckoutNumber { get; init; } = default!;
    public string Status { get; set; } = default!;
    public DateTimeOffset RequestedAt { get; init; }
    public DateTimeOffset UpdatedAt { get; set; }
    public DateTimeOffset CheckoutDateFor { get; set; }
    public DateTimeOffset? CheckoutDateAt { get; set; }
    public DateTimeOffset? AcknowledgeAt { get; set; }
    public Guid? AcknowledgeBy { get; set; }
    public string? AcknowledgeByName { get; set; }
    public string[] CheckoutEvidence { get; set; } = [];
    public DateTimeOffset? CheckoutEvidenceSubmittedAt { get; set; }

    public string GetPermitNumber()
    {
        return PermitNumber is null
            ? string.Empty
            : PermitNumber;
    }

    public string GetRequestedAtFormatted()
        => RequestedAt.ToJakartaTimeFormatted();

    public string GetCheckoutDateForFormatted()
        => CheckoutDateFor == default
            ? "Belum Checkout"
            : CheckoutDateFor.ToJakartaTimeFormatted();

    public string GetStatusFormatted()
    {
        return Status switch
        {
            "pending" => "Pending",
            "checked_out" => "Acknowledged",
            "rejected" => "Rejected",
            "cancelled" => "Cancelled",
            _ => "Unknown"
        };
    }

    public bool CanSubmitCheckoutEvidence()
    {
        return Status == "checked_out"
            && CheckoutEvidenceSubmittedAt is null;
    }

    public bool IsSubmittedEvidence()
        => CheckoutEvidenceSubmittedAt is not null;

    public string GetStatusCheckoutEvidence()
    {
        if (Status != "checked_out")
            return string.Empty;

        return IsSubmittedEvidence()
            ? "evidence-tersedia"
            : "menunggu-evidence";
    }

    public bool HasBeenAcknowledged()
        => AcknowledgeAt is not null;

    public string GetAcknowledgeAtFormatted()
    {
        if (AcknowledgeAt is null)
            return string.Empty;
        else
            return AcknowledgeAt.Value.ToJakartaTimeFormatted();
    }

    public string GetCheckoutEvidenceSubmittedAtFormatted()
    {
        if (CheckoutEvidenceSubmittedAt is null)
            return string.Empty;
        else
            return CheckoutEvidenceSubmittedAt.Value.ToJakartaTimeFormatted();
    }

    public TimeSpan? GetEvidenceSubmissionDuration()
    {
        if (AcknowledgeAt is null || CheckoutEvidenceSubmittedAt is null)
            return null;

        return CheckoutEvidenceSubmittedAt.Value - AcknowledgeAt.Value;
    }

    public string GetEvidenceSubmissionDurationFormatted()
    {
        TimeSpan? duration = GetEvidenceSubmissionDuration();

        if (duration is null)
            return "-";

        List<string> parts = [];

        if (duration.Value.Days > 0)
            parts.Add($"{duration.Value.Days} Hari");

        if (duration.Value.Hours > 0)
            parts.Add($"{duration.Value.Hours} Jam");

        if (duration.Value.Minutes > 0)
            parts.Add($"{duration.Value.Minutes} Menit");

        if (duration.Value.Seconds > 0)
            parts.Add($"{duration.Value.Seconds} Detik");

        return string.Join(" ", parts);
    }
}