using Microsoft.AspNetCore.Components;
using AliasTopan.EitherPattern;
using Havit;
using Havit.Blazor.Components.Web.Bootstrap;
using Persada.Pmo.ManagedService.Core.Handlers;
using Persada.Pmo.ManagedService.Core.Helpers;
using Persada.Pmo.ManagedService.Core.Models.Dtos;
using Persada.Pmo.ManagedService.Core.Models.Entities;
using Persada.Pmo.ManagedService.Core.Models.Errors;
using Persada.Pmo.ManagedService.Core.Models.Filters;
using Persada.Pmo.ManagedService.WebApp.Models.Forms.Filter;
using Persada.Pmo.ManagedService.Core.Models.Common;
using Persada.Pmo.ManagedService.Core.Extensions;
using Persada.Pmo.ManagedService.WebApp.Services;
using Persada.Pmo.ManagedService.WebApp.Security;
using System.Security.Cryptography;

namespace Persada.Pmo.ManagedService.WebApp.Components.Pages.PreventiveMaintenance.Components;

public partial class CompletedReview : ComponentBase
{
    [Inject] WhoIAm WhoIAm { get; set; } = default!;
    [Inject] UserAccountHandler UserAccountHandler { get; set; } = default!;
    [Inject] TaskHandler TaskHandler { get; init; } = default!;
    [Inject] SiteHandler SiteHandler { get; set; } = default!;
    [Inject] PreventiveMaintenanceHandler PmHandler { get; init; } = default!;

    private int _pageSize = 5;
    private int _pageSizePmGrid = 10;
    private readonly List<int> _pageSizes = [5, 10, 25];
    private HxGrid<TaskDetailDto>? _grid;
    private HxGrid<PmSectionDto>? _gridPm;

    private IReadOnlyList<SiteSnippetDto> _siteSnippets = [];
    private Dictionary<string, PmChecklistDto[]> _pmChecklists = [];
    private TaskDetailDto? _selectedTaskDetail = default!;
    private PmSectionDto? _selectedPm;

    private TaskFormFilter _filterForm = default!;
    private string[]? _statusOption;

    private IReadOnlyList<UserAccount> _spvs = [];
    private string? _userRole { get; set; }
    private Guid? _spvId => AccordionFilterState.SpvId;

    protected override async Task OnInitializedAsync()
    {
        _filterForm = new TaskFormFilter();

        _filterForm.Status = "completed";

        _statusOption = _filterForm.StatusOption
            .Where(x => x == "completed" || x == "cancelled")
            .ToArray();

        _userRole = await WhoIAm.GetMyRoleAsync();

        if (_userRole == "supervisor")
        {
            Guid SpvId = await WhoIAm.GetUserAccountIdAsync();

            AccordionFilterState.SetSpv(SpvId);
        }
        else
        {
            await GetSpvsOptionsAsync();
        }

        //TODO: create in memory cache
        Task[] tasks =
        {
            GetPmChecklistsAsync(),
            GetSiteAsync()
        };

        await Task.WhenAll(tasks);

        if (_grid is not null)
            await _grid.RefreshDataAsync();

        ManageTaskState.OnTaskUpdated += ReloadGridAsync;
        AccordionFilterState.OnChange += StateHasChanged;
    }

    public void Dispose()
    {
        ManageTaskState.OnTaskUpdated -= ReloadGridAsync;
        AccordionFilterState.OnChange -= StateHasChanged;
    }

    private async Task GetSpvsOptionsAsync()
    {
        UserFilterForm filterForm = new UserFilterForm
        {
            Name = null,
            Email = null,
            AccessGroupsAll = [],
            Roles = new List<string> {
                "supervisor"},
            Status = null
        };

        UserFilter filter = filterForm.GetFilter();

        Either<IError, PagedResult<UserAccount>> result = await UserAccountHandler
            .GetAllUserAccountAsync(
                filter: filter,
                skip: 0,
                take: int.MaxValue
            );

        result.Match(
            onSuccess: user =>
            {
                _spvs = user.Items;
            },
            onError: _ =>
            {

            }
        );
    }

