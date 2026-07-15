using AliasTopan.EitherPattern;
using DocumentFormat.OpenXml.Spreadsheet;
using Havit.Blazor.Components.Web.Bootstrap;
using Microsoft.AspNetCore.Components;
using Persada.Pmo.ManagedService.Core.Handlers;
using Persada.Pmo.ManagedService.Core.Models.Common;
using Persada.Pmo.ManagedService.Core.Models.Dtos;
using Persada.Pmo.ManagedService.Core.Models.Errors;
using Persada.Pmo.ManagedService.Core.Models.Filters;
using Persada.Pmo.ManagedService.WebApp.Models.Forms.Filter;
using Persada.Pmo.ManagedService.WebApp.Security;
using Persada.Pmo.ManagedService.WebApp.Services;

namespace Persada.Pmo.ManagedService.WebApp.Components.Pages.Permit.TabPanels;

public partial class PermitListTabPanel : ComponentBase
{
    [Parameter] public bool HasElevatedPrivilege { get; set; }

    [Inject] ILogger<PermitListTabPanel> Logger { get; init; } = default!;
    [Inject] SitePermitHandler SitePermitHandler { get; init; } = default!;
    [Inject] ManageTaskStateService ManageTaskStateService { get; init; } = default!;
    [Inject] WhoIAm WhoIAm { get; init; } = default!;

    private HxGrid<SitePermitDetailDto>? _grid;
    private int _pageSize = 8;
    private IReadOnlyList<int> _pageSizes = [8, 15, 25];
    private IReadOnlyList<SitePermitDetailDto>? _currentData; 

    private Guid? _viewerUserId;
    // private string? _requesterEmail;
    private PermitFilterForm _filterForm = new();
    private IReadOnlyList<string> _permitCategoryOptions = [];
    private List<string> _statusSelected = [];

    // private IReadOnlyList<SitePermitDetailDto> _permits = [];
    private SitePermitDetailDto? _selectedPermit;

    protected override async Task OnInitializedAsync()
    {
        await GetPermitCategoryOptions();

        Task<bool>[] tasks = new[]
        {
            WhoIAm.AmIDeveloper(),
            WhoIAm.HasAccessGroupAsync("permit_and_access"),
        };

        bool[] results = await Task.WhenAll(tasks);

        if (!results.Any(access => access))
            _viewerUserId = await WhoIAm.GetUserAccountIdAsync();

        ManageTaskStateService.OnTaskUpdated += RefreshGridAsync;
    }

    public void Dispose()
    {
        ManageTaskStateService.OnTaskUpdated -= RefreshGridAsync;
    }

    private async Task GetPermitCategoryOptions()
    {
        Either<IError, IReadOnlyList<string>> result = await SitePermitHandler
            .GetSitePermitCategoryAsync();

        result.Match(
            onSuccess: categories =>
            {
                _permitCategoryOptions = categories;
            },
            onError: _ =>
            {
                
            }
        );
    }

    private async Task<GridDataProviderResult<SitePermitDetailDto>> GetGridData(
        GridDataProviderRequest<SitePermitDetailDto> request)
    {
        if (!HasElevatedPrivilege)
        {
            //TODO: can be simplified on OnInitializedAsync
            _viewerUserId = null;
            _filterForm.ApplicantEmail = await WhoIAm.GetMyEmailAsync();
        }

        PermitFilter filter = _filterForm.GetPermitFilter(
            limitByAssessorId: _viewerUserId);

        Either<IError, PagedResult<SitePermitDetailDto>> result = await SitePermitHandler
            .GetSitePermitDetailsAsync(
                filter: filter,
                skip: request.StartIndex,
                take: request.Count ?? 0);

        return result.Match(
             onSuccess: pagedResult =>
             {
                _currentData = pagedResult.Items;

                 return new GridDataProviderResult<SitePermitDetailDto>
                 {
                     Data = pagedResult.Items,
                     TotalCount = pagedResult.TotalCount
                 };
             },
             onError: _ => new GridDataProviderResult<SitePermitDetailDto>
             {
                 Data = [],
                 TotalCount = 0
             });
    }

    private Task OnSelectedPermitAsync(SitePermitDetailDto value)
    {
        _selectedPermit = value;
        return Task.CompletedTask;
    }

    private async Task RefreshGridAsync()
    {
        if (_grid is null)
            return;

        Guid? selectedPermitId = _selectedPermit?.Id;

        await _grid.RefreshDataAsync();

        if (selectedPermitId.HasValue)
        {
            _selectedPermit = _currentData?
                .FirstOrDefault(x => x.Id == selectedPermitId.Value);
        }

        await InvokeAsync(StateHasChanged);
    }

    private async Task OnFilterPermitNumberChangedAsync(string value)
    {
        _filterForm.PermitNumber = value;

        if (_grid is not null)
            await _grid.RefreshDataAsync();
    }

    private async Task OnFilterApplicantNameChangedAsync(string value)
    {
        _filterForm.ApplicantName = value;

        if (_grid is not null)
            await _grid.RefreshDataAsync();
    }

    private async Task OnFilterCategoryChangedAsync(string value)
    {
        _filterForm.PermitCategory = value;

        if (_grid is not null)
            await _grid.RefreshDataAsync();
    }

    private async Task OnFilterStatusChangedAsync(List<string> value)
    {
        _statusSelected = value;

        _filterForm.PermitStatus = value.ToArray();

        if (_grid is not null)
            await _grid.RefreshDataAsync();
    }

    private async Task ResetFilterAsync()
    {
        _filterForm = new PermitFilterForm();

        if (_grid is not null)
            await _grid.RefreshDataAsync();
    }
}