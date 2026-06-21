using System.ComponentModel.DataAnnotations;

namespace SafeVault.Models;

public class VaultEntry
{
    public int Id { get; set; }

    [Required]
    [StringLength(100, MinimumLength = 1)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [StringLength(128, MinimumLength = 1)]
    public string AccountUsername { get; set; } = string.Empty;

    [Required]
    [StringLength(256, MinimumLength = 1)]
    public string Secret { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Notes { get; set; }

    [Required]
    public string OwnerId { get; set; } = string.Empty;

    public AppUser? Owner { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
