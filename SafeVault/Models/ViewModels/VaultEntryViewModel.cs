using System.ComponentModel.DataAnnotations;

namespace SafeVault.Models.ViewModels;

public class VaultEntryViewModel
{
    public int? Id { get; set; }

    [Required(ErrorMessage = "Title is required.")]
    [StringLength(100, ErrorMessage = "Title must be 100 characters or fewer.")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Account username is required.")]
    [StringLength(128, ErrorMessage = "Account username must be 128 characters or fewer.")]
    [Display(Name = "Username")]
    public string AccountUsername { get; set; } = string.Empty;

    [Required(ErrorMessage = "Secret/password is required.")]
    [StringLength(256, ErrorMessage = "Secret must be 256 characters or fewer.")]
    [DataType(DataType.Password)]
    public string Secret { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "Notes must be 500 characters or fewer.")]
    public string? Notes { get; set; }
}
