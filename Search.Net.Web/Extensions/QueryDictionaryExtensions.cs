using System.Globalization;

namespace Search.Net.Web.Extensions;

public static class QueryDictionaryExtensions
{
    public static Dictionary<string, string?> AddIfNotWhiteSpace(
        this Dictionary<string, string?> query,
        string key,
        string? value)
    {
        if (!string.IsNullOrWhiteSpace(value))
        {
            query[key] = value.Trim();
        }

        return query;
    }

    public static Dictionary<string, string?> AddIfHasValue<T>(
        this Dictionary<string, string?> query,
        string key,
        T? value)
        where T : struct, IFormattable
    {
        if (value.HasValue)
        {
            query[key] = value.Value.ToString(null, CultureInfo.InvariantCulture);
        }

        return query;
    }
}
