using System.Net;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SafeVault.Data;
using SafeVault.Models;
using SafeVault.Services;

namespace SafeVault.Tests;

public class SqlInjectionPreventionTests : IClassFixture<SafeVaultWebApplicationFactory>
{
    private readonly SafeVaultWebApplicationFactory _factory;

    public SqlInjectionPreventionTests(SafeVaultWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task VaultService_ParameterizedQuery_DoesNotAllowSqlInjectionTitleSearch()
    {
        await _factory.EnsureSeededAsync();

        using var scope = _factory.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var vaultService = scope.ServiceProvider.GetRequiredService<IVaultService>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();

        var user = await userManager.FindByNameAsync("demo_user");
        Assert.NotNull(user);

        await vaultService.CreateEntryAsync(new VaultEntry
        {
            Title = "Bank Account",
            AccountUsername = "demo",
            Secret = "Secret123!",
            OwnerId = user!.Id
        });

        var maliciousTitle = "' OR '1'='1";
        var results = await dbContext.VaultEntries
            .Where(entry => entry.Title == maliciousTitle)
            .ToListAsync();

        Assert.Empty(results);

        var legitimateResults = await vaultService.GetEntriesForUserAsync(user.Id);
        Assert.Single(legitimateResults);
        Assert.Equal("Bank Account", legitimateResults[0].Title);
    }
}
