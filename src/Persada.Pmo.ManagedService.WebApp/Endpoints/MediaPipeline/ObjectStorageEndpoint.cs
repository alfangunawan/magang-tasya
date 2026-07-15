using AliasTopan.EitherPattern;
using Microsoft.AspNetCore.Mvc;
using Persada.Pmo.ManagedService.Core.Models.Dtos;
using Persada.Pmo.ManagedService.Core.Models.Errors;
using Persada.Pmo.ManagedService.Core.Options;
using Persada.Pmo.ManagedService.Core.Services;
using Persada.Pmo.ManagedService.Core.Services.Client;
using Persada.Pmo.ManagedService.WebApp.Contracts.ObjectStorage;
using Persada.Pmo.ManagedService.WebApp.Interfaces;

namespace Persada.Pmo.ManagedService.WebApp.Endpoints.MediaPipeline;

public sealed class ObjectStorageEndpoint : IEndpointDefinition
{
    public void DefineEndpoints(WebApplication app)
    {
        app.MapPost(ApiEndpoints.MediaPipeline.UploadStreamedManagedService, UploadStreamedManagedServiceAsync);
        app.MapPost(ApiEndpoints.MediaPipeline.UploadStreamedIspAcquisition, UploadStreamedIspAcquisitionAsync);
        app.MapPost(ApiEndpoints.MediaPipeline.UploadStreamedLastMile, UploadStreamedLastMileAsync);
        app.MapPost(ApiEndpoints.MediaPipeline.UploadStreamedSmartLockTokenCheckout, UploadStreamedSmartLockTokenCheckoutAsync);
        app.MapPost(ApiEndpoints.MediaPipeline.UploadStreamedKeyCheckout, UploadStreamedKeyCheckoutAsync);
        app.MapPost(ApiEndpoints.MediaPipeline.UploadStreamedPermit, UploadStreamedPermitAsync);
    
        RouteGroupBuilder v2 = app.MapGroup("")
            .RequireAuthorization("ApiKey");

        v2.MapPost(ApiEndpoints.MediaPipelineV2.UploadStreamedManagedService, UploadStreamedManagedServiceAsync);
        v2.MapPost(ApiEndpoints.MediaPipelineV2.UploadStreamedIspAcquisition, UploadStreamedIspAcquisitionAsync);
        v2.MapPost(ApiEndpoints.MediaPipelineV2.UploadStreamedLastMile, UploadStreamedLastMileAsync);
        v2.MapPost(ApiEndpoints.MediaPipelineV2.UploadStreamedSmartLockTokenCheckout, UploadStreamedSmartLockTokenCheckoutAsync);
        v2.MapPost(ApiEndpoints.MediaPipelineV2.UploadStreamedKeyCheckout, UploadStreamedKeyCheckoutAsync);
        v2.MapPost(ApiEndpoints.MediaPipelineV2.UploadStreamedPermit, UploadStreamedPermitAsync);
    }

    internal async Task<IResult> UploadStreamedIspAcquisitionAsync(
        [FromServices] ObjectStorageService ObjectStorage,
        [FromServices] S3Options s3Options,
        [FromServices] IspAcquisitionMinioClient minioClient,
        HttpContext httpContext,
        CancellationToken cancellationToken)
    {
        HttpRequest request = httpContext.Request;

        string bucketName = s3Options.IspAcquisition.Bucket;

        Either<IError, ObjectMetadata> result = await ObjectStorage
            .UploadImageFileAsync(
                request,
                minioClient.Client,
                bucketName,
                prefixName: null,
                cancellationToken);

        return result.Match(
            onSuccess: metadata =>
            {
                var response = new ObjectMetadataResponse(
                    BucketName: metadata.BucketName,
                    FileName: metadata.FileName,
                    FileSize: metadata.FileSize,
                    ContentType: metadata.ContentType,
                    UploadedAt: metadata.UploadedAt);

                return Results.Ok(response);
            },
            onError: error =>
            {
                return Results.BadRequest(error);
            }
        );
    }

    internal async Task<IResult> UploadStreamedManagedServiceAsync(
        [FromServices] ObjectStorageService ObjectStorage,
        [FromServices] S3Options s3Options,
        [FromServices] ManagedServiceMinioClient minioClient,
        HttpContext httpContext,
        CancellationToken cancellationToken)
    {
        HttpRequest request = httpContext.Request;

        string bucketName = s3Options.ManagedService.Bucket;

        Either<IError, ObjectMetadata> result = await ObjectStorage
            .UploadImageFileAsync(
                request,
                minioClient.Client,
                bucketName,
                prefixName: null,
                cancellationToken);

        return result.Match(
            onSuccess: metadata =>
            {
                var response = new ObjectMetadataResponse(
                    BucketName: metadata.BucketName,
                    FileName: metadata.FileName,
                    FileSize: metadata.FileSize,
                    ContentType: metadata.ContentType,
                    UploadedAt: metadata.UploadedAt);

                return Results.Ok(response);
            },
            onError: error =>
            {
                return Results.BadRequest(error);
            }
        );
    }

