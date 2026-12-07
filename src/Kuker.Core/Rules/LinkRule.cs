using System.Text.RegularExpressions;

namespace Kuker.Core.Rules;

/// <summary>Пример: линк в съобщението, особено скъсен линк.</summary>
public sealed partial class LinkRule : IRule
{
    private static readonly string[] Shorteners = ["bit.ly", "tinyurl.com", "t.ly", "is.gd", "cutt.ly"];

    public string Name => "Линк";

    public RuleHit? Check(string message)
    {
        var match = UrlRegex().Match(message);
        if (!match.Success) return null;

        var url = match.Value.ToLowerInvariant();
        return Shorteners.Any(url.Contains)
            ? new RuleHit(40, "Има скъсен линк, който крие истинския адрес.")
            : new RuleHit(15, "Съобщението съдържа линк.");
    }

    [GeneratedRegex(@"(https?://|www\.)\S+|\b[a-z0-9-]+\.(com|bg|net|org|ly|info|xyz|top)\S*", RegexOptions.IgnoreCase)]
    private static partial Regex UrlRegex();
}
