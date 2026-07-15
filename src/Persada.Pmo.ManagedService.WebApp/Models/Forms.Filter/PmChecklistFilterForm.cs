using Persada.Pmo.ManagedService.Core.Extensions;
using Persada.Pmo.ManagedService.Core.Models.Filters;

namespace Persada.Pmo.ManagedService.WebApp.Models.Forms.Filter;

public sealed class PmChecklistFilterForm{
    public IReadOnlyList<IsDeletedOption> StatusOptions =>
        Enum.GetValues<IsDeletedOption>();

    public string[] ReportTypePmOptions = [
        "12/24/48/96/144",
        "24_jam/office_hour",
        "idle/active",
        "integer",
        "floating_point",
        "manual/smartlock/na",
        "ok/nok",
        "photo",
        "rbs/shelter/wm",
        "text",
        "yes/no"
    ];

    public string? ScopeSection { get; set; }
    public string? StepName { get; set; }
    public string? StepReferenceName { get; set; }
    public int? MaintenanceCycle { get; set; }
    public int? DisplayOrder { get; set; } = null;
    public List<string>? ReportTypes { get; set; } = [];
    public IsDeletedOption IsDeleted { get; set; } = IsDeletedOption.Active;

    public PmChecklistFilter GetPmChecklistFilter()
    {
        return new PmChecklistFilter(
            ScopeSection: ScopeSection,
            StepName: StepName,
            StepReferenceName: StepReferenceName,
            MaintenanceCycle: MaintenanceCycle,
            DisplayOrder: DisplayOrder,
            ReportTypes: ReportTypes?.ToArray() ?? [],
            IsDeleted: IsDeleted);
    }

    public bool HasFilter()
    {
        return ScopeSection.IsNotEmptyString()
            || StepName.IsNotEmptyString()
            || StepReferenceName.IsNotEmptyString()
            || MaintenanceCycle is not null
            || DisplayOrder is not null
            || ReportTypes is { Count: > 0 }
            || IsDeleted != IsDeletedOption.Active;
    }

    public string GetActiveFilterLabel()
    {
        if (!HasFilter())
            return "No filter used";

        int count = GetActiveFilterCount();
        string noun = count == 1 ? "filter" : "filters";

        return $"{count} {noun} applied";
    }

    public int GetActiveFilterCount()
    {
        int count = 0;

        if (ScopeSection.IsNotEmptyString())
            count++;

        if (StepName.IsNotEmptyString())
            count++;

        if (StepReferenceName.IsNotEmptyString())
            count++;

        if (MaintenanceCycle is not null)
            count++;

        if (DisplayOrder is not null)
            count++;

        if (ReportTypes is { Count: > 0 })
            count++;

        if (IsDeleted != IsDeletedOption.Active)
            count++;

        return count;
    }

    public List<(string Key, string Label)> GetActiveFilters()
    {
        List<(string, string)> filters = new List<(string, string)>();

        if (ScopeSection.IsNotEmptyString())
            filters.Add(("ScopeSection", $"Scope Section: {ScopeSection}"));

        if (StepName.IsNotEmptyString())
            filters.Add(("StepName", $"Step Name: {StepName}"));

        if (MaintenanceCycle is not null)
            filters.Add(("MaintenanceCycle", $"Maintenance Cycle: {MaintenanceCycle}"));

        if (DisplayOrder is not null)
            filters.Add(("DisplayOrder", $"Display Order: {DisplayOrder}"));

        if (IsDeleted != IsDeletedOption.Active)
            filters.Add(("IsDeleted", $"Status: {IsDeleted}"));

        if (StepReferenceName.IsNotEmptyString())
        {
            filters.Add((
                "StepReferenceName",
                $"Step Reference: {StepReferenceName}"
            ));
        }

        if (ReportTypes is { Count: > 0 })
        {
            filters.Add((
                "ReportTypes",
                $"Report Types: {string.Join(", ", ReportTypes)}"
            ));
        }
        return filters;
    }
}