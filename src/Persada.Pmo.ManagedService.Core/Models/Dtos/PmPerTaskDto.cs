namespace Persada.Pmo.ManagedService.Core.Models.Dtos;

public sealed class PmPerTaskDto
{
    public TaskDetailDto Task { get; set; }
    public IReadOnlyList<PmSectionDto> PmSections { get; set; }

    public PmPerTaskDto(TaskDetailDto task, IReadOnlyList<PmSectionDto> pmSections)
    {
        Task = task;
        PmSections = pmSections;
    }
}