using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Forms;
using AliasTopan.EitherPattern;
using Havit.Blazor.Components.Web;
using Havit.Blazor.Components.Web.Bootstrap;
using Persada.Pmo.ManagedService.Core.Extensions;
using Persada.Pmo.ManagedService.Core.Handlers;
using Persada.Pmo.ManagedService.Core.Models.Dtos;
using Persada.Pmo.ManagedService.Core.Models.Entities;
using Persada.Pmo.ManagedService.Core.Models.Errors;
using Persada.Pmo.ManagedService.Core.Models.Filters;
using Persada.Pmo.ManagedService.Core.Services;
using Persada.Pmo.ManagedService.WebApp.Models.Forms;
using Persada.Pmo.ManagedService.WebApp.Models.Forms.Filter;

namespace Persada.Pmo.ManagedService.WebApp.Components.Pages.PreventiveMaintenance.TabPanels;

public partial class CreatePmTaskTabPanel : ComponentBase
{
    [Parameter]
    public EventCallback OnTaskCreated { get; set; }

    [Inject] ILogger<CreatePmTaskTabPanel> Logger { get; set; } = default!;
    [Inject] IHxMessengerService Messenger { get; set; } = default!;
    [Inject] AuthenticationStateProvider AuthStateProvider { get; set; } = default!;
    [Inject] SiteHandler SiteService { get; set; } = default!;
    [Inject] TaskHandler TaskService { get; set; } = default!;

    private Guid _userId = Guid.Empty;

    private CreatePmTaskForm _createPmTaskForm = default!;
    private EditContext _editContext = default!;

    private IReadOnlyList<SiteSnippetDto> _siteSnippets = [];
    private SiteFilterForm _siteFilter = new SiteFilterForm();
    private SiteDetailDto? _selectedSite = default;

    private IReadOnlyList<SiteMemberDto> _fms = [];
    private IReadOnlyList<SiteMemberDto> _spvs = [];

    protected override async Task OnInitializedAsync()
    {
        AuthenticationState authState = await AuthStateProvider.GetAuthenticationStateAsync();
        string? sub = authState.User.FindFirst("sub")?.Value;

        if (Guid.TryParse(sub, out Guid parsed))
            _userId = parsed;

        ResetForm();

        await GetSiteOptions();
        await GetFmOptionsAsync();
        await GetSpvsOptionsAsync();
    }

    private async Task GetSiteOptions()
    {
        Either<IError, IReadOnlyList<SiteSnippetDto>> result = await SiteService.GetSiteSnippetsAsync();

        result.Match(
            onSuccess: siteIds => { _siteSnippets = siteIds; },
            onError: _ => { });
    }

    private async Task GetFmOptionsAsync()
    {
        SiteMemberFilter filter = new SiteMemberFilter(new string[]
        {
            "supervisor",
            "technician"
        });

        Either<IError, IReadOnlyList<SiteMemberDto>> result = await SiteService.GetSiteMembersAsync(filter);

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

        Either<IError, IReadOnlyList<SiteMemberDto>> result = await SiteService.GetSiteMembersAsync(filter);

        result.Match(
            onSuccess: spvs => { _spvs = spvs; },
            onError: _ => { });
    }


    private Task<SearchBoxDataProviderResult<SiteSnippetDto>> SitesProviderResults(
        SearchBoxDataProviderRequest request)
    {
        List<SiteSnippetDto> filtered = _siteSnippets
            .Where(site =>
                site.SiteId.Contains(
                    request.UserInput,
                    StringComparison.OrdinalIgnoreCase))
            .ToList();

        return Task.FromResult(
            new SearchBoxDataProviderResult<SiteSnippetDto>
            {
                Data = filtered
            });
    }

