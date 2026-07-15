using AliasTopan.EitherPattern;
using Havit.Blazor.Components.Web;
using Havit.Blazor.Components.Web.Bootstrap;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Persada.Pmo.ManagedService.Core.Handlers;
using Persada.Pmo.ManagedService.Core.Models.Common;
using Persada.Pmo.ManagedService.Core.Models.Dtos;
using Persada.Pmo.ManagedService.Core.Models.Entities;
using Persada.Pmo.ManagedService.Core.Models.Errors;
using Persada.Pmo.ManagedService.Core.Models.Filters;
using Persada.Pmo.ManagedService.WebApp.Models.Forms;
using Persada.Pmo.ManagedService.WebApp.Models.Forms.Filter;

namespace Persada.Pmo.ManagedService.WebApp.Components.Pages.PreventiveMaintenance.TabPanels;

public partial class SiteTabPanel : ComponentBase
{
    [Inject] SiteHandler SiteHandler { get; set; } = default!;
    [Inject] IHxMessengerService HxMessenger { get; set; } = default!;

    private HxGrid<SiteDetailDto>? _grid;
    private int _pageSize = 5;
    private readonly List<int> _pageSizes = [5, 10, 25];

    //TODO: drop obsoletes
    //private SiteFilter? _siteFilter;
    //private List<SiteDetailDto>? _sites;

    private SiteFilterForm _siteFilterForm = new();
    private IReadOnlyList<Cluster> _clusterOption = default!;

    private SiteDetailDto? _selectedSite;
    private IReadOnlyList<SiteMemberDto> _siteMembers = [];
    private IReadOnlyList<SiteMemberDto> _fms = [];
    private IReadOnlyList<SiteMemberDto> _spvs = [];

    private EditContext _editContext = default!;
    private SiteTeamForm _siteTeamForm = default!;

    protected override async Task OnInitializedAsync()
    {
        Either<IError, IReadOnlyList<Cluster>>? cluster = await SiteHandler
                .GetAllClusterAsync();

        cluster.Match(
            onSuccess: c => {_clusterOption = c.ToList();},
            onError: _ => {}
        );

        await GetSiteMemberAsync();
        await GetFmOptionsAsync();
        await GetSpvsOptionsAsync();
    }

    private async Task<GridDataProviderResult<SiteDetailDto>> GetSiteGridData(
        GridDataProviderRequest<SiteDetailDto> request)
    {
        SiteFilter _siteFilter = new SiteFilter(
            SiteId: _siteFilterForm.SiteId,
            SiteName: _siteFilterForm.SiteName,
            SiteCategory: _siteFilterForm.SiteCategory,
            SiteType: _siteFilterForm.SiteType,
            SiteStatus: _siteFilterForm.SiteStatus,
            ClusterId: _siteFilterForm.ClusterId,
            Region: _siteFilterForm.Region
        );

        Either<IError, PagedResult<SiteDetailDto>> result =
            await SiteHandler.GetSiteDetailsAsync(
                filter: _siteFilter,
                skip: request.StartIndex,
                take: request.Count ?? 0);

        return result.Match(
            onSuccess: pagedResult =>
            {
                return new GridDataProviderResult<SiteDetailDto>
                {
                    Data = pagedResult.Items,
                    TotalCount = pagedResult.TotalCount
                };

            },
            onError: _ => new GridDataProviderResult<SiteDetailDto>
            {
                Data = [],
                TotalCount = 0
            });
    }

    private async Task<AutosuggestDataProviderResult<Cluster>> ProvideSuggestions(AutosuggestDataProviderRequest request)
	{
        IEnumerable<Cluster> Suggestion;
		if (request.UserInput?.Length > 0)
		{
			Suggestion = _clusterOption
                .Where(c =>
                c.Name.Contains(
                    request.UserInput,
                    StringComparison.OrdinalIgnoreCase))
                .ToArray();

			return new AutosuggestDataProviderResult<Cluster> { Data = Suggestion };
		}

        Suggestion = _clusterOption
            .Take(10)
            .ToArray();
		return new AutosuggestDataProviderResult<Cluster>() { Data = Suggestion };
	}

    private Task<Cluster?> ResolveClusterFromValue(string value)
    {
        Cluster? result = _clusterOption
            .FirstOrDefault(x => x.Id == value);

        return Task.FromResult(result);
    }

