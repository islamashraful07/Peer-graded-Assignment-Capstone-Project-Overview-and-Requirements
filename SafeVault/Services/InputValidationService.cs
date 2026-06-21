using System.Text.RegularExpressions;

namespace SafeVault.Services;

public class InputValidationService : IInputValidationService
{
    private static readonly Regex UsernamePattern = new(@"^[a-zA-Z0-9_]{3,32}$", RegexOptions.Compiled);
    private static readonly Regex PasswordPattern = new(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).{8,}$", RegexOptions.Compiled);

    public bool IsValidUsername(string username) =>
        !string.IsNullOrWhiteSpace(username) && UsernamePattern.IsMatch(username);

    public bool IsValidPassword(string password) =>
        !string.IsNullOrWhiteSpace(password) && PasswordPattern.IsMatch(password);

    public string? ValidateVaultEntry(string title, string accountUsername, string secret, string? notes)
    {
        if (string.IsNullOrWhiteSpace(title) || title.Length > 100)
        {
            return "Title is required and must be 100 characters or fewer.";
        }

        if (string.IsNullOrWhiteSpace(accountUsername) || accountUsername.Length > 128)
        {
            return "Account username is required and must be 128 characters or fewer.";
        }

        if (string.IsNullOrWhiteSpace(secret) || secret.Length > 256)
        {
            return "Secret is required and must be 256 characters or fewer.";
        }

        if (notes is { Length: > 500 })
        {
            return "Notes must be 500 characters or fewer.";
        }

        return null;
    }
}
