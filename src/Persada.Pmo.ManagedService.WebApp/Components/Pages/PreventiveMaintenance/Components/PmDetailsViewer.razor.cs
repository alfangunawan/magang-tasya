using Havit.Blazor.Components.Web;
using Microsoft.AspNetCore.Components;
using Persada.Pmo.ManagedService.Core.Handlers;
using Persada.Pmo.ManagedService.Core.Helpers;
using Persada.Pmo.ManagedService.Core.Models.Dtos;
using Persada.Pmo.ManagedService.WebApp.Models.Forms;

namespace Persada.Pmo.ManagedService.WebApp.Components.Pages.PreventiveMaintenance.Components;

public partial class PmDetailsViewer : ComponentBase
{
    [Parameter] public TaskDetailDto? TaskDetail { get; set; } = default!;
    [Parameter] public IReadOnlyList<PmSectionDto> PmSections { get; set; } = [];
    [Parameter] public Dictionary<string, PmChecklistDto[]> PmChecklists { get; set; } = [];
    [Parameter] public EventCallback OnRefreshGrid { get; set; }

    [Inject] PreventiveMaintenanceHandler PmHandler { get; set; } = default!;
    [Inject] IHxMessengerService HxMessenger { get; set; } = default!;

    private ReviewPmForm _reviewPmForm = default!;
}