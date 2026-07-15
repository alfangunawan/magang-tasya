namespace Persada.Pmo.ManagedService.WebApp.Services;

public class ManageTaskStateService
{
    public event Func<Task>? OnTaskUpdated;

    public async Task NotifyTaskUpdated()
    {
        if (OnTaskUpdated is not null)
            await OnTaskUpdated.Invoke();
    }
}
