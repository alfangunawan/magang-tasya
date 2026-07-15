using System.Runtime.CompilerServices;

namespace Persada.Pmo.ManagedService.Core.Extensions;

public static class FormattableStringExtensions
{
    public static FormattableString AsWhereClauses(this IEnumerable<FormattableString> conditions, string separator)
    {
        List<FormattableString> list = conditions.ToList();

        if (list.Count == 0)
            return $"1=1";

        separator = $" {separator} ";

        List<string> formatParts = new List<string>();
        List<object?> allArgs = new List<object?>();
        int argIndexOffset = 0;

        foreach (FormattableString fs in list)
        {
            string format = fs.Format;

            // shift indexes: {0}, {1}, ... → {offset + index}
            string adjustedFormat = System.Text.RegularExpressions.Regex.Replace(
                format,
                @"\{(\d+)([^}]*)\}",
                match =>
                {
                    int index = int.Parse(match.Groups[1].Value);
                    return "{" + (index + argIndexOffset) + match.Groups[2].Value + "}";
                });

            formatParts.Add(adjustedFormat);
            allArgs.AddRange(fs.GetArguments());

            argIndexOffset += fs.ArgumentCount;
        }

        string finalFormat = string.Join(separator, formatParts);

        return FormattableStringFactory.Create(finalFormat, allArgs.ToArray());
    }
}