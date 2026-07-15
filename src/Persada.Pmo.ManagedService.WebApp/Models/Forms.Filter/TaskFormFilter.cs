using Havit;
using Persada.Pmo.ManagedService.Core.Models.Filters;

namespace Persada.Pmo.ManagedService.WebApp.Models.Forms.Filter;

public enum FilterTaskType
{
    PreventiveMaintenance,
    AuditIspAcquisition
}

public sealed class TaskFormFilter
{
    public string[] StatusOption = [
        "all",
        "pending",
        "in_progress",
        "completed",
        "cancelled"
    ];

    public string[] PriorityOption = [
        "all",
        "low",
        "medium",
        "high",
        "critical"
    ];

    public FilterTaskType TaskType { get; set; }
    public string? IdTask { get; set; }
    public string? Status = "all";
    public string? Priority = "all";
    public Guid? DelegatedSpvTo { get; set; }
    public Guid[]? AssignedTo { get; set; }

    public DateTimeRange CreatedAtRange { get; set; }

    //PM FIlter Form
    public string? SiteId { get; set; }
    public string? SiteName { get; set; }

    //Audit ISP Filter Form
    public string? IspName { get; set; }
    public Guid[]? AuditAreaIds { get; set; }
    public string? AuditArea { get; set; }

    public string? GetFilterStatusValue()
        => Status != "all" ? Status : null;

    public string? GetFilterPriorityValue()
        => Priority != "all" ? Priority : null;

    public TaskFilter GetTaskFilter(FilterTaskType taskType)
    {
        string? filterStatus = Status != "all"
            ? Status
            : null;

        string? filterPriority = Priority != "all"
            ? Priority
            : null;

        DateRangeFilter dateRange = new DateRangeFilter(
            FromDate: CreatedAtRange.StartDate,
            ToDate: CreatedAtRange.EndDate);

        return new TaskFilter(
            TaskTypes: GetTaskTypes(taskType),
            IdTask: IdTask,
            CreatedAtRange: dateRange,
            Status: filterStatus,
            Priority: filterPriority,
            AssignedTo : AssignedTo,
            DelegatedSpvTo: DelegatedSpvTo,
            SiteId: SiteId,
            SiteName: SiteName,
            IspName: IspName,
            AuditAreaIds: AuditAreaIds,
            AuditArea: AuditArea);
    }

    private string[] GetTaskTypes(FilterTaskType taskType)
    {
        return taskType switch
        {
            FilterTaskType.PreventiveMaintenance => new[]
            {
                "preventive_maintenance_1",
                "preventive_maintenance_3",
                "preventive_maintenance_6"
            },

            FilterTaskType.AuditIspAcquisition => new[]
            {
                "audit_isp_acquisition"
            },

            _ => throw new NotImplementedException()
        };

    }

    private string GetFormattedStatus(string? status)
    {
        return status switch
        {
            "pending" => "Pending",
            "in_progress" => "In Progress",
            "completed" => "Completed",
            "cancelled" => "Cancelled",
            _ => status ?? ""
        };
    }

    private string GetFormattedPriority(string? priority)
    {
        return priority switch
        {
            "low" => "Low",
            "medium" => "Medium",
            "high" => "High",
            "critical" => "Critical",
            _ => priority ?? ""
        };
    }

    public bool HasFilter()
    {
        return
            CreatedAtRange.StartDate != null ||
            CreatedAtRange.EndDate != null ||
            !string.IsNullOrWhiteSpace(IdTask) ||
            !string.IsNullOrWhiteSpace(SiteId) ||
            !string.IsNullOrWhiteSpace(SiteName) ||
            !string.IsNullOrWhiteSpace(IspName) ||
            !string.IsNullOrWhiteSpace(AuditArea) ||
            Status != "all" ||
            Priority != "all";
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

        if (CreatedAtRange.StartDate != null || CreatedAtRange.EndDate != null)
            count++;

        if (!string.IsNullOrWhiteSpace(IdTask))
            count++;

        if (!string.IsNullOrWhiteSpace(SiteId))
            count++;

        if (!string.IsNullOrWhiteSpace(SiteName))
            count++;

        if (!string.IsNullOrWhiteSpace(IspName))
            count++;

        if (!string.IsNullOrWhiteSpace(AuditArea))
            count++;

        if (Status != "all")
            count++;

        if (Priority != "all")
            count++;

        return count;
    }

    public List<(string Key, string Label)> GetActiveFilters()
    {
        List<(string, string)> filters = new List<(string, string)>();

        if (CreatedAtRange.StartDate != null || CreatedAtRange.EndDate != null)
        {
            string from = CreatedAtRange.StartDate?.ToString("dd/MM") ?? "...";
            string to = CreatedAtRange.EndDate?.ToString("dd/MM") ?? "...";

            filters.Add(("Date", $"Date: {from} - {to}"));
        }

        if (!string.IsNullOrWhiteSpace(IdTask))
            filters.Add(("Task", $"Task: {IdTask}"));

        if (!string.IsNullOrWhiteSpace(SiteId))
            filters.Add(("SiteId", $"Site ID: {SiteId}"));

        if (!string.IsNullOrWhiteSpace(SiteName))
            filters.Add(("SiteName", $"Site: {SiteName}"));

        if (!string.IsNullOrWhiteSpace(IspName))
            filters.Add(("IspName", $"Isp Name: {IspName}"));

        if (!string.IsNullOrWhiteSpace(AuditArea))
            filters.Add(("AuditArea", $"Audit Area: {AuditArea}"));

        if (Status != "all")
            filters.Add(("Status", $"Status: {GetFormattedStatus(Status)}"));

        if (Priority != "all")
            filters.Add(("Priority", $"Priority: {GetFormattedPriority(Priority)}"));

        return filters;
    }

    public void RemoveFilter(string key)
    {
        switch (key)
        {
            case "Date":
                CreatedAtRange = new DateTimeRange();
                break;

            case "Task":
                IdTask = null;
                break;

            case "SiteId":
                SiteId = null;
                break;

            case "SiteName":
                SiteName = null;
                break;

            case "IspName":
                IspName = null;
                break;

            case "AuditArea":
                AuditArea = null;
                break;

            case "Status":
                Status = "all";
                break;

            case "Priority":
                Priority = "all";
                break;
        }
    }
}
