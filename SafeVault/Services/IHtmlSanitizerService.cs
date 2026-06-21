namespace SafeVault.Services;

public interface IHtmlSanitizerService
{
    string Sanitize(string? input);
}
