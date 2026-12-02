using LibraryManagementSystem.Interfaces;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.UI;

// Provides administrative tools for books, loans, users, and the blacklist.
public class AdminMenu : AccountMenu
{
    private readonly Administrator _admin;
    private readonly IBlacklistService _blacklist;

    // Initializes the administrator menu.
    public AdminMenu(
        Administrator admin,
        IAuthService auth,
        IBookService books,
        ILoanService loans,
        IBlacklistService blacklist)
        : base(admin, auth, books, loans)
    {
        _admin = admin;
        _blacklist = blacklist;
    }

    // Defines all available administrator actions.
    protected override IReadOnlyList<(string Label, Func<Task> Run)> Options =>
        new (string, Func<Task>)[]
        {
            ("View all books", () => RunSync(ViewAllBooks)),
            ("Search books", () => RunSync(SearchBooks)),
            ("Add a book", AddBookAsync),
            ("Edit a book", EditBookAsync),
            ("Delete a book", DeleteBookAsync),

            ("View active loans", () => RunSync(ViewActiveLoans)),
            ("View overdue books", () => RunSync(ViewOverdueBooks)),
            ("View all borrowing records", () => RunSync(ViewAllRecords)),

            ("View registered users",
                () => RunSync(() =>
                    TablePrinter.Users(Auth.GetUsers(_admin)))),

            ("View a user's profile", () => RunSync(ViewUserProfile)),
            ("Check user violations", () => RunSync(CheckUserViolations)),

            ("View blacklist", () => RunSync(ViewBlacklist)),
            ("Add user to blacklist", AddToBlacklistAsync),
            ("Remove user from blacklist", RemoveFromBlacklistAsync),

            ("View my profile", () => RunSync(ViewProfile)),
            ("Edit my profile", EditProfileAsync),
            ("Change password", ChangePasswordAsync)
        };

    // Runs an action that does not require asynchronous work.
    private static Task RunSync(Action action)
    {
        action();
        return Task.CompletedTask;
    }

    // Displays all currently borrowed books.
    private void ViewActiveLoans()
    {
        List<BorrowRecord> active = Loans.GetAllRecords(_admin)
            .Where(r => r.IsActive)
            .ToList();

        Console.WriteLine();
        Console.WriteLine("=== Active Loans ===");

        TablePrinter.Records(active);
    }

    // Displays all overdue books.
    private void ViewOverdueBooks()
    {
        List<BorrowRecord> overdue = Loans.GetAllRecords(_admin)
            .Where(r => r.IsOverdue)
            .OrderBy(r => r.DueAt)
            .ToList();

        Console.WriteLine();
        Console.WriteLine("=== Overdue Books ===");

        if (overdue.Count == 0)
        {
            Console.WriteLine("There are no overdue books.");
            return;
        }

        TablePrinter.Records(overdue);

        Console.WriteLine();
        Console.WriteLine($"Total overdue books: {overdue.Count}");

        Console.WriteLine(
            $"Affected users: {overdue.Select(r => r.UserId).Distinct().Count()}");
    }

    // Displays the complete borrowing history.
    private void ViewAllRecords()
    {
        Console.WriteLine();
        Console.WriteLine("=== All Borrowing Records ===");

        TablePrinter.Records(
            Loans.GetAllRecords(_admin));
    }

