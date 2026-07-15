using Microsoft.AspNetCore.Components;
using AliasTopan.EitherPattern;
using Havit.Blazor.Components.Web.Bootstrap;
using Persada.Pmo.ManagedService.Core.Handlers;
using Persada.Pmo.ManagedService.Core.Models.Common;
using Persada.Pmo.ManagedService.Core.Models.Entities;
using Persada.Pmo.ManagedService.Core.Models.Errors;
using Persada.Pmo.ManagedService.Core.Models.Filters;
using Persada.Pmo.ManagedService.WebApp.Models.Forms.Filter;

namespace Persada.Pmo.ManagedService.WebApp.Components.Pages.PreventiveMaintenance.TabPanels;

public partial class ClusterTabPanel : ComponentBase
{
    [Inject] SiteHandler SiteHandler { get; set; } = default!;

    private HxGrid<Cluster>? _grid;
    private int _pageSize = 5;
    private IReadOnlyList<int> _pageSizes = [5, 10, 25];

    private Cluster? _selectedCluster;
    private ClusterFilterForm _clusterFilterForm = new();

    protected override async Task OnInitializedAsync()
    {

    }

    private async Task<GridDataProviderResult<Cluster>> GetClusterGridData(
        GridDataProviderRequest<Cluster> request)
    {
        ClusterFilter clusterFilter = new ClusterFilter(
            Id: _clusterFilterForm.Id,
            Name: _clusterFilterForm.Name,
            Region: _clusterFilterForm.Region);

        Either<IError, PagedResult<Cluster>> result =
            await SiteHandler.GetClusterAsync(
                filter: clusterFilter,
                skip: request.StartIndex,
                take: request.Count ?? 0);

        return result.Match(
            onSuccess: pagedResult =>
            {
                return new GridDataProviderResult<Cluster>
                {
                    Data = pagedResult.Items,
                    TotalCount = pagedResult.TotalCount
                };

            },
            onError: _ => new GridDataProviderResult<Cluster>
            {
                Data = [],
                TotalCount = 0
            });
    }

    private void OnSelectedCluster(Cluster value)
    {
        _selectedCluster = value;
    }

    private async Task ResetFilterAsync()
    {
        if (_grid is null)
            return;

        _clusterFilterForm = new ClusterFilterForm();
        await _grid.RefreshDataAsync();
    }

    private async Task OnSearchClusterIdChangedAsync(string value)
    {
        if (_grid is null)
            return;

        _clusterFilterForm.Id = value;
        await _grid.RefreshDataAsync();
    }

    private async Task OnSearchClusterNameChangedAsync(string value)
    {
        if (_grid is null)
            return;

        _clusterFilterForm.Name = value;
        await _grid.RefreshDataAsync();
    }

    private async Task OnSearchRegionChangedAsync(string value)
    {
        if (_grid is null)
            return;

        _clusterFilterForm.Region = value;
        await _grid.RefreshDataAsync();
    }
}