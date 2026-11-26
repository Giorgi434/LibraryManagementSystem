using LibraryManagementSystem.Interfaces;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.UI;

// The menu for regular users.
public class UserMenu : AccountMenu
{
    // The signed-in user.
    private readonly User _user;

    // Creates the user menu.
    public UserMenu(User user, IAuthService auth, IBookService books, ILoanService loans)
        : base(user, auth, books, loans) => _user = user;

    // The actions a regular user can perform.
    protected override IReadOnlyList<(string Label, Action Run)> Options => new (string, Action)[]
    {
        ("View available books", () => TablePrinter.Books(Books.GetAvailable(_user))),
        ("View all books", ViewAllBooks),
        ("Search books", SearchBooks),
        ("Borrow a book", Borrow),
        ("Return a book", Return),
        ("My borrowing history", () => TablePrinter.Records(Loans.GetMyRecords(_user))),
        ("View my profile", ViewProfile),
        ("Edit my profile", EditProfile),
        ("Change password", ChangePassword)
    };

    // Borrows a book chosen by ID.
    private void Borrow()
    {
        BorrowRecord record = Loans.Borrow(_user, ConsoleInput.Required("Book ID to borrow (e.g. BK-0001)"));
        Console.WriteLine($"You borrowed '{record.BookTitle}'. Record ID: {record.Id}");
    }

    // Shows current loans, then returns the chosen book.
    private void Return()
    {
        List<BorrowRecord> active = Loans.GetMyRecords(_user).Where(r => r.IsActive).ToList();
        if (active.Count == 0)
        {
            Console.WriteLine("You have no books to return.");
            return;
        }

        TablePrinter.Records(active);
        BorrowRecord record = Loans.Return(_user, ConsoleInput.Required("Book ID to return"));
        Console.WriteLine($"You returned '{record.BookTitle}'. Thank you!");
    }
}