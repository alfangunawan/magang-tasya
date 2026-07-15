using System.Globalization;
using CsvHelper;
using CsvHelper.Configuration;
using Microsoft.Extensions.Logging;

namespace Persada.Pmo.ManagedService.Core.Services;

public sealed class CsvParseService
{
    private readonly ILogger<CsvParseService> _logger;

    public CsvParseService(ILogger<CsvParseService> logger)
    {
        _logger = logger;
    }

    public async Task<List<T>> ParseCsvAsync<T, TMap>(string filePath)
        where TMap : ClassMap<T>
    {
        if (!File.Exists(filePath))
        {
            _logger.LogInformation("CSV file not found: {path}", filePath);
            return [];
        }

        try
        {
            var config = new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                Delimiter = ";",
                HasHeaderRecord = true
            };

            using var reader = new StreamReader(filePath);
            using var csv = new CsvReader(reader, config);

            csv.Context.RegisterClassMap<TMap>();

            var records = csv.GetRecords<T>().ToList();

            _logger.LogInformation("CSV has: {count} records", records.Count);

            return records;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error reading CSV");
            return [];
        }
    }

    public async Task<List<T>> ParseCsvFromStreamAsync<T, TMap>(Stream stream)
        where TMap : ClassMap<T>
    {
        if (stream is null || !stream.CanRead)
        {
            _logger.LogError("CSV stream is null or not readable");
            return [];
        }

        try
        {
            var config = new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                Delimiter = ";",
                HasHeaderRecord = true
            };

            using var reader = new StreamReader(stream, leaveOpen: true);
            using var csv = new CsvReader(reader, config);

            csv.Context.RegisterClassMap<TMap>();

            List<T> records = [];

            await foreach (var record in csv.GetRecordsAsync<T>())
            {
                records.Add(record);
            }

            _logger.LogInformation("CSV has: {count} records", records.Count);

            return records;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error reading CSV");
            return [];
        }
    }
}