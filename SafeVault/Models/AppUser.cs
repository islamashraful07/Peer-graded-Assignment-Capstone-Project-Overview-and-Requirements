using Microsoft.AspNetCore.Identity;

namespace SafeVault.Models;

public class AppUser : IdentityUser
{
    public ICollection<VaultEntry> VaultEntries { get; set; } = new List<VaultEntry>();
}