    private void OnSelectedSite(SiteDetailDto? value)
    {
        if (value is null)
        {
            _selectedSite = null;
            ResetForm();
            return;
        }

        ResetForm();

        _selectedSite = value;

        _siteTeamForm = new SiteTeamForm
        {
            SiteManager = value.SiteManagerId,
            SiteManagerName = value.SiteManagerName,

            OpsLeader = value.OpsLeaderId,
            OpsLeaderName = value.OpsLeaderName,

            Spv = value.SpvId,
            SpvName = value.SpvName,

            Fm1 = value.Fm1Id,
            Fm1Name = value.Fm1Name,

            Fm2 = value.Fm2Id,
            Fm2Name = value.Fm2Name,

            SiteId = value.SiteId
        };

        _editContext = new EditContext(_siteTeamForm);
    }

    private async Task OnSearchSiteIdChangedAsync(string value)
    {
        if (_grid is null)
            return;

        _siteFilterForm.SiteId = value;
        await _grid.RefreshDataAsync();
    }

    private async Task OnSearchSiteNameChangedAsync(string value)
    {
        if (_grid is null)
            return;

        _siteFilterForm.SiteName = value;
        await _grid.RefreshDataAsync();
    }

    private async Task OnSearchSiteCategoryChangedAsync(string value)
    {
        if (_grid is null)
            return;

        _siteFilterForm.SiteCategory = value;
        await _grid.RefreshDataAsync();
    }

    private async Task OnSearchSiteTypeChangedAsync(string value)
    {
        if (_grid is null)
            return;

        _siteFilterForm.SiteType = value;
        await _grid.RefreshDataAsync();
    }

    private async Task OnFilterClusterChangedAsync(string value)
    {
        if (_grid is null)
            return;

        _siteFilterForm.ClusterId = value;
        await _grid.RefreshDataAsync();
    }

    private async Task ResetFilterAsync()
    {
        if (_grid is null)
            return;

        _siteFilterForm = new SiteFilterForm();
        await _grid.RefreshDataAsync();
    }

    private async Task GetSiteMemberAsync()
    {
        SiteMemberFilter filter = new SiteMemberFilter(new string[]
        {});

        Either<IError, IReadOnlyList<SiteMemberDto>> result = await SiteHandler.GetSiteMembersAsync(filter);

        result.Match(
            onSuccess: members => { _siteMembers = members; },
            onError: _ => {});
    }

    private async Task GetFmOptionsAsync()
    {
        SiteMemberFilter filter = new SiteMemberFilter(new string[]
        {
            "supervisor",
            "technician"
        });

        Either<IError, IReadOnlyList<SiteMemberDto>> result = await SiteHandler.GetSiteMembersAsync(filter);

        result.Match(
            onSuccess: fms => { _fms = fms; },
            onError: _ => {});
    }

    private async Task GetSpvsOptionsAsync()
    {
        SiteMemberFilter filter = new SiteMemberFilter(new string[]
        {
            "admin",
            "supervisor"
        });

        Either<IError, IReadOnlyList<SiteMemberDto>> result = await SiteHandler.GetSiteMembersAsync(filter);

        result.Match(
            onSuccess: spvs => { _spvs = spvs; },
            onError: _ => { });
    }

    private Task<SearchBoxDataProviderResult<SiteMemberDto>> ProviderResults(
        SearchBoxDataProviderRequest request)
    {
        List<SiteMemberDto> filtered = _siteMembers
            .Where(member =>
                member.FullName.Contains(request.UserInput,
                StringComparison.OrdinalIgnoreCase))
            .ToList();

        return Task.FromResult(
            new SearchBoxDataProviderResult<SiteMemberDto>
            {
                Data = filtered
            });
    }

    private async Task OnManagerSelectedAsync(SiteMemberDto manager)
    {
        if (manager.Id is null)
            return;

        Guid id = manager.Id.Value;
        string name = manager.FullName;

        _siteTeamForm.SiteManager = id;
        _siteTeamForm.SiteManagerName = name;
    }

