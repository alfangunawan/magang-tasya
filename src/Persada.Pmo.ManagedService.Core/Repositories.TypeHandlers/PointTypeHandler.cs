using Dapper;
using NetTopologySuite.Geometries;
using Npgsql;
using NpgsqlTypes;
using System.Data;

namespace Persada.Pmo.ManagedService.Core.Repositories.TypeHandlers;

public sealed class PointTypeHandler : SqlMapper.TypeHandler<Point>
{
    public override void SetValue(IDbDataParameter parameter, Point? value)
    {
        parameter.Value = value;
        if (parameter is NpgsqlParameter npgsqlParameter)
        {
            npgsqlParameter.NpgsqlDbType = NpgsqlDbType.Geography;
        }
    }

    public override Point Parse(object value)
    {
        return (Point)value;
    }
}