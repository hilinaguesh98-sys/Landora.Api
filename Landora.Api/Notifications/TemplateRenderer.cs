using System.Text.RegularExpressions;

namespace Landora.Api.Notifications;

public static class TemplateRenderer
{
    private static readonly Regex PlaceholderPattern =
        new(@"\{\{\s*(?<key>[A-Za-z0-9_.]+)\s*\}\}", RegexOptions.Compiled);

    public static string Render(
        string template,
        IReadOnlyDictionary<string, string> values)
    {
        return PlaceholderPattern.Replace(template, match =>
        {
            var key = match.Groups["key"].Value;
            return values.TryGetValue(key, out var value) ? value : string.Empty;
        });
    }
}
