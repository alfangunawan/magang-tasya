using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Minio;
using Npgsql;
using Persada.Pmo.ManagedService.Core.Handlers;
using Persada.Pmo.ManagedService.Core.Options;
using Persada.Pmo.ManagedService.Core.Repositories;
using Persada.Pmo.ManagedService.Core.Repositories.TypeHandlers;
using Persada.Pmo.ManagedService.Core.Services;
using Persada.Pmo.ManagedService.Core.Services.Client;

namespace Persada.Pmo.ManagedService.Core;

public static class ConfigureService
{
    public static IServiceCollection AddCoreServices(this IServiceCollection services)
    {
        services.AddSingleton<CryptographyService>();
        services.AddSingleton<CsvParseService>();
        services.AddSingleton<ReportService>();
        services.AddSingleton<PermitDocumentPdfService>();
        services.AddSingleton<QRCodeService>();
        services.AddSingleton<AuditIspAcquisitionReportService>();
        services.AddSingleton<PreventiveMaintenanceXlsxReportService>();
        services.AddSingleton<PreventiveMaintenancePdfReportService>();
        services.AddHttpClient<PreventiveMaintenancePdfReportService>(client =>
        {
            client.Timeout = TimeSpan.FromSeconds(30);
        });

        services.AddScoped<UserAccountHandler>();
        services.AddScoped<SiteHandler>();
        services.AddScoped<SiteSmartLockTokenCheckoutHandler>();
        services.AddScoped<SiteKeyCheckoutHandler>();
        services.AddScoped<SitePermitHandler>();
        services.AddScoped<TaskHandler>();
        services.AddScoped<PreventiveMaintenanceHandler>();
        services.AddScoped<IspAcquisitionHandler>();
        services.AddScoped<LastMileHandler>();

        return services;
    }

    public static IServiceCollection AddDapper(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        Dapper.DefaultTypeMap.MatchNamesWithUnderscores = true;
        Dapper.SqlMapper.AddTypeHandler(new PointTypeHandler());
        Dapper.SqlMapper.AddTypeHandler(new DateOnlyTypeHandler());
        Dapper.SqlMapper.AddTypeHandler(new JsonElementTypeHandler());

        string connection = configuration.GetConnectionString("Postgres")
            ?? throw new InvalidOperationException("Missing `Postgres` connection string.");

        NpgsqlDataSourceBuilder dataSourceBuilder = new NpgsqlDataSourceBuilder(connection);
        dataSourceBuilder.UseNetTopologySuite();

        NpgsqlDataSource dataSource = dataSourceBuilder.Build();
        services.AddSingleton<NpgsqlDataSource>(dataSource);

        return services;
    }

    public static IServiceCollection AddRepository(this IServiceCollection services)
    {
        services.AddScoped<Repository>();

        return services;
    }

    public static IServiceCollection AddMediaPipeline(this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<S3Options>(configuration.GetSection("S3"));

        S3Options s3Options = configuration
            .GetSection("S3")
            .Get<S3Options>() ?? new S3Options();

        services.AddSingleton(s3Options);

        services.AddSingleton<ManagedServiceMinioClient>();
        services.AddSingleton<IspAcquisitionMinioClient>();
        services.AddSingleton<FtthMinioClient>();

        services.AddSingleton<ImageProcessingService>();
        services.AddSingleton<ObjectStorageService>();

        return services;
    }
}