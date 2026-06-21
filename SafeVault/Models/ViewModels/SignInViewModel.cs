using System.ComponentModel.DataAnnotations;

namespace SafeVault.Models.ViewModels;

public class SignInViewModel
{
    [Required(ErrorMessage = "Username is required.")]
    [RegularExpression(@"^[a-zA-Z0-9_]{3,32}$", ErrorMessage = "Username must be 3-32 characters (letters, numbers, underscore only).")]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password is required.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;
}
