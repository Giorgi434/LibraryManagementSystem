using LibraryManagementSystem.Interfaces;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.UI;

// The start screen for registration and login.
public class MainMenu : MenuBase
{
    // The services needed by this menu and the menus it opens.
    private readonly IAuthService _auth;
    private readonly IBookService _books;
    private readonly ILoanService _loans;

    // Creates the main menu.
    public MainMenu(IAuthService auth, IBookService books, ILoanService loans)
    {
        _auth = auth;
        _books = books;
        _loans = loans;
    }

    // The main menu heading.
    protected override string Title => "Library Management System (type /cancel to leave a form)";

    // The main menu closes the program.
    protected override string ExitLabel => "Exit";

    // The choices available before login.
    protected override IReadOnlyList<(string Label, Action Run)> Options => new (string, Action)[]
    {
        ("Register a new user", Register),
        ("User login", LoginUser),
        ("Administrator login", LoginAdministrator)
    };

    // Collects account and profile details, then registers the user.
    private void Register()
    {
        string username = ConsoleInput.Ask("Username", Guard.Username);
        string password = ConsoleInput.NewPassword();
        string fullName = ConsoleInput.Ask("Full name", v => Guard.Text(v, "Full name", 100));
        string email = ConsoleInput.Ask("Email", Guard.Email);
        string phone = ConsoleInput.Ask("Phone number", Guard.Phone);

        User user = _auth.Register(username, password, new Profile(fullName, email, phone));
        Console.WriteLine($"Account created. Your unique user ID is {user.Id}. You can now log in.");
    }

    // Logs in a user and opens the user menu.
    private void LoginUser()
    {
        string login = ConsoleInput.Required("Username or user ID");
        User user = _auth.LoginUser(login, ConsoleInput.Password("Password"));
        new UserMenu(user, _auth, _books, _loans).Show();
    }

    // Logs in an administrator and opens the administrator menu.
    private void LoginAdministrator()
    {
        string id = ConsoleInput.Required("Administrator ID");
        Administrator admin = _auth.LoginAdministrator(id, ConsoleInput.Password("Password"));
        new AdminMenu(admin, _auth, _books, _loans).Show();
    }
}