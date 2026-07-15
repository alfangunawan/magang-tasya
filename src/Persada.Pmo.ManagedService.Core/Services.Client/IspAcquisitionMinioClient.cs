using Microsoft.Extensions.Options;
using Minio;
using Persada.Pmo.ManagedService.Core.Options;

namespace Persada.Pmo.ManagedService.Core.Services.Client;

public sealed class IspAcquisitionMinioClient
{
    public IMinioClient Client { get; }

    public IspAcquisitionMinioClient(IOptions<S3Options> options)
    {
        S3BucketOptions option = options.Value.IspAcquisition!;

        Client = new MinioClient()
            .WithEndpoint(option.Endpoint!)
            .WithCredentials(option.AccessKey!, option.SecretKey!)
            .WithSSL()
            .Build();
    }
}