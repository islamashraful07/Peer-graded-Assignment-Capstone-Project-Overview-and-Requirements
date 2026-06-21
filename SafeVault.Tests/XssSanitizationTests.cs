using SafeVault.Services;

namespace SafeVault.Tests;

public class XssSanitizationTests
{
    private readonly IHtmlSanitizerService _sanitizer = new HtmlSanitizerService();

    [Fact]
    public void Sanitize_EncodesScriptTags()
    {
        const string payload = "<script>alert('xss')</script>Important note";

        var sanitized = _sanitizer.Sanitize(payload);

        Assert.DoesNotContain("<script>", sanitized, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("Important note", sanitized);
    }

    [Fact]
    public void Sanitize_EncodesHtmlEntities()
    {
        const string payload = "<img src=x onerror=alert(1)>";

        var sanitized = _sanitizer.Sanitize(payload);

        Assert.DoesNotContain("<img", sanitized, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("&lt;", sanitized);
    }
}
