using AliasTopan.EitherPattern;
using Havit.Blazor.Components.Web;
using Havit.Blazor.Components.Web.Bootstrap;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Forms;
using Persada.Pmo.ManagedService.Core.Extensions;
using Persada.Pmo.ManagedService.Core.Handlers;
using Persada.Pmo.ManagedService.Core.Models.Dtos;
using Persada.Pmo.ManagedService.Core.Models.Entities;
using Persada.Pmo.ManagedService.Core.Models.Errors;
using Persada.Pmo.ManagedService.Core.Models.Filters;
using Persada.Pmo.ManagedService.Core.Services;
using Persada.Pmo.ManagedService.WebApp.Models.Forms;
using Persada.Pmo.ManagedService.WebApp.Models.Forms.Filter;

namespace Persada.Pmo.ManagedService.WebApp.Components.Pages.AuditIspAcquisition.TabPanels;

public partial class CreateAuditTaskTabPanel : ComponentBase
{
    [Inject] AuthenticationStateProvider AuthStateProvider { get; set; } = default!;
    [Inject] IHxMessengerService Messenger { get; set; } = default!;
    [Inject] UserAccountHandler UserAccountHandler { get; set; } = default!;
    [Inject] TaskHandler TaskHandler { get; set; } = default!;
    [Inject] IspAcquisitionHandler IspAcquisitionHandler { get; set; } = default!;

    private IReadOnlyList<UserDto> _auditors = [];

    private IReadOnlyList<IspAcquisition> _ispAcquisitions = [];
    private IspAcquisition? _selectedIspAcquisition;
    private IReadOnlyList<IspAcquisitionArea> _ispAreas = [];
    private IspAcquisitionArea? _selectedIspArea;

    private Guid _userId = Guid.Empty;

    private CreateAuditTaskForm _createAuditTaskForm = default!;
    private EditContext _editContext = default!;

    private string[] _taskTypeOptions =
    [
        "audit_isp_acquisition"
    ];

    private string[] _taskPriorityOptions =
    [
        "low",
        "medium",
        "high",
        "critical"
    ];

    protected override async Task OnInitializedAsync()
    {
        AuthenticationState authState = await AuthStateProvider.GetAuthenticationStateAsync();
        string? sub = authState.User.FindFirst("sub")?.Value;

        if (Guid.TryParse(sub, out Guid parsed))
            _userId = parsed;

        ResetForm();

        await GetAuditorOptionsAsync();

        Either<IError, IReadOnlyList<IspAcquisition>> result = await IspAcquisitionHandler
            .GetIspAcquisitionsAsync();

        result.Match(
            onSuccess: ispAcquisitions =>
            {
                _ispAcquisitions = ispAcquisitions;
            },
            onError: _ =>
            {

            });
    }

    private async Task CreateAuditTaskAsync()
    {
        PolymorphicTask task = new PolymorphicTask
        {
            TaskType = _createAuditTaskForm.TaskType,
            IspAcquisitionAreaId = _createAuditTaskForm.IspAcquisitionAreaId,
            Title = _createAuditTaskForm.Title,
            Description = _createAuditTaskForm.Description,
            Priority = _createAuditTaskForm.Priority,
            DueDate = DateOnly.FromDateTime(_createAuditTaskForm.DueDate),
            SpecialInstructions = _createAuditTaskForm.SpecialInstructions,
            AssignedBy = _userId,
            AssignedTo = _createAuditTaskForm.GetAssignedTo(),
        };

        Either<IError, Success> result = await TaskHandler
            .AddAuditTaskAsync(task);

        result.Match(
            onSuccess: async _ =>
            {
                Messenger.AddInformation("Success", "Task has been created");

                if (_modalConfirmation is not null)
                    await _modalConfirmation.HideAsync();

                ResetForm();
            },
            onError: _ =>
            {
                Messenger.AddError("Failed", "Task fail created");
            });
    }

