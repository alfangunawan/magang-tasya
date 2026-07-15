using System.Runtime.InteropServices;

namespace Persada.Pmo.ManagedService.Core.Extensions;

public static class DateTimeOffsetExtensions
{
    private static readonly TimeZoneInfo JakartaTimeZone = ResolveJakartaTimeZone();

    private static TimeZoneInfo ResolveJakartaTimeZone()
    {
        if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            return TimeZoneInfo.FindSystemTimeZoneById("SE Asia Standard Time");

        return TimeZoneInfo.FindSystemTimeZoneById("Asia/Jakarta");
    }

    public static DateTimeOffset ToJakartaTime(this DateTimeOffset value)
    {
        return TimeZoneInfo.ConvertTime(value, JakartaTimeZone);
    }

    public static string ToJakartaTimeFormatted(this DateTimeOffset value, string format = "")
    {
        return string.IsNullOrWhiteSpace(format)
            ? TimeZoneInfo.ConvertTime(value, JakartaTimeZone).ToString("dd MMM yyyy HH:mm")
            : TimeZoneInfo.ConvertTime(value, JakartaTimeZone).ToString(format);
    }

    public static DateTimeOffset JakartaToday(this DateTimeOffset utcNow)
    {
        DateTimeOffset jakartaTime = utcNow.ToJakartaTime();

        return new DateTimeOffset(jakartaTime.Date, jakartaTime.Offset);
    }
}