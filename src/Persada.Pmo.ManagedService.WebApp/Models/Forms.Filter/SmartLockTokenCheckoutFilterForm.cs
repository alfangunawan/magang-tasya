using Persada.Pmo.ManagedService.Core.Extensions;
using Persada.Pmo.ManagedService.Core.Models.Filters;

namespace Persada.Pmo.ManagedService.WebApp.Models.Forms.Filter;

public sealed class SmartLockTokenCheckoutFilterForm
{
    public string[] StatusOptions =
    [
        "pending",
        "checked_out",
        "rejected",
        "cancelled"
    ];

    public string[] EvidenceOptions =
    [
        "All",
        "With Evidence",
        "No Evidence"  
    ];

    public string? CheckoutNumber { get; set; }
    public string? ApplicantName { get; set; }
    public string? ApplicantEmail { get; set; }
    public string? PermitNumber { get; set; }
    public string[] RequestStatus { get; set; } = [];
    public string? Evidence { get; set; } = "All";

    public SmartLockTokenCheckoutFilter GetSmartLockTokenCheckoutFilter()
    {
        return new SmartLockTokenCheckoutFilter(
            CheckoutNumber: CheckoutNumber,
            ApplicantName: ApplicantName,
            ApplicantEmail: ApplicantEmail,
            PermitNumber: PermitNumber,
            RequestStatus: RequestStatus,
            Evidence: Evidence ?? "All"
        );
    }

    public string GetStatusLabel(string status)
    {
        return status switch
        {
            "pending" => "Pending",
            "checked_out" => "Acknowledge",
            "rejected" => "Rejected",
            "cancelled" => "Cancelled",
            _ => status
        };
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
            || CheckoutNumber.IsNotEmptyString()
            || Evidence != "All"
            || RequestStatus.Length > 0;
    }

    public int GetActiveFilterCount()
    {
        int count = 0;

        if (ApplicantName.IsNotEmptyString())
            count++;

        if (PermitNumber.IsNotEmptyString())
            count++;

        if (CheckoutNumber.IsNotEmptyString())
            count++;

        if (Evidence != "All")
            count++;

        if (RequestStatus.Length > 0)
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

        if (CheckoutNumber.IsNotEmptyString())
            filters.Add(("CheckoutNumber", $"Category: {CheckoutNumber}"));

        if (Evidence != "All")
            filters.Add(("Evidence", $"Evidence: {Evidence}"));

        if (RequestStatus.Length > 0)
        {
            filters.Add((
                "RequestStatus",
                $"Status: {string.Join(", ", RequestStatus)}"
            ));
        }

        return filters;
    }
}