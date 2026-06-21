using System.Net;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using SafeVault.Data;
using SafeVault.Models;
using SafeVault.Services;

namespace SafeVault.Tests;

public class InputValidationTests
{
    private readonly IInputValidationService _validationService = new InputValidationService();

    [Theory]
    [InlineData("valid_user")]
    [InlineData("User123")]
    public void IsValidUsername_AcceptsValidValues(string username)
    {
        Assert.True(_validationService.IsValidUsername(username));
    }

    [Theory]
    [InlineData("ab")]
    [InlineData("user name")]
    [InlineData("'; DROP TABLE users;--")]
    public void IsValidUsername_RejectsInvalidValues(string username)
    {
        Assert.False(_validationService.IsValidUsername(username));
    }

    [Theory]
    [InlineData("Password1")]
    [InlineData("Admin@123")]
    public void IsValidPassword_AcceptsStrongPasswords(string password)
    {
        Assert.True(_validationService.IsValidPassword(password));
    }

    [Fact]
    public void ValidateVaultEntry_RejectsOversizedNotes()
    {
        var notes = new string('a', 501);
        var error = _validationService.ValidateVaultEntry("Title", "account", "secret123", notes);

        Assert.NotNull(error);
    }
}
