using System.Text.Json;
using System.Text.Json.Serialization;
using Persada.Pmo.ManagedService.Core.Extensions;
using Persada.Pmo.ManagedService.Core.Models.Entities;

namespace Persada.Pmo.ManagedService.Core.Models.Dtos;

public sealed class PmSectionDto
{
    public Guid Id { get; set; }
    public Guid TaskId { get; set; }
    public string SiteId { get; set; } = default!;
    public string ScopeSection { get; set; } = default!;
    public JsonElement MaintenanceDetails { get; set; } = default!;
    public JsonElement ChecklistSnapshot { get; set; } = default!;

    public Guid CreatedBy { get; set; }
    public string CreatedByFullName { get; set; } = default!;
    public string CreatedByRole { get; set; } = default!;
    public string? CreatedByPhoneNumber { get; set; }

    public DateTimeOffset CreatedAt { get; set; }
    public string ApprovalStatus { get; set; } = default!;
    public string? ApprovalRemark { get; set; }
    public DateTimeOffset? ReviewedAt { get; set; }

    public string GetPmApprovalStatus()
    {
        if (ApprovalStatus == "pending")
            return "waiting review";

        return ApprovalStatus;
    }

    public IReadOnlyList<MaintenanceDetailDto> GetMaintenanceDetails()
    {
        if (MaintenanceDetails.ValueKind != JsonValueKind.Array)
            return [];

        JsonSerializerOptions _jsonOptions = new()
        {
            PropertyNameCaseInsensitive = true,
            NumberHandling = JsonNumberHandling.AllowReadingFromString
        };

        return MaintenanceDetails.Deserialize<List<MaintenanceDetailDto>>(_jsonOptions) ?? [];
    }

    public IReadOnlyList<ChecklistSnapshotDto> GetChecklistSnapshot()
    {
        if (ChecklistSnapshot.ValueKind != JsonValueKind.Array)
            return [];

        JsonSerializerOptions _jsonOptions = new()
        {
            PropertyNameCaseInsensitive = true,
            NumberHandling = JsonNumberHandling.AllowReadingFromString
        };

        return ChecklistSnapshot.Deserialize<List<ChecklistSnapshotDto>>(_jsonOptions) ?? [];
    }

    public ProgressDto CalculateProgress()
    {
        int checklistsCount = GetChecklistSnapshot().CountSnapshotSteps();
        int completedItemsCount = GetMaintenanceDetails()
            .Flatten()
            .Count;

        return new ProgressDto(
            itemTotal: checklistsCount,
            itemCompleted: completedItemsCount);
    }
}