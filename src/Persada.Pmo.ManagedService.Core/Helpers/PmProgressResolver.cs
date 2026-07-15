using Persada.Pmo.ManagedService.Core.Models.Dtos;

namespace Persada.Pmo.ManagedService.Core.Helpers;

public static class PmProgressResolver
{
    public static int ResolvePmTaskCycle(TaskDetailDto task)
    {
        return task.TaskType switch
        {
            "preventive_maintenance_6" => 6,
            "preventive_maintenance_3" => 3,
            "preventive_maintenance_1" => 1,
            _ => throw new InvalidOperationException($"Unknown TaskType: {task.TaskType}")
        };
    }

    public static string ResolvePmSectionProgress(TaskDetailDto? task, PmSectionDto pmSection)
    {
        if (task is null)
            return string.Empty;

        ProgressDto progress = pmSection.CalculateProgress();

        return $"{progress.ItemCompleted}/{progress.ItemTotal} [{progress.GetPercentage()}%]";
    }

    public static string ResolvePmTaskProgress(
        Dictionary<string, PmChecklistDto[]> pmChecklists,
        TaskDetailDto task)
    {
        int maintenanceCycle = ResolvePmTaskCycle(task);

        HashSet<string> applicableSections = pmChecklists
            .Where(kvp => kvp.Value.Any(x =>
                x.MaintenanceCycle <= maintenanceCycle &&
                x.MaintenanceScopes.Contains(
                    task.SiteCategory ?? string.Empty,
                    StringComparer.OrdinalIgnoreCase)))
            .Select(kvp => kvp.Key)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        int total = applicableSections.Count;

        int completedSection = task.PmSections
            .Count(x =>
                applicableSections.Contains(x.ScopeSection) &&
                (x.ApprovalStatus == "pending" ||
                x.ApprovalStatus == "approved"));

        decimal progress = total == 0
            ? 0m
            : Math.Round((decimal)completedSection / total * 100m, 2);

        return $"{completedSection}/{total} ({progress}%)";
    }
}