    // Checks a user's borrowing history for violations.
    private void CheckUserViolations()
    {
        User user = Auth.GetUser(
            _admin,
            ConsoleInput.Required("User ID or username"));

        List<BorrowRecord> records = Loans.GetAllRecords(_admin)
            .Where(r => r.UserId == user.Id)
            .ToList();

        List<BorrowRecord> active = records
            .Where(r => r.IsActive)
            .ToList();

        List<BorrowRecord> overdue = active
            .Where(r => r.IsOverdue)
            .ToList();

        List<BorrowRecord> lateReturns = records
            .Where(r =>
                r.ReturnedAt.HasValue &&
                r.ReturnedAt.Value > r.DueAt)
            .ToList();

        bool hasUnreturnedOverdue = overdue.Count > 0;
        bool hasRepeatedLateReturns = lateReturns.Count >= 3;

        BlacklistEntry? existing = _blacklist
            .GetEntries(_admin)
            .FirstOrDefault(e => e.UserId == user.Id);

        Console.WriteLine();
        Console.WriteLine("========================================");
        Console.WriteLine("          USER VIOLATION REPORT");
        Console.WriteLine("========================================");

        Console.WriteLine($"Name: {user.Profile.FullName}");
        Console.WriteLine($"User ID: {user.Id}");
        Console.WriteLine($"Username: {user.Username}");
        Console.WriteLine($"Email: {user.Profile.Email}");
        Console.WriteLine($"Phone: {user.Profile.Phone}");

        Console.WriteLine();
        Console.WriteLine("=== Borrowing Statistics ===");

        Console.WriteLine($"Total borrowing records: {records.Count}");
        Console.WriteLine($"Currently borrowed books: {active.Count}");
        Console.WriteLine($"Overdue unreturned books: {overdue.Count}");
        Console.WriteLine($"Previous late returns: {lateReturns.Count}");

        Console.WriteLine();
        Console.WriteLine("=== Violation Assessment ===");

        Console.WriteLine(
            hasUnreturnedOverdue
                ? "[WARNING] Unreturned overdue book: CONFIRMED"
                : "[OK] No unreturned overdue books.");

        Console.WriteLine(
            hasRepeatedLateReturns
                ? "[WARNING] Repeated late returns: CONFIRMED"
                : $"[OK] Late returns: {lateReturns.Count}/3.");

        Console.WriteLine();
        Console.WriteLine("=== Blacklist Status ===");

        if (existing is not null)
        {
            Console.WriteLine(
                $"RESTRICTED - Entry ID: {existing.Id}");

            Console.WriteLine($"Reason: {existing.Reason}");
        }
        else if (hasUnreturnedOverdue || hasRepeatedLateReturns)
        {
            Console.WriteLine(
                "ELIGIBLE - Administrator review required.");

            Console.WriteLine(
                "The user has a confirmed violation.");
        }
        else
        {
            Console.WriteLine(
                "CLEAR - No confirmed blacklist violation.");
        }

        if (overdue.Count > 0)
        {
            Console.WriteLine();
            Console.WriteLine("=== Overdue Books ===");
            TablePrinter.Records(overdue);
        }

        if (lateReturns.Count > 0)
        {
            Console.WriteLine();
            Console.WriteLine("=== Previous Late Returns ===");
            TablePrinter.Records(lateReturns);
        }
    }

    // Displays detailed blacklist information.
    private void ViewBlacklist()
    {
        IReadOnlyList<BlacklistEntry> entries =
            _blacklist.GetEntries(_admin);

        Console.WriteLine();
        Console.WriteLine("========================================");
        Console.WriteLine("          BLACKLIST MANAGEMENT");
        Console.WriteLine("========================================");

        if (entries.Count == 0)
        {
            Console.WriteLine("The blacklist is empty.");
            return;
        }

        foreach (BlacklistEntry entry in entries)
        {
            Console.WriteLine();
            Console.WriteLine(new string('-', 55));

            Console.WriteLine($"Entry ID: {entry.Id}");
            Console.WriteLine($"User ID: {entry.UserId}");

            Console.WriteLine(
                $"Full name: {entry.FirstName} {entry.LastName}");

            Console.WriteLine($"Email: {entry.Email}");
            Console.WriteLine($"Phone: {entry.Phone}");
            Console.WriteLine($"Reason: {entry.Reason}");
            Console.WriteLine($"Details: {entry.Details}");

            Console.WriteLine(
                $"Added at: {entry.AddedAt.ToLocalTime():yyyy-MM-dd HH:mm}");

            Console.WriteLine(
                $"Administrator ID: {entry.AdministratorId}");

            List<BorrowRecord> records = Loans.GetAllRecords(_admin)
                .Where(r => r.UserId == entry.UserId)
                .ToList();

            int lateReturns = records.Count(r =>
                r.ReturnedAt.HasValue &&
                r.ReturnedAt.Value > r.DueAt);

            int overdue = records.Count(r =>
                r.IsActive && r.IsOverdue);

            Console.WriteLine($"Previous late returns: {lateReturns}");
            Console.WriteLine($"Currently overdue books: {overdue}");
        }

        Console.WriteLine();
        Console.WriteLine($"Total blacklist entries: {entries.Count}");
    }

