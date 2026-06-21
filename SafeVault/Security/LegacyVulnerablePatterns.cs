namespace SafeVault.Security;

/// <summary>
/// Documents insecure patterns that were removed during SafeVault hardening.
/// These examples are intentionally non-functional and kept for educational review.
/// </summary>
public static class LegacyVulnerablePatterns
{
    // VULNERABLE (removed): string concatenation enables SQL injection.
    // var sql = $"SELECT * FROM VaultEntries WHERE Title = '{title}'";

    // SECURE (current): EF Core translates LINQ into parameterized queries.
    // await _dbContext.VaultEntries.Where(entry => entry.Title == title).ToListAsync();

    // VULNERABLE (removed): rendering raw HTML allows stored XSS.
    // return Content($"<div>{notes}</div>", "text/html");

    // SECURE (current): sanitize on write and rely on Razor HTML encoding on read.
    // entry.Notes = _htmlSanitizer.Sanitize(model.Notes);
}