    private Task<AutosuggestDataProviderResult<UserAccount>> SpvsProviderResults(
        AutosuggestDataProviderRequest request)
    {
        IEnumerable<UserAccount> filtered = _spvs;

        if (!string.IsNullOrWhiteSpace(request.UserInput))
        {
            filtered = _spvs.Where(spv =>
                spv.FullName.Contains(request.UserInput, StringComparison.OrdinalIgnoreCase));
        }

        return Task.FromResult(new AutosuggestDataProviderResult<UserAccount>
        {
            Data = filtered.Take(10).ToList()
        });
    }

    private async Task OnSpvFilterChangedAsync(Guid? value)
    {
        AccordionFilterState.SetSpv(value);

        if (_grid is not null)
            await _grid.RefreshDataAsync();
    }

    private Task<UserAccount?> ResolveAutosuggestItemFromValue(Guid? value)
    {
        if (value is null)
            return Task.FromResult<UserAccount?>(null);

        var user = _spvs.FirstOrDefault(x => x.Id == value);

        return Task.FromResult(user);
    }

    //TODO: make resolver
    private string GetTaskProgress(TaskDetailDto task)
    {
        int maintenanceCycle = PmProgressResolver.ResolvePmTaskCycle(task);

        string[] checklists = _pmChecklists
            .Where(kvp => kvp.Value
                .Any(x => x.MaintenanceCycle <= maintenanceCycle))
            .Select(kvp => kvp.Key)
            .ToArray();

        int completedSection = task.PmSections
            .Count(x => x.ApprovalStatus == "pending" || x.ApprovalStatus == "approved");

        decimal progress = checklists.Length == 0
            ? 0m
            : Math.Round((decimal)completedSection / checklists.Length * 100m, 2);

        return $"{completedSection}/{checklists.Length} ({progress}%)";
    }

    private async Task GetPmChecklistsAsync()
    {
        PmChecklistFilter filter = new PmChecklistFilter(
            ScopeSection: null,
            MaintenanceCycle: null);

        Either<IError, IReadOnlyList<PmChecklistDto>> result = await PmHandler
            .GetPmChecklistAsync(filter);

        result.Match(
            onSuccess: checklists =>
            {
                _pmChecklists = checklists
                    .GroupBy(x => x.ScopeSection)
                    .ToDictionary(
                        g => g.Key,
                        g => g.ToArray()
                    );
            },
            onError: error => { });
    }

    private async Task OnSelectedTaskDetail(TaskDetailDto taskDetail)
    {
        _selectedTaskDetail = taskDetail;

        if (_gridPm is not null)
            await _gridPm.RefreshDataAsync();
    }

    private async Task<GridDataProviderResult<TaskDetailDto>> GetGridData(
        GridDataProviderRequest<TaskDetailDto> request)
    {
        _filterForm.DelegatedSpvTo = _spvId;

        if (_filterForm.DelegatedSpvTo is null)
            return new GridDataProviderResult<TaskDetailDto>
            {
                Data = [],
                TotalCount = 0
            };

        TaskFilter filter = _filterForm.GetTaskFilter(
            FilterTaskType.PreventiveMaintenance
        );

        Either<IError, PagedResult<TaskDetailDto>> result =
            await TaskHandler.GetTaskDetailsAsync(
                filter: filter,
                skip: request.StartIndex,
                take: request.Count ?? 0);

        return result.Match(
            onSuccess: pagedResult =>
            {
                InvokeAsync(StateHasChanged);

                return new GridDataProviderResult<TaskDetailDto>
                {
                    Data = pagedResult.Items,
                    TotalCount = pagedResult.TotalCount
                };
            },
            onError: _ => new GridDataProviderResult<TaskDetailDto>
            {
                Data = [],
                TotalCount = 0
            });
    }

    private async Task<GridDataProviderResult<PmSectionDto>> GetPmGridData(
        GridDataProviderRequest<PmSectionDto> request)
    {
        IEnumerable<PmSectionDto> data = [];

        if (_selectedTaskDetail is not null)
        {
            data = _selectedTaskDetail.PmSections;
        }

        int totalCount = data.Count();

        data = data.Skip(request.StartIndex)
            .Take(request.Count ?? 10);

        return new GridDataProviderResult<PmSectionDto>
        {
            Data = data.ToList(),
            TotalCount = totalCount
        };
    }

    private async Task GetSiteAsync()
    {
        Either<IError, IReadOnlyList<SiteSnippetDto>> result = await SiteHandler.GetSiteSnippetsAsync();

        result.Match(
            onSuccess: siteIds => { _siteSnippets = siteIds; },
            onError: _ => { });
    }

