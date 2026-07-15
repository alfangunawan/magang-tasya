namespace Persada.Pmo.ManagedService.Core.Models.Errors;

public sealed class InternalServerError : IError
{
    public int Code => ErrorCode.InternalServerError;
    public string Title => "Internal Server Error";
    public string Detail { get; init; }

    public InternalServerError(string detail = "")
    {
        Detail = detail;
    }
}