using System.Text.Json;

namespace Persada.Pmo.ManagedService.Core.Extensions;

public static class JsonElementExtensions
{
    public static bool IsEmptyJson(this JsonElement element)
    {
        return element.ValueKind switch
        {
            JsonValueKind.Undefined => true,
            JsonValueKind.Null => true,
            JsonValueKind.Object => !element.EnumerateObject().Any(),
            JsonValueKind.Array => !element.EnumerateArray().Any(),
            _ => false
        };
    }
}