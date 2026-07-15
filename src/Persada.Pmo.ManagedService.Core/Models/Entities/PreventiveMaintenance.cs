using System.Text.Json;

namespace Persada.Pmo.ManagedService.Core.Models.Entities;

public sealed class PreventiveMaintenance
{
    public Guid Id { get; set; }
    public required Guid TaskId { get; set; }
    public required string SiteId { get; set; } = default!;
    public required string ScopeSection { get; set; } = default!;
    public required JsonElement MaintenanceDetails { get; set; } = default!;
    public required Guid CreatedBy { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public string ApprovalStatus { get; set; } = default!;
    public string? ApprovalRemark { get; set; }
    public DateTimeOffset? ReviewedAt { get; set; }
    public JsonElement? ChecklistSnapshot { get; set; } = default!;
    //TODO: add reviewer Id
    // public Guid? ReviewerId { get; set; }
}