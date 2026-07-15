namespace Persada.Pmo.ManagedService.WebApp.Services;

public class AccordionFilterStateService
{
    public bool IsExpanded { get; private set; }
    public Guid? SpvId { get; private set; }

    public event Action? OnChange;

    public void Set(bool value)
    {
        IsExpanded = value;
        OnChange?.Invoke();
    }

    public void Toggle()
    {
        IsExpanded = !IsExpanded;
        OnChange?.Invoke();
    }

    public void SetSpv(Guid? spvId)
    {
        SpvId = spvId;
        Notify();
    }

    private void Notify() => OnChange?.Invoke();
}