
using LibraryManagementSystem.Interfaces;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Data;

// Creates initial data for the library.
public static class DataSeeder
{
    // Default password for the first administrator.
    public const string DefaultAdminPassword = "Admin@123";

    // Creates the default administrator and books.
    public static LibraryData Create(IPasswordHasher hasher)
    {
        LibraryData data = new();

        // Creates the initial administrator account.
        var (hash, salt) = hasher.Hash(DefaultAdminPassword);

        data.Administrators.Add(new Administrator(
            IdGenerator.Next(data, IdGenerator.Admin),
            "admin",
            hash,
            salt,
            DateTime.UtcNow,
            new Profile(
                "Library",
                "Administrator",
                "admin@library.local",
                "000 000 0000",
                position: "Head Librarian",
                department: "Administration",
                workingSince: DateOnly.FromDateTime(DateTime.Today)
            )
        ));

        // Adds all starting books with unique IDs.
        foreach (var (title, author, year) in BookCatalog.Books)
        {
            data.Books.Add(
                new Book(
                    IdGenerator.Next(data, IdGenerator.Book),
                    title,
                    author,
                    year));
        }

        return data;
    }
}
