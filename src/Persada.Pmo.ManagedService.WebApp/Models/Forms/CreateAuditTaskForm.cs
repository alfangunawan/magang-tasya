using System.ComponentModel.DataAnnotations;
using Persada.Pmo.ManagedService.Core.Extensions;
using SimplyValidate = AliasTopan.SimplyValidate.DataAnnotations;

namespace Persada.Pmo.ManagedService.WebApp.Models.Forms;

public sealed class CreateAuditTaskForm
{
    [Required]
    public string TaskType { get; set; } = "audit_isp_acquisition";

    [SimplyValidate.NotEmptyGuid(ErrorMessage = "Please select area first")]
    public Guid IspAcquisitionAreaId { get; set; }

    [Required]
    public string Title { get; set; } = default!;

    [Required]
    public string Description { get; set; } = default!;

    [Required] // low | medium | high | critical
    public string Priority { get; set; } = default!;
    public DateTime DueDate { get; set; } = DateTimeOffset.UtcNow.JakartaToday().DateTime;
    public string? SpecialInstructions { get; set; }
    public Guid? AssignedBy { get; set; }

    public Dictionary<Guid, string> AssignedTo { get; set; } = [];

    [Range(1, int.MaxValue, ErrorMessage = "Assign To must be at least 1.") ]
    public int NumberOfAssignedTo => AssignedTo.Count;

    public Guid[] GetAssignedTo()
        => AssignedTo.Keys.ToArray();

    public void RemoveAssignedTo(Guid id)
        => AssignedTo.Remove(id);
}