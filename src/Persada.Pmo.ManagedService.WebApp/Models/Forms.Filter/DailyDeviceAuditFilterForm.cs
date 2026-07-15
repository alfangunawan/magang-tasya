using Persada.Pmo.ManagedService.Core.Extensions;
using Persada.Pmo.ManagedService.Core.Models.Filters;

namespace Persada.Pmo.ManagedService.WebApp.Models.Forms.Filter;

public class DailyDeviceAuditFilterForm
{
    public string[] RfidOption = [
        "All",
        "No RFID"
    ];

    public DateTime? CreatedAt { get; set; }
    public string? AreaName { get; set; }
    public string? IspName { get; set; }

    public string? RfidFilter { get; set; } = "All";

    public DeviceAuditFilter GetFilter()
    {
        bool noRfidOnly = RfidFilter == "No RFID";

        return new DeviceAuditFilter(
            CreatedAt: CreatedAt,
            AreaName: AreaName,
            IspName: IspName,
            RfidFilter: noRfidOnly
        );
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
        return CreatedAt.HasValue ||
            !string.IsNullOrWhiteSpace(IspName) ||
            !string.IsNullOrWhiteSpace(AreaName) ||
            RfidFilter == "No RFID";
    }

    public int GetActiveFilterCount()
    {
        int count = 0;

        if (CreatedAt.HasValue)
            count++;

        if (!string.IsNullOrWhiteSpace(IspName))
            count++;

        if (!string.IsNullOrWhiteSpace(AreaName))
            count++;

        if (RfidFilter == "No RFID")
            count++;

        return count;
    }

    public List<(string Key, string Label)> GetActiveFilters()
    {
        var filters = new List<(string, string)>();

        if (CreatedAt.HasValue)
            filters.Add(("Date", $"Date: {CreatedAt.Value:dd MMM yyyy}"));

        if (!string.IsNullOrWhiteSpace(IspName))
            filters.Add(("IspName", $"ISP: {IspName}"));

        if (!string.IsNullOrWhiteSpace(AreaName))
            filters.Add(("AreaName", $"Area: {AreaName}"));

        if (RfidFilter == "No RFID")
            filters.Add(("RFID", $"RFID: {RfidFilter}"));

        return filters;
    }
}
