namespace SafeVault.Services;

public interface IInputValidationService
{
    bool IsValidUsername(string username);
    bool IsValidPassword(string password);
    string? ValidateVaultEntry(string title, string accountUsername, string secret, string? notes);
}
