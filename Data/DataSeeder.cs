using LibraryManagementSystem.Interfaces;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Data;

// Builds the data used on the first run.
public static class DataSeeder
{
    // The starting administrator password, which should be changed after first login.
    public const string DefaultAdminPassword = "Admin@123";

    // Creates the default administrator and the starting books.
    public static LibraryData Create(IPasswordHasher hasher)
    {
        LibraryData data = new();

        // Create the first administrator account.
        var (hash, salt) = hasher.Hash(DefaultAdminPassword);
        data.Administrators.Add(new Administrator(
            IdGenerator.Next(data, IdGenerator.Admin), "admin", hash, salt, DateTime.UtcNow,
            new Profile("Library Administrator", "admin@library.local", "000 000 0000")));

        // Give every catalog book its own unique ID.
        foreach (var (title, author, year) in BookCatalog.Books)
            data.Books.Add(new Book(IdGenerator.Next(data, IdGenerator.Book), title, author, year));

        return data;
    }
}