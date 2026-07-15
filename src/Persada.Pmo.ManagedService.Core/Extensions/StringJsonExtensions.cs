using System.Text.Json;

namespace Persada.Pmo.ManagedService.Core.Extensions;

public static class StringJsonExtensions
{
    public static JsonElement ToJsonElement(this string json)
    {
        using var doc = JsonDocument.Parse(json);
        return doc.RootElement.Clone(); // detach from document
    }
}