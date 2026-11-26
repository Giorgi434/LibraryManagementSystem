using LibraryManagementSystem.Models;
using System.Diagnostics.CodeAnalysis;

namespace LibraryManagementSystem.Data;

// Checks that loaded data has unique IDs and consistent relationships.
public static class DataValidator
{
    // Runs every integrity check and throws on the first problem.
    public static void Validate(LibraryData data)
    {
        // Make sure no collection or item is missing.
        Require(data.Books is not null && data.Users is not null && data.Administrators is not null &&
                data.BorrowRecords is not null && data.IdCounters is not null, "a section is missing");
        Require(!data.Books.Contains(null!) && !data.Users.Contains(null!) &&
                !data.Administrators.Contains(null!) && !data.BorrowRecords.Contains(null!),
                "a list contains an empty entry");
        Require(data.Administrators.Count > 0, "there is no administrator account");

        List<Account> accounts = data.Users.Cast<Account>().Concat(data.Administrators).ToList();

        // IDs, usernames, and emails must never repeat.
        RequireUnique(data.Books.Select(b => b.Id), "book ID");
        RequireUnique(accounts.Select(a => a.Id), "account ID");
        RequireUnique(accounts.Select(a => a.Username), "username");
        RequireUnique(accounts.Select(a => a.Profile.Email), "email");
        RequireUnique(data.BorrowRecords.Select(r => r.Id), "record ID");

        // Every record must belong to an existing user.
        HashSet<string> userIds = data.Users.Select(u => u.Id).ToHashSet();
        Require(data.BorrowRecords.All(r => userIds.Contains(r.UserId)), "a record has an unknown user");

        // Active records must match unavailable books exactly, one for one.
        List<string> activeBookIds = data.BorrowRecords.Where(r => r.IsActive).Select(r => r.BookId).ToList();
        RequireUnique(activeBookIds, "active loan for a book");
        HashSet<string> unavailableIds = data.Books.Where(b => !b.IsAvailable).Select(b => b.Id).ToHashSet();
        Require(unavailableIds.SetEquals(activeBookIds), "book availability does not match the active loans");

        // Counters must be at least as high as every issued ID, including deleted books in history.
        IEnumerable<string> issuedIds = data.Books.Select(b => b.Id)
            .Concat(accounts.Select(a => a.Id))
            .Concat(data.BorrowRecords.Select(r => r.Id))
            .Concat(data.BorrowRecords.Select(r => r.BookId));

        foreach (string id in issuedIds)
        {
            string[] parts = id.Split('-');
            Require(parts.Length == 2 && int.TryParse(parts[1], out int number) &&
                    data.IdCounters.TryGetValue(parts[0], out int last) && number <= last,
                    $"ID '{id}' does not match the ID counters");
        }
    }

    // Throws a clear error when a condition is false.
    private static void Require([DoesNotReturnIf(false)] bool condition, string problem)
    {
        if (!condition)
            throw new LibraryException($"Data integrity error: {problem}.");
    }

    // Throws when a list of values contains duplicates (ignoring letter case).
    private static void RequireUnique(IEnumerable<string> values, string name)
    {
        HashSet<string> seen = new(StringComparer.OrdinalIgnoreCase);
        Require(values.All(seen.Add), $"duplicate {name}");
    }
}