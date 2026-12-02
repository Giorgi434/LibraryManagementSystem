using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Interfaces;

// Defines administrator operations for the blacklist.
public interface IBlacklistService
{
    IReadOnlyList<BlacklistEntry> GetEntries(Account actor);

    // Adds a blacklist entry asynchronously.
    Task<BlacklistEntry> AddAsync(
        Account actor,
        string userIdOrUsername,
        BlacklistReason reason,
        CancellationToken cancellationToken = default);

    // Removes a blacklist entry asynchronously.
    Task RemoveAsync(
        Account actor,
        string entryId,
        CancellationToken cancellationToken = default);
}