    private Task<SearchBoxDataProviderResult<IspAcquisition>> IspAcquisitionsProviderResults(
        SearchBoxDataProviderRequest request)
    {
        IEnumerable<IspAcquisition> query = _ispAcquisitions;

        if (!string.IsNullOrWhiteSpace(request.UserInput))
        {
            query = query.Where(isp =>
                isp.IspName.Contains(
                    request.UserInput,
                    StringComparison.OrdinalIgnoreCase));
        }

        var result = query.Take(10).ToList();

        return Task.FromResult(
            new SearchBoxDataProviderResult<IspAcquisition>
            {
                Data = result
            });
    }

    private async Task OnIspAcquisitionSelectedAsync(IspAcquisition ispAcquisition)
    {
        _selectedIspAcquisition = ispAcquisition;
        _createAuditTaskForm.IspAcquisitionAreaId = _selectedIspAcquisition.Id;

        Either<IError, IReadOnlyList<IspAcquisitionArea>> result = await IspAcquisitionHandler
            .GetIspAcquisitionAreasAsync(_selectedIspAcquisition.Id);

        result.Match(
            onSuccess: ispAreas =>
            {
                _ispAreas = ispAreas;
            },
            onError: _ =>
            {

            });
    }

    private Task<SearchBoxDataProviderResult<IspAcquisitionArea>> IspAreasProviderResults(
        SearchBoxDataProviderRequest request)
    {
        IEnumerable<IspAcquisitionArea> query = _ispAreas;

        if (!string.IsNullOrWhiteSpace(request.UserInput))
        {
            query = query.Where(isp =>
                isp.Name.Contains(
                    request.UserInput,
                    StringComparison.OrdinalIgnoreCase));
        }

        var result = query.Take(10).ToList();

        return Task.FromResult(
            new SearchBoxDataProviderResult<IspAcquisitionArea>
            {
                Data = result
            });
    }

    private async Task OnIspAreaSelectedAsync(IspAcquisitionArea ispArea)
    {
        _selectedIspArea = ispArea;
        _createAuditTaskForm.IspAcquisitionAreaId = _selectedIspArea.Id;
    }

    private void ResetForm()
    {
        _selectedIspAcquisition = null;
        _selectedIspArea = null;

        _createAuditTaskForm = new CreateAuditTaskForm();
        _editContext = new EditContext(_createAuditTaskForm);

        Guid assignTo = Guid.Parse("019cf00b-a9d3-72a1-a6e5-792ddaec905e");
        _createAuditTaskForm.AssignedTo[assignTo] = "Audit Team";
    }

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

    private async Task GetAuditorOptionsAsync()
    {
        UserFilterForm filterForm = new UserFilterForm
        {
            Name = null,
            Email = null,
            AccessGroupsAll = [],
            Roles = new List<string> {
                "supervisor",
                "technician"},
            Status = null
        };

        UserFilter filter = filterForm.GetFilter();

        Either<IError, IReadOnlyList<UserDto>> result = await UserAccountHandler
            .GetUsersAsync(filter);

        result.Match(
            onSuccess: auditor => { _auditors = auditor; },
            onError: _ => { });
    }

    private Task<SearchBoxDataProviderResult<UserDto>> AuditorProviderResults(
        SearchBoxDataProviderRequest request)
    {
        IEnumerable<UserDto> query = _auditors;

        if (!string.IsNullOrWhiteSpace(request.UserInput))
        {
            query = query.Where(auditor =>
                auditor.FullName.Contains(
                    request.UserInput,
                    StringComparison.OrdinalIgnoreCase));
        }

        var result = query.Take(10).ToList();

        return Task.FromResult(
            new SearchBoxDataProviderResult<UserDto>
            {
                Data = result
            });
    }

    private async Task OnAuditorSelectedAsync(UserDto auditor)
    {
        Guid id = auditor.Id;
        string name = auditor.FullName;

        _createAuditTaskForm.AssignedTo[id] = name;
    }
}