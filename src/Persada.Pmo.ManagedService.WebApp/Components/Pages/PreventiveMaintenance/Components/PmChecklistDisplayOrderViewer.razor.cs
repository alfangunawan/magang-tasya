using System.ComponentModel.DataAnnotations;
using AliasTopan.EitherPattern;
using Havit.Blazor.Components.Web;
using Havit.Blazor.Components.Web.Bootstrap;
using Microsoft.AspNetCore.Components;
using Persada.Pmo.ManagedService.Core.Extensions;
using Persada.Pmo.ManagedService.Core.Handlers;
using Persada.Pmo.ManagedService.Core.Models.Dtos;
using Persada.Pmo.ManagedService.Core.Models.Entities;
using Persada.Pmo.ManagedService.Core.Models.Errors;
using Persada.Pmo.ManagedService.Core.Models.Filters;
using Persada.Pmo.ManagedService.WebApp.Models.Forms;
using Persada.Pmo.ManagedService.WebApp.Models.Forms.Filter;

namespace Persada.Pmo.ManagedService.WebApp.Components.Pages.PreventiveMaintenance.Components;

public partial class PmChecklistDisplayOrderViewer : ComponentBase
{
    [Parameter] public string? ScopeSection { get; set; }
    [Parameter, EditorRequired] public IReadOnlyList<string> ScopeSectionOptions { get; set; } = [];

    [Inject] IHxMessengerService HxMessenger { get; init; } = default!;
    [Inject] ILogger<PmChecklistDisplayOrderViewer> Logger { get; init; } = default!;
    [Inject] PreventiveMaintenanceHandler PmHandler { get; init; } = default!;

    private PmChecklistFilterForm _filterForm = new();
    private IReadOnlyList<PmChecklistDto>? _pmChecklists;

    protected override async Task OnParametersSetAsync()
    {
        if (ScopeSection.IsEmptyString())
        {
            _pmChecklists = [];
            return;
        }

        await GetPmChecklistsAsync(ScopeSection!);
    }

    private async Task GetPmChecklistsAsync(string scopeSection)
    {
        _filterForm.ScopeSection = scopeSection;

        PmChecklistFilter filter = _filterForm.GetPmChecklistFilter();

        Either<IError, IReadOnlyList<PmChecklistDto>> result =
            await PmHandler.GetPmChecklistAsync(filter);

        result.Match(
            onSuccess: checklists =>
            {
                _pmChecklists = checklists
                    .OrderBy(x => x.DisplayOrder)
                    .ToList();
            },
            onError: error =>
            {
                _pmChecklists = [];
                return;
            });

        await InvokeAsync(StateHasChanged);
    }

    private async Task SaveOrderAsync()
    {
        if (_pmChecklists is null || !_pmChecklists.Any())
            return;

        try
        {
            List<PmChecklistDisplayOrderDto> request = _pmChecklists
                .Select((item, index) => new PmChecklistDisplayOrderDto
                {
                    Id = item.Id,
                    DisplayOrder = index + 1
                })
                .ToList();

            Either<IError, Success> result = await PmHandler
                .UpdatePmChecklistDisplayOrderAsync(request);

            await result.MatchAsync(
                onSuccess: async _ =>
                {
                    HxMessenger.AddInformation(
                        "Display Order Updated",
                        "Checklist display order updated successfully.");

                    await HideModalSaveOrderAsync();
                },
                onError: error =>
                {
                    HxMessenger.AddError(
                        "Update Failed",
                        "Failed to update checklist display order.");

                    return Task.CompletedTask;
                });
        }
        catch (Exception ex)
        {
            Logger.LogError(
                ex,
                "Failed to update PM Checklist display order.");

            HxMessenger.AddError(
                "Error",
                "An unexpected error occurred while updating display order.");
        }
    }
}