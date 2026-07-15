using Microsoft.Extensions.Configuration;
using QRCoder;

namespace Persada.Pmo.ManagedService.Core.Services;

public sealed class QRCodeService
{
    private readonly IConfiguration _configuration = default!;

    public QRCodeService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public string GeneratePermitQRCode(string content)
    {
        using QRCodeGenerator qrGenerator = new QRCodeGenerator();
        using QRCodeData qrCodeData = qrGenerator.CreateQrCode(content, QRCodeGenerator.ECCLevel.Q);
        using PngByteQRCode qrCode = new PngByteQRCode(qrCodeData);

        byte[] qrCodeImage = qrCode.GetGraphic(20);

        return $"data:image/png;base64,{Convert.ToBase64String(qrCodeImage)}";
    }

    public string GeneratePermitQRCode(Guid permitId)
    {
        string url = _configuration["AppUrl:PermitInspect"]!.TrimEnd('/');
        string content = $"{url}/{permitId}";

        using QRCodeGenerator qrGenerator = new QRCodeGenerator();
        using QRCodeData qrCodeData = qrGenerator.CreateQrCode(content, QRCodeGenerator.ECCLevel.Q);
        using PngByteQRCode qrCode = new PngByteQRCode(qrCodeData);

        byte[] qrCodeImage = qrCode.GetGraphic(20);

        return $"data:image/png;base64,{Convert.ToBase64String(qrCodeImage)}";
    }

    public byte[] GeneratePermitQRCodeBytes(Guid permitId)
    {
        string url = _configuration["AppUrl:PermitInspect"]!.TrimEnd('/');
        string content = $"{url}/{permitId}";

        using QRCodeGenerator qrGenerator = new QRCodeGenerator();
        using QRCodeData qrCodeData = qrGenerator.CreateQrCode(content, QRCodeGenerator.ECCLevel.Q);
        using PngByteQRCode qrCode = new PngByteQRCode(qrCodeData);

        return qrCode.GetGraphic(20);
    }
}