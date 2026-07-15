namespace Persada.Pmo.ManagedService.Core.Models.Errors;

public sealed class MultipartContentTypeError : IError
{
    public int Code => ErrorCode.BadRequest;
    public string Title => "Request is Not Multipart/Form-Data";
    public string Detail { get; init; }

    public MultipartContentTypeError(string detail = "")
    {
        Detail = detail;
    }
}