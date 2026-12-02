using LibraryManagementSystem.Interfaces;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.UI;

// Base menu with actions shared by logged-in accounts.
public abstract class AccountMenu : MenuBase
{
    private readonly Account _account;

    protected IAuthService Auth { get; }
    protected IBookService Books { get; }
    protected ILoanService Loans { get; }

    // Initializes the account menu.
    protected AccountMenu(
        Account account,
        IAuthService auth,
        IBookService books,
        ILoanService loans)
    {
        _account = account;
        Auth = auth;
        Books = books;
        Loans = loans;
    }

    protected override string Title =>
        $"{_account.Role} Menu: {_account.Profile.FullName} ({_account.Id})";

    // Displays all library books.
    protected void ViewAllBooks() =>
        TablePrinter.Books(Books.GetAll(_account));

    // Searches for books.
    protected void SearchBooks() =>
        TablePrinter.Books(
            Books.Search(
                _account,
                ConsoleInput.Required(
                    "Search by ID, title, author, or year")));

    // Displays the current account profile.
    protected void ViewProfile() =>
        TablePrinter.Profile(_account);

    // Edits the current account profile asynchronously.
    protected async Task EditProfileAsync()
    {
        Profile current = _account.Profile;

        Console.WriteLine(
            "Press Enter to keep the current value. " +
            "Type '-' to clear an optional value.");

        string firstName = ConsoleInput.Optional(
            "First name",
            current.FirstName,
            v => Guard.PersonName(v, "First name"));

        string lastName = ConsoleInput.Optional(
            "Last name",
            current.LastName,
            v => Guard.PersonName(v, "Last name"));

        string? patronymic = ConsoleInput.OptionalField(
            "Patronymic",
            current.Patronymic,
            v => Guard.OptionalPersonName(v, "Patronymic"));

        DateOnly? birthDate = ConsoleInput.OptionalDate(
            "Birth date",
            current.BirthDate,
            Guard.BirthDate);

        Gender? gender =
            ConsoleInput.OptionalGender(current.Gender);

        string email = ConsoleInput.Optional(
            "Email",
            current.Email,
            Guard.Email);

        string phone = ConsoleInput.Optional(
            "Phone",
            current.Phone,
            Guard.Phone);

        string? location = ConsoleInput.OptionalField(
            "Location",
            current.Location,
            v => Guard.OptionalText(v, "Location", 100));

        string? description = ConsoleInput.OptionalField(
            "Description",
            current.Description,
            v => Guard.OptionalText(v, "Description", 300));

        string language =
            ConsoleInput.Language(current.Language);

        string? position = current.Position;
        string? department = current.Department;
        DateOnly? workingSince = current.WorkingSince;

        if (_account.Role == UserRole.Administrator)
        {
            position = ConsoleInput.OptionalField(
                "Position",
                current.Position,
                v => Guard.OptionalText(v, "Position", 60));

            department = ConsoleInput.OptionalField(
                "Department",
                current.Department,
                v => Guard.OptionalText(v, "Department", 60));

            workingSince = ConsoleInput.OptionalDate(
                "Working since",
                current.WorkingSince,
                d => Guard.WorkingSince(d, birthDate));
        }

        // Waits until the updated profile is saved.
        await Auth.UpdateProfileAsync(
            _account,
            new Profile(
                firstName,
                lastName,
                email,
                phone,
                patronymic,
                birthDate,
                gender,
                position,
                department,
                workingSince,
                location,
                description,
                language));

        Console.WriteLine("Profile updated.");
    }

    // Changes the current account password asynchronously.
    protected async Task ChangePasswordAsync()
    {
        string current = ConsoleInput.Password(
            "Current password");

        string newPassword = ConsoleInput.NewPassword();

        await Auth.ChangePasswordAsync(
            _account,
            current,
            newPassword);

        Console.WriteLine("Password changed.");
    }
}