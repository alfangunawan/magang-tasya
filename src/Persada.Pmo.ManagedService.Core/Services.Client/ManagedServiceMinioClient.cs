using Microsoft.Extensions.Options;
using Minio;
using Persada.Pmo.ManagedService.Core.Options;

namespace Persada.Pmo.ManagedService.Core.Services.Client;

public sealed class ManagedServiceMinioClient
{
    public IMinioClient Client { get; }

    public ManagedServiceMinioClient(IOptions<S3Options> options)
    {
        S3BucketOptions option = options.Value.ManagedService!;

        Client = new MinioClient()
            .WithEndpoint(option.Endpoint!)
            .WithCredentials(option.AccessKey!, option.SecretKey!)
            .WithSSL()
            .Build();
    }
}