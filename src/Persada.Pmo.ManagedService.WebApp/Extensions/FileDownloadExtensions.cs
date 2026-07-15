using Microsoft.JSInterop;

namespace Persada.Pmo.ManagedService.WebApp.Extensions;

public static class FileDownloadExtensions
{
    public static async Task DownloadExcelAsync(
        this IJSRuntime js,
        byte[] bytes,
        string fileName)
    {
        string base64 = Convert.ToBase64String(bytes);

        await js.InvokeVoidAsync(
            "downloadFileFromBytes",
            fileName,
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            base64
        );
    }

    public static async Task DownloadPdfAsync(
        this IJSRuntime js,
        byte[] bytes,
        string fileName)
    {
        string base64 = Convert.ToBase64String(bytes);

        await js.InvokeVoidAsync(
            "downloadFileFromBytes",
            fileName,
            "application/pdf",
            base64
        );
    }
}