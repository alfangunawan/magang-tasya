using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Net.Http.Headers;
using Microsoft.Extensions.Logging;
using AliasTopan.EitherPattern;
using ImageMagick;
using Minio;
using Minio.DataModel.Args;
using Persada.Pmo.ManagedService.Core.Models.Errors;
using Persada.Pmo.ManagedService.Core.Models.Dtos;
using Persada.Pmo.ManagedService.Core.Extensions;

namespace Persada.Pmo.ManagedService.Core.Services;

public sealed class ObjectStorageService
{
    private const int BoundaryLengthLimit = 512 * 1024;

    private readonly ILogger<ObjectStorageService> _logger;

    public ObjectStorageService(ILogger<ObjectStorageService> logger)
    {
        _logger = logger;
    }

    public async Task<Either<IError, ObjectMetadata>> UploadImageFileAsync(
        HttpRequest httpRequest,
        IMinioClient minioClient,
        string bucketName,
        string? prefixName,
        CancellationToken ct,
        bool onlyWebp = true)
    {
        string errorMessage;

        if (!IsMultipartContentType(httpRequest.ContentType))
        {
            errorMessage = $"UploadImageFileAsync: Invalid content type. ContentType={httpRequest.ContentType}";
            _logger.LogError(errorMessage);

            return Either<IError, ObjectMetadata>.Error(new MultipartContentTypeError(errorMessage));
        }

        string boundary;

        try
        {
            boundary = GetBoundary(
                MediaTypeHeaderValue.Parse(httpRequest.ContentType!),
                BoundaryLengthLimit);
        }
        catch (Exception ex)
        {
            errorMessage = $"UploadImageFileAsync: Failed to parse multipart boundary. {ex.Message}";
            _logger.LogError(errorMessage);

            return Either<IError, ObjectMetadata>.Error(new BadRequestError(errorMessage));
        }

        var reader = new MultipartReader(boundary, httpRequest.Body);
        MultipartSection? section;

        try
        {
            section = await reader.ReadNextSectionAsync(ct);
        }
        catch (Exception ex)
        {
            errorMessage = $"UploadImageFileAsync: Failed reading multipart section. {ex.Message}";
            _logger.LogError(errorMessage);

            return Either<IError, ObjectMetadata>.Error(new BadRequestError(errorMessage));
        }

        while (section != null)
        {
            if (ContentDispositionHeaderValue.TryParse(
                    section.ContentDisposition,
                    out ContentDispositionHeaderValue? contentDisposition) &&
                HasFileContentDisposition(contentDisposition))
            {
                string trustedFileName = Guid.CreateVersion7().ToString();

                string objectKey = prefixName.IsEmptyString()
                    ? trustedFileName
                    : $"{prefixName!.TrimEnd('/')}/{trustedFileName}";

                string imageFileExt = "webp";

                try
                {
                    using MemoryStream memoryStream = new MemoryStream();
                    await section.Body.CopyToAsync(memoryStream, ct);

                    memoryStream.Position = 0;

                    try
                    {
                        using MagickImage image = new MagickImage(memoryStream);

                        if (onlyWebp && image.Format != MagickFormat.WebP)
                        {
                            errorMessage = $"UploadImageFileAsync: Uploaded file is not WebP. DetectedFormat={image.Format}";
                            _logger.LogError(errorMessage);

                            return Either<IError, ObjectMetadata>.Error(new BadRequestError(errorMessage));
                        }
                        else
                        {
                            // derive extension from actual format
                            imageFileExt = image.Format switch
                            {
                                MagickFormat.WebP => "webp",
                                MagickFormat.Avif => "avif",
                                MagickFormat.Jpeg => "jpg",
                                MagickFormat.Png  => "png",
                                _ => string.Empty
                            };

                            if (imageFileExt.IsEmptyString())
                            {
                                errorMessage = $"UploadImageFileAsync: Unsupported image format: {image.Format}";
                                _logger.LogError(errorMessage);

                                return Either<IError, ObjectMetadata>.Error(new BadRequestError(errorMessage));
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        errorMessage = $"UploadImageFileAsync: Invalid image payload. {ex.Message}";
                        _logger.LogError(errorMessage);

                        return Either<IError, ObjectMetadata>.Error(new BadRequestError(errorMessage));
                    }

                    memoryStream.Position = 0;
                    bool exists;

                    try
                    {
                        BucketExistsArgs bucket = new BucketExistsArgs()
                            .WithBucket(bucketName);

                        exists = await minioClient.BucketExistsAsync(bucket);
                    }
                    catch (Exception ex)
                    {
                        errorMessage = $"UploadImageFileAsync: BucketExistsAsync failed. Bucket={bucketName}. {ex.Message}";
                        _logger.LogError(errorMessage);

                        return Either<IError, ObjectMetadata>.Error(new BadRequestError(errorMessage));
                    }

                    if (!exists)
                    {
                        try
                        {
                            await minioClient.MakeBucketAsync(
                                new MakeBucketArgs().WithBucket(bucketName));
                        }
                        catch (Exception ex)
                        {
                            errorMessage = $"UploadImageFileAsync: MakeBucketAsync failed. Bucket={bucketName}. {ex.Message}";
                            _logger.LogError(errorMessage);

                            return Either<IError, ObjectMetadata>.Error(new BadRequestError(errorMessage));
                        }
                    }

                    try
                    {
                        await minioClient.PutObjectAsync(new PutObjectArgs()
                            .WithHeaders(new Dictionary<string, string>
                            {
                                { "x-amz-acl", "public-read" }
                            })
                            .WithBucket(bucketName)
                            .WithObject($"{objectKey}.{imageFileExt}")
                            .WithStreamData(memoryStream)
                            .WithObjectSize(memoryStream.Length)
                            .WithContentType($"image/{imageFileExt}"));
                    }
                    catch (Exception ex)
                    {
                        errorMessage = $"UploadImageFileAsync: PutObjectAsync failed. Bucket={bucketName}, Object={objectKey}. {ex.Message}";
                        _logger.LogError(errorMessage);

                        return Either<IError, ObjectMetadata>.Error(new BadRequestError(errorMessage));
                    }

                    ObjectMetadata objectMetadata = new ObjectMetadata(
                        bucketName: bucketName,
                        fileName: $"{objectKey}.{imageFileExt}",
                        fileSize: memoryStream.Length,
                        contentType: $"image/{imageFileExt}",
                        uploadedAt: DateTimeOffset.UtcNow);

                    return Either<IError, ObjectMetadata>.Success(objectMetadata);
                }
                catch (Exception ex)
                {
                    errorMessage = $"UploadImageFileAsync: Unexpected error during file processing. {ex.Message}";
                    _logger.LogError(errorMessage);

                    return Either<IError, ObjectMetadata>.Error(new BadRequestError(errorMessage));
                }
            }

            try
            {
                section = await reader.ReadNextSectionAsync(ct);
            }
            catch (Exception ex)
            {
                errorMessage = $"UploadImageFileAsync: Failed reading next multipart section. {ex.Message}";
                _logger.LogError(errorMessage);

                return Either<IError, ObjectMetadata>.Error(new BadRequestError(errorMessage));
            }
        }

        errorMessage = $"UploadImageFileAsync: No valid file section found in multipart request.";
        _logger.LogError(errorMessage);

        return Either<IError, ObjectMetadata>.Error(new BadRequestError(errorMessage));
    }

    private static string GetBoundary(MediaTypeHeaderValue contentType, int lengthLimit)
    {
        string? boundary = HeaderUtilities.RemoveQuotes(contentType.Boundary).Value;

        if (string.IsNullOrWhiteSpace(boundary))
            throw new InvalidDataException("Missing content-type boundary.");

        if (boundary.Length > lengthLimit)
            throw new InvalidDataException(
                $"Multipart boundary length limit {lengthLimit} exceeded.");

        return boundary;
    }

    private static bool IsMultipartContentType(string? contentType)
    {
        return !string.IsNullOrEmpty(contentType)
            && contentType.Contains("multipart/", StringComparison.OrdinalIgnoreCase);
    }

    private static bool HasFileContentDisposition(ContentDispositionHeaderValue contentDisposition)
    {
        return contentDisposition != null
            && contentDisposition.DispositionType.Equals("form-data")
            && (!string.IsNullOrEmpty(contentDisposition.FileName.Value)
                || !string.IsNullOrEmpty(contentDisposition.FileNameStar.Value));
    }
}