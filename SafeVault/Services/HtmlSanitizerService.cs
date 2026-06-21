using System.Net;
using System.Text.RegularExpressions;

namespace SafeVault.Services;

public class HtmlSanitizerService : IHtmlSanitizerService
{
    private static readonly Regex ScriptTagPattern = new(
        @"<\s*script\b[^>]*>.*?<\s*/\s*script\s*>",
        RegexOptions.IgnoreCase | RegexOptions.Singleline | RegexOptions.Compiled);

    public string Sanitize(string? input)
    {
        if (string.IsNullOrEmpty(input))
        {
            return string.Empty;
        }

        var withoutScripts = ScriptTagPattern.Replace(input, string.Empty);
        return WebUtility.HtmlEncode(withoutScripts);
    }
}