    // Adds a user to the blacklist asynchronously.
    private async Task AddToBlacklistAsync()
    {
        string user = ConsoleInput.Required(
            "User ID or username");

        Console.WriteLine();
        Console.WriteLine("Select the verified violation:");
        Console.WriteLine("1. Unreturned overdue book");
        Console.WriteLine("2. Three or more late returns");

        string choice = ConsoleInput.Choice();

        BlacklistReason reason = choice switch
        {
            "1" => BlacklistReason.UnreturnedOverdueBook,
            "2" => BlacklistReason.RepeatedLateReturns,
            _ => throw new LibraryException("Choose 1 or 2.")
        };

        BlacklistEntry entry = await _blacklist.AddAsync(
            _admin,
            user,
            reason);

        Console.WriteLine();
        Console.WriteLine(
            "User successfully added to the blacklist.");

        Console.WriteLine($"Entry ID: {entry.Id}");
        Console.WriteLine($"Reason: {entry.Reason}");
        Console.WriteLine($"Details: {entry.Details}");
    }

    // Removes a blacklist entry asynchronously.
    private async Task RemoveFromBlacklistAsync()
    {
        string id = ConsoleInput.Required(
            "Blacklist entry ID");

        if (!ConsoleInput.Confirm(
            $"Remove blacklist entry {id}?"))
        {
            Console.WriteLine("Nothing was removed.");
            return;
        }

        await _blacklist.RemoveAsync(_admin, id);

        Console.WriteLine(
            "Blacklist entry removed successfully.");
    }

    // Displays a selected user's profile.
    private void ViewUserProfile()
    {
        User user = Auth.GetUser(
            _admin,
            ConsoleInput.Required("User ID or username"));

        TablePrinter.Profile(user);
    }

    // Adds a new book asynchronously.
    private async Task AddBookAsync()
    {
        string title = ConsoleInput.Required("Title");

        string author = ConsoleInput.Ask(
            "Author's full name",
            v => Guard.Text(v, "Author", 100));

        int year = ConsoleInput.Year();

        Book book = await Books.AddAsync(
            _admin,
            title,
            author,
            year);

        Console.WriteLine(
            $"Book added with ID {book.Id}.");
    }

    // Updates an existing book asynchronously.
    private async Task EditBookAsync()
    {
        Book book = Books.GetById(
            _admin,
            ConsoleInput.Required("Book ID to edit"));

        Console.WriteLine(
            "Press Enter to keep the current value.");

        string title = ConsoleInput.Optional(
            "Title",
            book.Title,
            v => Guard.Text(v, "Title"));

        string author = ConsoleInput.Optional(
            "Author",
            book.Author,
            v => Guard.Text(v, "Author", 100));

        int year = ConsoleInput.Year(
            book.PublicationYear);

        await Books.UpdateAsync(
            _admin,
            book.Id,
            title,
            author,
            year);

        Console.WriteLine("Book updated.");
    }

    // Deletes a book asynchronously after confirmation.
    private async Task DeleteBookAsync()
    {
        Book book = Books.GetById(
            _admin,
            ConsoleInput.Required("Book ID to delete"));

        if (!ConsoleInput.Confirm(
            $"Delete '{book.Title}' by {book.Author}?"))
        {
            Console.WriteLine("Nothing was deleted.");
            return;
        }

        await Books.DeleteAsync(_admin, book.Id);

        Console.WriteLine("Book deleted.");
    }
}