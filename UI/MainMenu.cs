using LibraryManagementSystem.Interfaces;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.UI;

// The start screen for registration and login.
public class MainMenu : MenuBase
{
    private readonly IAuthService _auth;
    private readonly IBookService _books;
    private readonly ILoanService _loans;
    private readonly IBlacklistService _blacklist;

    public MainMenu(
        IAuthService auth,
        IBookService books,
        ILoanService loans,
        IBlacklistService blacklist)
    {
        _auth = auth;
        _books = books;
        _loans = loans;
        _blacklist = blacklist;
    }

    protected override string Title =>
        "Library Management System (type /cancel to leave a form)";

    protected override string ExitLabel => "Exit";

    protected override IReadOnlyList<(string Label, Func<Task> Run)> Options =>
        new (string, Func<Task>)[]
        {
            ("Register a new user", RegisterAsync),
            ("User login", LoginUserAsync),
            ("Administrator login", LoginAdministratorAsync)
        };

    // Registers a new user with all profile fields.
    private async Task RegisterAsync()
    {
        Console.WriteLine();
        Console.WriteLine("=== User Registration ===");
        Console.WriteLine();

        string username = ConsoleInput.Ask(
            "Username",
            Guard.Username);

        string password = ConsoleInput.NewPassword();

        string firstName = ConsoleInput.Ask(
            "First name",
            v => Guard.PersonName(v, "First name"));

        string lastName = ConsoleInput.Ask(
            "Last name",
            v => Guard.PersonName(v, "Last name"));

        string email = ConsoleInput.Ask(
            "Email",
            Guard.Email);

        string phone = ConsoleInput.Ask(
            "Phone number",
            Guard.Phone);

        string? patronymic = ConsoleInput.OptionalField(
            "Patronymic",
            null,
            v => Guard.OptionalPersonName(v, "Patronymic"));

        DateOnly? birthDate = ConsoleInput.OptionalDate(
            "Birth date (YYYY-MM-DD)",
            null,
            Guard.BirthDate);

        Gender? gender = ConsoleInput.OptionalGender(null);

        string? location = ConsoleInput.OptionalField(
            "Location",
            null,
            v => Guard.OptionalText(v, "Location", 100));

        string? description = ConsoleInput.OptionalField(
            "Description",
            null,
            v => Guard.OptionalText(v, "Description", 300));

        string language = ConsoleInput.Language(
            Guard.DefaultLanguage);

        Profile profile = new(
            firstName,
            lastName,
            email,
            phone,
            patronymic: patronymic,
            birthDate: birthDate,
            gender: gender,
            location: location,
            description: description,
            language: language);

        // Waits until the new account is saved.
        User user = await _auth.RegisterAsync(
            username,
            password,
            profile);

        Console.WriteLine();
        Console.WriteLine("Account created successfully!");
        Console.WriteLine($"Your unique user ID is: {user.Id}");
        Console.WriteLine("You can now log in.");
    }

    // Logs in a regular user.
    private async Task LoginUserAsync()
    {
        string login = ConsoleInput.Required(
            "Username or user ID");

        User user = _auth.LoginUser(
            login,
            ConsoleInput.Password("Password"));

        await new UserMenu(
            user,
            _auth,
            _books,
            _loans).ShowAsync();
    }

    // Logs in an administrator.
    private async Task LoginAdministratorAsync()
    {
        string id = ConsoleInput.Required(
            "Administrator ID");

        Administrator admin = _auth.LoginAdministrator(
            id,
            ConsoleInput.Password("Password"));

        await new AdminMenu(
            admin,
            _auth,
            _books,
            _loans,
            _blacklist).ShowAsync();
    }
}