    private async Task<AutosuggestDataProviderResult<SiteSnippetDto>> ProvideSuggestions(
        AutosuggestDataProviderRequest request)
    {
        IEnumerable<SiteSnippetDto> Suggestion;
        if (request.UserInput?.Length > 0)
        {
            Suggestion = _siteSnippets
                .Where(site =>
                site.SiteName.Contains(
                    request.UserInput,
                    StringComparison.OrdinalIgnoreCase))
                .ToArray();

            return new AutosuggestDataProviderResult<SiteSnippetDto> { Data = Suggestion };
        }

        Suggestion = _siteSnippets
            .Take(10)
            .ToArray();

        return new AutosuggestDataProviderResult<SiteSnippetDto>() { Data = Suggestion };
    }

    private async Task OnFilterDateRangeChangedAsync(DateTimeRange value)
    {
        if (_grid is null)
            return;

        _filterForm.CreatedAtRange = value;
        await _grid.RefreshDataAsync();
    }

    private async Task OnFilterStatusChangedAsync(string value)
    {
        if (_grid is null)
            return;

        _filterForm.Status = value;
        await _grid.RefreshDataAsync();
    }

    private async Task OnFilterPriorityChangedAsync(string value)
    {
        if (_grid is null)
            return;

        _filterForm.Priority = value;
        await _grid.RefreshDataAsync();
    }

    private async Task OnFilterIdTaskChangedAsync(string value)
    {
        if (_grid is null)
            return;

        _filterForm.IdTask = value;
        await _grid.RefreshDataAsync();
    }

    private async Task OnFilterSiteNameChangedAsync(string value)
    {
        if (_grid is null)
            return;

        _filterForm.SiteName = value;
        await _grid.RefreshDataAsync();
    }

    private async Task OnFilterSiteIdChangedAsync(string value)
    {
        if (_grid is null)
            return;

        _filterForm.SiteId = value;
        await _grid.RefreshDataAsync();
    }

    private Task<SiteSnippetDto?> ResolveSiteNameFromValue(string value)
    {
        SiteSnippetDto? result = _siteSnippets
            .FirstOrDefault(x => x.SiteName == value);

        return Task.FromResult(result);
    }

    private async Task RemoveFilterAsync(string key)
    {
        _filterForm.RemoveFilter(key);

        if (_grid is not null)
            await _grid.RefreshDataAsync();
    }

    private async Task ResetFilterAsync()
    {
        _filterForm = new TaskFormFilter
        {
            CreatedAtRange = new DateTimeRange(),
            Status = "completed"
        };

        AccordionFilterState.SetSpv(null);

        if (_grid is not null)
            await _grid.RefreshDataAsync();
    }

    private async Task SetLast3Days()
    {
        DateTimeOffset today = DateTimeOffset.UtcNow.JakartaToday();

        _filterForm.CreatedAtRange = new DateTimeRange
        {
            StartDate = today.AddDays(-2).DateTime,
            EndDate = today.DateTime
        };

        if (_grid is not null)
            await _grid.RefreshDataAsync();
    }

    private async Task SetThisWeek()
    {
        DateTimeOffset today = DateTimeOffset.UtcNow.JakartaToday();
        int weekOffset = (7 + (today.DayOfWeek - DayOfWeek.Monday)) % 7;

        DateTime startOfWeek = today.AddDays(-weekOffset).DateTime;
        DateTime endOfWeek = startOfWeek.AddDays(6);

        _filterForm.CreatedAtRange = new DateTimeRange
        {
            StartDate = startOfWeek,
            EndDate = endOfWeek
        };

        if (_grid is not null)
            await _grid.RefreshDataAsync();
    }

    private async Task SetLast30Days()
    {
        DateTimeOffset today = DateTimeOffset.UtcNow.JakartaToday();

        _filterForm.CreatedAtRange = new DateTimeRange
        {
            StartDate = today.AddDays(-29).DateTime,
            EndDate = today.DateTime
        };

        if (_grid is not null)
            await _grid.RefreshDataAsync();
    }

    public async Task ReloadGridAsync()
    {
        if (_grid is not null)
            await _grid.RefreshDataAsync();
    }
}