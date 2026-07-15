namespace Persada.Pmo.ManagedService.Core.Models.Errors;

public interface IError
{
    int Code { get; }
    string Title { get; }
    string Detail { get; }
}