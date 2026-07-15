using Persada.Pmo.ManagedService.Core.Extensions;
using Persada.Pmo.ManagedService.Core.Models.Filters;

namespace Persada.Pmo.ManagedService.WebApp.Models.Forms.Filter;

public sealed class PermitFilterForm
{
    public string[] StatusOptions =
    [
        "pending",
        "active",
        "rejected",
        "expired",
        "invalid",
        "cancelled"
    ];

    public string? ApplicantName { get; set; }
    public string? ApplicantEmail { get; set; }
    public string? PermitNumber { get; set; }
    public string? PermitCategory { get; set; }
    public string[] PermitStatus { get; set; } = [];
    public Guid? LimitByAssessorId { get; set; }

    public PermitFilter GetPermitFilter(Guid? limitByAssessorId)
    {
        return new PermitFilter(
            ApplicantName: ApplicantName,
            ApplicantEmail: ApplicantEmail,
            PermitNumber: PermitNumber,
            PermitCategory: PermitCategory,
            PermitStatus: PermitStatus,
            LimitByAssessorId: limitByAssessorId);
    }

    public string GetActiveFilterLabel()
    {
        if (!HasFilter())
            return "No filter used";

        int count = GetActiveFilterCount();
        string noun = count == 1 ? "filter" : "filters";

        return $"{count} {noun} applied";
    }

    public bool HasFilter()
    {
        return ApplicantName.IsNotEmptyString()
            || PermitNumber.IsNotEmptyString()
            || PermitCategory.IsNotEmptyString()
            || PermitStatus.Length > 0;
    }

    public int GetActiveFilterCount()
    {
        int count = 0;

        if (ApplicantName.IsNotEmptyString())
            count++;

        if (PermitNumber.IsNotEmptyString())
            count++;

        if (PermitCategory.IsNotEmptyString())
            count++;

        if (PermitStatus.Length > 0)
            count++;

        return count;
    }

    public List<(string Key, string Label)> GetActiveFilters()
    {
        List<(string, string)> filters = [];

        if (ApplicantName.IsNotEmptyString())
            filters.Add(("ApplicantName", $"Requester: {ApplicantName}"));

        if (PermitNumber.IsNotEmptyString())
            filters.Add(("PermitNumber", $"Permit Number: {PermitNumber}"));

        if (PermitCategory.IsNotEmptyString())
            filters.Add(("PermitCategory", $"Category: {PermitCategory}"));

        if (PermitStatus.Length > 0)
        {
            filters.Add((
                "PermitStatus",
                $"Status: {string.Join(", ", PermitStatus)}"
            ));
        }

        return filters;
    }
}