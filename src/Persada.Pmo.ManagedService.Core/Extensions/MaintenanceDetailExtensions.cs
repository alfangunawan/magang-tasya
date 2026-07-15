using Persada.Pmo.ManagedService.Core.Models.Dtos;

namespace Persada.Pmo.ManagedService.Core.Extensions;

public static class MaintenanceDetailExtensions
{
    public static IReadOnlyList<MaintenanceDetailFlatDto> Flatten(
        this IReadOnlyList<MaintenanceDetailDto> items)
    {
        List<MaintenanceDetailFlatDto> result = [];

        foreach (MaintenanceDetailDto item in items)
            Flatten(item, null, result);

        return result;
    }

    private static void Flatten(
        MaintenanceDetailDto item,
        string? parentStep,
        ICollection<MaintenanceDetailFlatDto> result)
    {
        result.Add(new MaintenanceDetailFlatDto
        {
            Step = item.Step,
            ParentStep = parentStep,
            IsAvailable = item.IsAvailable,
            Reports = item.Reports,
            MaintenanceCycle = item.MaintenanceCycle
        });

        foreach (MaintenanceDetailDto subStep in item.SubSteps)
        {
            Flatten(subStep, item.Step, result);
        }
    }
}