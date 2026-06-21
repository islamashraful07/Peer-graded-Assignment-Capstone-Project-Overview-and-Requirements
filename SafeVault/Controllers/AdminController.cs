using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SafeVault.Data;
using SafeVault.Services;

namespace SafeVault.Controllers;

[Authorize(Roles = DbInitializer.AdminRole)]
public class AdminController : Controller
{
    private readonly IVaultService _vaultService;

    public AdminController(IVaultService vaultService)
    {
        _vaultService = vaultService;
    }

    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var entries = await _vaultService.GetAllEntriesAsync(cancellationToken);
        return View(entries);
    }
}
