namespace Persada.Pmo.ManagedService.Core.Models.Dtos;

public sealed class ChecklistSnapshotDto
{
    public string Step { get; set; } = default!;
    public List<ChecklistSnapshotDto> SubSteps { get; set; } = [];
}