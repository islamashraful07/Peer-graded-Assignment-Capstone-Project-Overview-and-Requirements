using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SafeVault.Models;
using SafeVault.Models.ViewModels;
using SafeVault.Services;

namespace SafeVault.Controllers;

[Authorize]
public class VaultController : Controller
{
    private readonly IVaultService _vaultService;
    private readonly IInputValidationService _inputValidationService;
    private readonly IHtmlSanitizerService _htmlSanitizer;

    public VaultController(
        IVaultService vaultService,
        IInputValidationService inputValidationService,
        IHtmlSanitizerService htmlSanitizer)
    {
        _vaultService = vaultService;
        _inputValidationService = inputValidationService;
        _htmlSanitizer = htmlSanitizer;
    }

    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        var entries = await _vaultService.GetEntriesForUserAsync(userId, cancellationToken);
        return View(entries);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new VaultEntryViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(VaultEntryViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var validationError = _inputValidationService.ValidateVaultEntry(
            model.Title,
            model.AccountUsername,
            model.Secret,
            model.Notes);

        if (validationError is not null)
        {
            ModelState.AddModelError(string.Empty, validationError);
            return View(model);
        }

        var entry = new VaultEntry
        {
            Title = model.Title.Trim(),
            AccountUsername = model.AccountUsername.Trim(),
            Secret = model.Secret,
            Notes = _htmlSanitizer.Sanitize(model.Notes),
            OwnerId = GetCurrentUserId()
        };

        await _vaultService.CreateEntryAsync(entry, cancellationToken);
        TempData["SuccessMessage"] = "Vault entry saved securely.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var deleted = await _vaultService.DeleteEntryAsync(id, GetCurrentUserId(), cancellationToken);
        if (!deleted)
        {
            return NotFound();
        }

        TempData["SuccessMessage"] = "Vault entry deleted.";
        return RedirectToAction(nameof(Index));
    }

    private string GetCurrentUserId()
    {
        return User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new InvalidOperationException("Authenticated user id is missing.");
    }
}
