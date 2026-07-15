namespace Persada.Pmo.ManagedService.Core.Models.Errors;

public sealed class AuthenticationError : IError
{
    public int Code => ErrorCode.Unauthorized;
    public string Title => "Authentication Error";
    public string Detail { get; init; }

    public AuthenticationError(string detail = "")
    {
        Detail = detail;
    }
}