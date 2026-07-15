using Persada.Pmo.ManagedService.Core.Models.Dtos;

namespace Persada.Pmo.ManagedService.Core.Extensions;

public static class ChecklistSnapshotExtensions
{
    public static int CountSnapshotSteps(this IReadOnlyList<ChecklistSnapshotDto> items)
    {
        return items.Sum(CountSteps);
    }

    private static int CountSteps(ChecklistSnapshotDto item)
    {
        return 1 + (item.SubSteps?.Sum(CountSteps) ?? 0);
    }
}