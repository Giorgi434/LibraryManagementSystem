
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.UI;

// Displays books, borrowing records, users, and account profiles.
public static class TablePrinter
{
    // Defines the maximum number of rows displayed on one page.
    private const int PageSize = 20;

    // Displays books and their availability.
    public static void Books(IReadOnlyList<Book> books)
    {
        string header =
            $"{"ID",-9} {"Title",-40} {"Author",-30} {"Year",-5} Status";

        Paged(books, header, b =>
            $"{b.Id,-9} {Fit(b.Title, 40),-40} " +
            $"{Fit(b.Author, 30),-30} {b.PublicationYear,-5} " +
            (b.IsAvailable ? "Available" : "Borrowed"));
    }

    // Displays borrowing dates, return deadlines, and overdue information.
    public static void Records(IReadOnlyList<BorrowRecord> records)
    {
        string header =
            $"{"Record",-9} {"User",-9} {"Book",-9} " +
            $"{"Title",-25} {"Borrowed",-12} {"Due date",-12} " +
            $"{"Returned",-12} Status";

        Paged(records, header, r =>
        {
            string returned = r.ReturnedAt.HasValue
                ? Date(r.ReturnedAt.Value)
                : "-";

            string status;

            if (r.IsActive && r.IsOverdue)
                status = $"OVERDUE ({r.DaysLate}d late)";
            else if (r.IsActive)
                status = $"Active ({r.DaysRemaining}d left)";
            else if (r.ReturnedAt.HasValue &&
                     r.ReturnedAt.Value > r.DueAt)
                status = $"Late ({r.DaysLate}d)";
            else
                status = "Returned";

            return
                $"{r.Id,-9} {r.UserId,-9} {r.BookId,-9} " +
                $"{Fit(r.BookTitle, 25),-25} " +
                $"{Date(r.BorrowedAt),-12} " +
                $"{Date(r.DueAt),-12} " +
                $"{returned,-12} {status}";
        });
    }

    // Displays registered users.
    public static void Users(IReadOnlyList<User> users)
    {
        string header =
            $"{"ID",-9} {"Username",-20} {"Full name",-30} Email";

        Paged(users, header, u =>
            $"{u.Id,-9} {u.Username,-20} " +
            $"{Fit(u.Profile.FullName, 30),-30} {u.Profile.Email}");
    }

    // Displays the details of an account.
    public static void Profile(Account account)
    {
        var p = account.Profile;

        List<string> summary = new();

        if (p.Age is int age)
            summary.Add($"Age: {age}");

        if (p.Position is not null)
            summary.Add($"Position: {p.Position}");

        Console.WriteLine();
        Console.WriteLine(
            $"Profile: {p.DefaultAvatar} {p.FullName}" +
            (summary.Count > 0
                ? $" ({string.Join(", ", summary)})"
                : ""));

        Console.WriteLine(new string('-', 50));

        Row("Avatar", p.DefaultAvatar);
        Row("ID", account.Id);
        Row("Role", account.Role.ToString());
        Row("Username", account.Username);
        Row("First name", p.FirstName);
        Row("Last name", p.LastName);
        Row("Patronymic", p.Patronymic);
        Row("Birth date", p.BirthDate?.ToString(Guard.DateFormat));
        Row("Age", p.Age?.ToString());
        Row("Sex", p.Gender?.ToString());
        Row("Email", p.Email);
        Row("Phone", p.Phone);

        // Displays employment information for administrators.
        if (account.Role == UserRole.Administrator)
        {
            Row("Position", p.Position);
            Row("Department", p.Department);
            Row("Working since",
                p.WorkingSince?.ToString(Guard.DateFormat));
        }

        Row("Location", p.Location);
        Row("Description", p.Description);
        Row("Language", p.Language);

        Row(
            account.Role == UserRole.Administrator
                ? "Account created"
                : "Member since",
            Date(account.CreatedAt));
    }

    // Prints one profile field.
    private static void Row(string label, string? value)
    {
        Console.WriteLine(
            $"{label + ":",-16} " +
            $"{(string.IsNullOrWhiteSpace(value) ? "-" : value)}");
    }

    // Displays long lists in pages.
    private static void Paged<T>(
        IReadOnlyList<T> items,
        string header,
        Func<T, string> format)
    {
        if (items.Count == 0)
        {
            Console.WriteLine("Nothing to show.");
            return;
        }

        for (int start = 0; start < items.Count; start += PageSize)
        {
            Console.WriteLine();
            Console.WriteLine(header);
            Console.WriteLine(new string('-', header.Length));

            foreach (T item in items.Skip(start).Take(PageSize))
                Console.WriteLine(format(item));

            int shown = Math.Min(start + PageSize, items.Count);

            Console.WriteLine(
                $"Showing {start + 1}-{shown} of {items.Count}");

            // Allows users to stop browsing additional pages.
            if (shown < items.Count &&
                ConsoleInput.Ask(
                    "Press Enter for more, or Q to stop",
                    v => v.Trim())
                .Equals("q", StringComparison.OrdinalIgnoreCase))
            {
                break;
            }
        }
    }

    // Shortens long text to fit the table column.
    private static string Fit(string text, int width)
    {
        return text.Length <= width
            ? text
            : text[..(width - 3)] + "...";
    }

    // Converts stored UTC dates into local display dates.
    private static string Date(DateTime utc)
    {
        return utc.ToLocalTime().ToString("yyyy-MM-dd");
    }
}
