using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.UI;

// Displays books, records, and accounts in aligned tables.
public static class TablePrinter
{
    // The number of rows shown on each page.
    private const int PageSize = 20;

    // Shows books with all of their details.
    public static void Books(IReadOnlyList<Book> books)
    {
        string header = $"{"ID",-9} {"Title",-40} {"Author",-30} {"Year",-5} Status";

        Paged(books, header, b =>
            $"{b.Id,-9} {Fit(b.Title, 40),-40} {Fit(b.Author, 30),-30} {b.PublicationYear,-5} " +
            (b.IsAvailable ? "Available" : "Borrowed"));
    }

    // Shows borrowing records with local dates.
    public static void Records(IReadOnlyList<BorrowRecord> records)
    {
        string header = $"{"Record",-9} {"User",-9} {"Book",-9} {"Title",-35} {"Borrowed",-17} Returned";

        Paged(records, header, r =>
            $"{r.Id,-9} {r.UserId,-9} {r.BookId,-9} {Fit(r.BookTitle, 35),-35} " +
            $"{Date(r.BorrowedAt),-17} {(r.ReturnedAt is null ? "Not yet" : Date(r.ReturnedAt.Value))}");
    }

    // Shows registered users.
    public static void Users(IReadOnlyList<User> users)
    {
        string header = $"{"ID",-9} {"Username",-20} {"Full name",-30} Email";

        Paged(users, header, u =>
            $"{u.Id,-9} {u.Username,-20} {Fit(u.Profile.FullName, 30),-30} {u.Profile.Email}");
    }

    // Shows the details of one account.
    public static void Profile(Account account)
    {
        Console.WriteLine($"ID:        {account.Id}");
        Console.WriteLine($"Role:      {account.Role}");
        Console.WriteLine($"Username:  {account.Username}");
        Console.WriteLine($"Full name: {account.Profile.FullName}");
        Console.WriteLine($"Email:     {account.Profile.Email}");
        Console.WriteLine($"Phone:     {account.Profile.Phone}");
        Console.WriteLine($"Joined:    {Date(account.CreatedAt)}");
    }

    // Prints rows one page at a time.
    private static void Paged<T>(IReadOnlyList<T> items, string header, Func<T, string> format)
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
            Console.WriteLine($"Showing {start + 1}-{shown} of {items.Count}");

            // Let the user stop early on long lists.
            if (shown < items.Count && ConsoleInput.Ask("Press Enter for more, or Q to stop", v => v.Trim())
                    .Equals("q", StringComparison.OrdinalIgnoreCase))
                break;
        }
    }

    // Shortens long text to fit a column.
    private static string Fit(string text, int width) =>
        text.Length <= width ? text : text[..(width - 3)] + "...";

    // Formats a stored UTC time as local time.
    private static string Date(DateTime utc) => utc.ToLocalTime().ToString("yyyy-MM-dd HH:mm");
}