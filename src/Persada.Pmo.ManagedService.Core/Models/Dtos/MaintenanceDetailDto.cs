namespace Persada.Pmo.ManagedService.Core.Models.Dtos;

public sealed class MaintenanceDetailFlatDto
{
    public string Step { get; set; } = default!;
    public string? ParentStep { get; set; }
    public bool IsAvailable { get; set; }
    public IReadOnlyList<MaintenanceReportDto> Reports { get; set; } = [];
    public int MaintenanceCycle { get; set; }

    public bool IsStepAvailable()
        => IsAvailable && Reports.Count > 0;
}

public sealed class MaintenanceDetailDto
{
    public string Step { get; set; } = default!;
    public bool IsAvailable { get; set; } = true;
    public IReadOnlyList<MaintenanceReportDto> Reports { get; set; } = [];
    public IReadOnlyList<MaintenanceDetailDto> SubSteps { get; set; } = [];
    public int MaintenanceCycle { get; set; }

    public bool IsStepMissing()
        => !IsAvailable
           && Reports.Count == 0
           && SubSteps.All(x => x.IsStepMissing());
}

public sealed class MaintenanceReportDto
{
    public string Type { get; set; } = default!;
    public string Value { get; set; } = default!;

    public bool IsImage => Type == "photo";
    public bool HasValue => !string.IsNullOrWhiteSpace(Value);

    public bool IsArrayText => Type == "array_text";
    public bool IsArrayImage => Type == "array_photo";

    public string[] GetArrayReport()
    {
        return Value.Split(';', StringSplitOptions.RemoveEmptyEntries);
    }
}
