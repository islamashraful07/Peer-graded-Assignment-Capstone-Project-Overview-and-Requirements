using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SafeVault.Data;
using SafeVault.Models;

namespace SafeVault.Tests;

public class SafeVaultWebApplicationFactory : WebApplicationFactory<Program>
{
    private readonly string _databaseName = $"SafeVaultTests_{Guid.NewGuid()}";
    private bool _seeded;

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.ConfigureServices(services =>
        {
            var descriptor = services.SingleOrDefault(
                service => service.ServiceType == typeof(DbContextOptions<AppDbContext>));

            if (descriptor is not null)
            {
                services.Remove(descriptor);
            }

            services.AddDbContext<AppDbContext>(options =>
                options.UseInMemoryDatabase(_databaseName));
        });
    }

    public async Task EnsureSeededAsync()
    {
        if (_seeded)
        {
            return;
        }

        using var scope = Services.CreateScope();
        await DbInitializer.InitializeAsync(scope.ServiceProvider);
        _seeded = true;
    }
}
