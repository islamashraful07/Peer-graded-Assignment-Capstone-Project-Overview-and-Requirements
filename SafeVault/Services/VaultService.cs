using Microsoft.EntityFrameworkCore;
using SafeVault.Data;
using SafeVault.Models;

namespace SafeVault.Services;

public interface IVaultService
{
    Task<IReadOnlyList<VaultEntry>> GetEntriesForUserAsync(string userId, CancellationToken cancellationToken = default);
    Task<VaultEntry?> GetEntryForUserAsync(int entryId, string userId, CancellationToken cancellationToken = default);
    Task<VaultEntry> CreateEntryAsync(VaultEntry entry, CancellationToken cancellationToken = default);
    Task<bool> DeleteEntryAsync(int entryId, string userId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<VaultEntry>> GetAllEntriesAsync(CancellationToken cancellationToken = default);
}

public class VaultService : IVaultService
{
    private readonly AppDbContext _dbContext;

    public VaultService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<VaultEntry>> GetEntriesForUserAsync(
        string userId,
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.VaultEntries
            .AsNoTracking()
            .Where(entry => entry.OwnerId == userId)
            .OrderByDescending(entry => entry.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<VaultEntry?> GetEntryForUserAsync(
        int entryId,
        string userId,
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.VaultEntries
            .AsNoTracking()
            .FirstOrDefaultAsync(entry => entry.Id == entryId && entry.OwnerId == userId, cancellationToken);
    }

    public async Task<VaultEntry> CreateEntryAsync(VaultEntry entry, CancellationToken cancellationToken = default)
    {
        _dbContext.VaultEntries.Add(entry);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return entry;
    }

    public async Task<bool> DeleteEntryAsync(
        int entryId,
        string userId,
        CancellationToken cancellationToken = default)
    {
        var entry = await _dbContext.VaultEntries
            .FirstOrDefaultAsync(item => item.Id == entryId && item.OwnerId == userId, cancellationToken);

        if (entry is null)
        {
            return false;
        }

        _dbContext.VaultEntries.Remove(entry);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<IReadOnlyList<VaultEntry>> GetAllEntriesAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.VaultEntries
            .AsNoTracking()
            .Include(entry => entry.Owner)
            .OrderByDescending(entry => entry.CreatedAt)
            .ToListAsync(cancellationToken);
    }
}
