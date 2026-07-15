namespace Persada.Pmo.ManagedService.Core.Models.Errors;

public sealed class BadRequestError : IError
{
    public int Code => ErrorCode.BadRequest;
    public string Title => "Bad Request";
    public string Detail { get; init; }

    public BadRequestError(string detail = "")
    {
        Detail = detail;
    }
}