    private Task<SearchBoxDataProviderResult<SiteMemberDto>> FmsProviderResults(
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

	private void OnSiteQueryTriggered(string text)
    {
        _siteFilter.SiteId = text;
    }

	private async Task OnFmSelectedAsync(SiteMemberDto fm)
    {
        if (fm.Id is null)
            return;

        Guid id = fm.Id.Value;
        string name = fm.FullName;

        _createPmTaskForm.AssignedTo[id] = name;
    }

	private async Task OnSpvSelectedAsync(SiteMemberDto spv)
    {
        if (spv.Id is null)
            return;

        Guid id = spv.Id.Value;
        string name = spv.FullName;

        _createPmTaskForm.DelegatedSpvTo[id] = name;
    }

	private async Task OnSiteSelectedAsync(SiteSnippetDto site)
    {
        ResetForm();

        _siteFilter.SiteId = site.SiteId;

        SiteFilter filter = new SiteFilter(
            SiteId: _siteFilter.SiteId,
            SiteName: _siteFilter.SiteName,
            SiteCategory: _siteFilter.SiteCategory,
            SiteType: _siteFilter.SiteType,
            SiteStatus: _siteFilter.SiteStatus,
            ClusterId: _siteFilter.ClusterId,
            Region: _siteFilter.Region);

        Either<IError, SiteDetailDto> result = await SiteService
            .GetSiteDetailAsync(filter);

        result.Match(
            onSuccess: siteDetail =>
            {
                _selectedSite = siteDetail;
                _createPmTaskForm.SiteId = _siteFilter.SiteId;

                // add assign to
                if(_selectedSite.Fm1Name is not null)
                    _createPmTaskForm.AssignedTo[_selectedSite.Fm1Id] = _selectedSite.Fm1Name;

                if(_selectedSite.Fm2Name is not null)
                    _createPmTaskForm.AssignedTo[_selectedSite.Fm2Id] = _selectedSite.Fm2Name;

                // add delegate spv
                if (_selectedSite.SpvName is not null)
                    _createPmTaskForm.DelegatedSpvTo[_selectedSite.SpvId] = _selectedSite.SpvName;
            },
            onError: error =>
            {
                Logger.LogError($"{error.Detail}");
            });
    }

    private string GetSiteSubtitle(SiteSnippetDto site) => $"{site.SiteCategory} - {site.SiteName}";

	private CalendarDateCustomizationResult GetDueDateConstraint(CalendarDateCustomizationRequest request)
	{
		if (request.Date < DateTimeOffset.UtcNow.JakartaToday().DateTime)
		{
			return new CalendarDateCustomizationResult()
			{
				Enabled = false,
				CssClass = "text-muted"
			};
		}
		return null!;
	}

    private async Task CreateTaskAsync()
    {
        if (_createPmTaskForm.AssignedTo.Count == 0)
            return;

        if (_createPmTaskForm.DelegatedSpvTo.Count == 0)
            return;

        PolymorphicTask task = new PolymorphicTask
        {
            TaskType = _createPmTaskForm.TaskType,
            SiteId = _createPmTaskForm.SiteId,
            Title = _createPmTaskForm.Title,
            Description = _createPmTaskForm.Description,
            Priority = _createPmTaskForm.Priority,
            DueDate = DateOnly.FromDateTime(_createPmTaskForm.DueDate),
            SpecialInstructions = _createPmTaskForm.SpecialInstructions,
            AssignedBy = _userId,
            AssignedTo = _createPmTaskForm.GetAssignedTo(),
            DelegatedSpvTo = _createPmTaskForm.GetDelegatedSpvTo()
        };

        Either<IError, Success> result = await TaskService
            .AddPmTaskAsync(task);

        result.Match(
            onSuccess: async _ =>
            {
                ResetForm();

                Messenger.AddInformation(
                    title: "Task Created",
                    message: "The task has been successfully created.");

                await OnTaskCreated.InvokeAsync();
            },
            onError: _ =>
            {

            });
    }

    private void ResetForm()
    {
        _selectedSite = null;

        _createPmTaskForm = new CreatePmTaskForm();
        _editContext = new EditContext(_createPmTaskForm);
    }
}