    internal async Task<IResult> UploadStreamedLastMileAsync(
        [FromServices] ObjectStorageService ObjectStorage,
        [FromServices] S3Options s3Options,
        [FromServices] FtthMinioClient minioClient,
        HttpContext httpContext,
        CancellationToken cancellationToken)
    {
        HttpRequest request = httpContext.Request;

        string bucketName = s3Options.ManagedService.Bucket;

        Either<IError, ObjectMetadata> result = await ObjectStorage
            .UploadImageFileAsync(
                request,
                minioClient.Client,
                bucketName,
                prefixName: "last-mile",
                cancellationToken);

        return result.Match(
            onSuccess: metadata =>
            {
                var response = new ObjectMetadataResponse(
                    BucketName: metadata.BucketName,
                    FileName: metadata.FileName,
                    FileSize: metadata.FileSize,
                    ContentType: metadata.ContentType,
                    UploadedAt: metadata.UploadedAt);

                return Results.Ok(response);
            },
            onError: error =>
            {
                return Results.BadRequest(error);
            }
        );
    }

    internal async Task<IResult> UploadStreamedSmartLockTokenCheckoutAsync(
        [FromServices] ObjectStorageService ObjectStorage,
        [FromServices] S3Options s3Options,
        [FromServices] ManagedServiceMinioClient minioClient,
        HttpContext httpContext,
        CancellationToken cancellationToken)
    {
        HttpRequest request = httpContext.Request;

        string bucketName = s3Options.ManagedService.Bucket;

        Either<IError, ObjectMetadata> result = await ObjectStorage
            .UploadImageFileAsync(
                request,
                minioClient.Client,
                bucketName,
                prefixName: "token-checkout",
                cancellationToken,
                onlyWebp: false);

        return result.Match(
            onSuccess: metadata =>
            {
                var response = new ObjectMetadataResponse(
                    BucketName: metadata.BucketName,
                    FileName: metadata.FileName,
                    FileSize: metadata.FileSize,
                    ContentType: metadata.ContentType,
                    UploadedAt: metadata.UploadedAt);

                return Results.Ok(response);
            },
            onError: error =>
            {
                return Results.BadRequest(error);
            }
        );
    }

    internal async Task<IResult> UploadStreamedKeyCheckoutAsync(
        [FromServices] ObjectStorageService ObjectStorage,
        [FromServices] S3Options s3Options,
        [FromServices] ManagedServiceMinioClient minioClient,
        HttpContext httpContext,
        CancellationToken cancellationToken)
    {
        HttpRequest request = httpContext.Request;

        string bucketName = s3Options.ManagedService.Bucket;

        Either<IError, ObjectMetadata> result = await ObjectStorage
            .UploadImageFileAsync(
                request,
                minioClient.Client,
                bucketName,
                prefixName: "key-checkout",
                cancellationToken,
                onlyWebp: false);

        return result.Match(
            onSuccess: metadata =>
            {
                var response = new ObjectMetadataResponse(
                    BucketName: metadata.BucketName,
                    FileName: metadata.FileName,
                    FileSize: metadata.FileSize,
                    ContentType: metadata.ContentType,
                    UploadedAt: metadata.UploadedAt);

                return Results.Ok(response);
            },
            onError: error =>
            {
                return Results.BadRequest(error);
            }
        );
    }

    internal async Task<IResult> UploadStreamedPermitAsync(
        [FromServices] ObjectStorageService ObjectStorage,
        [FromServices] S3Options s3Options,
        [FromServices] ManagedServiceMinioClient minioClient,
        HttpContext httpContext,
        CancellationToken cancellationToken)
    {
        HttpRequest request = httpContext.Request;

        string bucketName = s3Options.ManagedService.Bucket;

        Either<IError, ObjectMetadata> result = await ObjectStorage
            .UploadImageFileAsync(
                request,
                minioClient.Client,
                bucketName,
                prefixName: "permit",
                cancellationToken,
                onlyWebp: false);

        return result.Match(
            onSuccess: metadata =>
            {
                var response = new ObjectMetadataResponse(
                    BucketName: metadata.BucketName,
                    FileName: metadata.FileName,
                    FileSize: metadata.FileSize,
                    ContentType: metadata.ContentType,
                    UploadedAt: metadata.UploadedAt);

                return Results.Ok(response);
            },
            onError: error =>
            {
                return Results.BadRequest(error);
            }
        );
    }
}