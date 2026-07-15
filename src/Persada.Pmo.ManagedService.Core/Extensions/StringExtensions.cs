using System.Globalization;
using System.Text.RegularExpressions;

namespace Persada.Pmo.ManagedService.Core.Extensions;

public static class StringExtensions
{
    public static bool IsNotEmptyString(this string? value)
        => !string.IsNullOrWhiteSpace(value);

    public static bool IsEmptyString(this string? value)
        => string.IsNullOrWhiteSpace(value);

    public static string ToNameCase(this string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return value;

        return System.Globalization.CultureInfo.CurrentCulture.TextInfo
            .ToTitleCase(value.ToLower());
    }

    public static string ToTitleCase(this string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return string.Empty;

        string normalized = Regex.Replace(value, @"[-_\s]+", " ");

        return CultureInfo.InvariantCulture.TextInfo
            .ToTitleCase(normalized.ToLowerInvariant());
    }

    public static string RemoveCompanyPrefix(this string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return string.Empty;

        return Regex.Replace(
                value.Trim(),
                @"^(PT\.?\s+)",
                string.Empty,
                RegexOptions.IgnoreCase)
            .Trim();
    }
}