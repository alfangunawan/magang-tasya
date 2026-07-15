using System.ComponentModel.DataAnnotations;
using Persada.Pmo.ManagedService.Core.Extensions;

namespace Persada.Pmo.ManagedService.WebApp.Models.Forms;

public sealed class CreatePmTaskForm
{
    public static string[] TaskTypeOptions =
    [
        "Preventive Maintenance"
    ];

    public static string[] CycleOptions =
    [
        "1 Month",
        "3 Months",
        "6 Months"
    ];

    public static string[] TaskPriorityOptions =
    [
        "low",
        "medium",
        "high",
        "critical"
    ];

    [Required(ErrorMessage = "Please select a task type.")]
    public string TaskType { get; set; } = default!;
    [Required]
    public string SiteId { get; set; } = default!;

    [Required(ErrorMessage = "Title is required.")]
    public string Title { get; set; } = default!;

    [Required(ErrorMessage = "Description is required.")]
    public string Description { get; set; } = default!;

    [Required(ErrorMessage = "Please select task priority.")]
    public string Priority { get; set; } = default!;
    public DateTime DueDate { get; set; } = DateTimeOffset.UtcNow.JakartaToday().DateTime;
    public string? SpecialInstructions { get; set; }
    public Guid? AssignedBy { get; set; }

    public Dictionary<Guid, string> AssignedTo { get; set; } = [];
    public Dictionary<Guid, string> DelegatedSpvTo { get; set; } = [];

    [Range(1, int.MaxValue, ErrorMessage = "FM must be at least 1.") ]
    public int NumberOfAssignedTo => AssignedTo.Count;

    [Range(1, int.MaxValue, ErrorMessage = "SPV must be at least 1.") ]
    public int NumberOfDelegatedSpvTo => DelegatedSpvTo.Count;

    public Guid[] GetAssignedTo()
        => AssignedTo.Keys.ToArray();

    public Guid[] GetDelegatedSpvTo()
        => DelegatedSpvTo.Keys.ToArray();

    public void RemoveAssignedTo(Guid id)
        => AssignedTo.Remove(id);

    public void RemoveDelegatedSpvTo(Guid id)
        => DelegatedSpvTo.Remove(id);


    private string? _selectedTaskType;
    public string SelectedTaskType
    {
        get => _selectedTaskType!;
        set
        {
            _selectedTaskType = value;
            SetTaskType();
        }
    }

    private string? _selectedPmCycle;
    public string SelectedPmCycle
    {
        get => _selectedPmCycle!;
        set
        {
            _selectedPmCycle = value;
            SetTaskType();
        }
    }

    private void SetTaskType()
    {
        if (_selectedTaskType.IsEmptyString() || _selectedPmCycle.IsEmptyString())
        {
            TaskType = default!;
            return;
        }

        string type = _selectedTaskType!.ToLower().Replace(" ", "_");
        string cycle = _selectedPmCycle!.Split(" ")[0];

        TaskType = $"{type}_{cycle}";
    }
}