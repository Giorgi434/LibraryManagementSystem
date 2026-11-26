using LibraryManagementSystem.Interfaces;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.UI;

// Base menu with the actions shared by all logged-in accounts.
public abstract class AccountMenu : MenuBase
{
    // The signed-in account.
    private readonly Account _account;

    // The shared services.
    protected IAuthService Auth { get; }
    protected IBookService Books { get; }
    protected ILoanService Loans { get; }

    // Stores the signed-in account and services.
    protected AccountMenu(Account account, IAuthService auth, IBookService books, ILoanService loans)
    {
        _account = account;
        Auth = auth;
        Books = books;
        Loans = loans;
    }

    // Shows who is signed in.
    protected override string Title => $"{_account.Role} Menu: {_account.Profile.FullName} ({_account.Id})";

    // Shows every book in the library.
    protected void ViewAllBooks() => TablePrinter.Books(Books.GetAll(_account));

    // Searches the collection.
    protected void SearchBooks() =>
        TablePrinter.Books(Books.Search(_account, ConsoleInput.Required("Search by ID, title, author, or year")));

    // Shows the signed-in account's profile.
    protected void ViewProfile() => TablePrinter.Profile(_account);

    // Edits the profile; blank input keeps the current value.
    protected void EditProfile()
    {
        Profile current = _account.Profile;
        Console.WriteLine("Press Enter to keep the current value.");

        string name = ConsoleInput.Optional("Full name", current.FullName, v => Guard.Text(v, "Full name", 100));
        string email = ConsoleInput.Optional("Email", current.Email, Guard.Email);
        string phone = ConsoleInput.Optional("Phone", current.Phone, Guard.Phone);

        Auth.UpdateProfile(_account, new Profile(name, email, phone));
        Console.WriteLine("Profile updated.");
    }

    // Changes the account password.
    protected void ChangePassword()
    {
        string current = ConsoleInput.Password("Current password");
        Auth.ChangePassword(_account, current, ConsoleInput.NewPassword());
        Console.WriteLine("Password changed.");
    }
}