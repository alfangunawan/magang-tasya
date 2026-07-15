namespace Persada.Pmo.ManagedService.Core.Models.Errors;

public sealed class NotFoundError : IError
{
    public int Code => ErrorCode.NotFound;
    public string Title => "Not Found";
    public string Detail { get; init; }

    public NotFoundError(string detail = "")
    {
        Detail = detail;
    }
}