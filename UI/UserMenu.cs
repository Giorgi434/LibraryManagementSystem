using LibraryManagementSystem.Interfaces;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.UI;

// Provides the menu and borrowing operations for regular users.
public class UserMenu : AccountMenu
{
    private readonly User _user;

    // Initializes the user menu.
    public UserMenu(
        User user,
        IAuthService auth,
        IBookService books,
        ILoanService loans)
        : base(user, auth, books, loans)
    {
        _user = user;
    }

    // Defines all actions available to regular users.
    protected override IReadOnlyList<(string Label, Func<Task> Run)> Options =>
        new (string, Func<Task>)[]
        {
            ("View available books",
                () => RunSync(() =>
                    TablePrinter.Books(Books.GetAvailable(_user)))),

            ("View all books",
                () => RunSync(ViewAllBooks)),

            ("Search books",
                () => RunSync(SearchBooks)),

            ("Borrow a book",
                BorrowAsync),

            ("Return a book",
                ReturnAsync),

            ("My current loans",
                () => RunSync(ViewCurrentLoans)),

            ("My borrowing history",
                () => RunSync(() =>
                    TablePrinter.Records(
                        Loans.GetMyRecords(_user)))),

            ("View my profile",
                () => RunSync(ViewProfile)),

            ("Edit my profile",
                EditProfileAsync),

            ("Change password",
                ChangePasswordAsync)
        };

    // Runs an action that does not require asynchronous work.
    private static Task RunSync(Action action)
    {
        action();
        return Task.CompletedTask;
    }

    // Displays the user's active loans.
    private void ViewCurrentLoans()
    {
        List<BorrowRecord> active = Loans.GetMyRecords(_user)
            .Where(r => r.IsActive)
            .OrderBy(r => r.DueAt)
            .ToList();

        Console.WriteLine();
        Console.WriteLine("=== My Current Loans ===");

        if (active.Count == 0)
        {
            Console.WriteLine(
                "You currently have no borrowed books.");

            return;
        }

        TablePrinter.Records(active);

        int overdueCount = active.Count(r => r.IsOverdue);

        Console.WriteLine();
        Console.WriteLine($"Active loans: {active.Count}");
        Console.WriteLine($"Overdue books: {overdueCount}");
    }

    // Borrows a book asynchronously.
    private async Task BorrowAsync()
    {
        string bookId = ConsoleInput.Required(
            "Book ID to borrow (e.g. BK-0001)");

        BorrowRecord record = await Loans.BorrowAsync(
            _user,
            bookId);

        Console.WriteLine();
        Console.WriteLine(
            $"You borrowed '{record.BookTitle}'.");

        Console.WriteLine($"Record ID: {record.Id}");

        Console.WriteLine(
            $"Borrowed on: {record.BorrowedAt.ToLocalTime():yyyy-MM-dd}");

        Console.WriteLine(
            $"Return by: {record.DueAt.ToLocalTime():yyyy-MM-dd}");

        Console.WriteLine("Loan period: 14 days.");
    }

    // Returns one of the user's active loans asynchronously.
    private async Task ReturnAsync()
    {
        List<BorrowRecord> active = Loans.GetMyRecords(_user)
            .Where(r => r.IsActive)
            .ToList();

        if (active.Count == 0)
        {
            Console.WriteLine(
                "You have no books to return.");

            return;
        }

        Console.WriteLine();
        Console.WriteLine("=== Books You Can Return ===");

        TablePrinter.Records(active);

        string bookId = ConsoleInput.Required(
            "Book ID to return");

        BorrowRecord record = await Loans.ReturnAsync(
            _user,
            bookId);

        Console.WriteLine();
        Console.WriteLine(
            $"You returned '{record.BookTitle}'.");

        if (record.ReturnedAt.HasValue &&
            record.ReturnedAt.Value > record.DueAt)
        {
            Console.WriteLine(
                $"This book was returned {record.DaysLate} day(s) late.");

            Console.WriteLine(
                "The late return has been saved in your borrowing history.");
        }
        else
        {
            Console.WriteLine(
                "The book was returned on time.");
        }
    }
}
