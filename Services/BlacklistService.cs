using LibraryManagementSystem.Data;
using LibraryManagementSystem.Interfaces;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Services;

// Verifies violations before adding a user to the blacklist.
public class BlacklistService : ServiceBase, IBlacklistService
{
    public const int LoanPeriodDays = 14;
    public const int LateReturnThreshold = 3;

    public BlacklistService(LibraryContext context) : base(context) { }

    // Returns all blacklist entries.
    public IReadOnlyList<BlacklistEntry> GetEntries(Account actor)
    {
        Authorize(actor, Permission.ViewAllRecords);

        return Context.Data.BlacklistEntries
            .OrderByDescending(x => x.AddedAt)
            .ToList();
    }

    // Adds a verified user to the blacklist asynchronously.
    public async Task<BlacklistEntry> AddAsync(
        Account actor,
        string userIdOrUsername,
        BlacklistReason reason,
        CancellationToken cancellationToken = default)
    {
        Authorize(actor, Permission.ViewAllRecords);

        User user = Context.Data.Users.FirstOrDefault(u =>
            Same(u.Id, userIdOrUsername) ||
            Same(u.Username, userIdOrUsername))
            ?? throw new LibraryException("User not found.");

        string details = VerifyViolation(user, reason);

        if (Context.Data.BlacklistEntries.Any(
            x => x.UserId == user.Id))
        {
            throw new LibraryException(
                "This user is already on the blacklist.");
        }

        BlacklistEntry entry = new(
            IdGenerator.Next(
                Context.Data,
                IdGenerator.Blacklist),
            user.Id,
            user.Profile.FirstName,
            user.Profile.LastName,
            user.Profile.Email,
            user.Profile.Phone,
            reason,
            details,
            DateTime.UtcNow,
            actor.Id);

        Context.Data.BlacklistEntries.Add(entry);

        await Context.SaveOrRollbackAsync(
            () => Context.Data.BlacklistEntries.Remove(entry),
            cancellationToken);

        return entry;
    }

    // Removes a blacklist entry asynchronously.
    public async Task RemoveAsync(
        Account actor,
        string entryId,
        CancellationToken cancellationToken = default)
    {
        Authorize(actor, Permission.ViewAllRecords);

        BlacklistEntry entry = Context.Data.BlacklistEntries
            .FirstOrDefault(x => Same(x.Id, entryId))
            ?? throw new LibraryException(
                "Blacklist entry not found.");

        Context.Data.BlacklistEntries.Remove(entry);

        await Context.SaveOrRollbackAsync(
            () => Context.Data.BlacklistEntries.Add(entry),
            cancellationToken);
    }

    // Confirms that the selected violation actually exists.
    private string VerifyViolation(
        User user,
        BlacklistReason reason)
    {
        List<BorrowRecord> records = Context.Data.BorrowRecords
            .Where(x => x.UserId == user.Id)
            .ToList();

        DateTime now = DateTime.UtcNow;

        if (reason == BlacklistReason.UnreturnedOverdueBook)
        {
            BorrowRecord? overdue = records.FirstOrDefault(
                x => x.IsActive && x.DueAt < now);

            if (overdue is null)
            {
                throw new LibraryException(
                    "Violation not confirmed: this user has no overdue unreturned book.");
            }

            return $"Overdue unreturned book: {overdue.BookTitle}; " +
                   $"due date: {overdue.DueAt:yyyy-MM-dd}.";
        }

        int lateReturns = records.Count(
            x => x.ReturnedAt.HasValue &&
                 x.ReturnedAt.Value > x.DueAt);

        if (lateReturns < LateReturnThreshold)
        {
            throw new LibraryException(
                $"Violation not confirmed: {lateReturns} late return(s); " +
                $"{LateReturnThreshold} are required.");
        }

        return $"Repeated late returns: {lateReturns} late return(s); " +
               $"threshold: {LateReturnThreshold}.";
    }

    // Compares strings without case sensitivity.
    private static bool Same(string a, string b) =>
        string.Equals(
            a,
            b?.Trim(),
            StringComparison.OrdinalIgnoreCase);
}