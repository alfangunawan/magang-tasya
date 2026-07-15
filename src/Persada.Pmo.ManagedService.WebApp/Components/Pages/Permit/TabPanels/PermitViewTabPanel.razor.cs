using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Persada.Pmo.ManagedService.Core.Handlers;
using Persada.Pmo.ManagedService.Core.Models.Dtos;
using Persada.Pmo.ManagedService.Core.Models.Entities;

namespace Persada.Pmo.ManagedService.WebApp.Components.Pages.Permit.TabPanels;

public partial class PermitViewTabPanel : ComponentBase
{
    [Inject] ILogger<PermitViewTabPanel> Logger { get; init; } = default!;
    [Inject] SitePermitHandler SitePermitHandler { get; init; } = default!;

    private string? _permitNumber;
    private bool _hasSearched;

    private SitePermitDetailDto? _permitDetail;

    private async Task GetSitePermitDetailAsync()
    {
        if(_permitNumber is null)
            return;

        var result = await SitePermitHandler
            .GetSitePermitDetailByPermitNumberAsync(_permitNumber);

        result.Match(
            onSuccess: permit =>
            {
                _permitDetail = permit;
            },
            onError: error =>
            {
                _permitDetail = null;
            });
    }

    public void ResetForm()
    {
        _hasSearched = false;

        _permitNumber = null;
    }
}