    private Task<SearchBoxDataProviderResult<SiteMemberDto>> SpvsProviderResults(
        SearchBoxDataProviderRequest request)
    {
        List<SiteMemberDto> filtered = _spvs
            .Where(spv =>
                spv.FullName.Contains(request.UserInput,
                StringComparison.OrdinalIgnoreCase))
            .ToList();

        return Task.FromResult(
            new SearchBoxDataProviderResult<SiteMemberDto>
            {
                Data = filtered
            });
    }

    private async Task OnOpsLeadSelectedAsync(SiteMemberDto ops)
    {
        if (ops.Id is null)
            return;

        Guid id = ops.Id.Value;
        string name = ops.FullName;

        _siteTeamForm.OpsLeader = ops.Id;
        _siteTeamForm.OpsLeaderName = ops.FullName;
    }

    private async Task OnSpvSelectedAsync(SiteMemberDto spv)
    {
        if (spv.Id is null)
            return;

        Guid id = spv.Id.Value;
        string name = spv.FullName;

        _siteTeamForm.Spv = spv.Id;
        _siteTeamForm.SpvName = spv.FullName;
    }

    private Task<SearchBoxDataProviderResult<SiteMemberDto>> FmProviderResults(
        SearchBoxDataProviderRequest request)
    {
        List<SiteMemberDto> filtered = _fms
            .Where(fm =>
                fm.FullName.Contains(request.UserInput,
                StringComparison.OrdinalIgnoreCase))
            .ToList();

        return Task.FromResult(
            new SearchBoxDataProviderResult<SiteMemberDto>
            {
                Data = filtered
            });
    }

    private async Task OnFm1SelectedAsync(SiteMemberDto fm)
    {
        if (fm.Id is null)
            return;

        Guid id = fm.Id.Value;
        string name = fm.FullName;

        _siteTeamForm.Fm1 = id;
        _siteTeamForm.Fm1Name = name;
    }

    private async Task OnFm2SelectedAsync(SiteMemberDto fm)
    {
        if (fm.Id is null)
            return;

        Guid id = fm.Id.Value;
        string name = fm.FullName;

        _siteTeamForm.Fm2 = id;
        _siteTeamForm.Fm2Name = name;
    }

    private async Task EditSiteTeamAsync()
    {
        if(_selectedSite is null)
            return;

        SiteTeam siteTeam = new SiteTeam
        {
            SiteManager = _siteTeamForm.SiteManager,
            OpsLeader = _siteTeamForm.OpsLeader,
            Spv = _siteTeamForm.Spv,
            Fm1 = _siteTeamForm.Fm1,
            Fm2 = _siteTeamForm.Fm2,
            SiteId = _selectedSite.SiteId
        };

        Either<IError, Success> result = await SiteHandler
            .UpsertSiteTeamAsync(siteTeam);

        result.Match(
            onSuccess: async _ =>
            {
                HxMessenger.AddInformation("Success", "Site team changed");

                _isConsent = false;
                ResetForm();

                if(_modalEditTeam is not null)
                    await _modalEditTeam.HideAsync();

                if(_grid is not null)
                    await _grid.RefreshDataAsync();
            },
            onError: _ =>
            {
                HxMessenger.AddError("Failed", "Site team cannot be changed");
            });
    }

    private void ClearSiteManager()
    {
        _siteTeamForm.SiteManager = Guid.Empty;
        _siteTeamForm.SiteManagerName = null;
    }

    private void ClearOpsLeader()
    {
        _siteTeamForm.OpsLeader = null;
        _siteTeamForm.OpsLeaderName = null;
    }

    private void ClearSupervisor()
    {
        _siteTeamForm.Spv = null;
        _siteTeamForm.SpvName = null;
    }

    private void ClearFm1()
    {
        _siteTeamForm.Fm1 = null;
        _siteTeamForm.Fm1Name = null;
    }

    private void ClearFm2()
    {
        _siteTeamForm.Fm2 = null;
        _siteTeamForm.Fm2Name = null;
    }

    private void ResetForm()
    {
        _siteTeamForm = new SiteTeamForm();
        _editContext = new EditContext(_siteTeamForm);
    }

    private async Task HandleSubmit()
    {
        if (_siteTeamForm.SiteManager == Guid.Empty)
        {
            HxMessenger.AddWarning("Validation", "Select manager first");
            return;
        }

        await EditSiteTeamAsync();
    }
}