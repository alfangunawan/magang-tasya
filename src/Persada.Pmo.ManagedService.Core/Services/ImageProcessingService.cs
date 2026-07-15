using ImageMagick;

namespace Persada.Pmo.ManagedService.Core.Services;

public sealed class ImageProcessingService
{
    public Stream ConvertToAvif(Stream inputStream)
    {
        inputStream.Position = 0;

        using var image = new MagickImage(inputStream);

        // Normalize color space explicitly to avoid P3 → wrong rendering
        image.ColorSpace = ColorSpace.sRGB;

        // Remove metadata but keep color handling correct
        image.RemoveProfile("exif");

        // Improve gradient handling (AVIF supports 10-bit)
        image.Depth = 10;

        // Configure AVIF
        image.Format = MagickFormat.Avif;

        // Balanced for JPEG → AVIF pipeline
        image.Settings.SetDefine(MagickFormat.Avif, "quality", "60");
        image.Settings.SetDefine(MagickFormat.Avif, "speed", "4");

        var outputStream = new MemoryStream();
        image.Write(outputStream);
        outputStream.Position = 0;

        return outputStream;
    }
}