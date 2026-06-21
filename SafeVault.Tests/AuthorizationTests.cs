using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;

namespace SafeVault.Tests;

public class AuthorizationTests : IClassFixture<SafeVaultWebApplicationFactory>
{
    private readonly SafeVaultWebApplicationFactory _factory;

    public AuthorizationTests(SafeVaultWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task VaultIndex_RequiresAuthentication()
    {
        var client = _factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false
        });

        var response = await client.GetAsync("/Vault");

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Contains("/Account/Login", response.Headers.Location?.OriginalString);
    }

    [Fact]
    public async Task AdminPanel_DeniesStandardUser()
    {
        await _factory.EnsureSeededAsync();
        var client = _factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false,
            HandleCookies = true
        });

        await LoginAsync(client, "demo_user", "User@123");

        var response = await client.GetAsync("/Admin");

        Assert.True(
            response.StatusCode is HttpStatusCode.Forbidden or HttpStatusCode.Redirect,
            $"Expected forbidden or redirect, got {response.StatusCode}");
    }

    [Fact]
    public async Task AdminPanel_AllowsAdminUser()
    {
        await _factory.EnsureSeededAsync();
        var client = _factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false,
            HandleCookies = true
        });

        await LoginAsync(client, "admin", "Admin@123");

        var response = await client.GetAsync("/Admin");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadAsStringAsync();
        Assert.Contains("Admin Panel", body);
    }

    private async Task LoginAsync(HttpClient client, string username, string password)
    {
        var loginPage = await client.GetAsync("/Account/Login");
        var loginContent = await loginPage.Content.ReadAsStringAsync();
        var token = ExtractAntiForgeryToken(loginContent);

        var form = new Dictionary<string, string>
        {
            ["Username"] = username,
            ["Password"] = password,
            ["__RequestVerificationToken"] = token
        };

        var loginResponse = await client.PostAsync("/Account/Login", new FormUrlEncodedContent(form));
        Assert.True(
            loginResponse.StatusCode is HttpStatusCode.Redirect or HttpStatusCode.OK,
            $"Login failed with status {loginResponse.StatusCode}");
    }

    private static string ExtractAntiForgeryToken(string html)
    {
        const string marker = "name=\"__RequestVerificationToken\"";
        var start = html.IndexOf(marker, StringComparison.Ordinal);
        if (start < 0)
        {
            throw new InvalidOperationException("Anti-forgery token not found.");
        }

        var valueStart = html.IndexOf("value=\"", start, StringComparison.Ordinal) + "value=\"".Length;
        var valueEnd = html.IndexOf('"', valueStart);
        return html[valueStart..valueEnd];
    }
}
