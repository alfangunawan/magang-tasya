using AliasTopan.EitherPattern;
using Havit.Blazor.Components.Web;
using Havit.Blazor.Components.Web.Bootstrap;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Persada.Pmo.ManagedService.Core.Handlers;
using Persada.Pmo.ManagedService.Core.Models.Entities;
using Persada.Pmo.ManagedService.Core.Models.Errors;
using Persada.Pmo.ManagedService.WebApp.Models.Forms;

namespace Persada.Pmo.ManagedService.WebApp.Components.Pages.Permit.Components;

public partial class CreateApprovalLineViewer : ComponentBase
{
    [Parameter] public EventCallback OnCreatedNewApprovalLine { get; set; }
    [Parameter] public IReadOnlyList<UserAccount> UserAccountOptions { get; set; } = [];

    [Inject] ILogger<CreateApprovalLineViewer> Logger { get; init; } = default!;
    [Inject] IHxMessengerService HxMessenger { get; init; } = default!;
    [Inject] SitePermitHandler PermitHandler { get; init; } = default!;

    private EditContext _editContext = default!;
    private PermitApprovalSchemaForm _permitApprovalSchemaForm = new();

    protected override async Task OnInitializedAsync()
    {
        ResetForm();
        AddApproval();
    }

    private void ResetForm()
    {
        _permitApprovalSchemaForm = new PermitApprovalSchemaForm();
        _editContext = new EditContext(_permitApprovalSchemaForm);
    }

    private void SetApproval(int index, Guid? value)
        => _permitApprovalSchemaForm.SetApproval(index, value);

    private void AddApproval()
    {
        _permitApprovalSchemaForm.AddApproval();
        StateHasChanged();
    }

    private async Task CreateApprovalLineAsync()
    {
        if(_editContext is null || !_editContext.Validate())
            return;

        SitePermitApprovalSchema newSchema = _permitApprovalSchemaForm
            .CreateSitePermitApprovalSchema();

        Either<IError, Success> result = await PermitHandler
            .AddSitePermitApprovalSchemasAsync(newSchema);

        result.Match(
            onSuccess: async _ =>
            {
                await OnSuccessCreation();
            },
            onError: _ =>
            {
                HxMessenger.AddError("Failed", "New approval schema failed to add");
            }
        );
    }

    private async Task OnSuccessCreation()
    {
        HxMessenger.AddInformation("Success", "New approval schema successfully added");
        
        await CloseModalConfirmation();
        ResetForm();

        await OnCreatedNewApprovalLine.InvokeAsync();
    }
}