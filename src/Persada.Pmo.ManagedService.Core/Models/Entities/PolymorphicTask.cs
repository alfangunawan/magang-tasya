namespace Persada.Pmo.ManagedService.Core.Models.Entities;

public sealed class PolymorphicTask
{
    public Guid Id { get; set; }
    public required string TaskType { get; set; } = default!;

    // polymorphic target
    public string? SiteId { get; set; }
    public Guid? IspAcquisitionAreaId { get; set; }

    public required string Title { get; set; } = default!;
    public required string Description { get; set; } = default!;
    public required string Priority { get; set; } = default!;
    public string Status { get; set; } = "pending";
    public required DateOnly DueDate { get; set; }
    public string? SpecialInstructions { get; set; }
    public DateTimeOffset? StartedAt { get; set; }
    public DateTimeOffset? CompletedAt { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public Guid? AssignedBy { get; set; }
    public Guid[] AssignedTo { get; set; } = [];
    public Guid[] DelegatedSpvTo { get; set; } = [];
}