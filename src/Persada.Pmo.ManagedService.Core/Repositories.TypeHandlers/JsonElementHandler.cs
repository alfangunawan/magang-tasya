using System.Data;
using System.Text.Json;
using Dapper;
using Npgsql;

namespace Persada.Pmo.ManagedService.Core.Repositories.TypeHandlers;

public sealed class JsonElementTypeHandler : SqlMapper.TypeHandler<JsonElement>
{
    public override JsonElement Parse(object value)
    {
        if (value is null || value is DBNull)
            return default;

        if (value is string json)
        {
            using var doc = JsonDocument.Parse(json);
            return doc.RootElement.Clone();
        }

        if (value is JsonDocument document)
            return document.RootElement.Clone();

        if (value is JsonElement element)
            return element;

        throw new DataException($"Cannot convert {value.GetType()} to JsonElement");
    }

    public override void SetValue(IDbDataParameter parameter, JsonElement value)
    {
        parameter.Value = value.GetRawText();

        if (parameter is NpgsqlParameter npgsqlParameter)
        {
            npgsqlParameter.NpgsqlDbType = NpgsqlTypes.NpgsqlDbType.Jsonb;
        }
    }
}