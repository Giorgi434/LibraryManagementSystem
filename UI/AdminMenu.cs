using LibraryManagementSystem.Interfaces;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.UI;

// The menu for administrators.
public class AdminMenu : AccountMenu
{
    // The signed-in administrator.
    private readonly Administrator _admin;

    // Creates the administrator menu.
    public AdminMenu(Administrator admin, IAuthService auth, IBookService books, ILoanService loans)
        : base(admin, auth, books, loans) => _admin = admin;

    // The actions an administrator can perform.
    protected override IReadOnlyList<(string Label, Action Run)> Options => new (string, Action)[]
    {
        ("View all books", ViewAllBooks),
        ("Search books", SearchBooks),
        ("Add a book", AddBook),
        ("Edit a book", EditBook),
        ("Delete a book", DeleteBook),
        ("View active loans", () => TablePrinter.Records(
            Loans.GetAllRecords(_admin).Where(r => r.IsActive).ToList())),
        ("View all borrowing records", () => TablePrinter.Records(Loans.GetAllRecords(_admin))),
        ("View registered users", () => TablePrinter.Users(Auth.GetUsers(_admin))),
        ("View my profile", ViewProfile),
        ("Edit my profile", EditProfile),
        ("Change password", ChangePassword)
    };

    // Collects details and adds a new book.
    private void AddBook()
    {
        string title = ConsoleInput.Required("Title");
        string author = ConsoleInput.Ask("Author's full name", v => Guard.Text(v, "Author", 100));
        int year = ConsoleInput.Year();

        Book book = Books.Add(_admin, title, author, year);
        Console.WriteLine($"Book added with ID {book.Id}.");
    }

    // Edits a book; blank input keeps the current value.
    private void EditBook()
    {
        Book book = Books.GetById(_admin, ConsoleInput.Required("Book ID to edit"));
        Console.WriteLine("Press Enter to keep the current value.");

        string title = ConsoleInput.Optional("Title", book.Title, v => Guard.Text(v, "Title"));
        string author = ConsoleInput.Optional("Author", book.Author, v => Guard.Text(v, "Author", 100));
        int year = ConsoleInput.Year(book.PublicationYear);

        Books.Update(_admin, book.Id, title, author, year);
        Console.WriteLine("Book updated.");
    }

    // Deletes a book after confirmation.
    private void DeleteBook()
    {
        Book book = Books.GetById(_admin, ConsoleInput.Required("Book ID to delete"));

        if (!ConsoleInput.Confirm($"Delete '{book.Title}' by {book.Author}?"))
        {
            Console.WriteLine("Nothing was deleted.");
            return;
        }

        Books.Delete(_admin, book.Id);
        Console.WriteLine("Book deleted.");
    }
}