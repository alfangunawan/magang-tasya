using System.ComponentModel.DataAnnotations;
using Persada.Pmo.ManagedService.Core.Extensions;
using Persada.Pmo.ManagedService.Core.Models.Dtos;
using Persada.Pmo.ManagedService.Core.Models.Entities;

namespace Persada.Pmo.ManagedService.WebApp.Models.Forms;

public sealed class PmChecklistForm
{
    public string[] MaintenanceScopeOptions = [
        "POP",
        "FWA"
    ];

    public string[] ReportTypePmOptions = [
        "12/24/48/96/144",
        "24_jam/office_hour",
        "idle/active",
        "integer",
        "floating_point",
        "manual/smartlock/na",
        "ok/nok",
        "photo",
        "rbs/shelter/wm",
        "text",
        "yes/no"
    ];

    public Guid Id { get; set; }

    [Required(ErrorMessage = "Step wajib diisi.")]
    [MaxLength(500, ErrorMessage = "Step maksimal 500 karakter.")]
    public string Step { get; set; } = default!;

    [Required(ErrorMessage = "Scope section wajib diisi.")]
    [MaxLength(200, ErrorMessage = "Scope section maksimal 200 karakter.")]
    public string ScopeSection { get; set; } = default!;

    [Required(ErrorMessage = "Maintenance cycle wajib diisi.")]
    [Range(1, 999, ErrorMessage = "Maintenance cycle tidak valid.")]
    public int? MaintenanceCycle { get; set; }

    public List<string> MaintenanceScopes { get; set; } = [];

    [Required(ErrorMessage = "Display order wajib diisi.")]
    public int? DisplayOrder { get; set; }

    [Required(ErrorMessage = "Report type 1 wajib diisi.")]
    [MaxLength(200, ErrorMessage = "Report type 1 maksimal 200 karakter.")]
    public string ReportType1 { get; set; } = default!;

    [MaxLength(200, ErrorMessage = "Report type 2 maksimal 200 karakter.")]
    public string? ReportType2 { get; set; }

    [MaxLength(200, ErrorMessage = "Report type 3 maksimal 200 karakter.")]
    public string? ReportType3 { get; set; }

    public bool IsDeleted { get; set; }

    public Guid? StepReferenceId;
    public string? AdditionalInfo { get; set; }

    public void SetValues(PmChecklistDto data)
    {
        Id = data.Id;
        Step = data.Step;
        ScopeSection = data.ScopeSection;
        MaintenanceCycle = data.MaintenanceCycle;
        MaintenanceScopes = data.MaintenanceScopes.ToList();
        DisplayOrder = data.DisplayOrder;

        ReportType1 = data.ReportType1.IsEmptyString()
            ? null!
            : data.ReportType1;

        ReportType2 = data.ReportType2.IsEmptyString()
            ? null
            : data.ReportType2;

        ReportType3 = data.ReportType3.IsEmptyString()
            ? null
            : data.ReportType3;

        IsDeleted = data.IsDeleted;
        StepReferenceId = data.StepReferenceId;
        AdditionalInfo = data.AdditionalInfo;
    }

    public PmChecklist CreatePmChecklist()
    {
        return new PmChecklist
        {
            Id = Id,
            Step = Step,
            ScopeSection = ScopeSection,
            MaintenanceCycle = MaintenanceCycle!.Value,
            MaintenanceScopes = MaintenanceScopes.ToArray(),
            DisplayOrder = DisplayOrder!.Value,
            ReportType1 = ReportType1 ?? string.Empty,
            ReportType2 = ReportType2 ?? string.Empty,
            ReportType3 = ReportType3 ?? string.Empty,
            IsDeleted = IsDeleted,
            StepReferenceId = StepReferenceId,
            AdditionalInfo = AdditionalInfo
        };
    }

    public string GetMaintenanceScopes()
    {
        return string.Join(",", MaintenanceScopes);
    }
}