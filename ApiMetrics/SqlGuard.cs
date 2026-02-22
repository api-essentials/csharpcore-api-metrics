using System.Text.RegularExpressions;

namespace ApiCore.Metrics;

public static class SqlGuard
{
    private static readonly Regex MutatingRegex =
        new(@"\b(insert|update|delete|merge|upsert|replace|truncate|alter|drop|create|grant|revoke|comment|rename|attach|detach|optimize|vacuum|reindex|cluster|analyze|refresh|materialized|set|reset|copy|call|execute|prepare|deallocate|lock|unlock)\b",
            RegexOptions.IgnoreCase | RegexOptions.Compiled);

    public static string? StripAemPrefix(string query)
    {
        if (string.IsNullOrWhiteSpace(query)) return null;

        var trimmed = query.Trim();
        if (!trimmed.StartsWith("aem:", StringComparison.OrdinalIgnoreCase))
            return null;

        var stripped = trimmed.Substring(4).Trim();
        return string.IsNullOrWhiteSpace(stripped) ? null : stripped;
    }

    public static bool IsMutatingOrDangerous(string query)
    {
        if (string.IsNullOrWhiteSpace(query)) return true;

        var q = query.Trim();

        if (q.Contains(";"))
        {
            var count = q.Count(c => c == ';');
            if (!(count == 1 && q.EndsWith(";"))) return true;
            q = q.TrimEnd(';').Trim();
            if (string.IsNullOrWhiteSpace(q)) return true;
        }

        var lower = q.ToLowerInvariant();

        if (!(lower.StartsWith("select") ||
              lower.StartsWith("with") ||
              lower.StartsWith("show") ||
              lower.StartsWith("describe") ||
              lower.StartsWith("desc") ||
              lower.StartsWith("explain")))
            return true;

        return MutatingRegex.IsMatch(q);
    }
}
