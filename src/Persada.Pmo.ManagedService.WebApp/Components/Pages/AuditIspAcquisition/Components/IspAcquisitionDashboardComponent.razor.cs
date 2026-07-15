using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using Persada.Pmo.ManagedService.Core.Models.Dtos;

namespace Persada.Pmo.ManagedService.WebApp.Components.Pages.AuditIspAcquisition.Components;

public partial class IspAcquisitionDashboardComponent : ComponentBase
{
    [Inject] IJSRuntime JS { get; set; } = default!;

    [Parameter] public TaskDetailDto? TaskDetail { get; set; }
    [Parameter] public IReadOnlyList<DeviceAuditDetailDto> DeviceAudits { get; set; } = [];

    private int CountOdp => DeviceAudits.Count(x => x.IsOdp);
    private int CountOdc => DeviceAudits.Count(x => x.IsOdc);
    private int CountPole => DeviceAudits.Count(x => x.IsPole);
}