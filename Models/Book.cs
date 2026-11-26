using System.Text.Json.Serialization;

namespace LibraryManagementSystem.Models;

// Represents one book in the library collection.
public class Book
{
    // The unique book ID.
    public string Id { get; }

    // The book title.
    public string Title { get; private set; }

    // The author's full name.
    public string Author { get; private set; }

    // The year of first publication.
    public int PublicationYear { get; private set; }

    // True when the book can be borrowed.
    public bool IsAvailable { get; private set; }

    // Creates a book and validates its details.
    [JsonConstructor]
    public Book(string id, string title, string author, int publicationYear, bool isAvailable = true)
    {
        Id = Guard.Text(id, "Book ID", 20);
        Title = Guard.Text(title, "Title");
        Author = Guard.Text(author, "Author", 100);
        PublicationYear = Guard.Year(publicationYear);
        IsAvailable = isAvailable;
    }

    // Changes the book details after validating all of them.
    public void UpdateDetails(string title, string author, int publicationYear)
    {
        // Validate everything first so a failure cannot leave a partial update.
        string newTitle = Guard.Text(title, "Title");
        string newAuthor = Guard.Text(author, "Author", 100);
        int newYear = Guard.Year(publicationYear);

        Title = newTitle;
        Author = newAuthor;
        PublicationYear = newYear;
    }

    // Marks an available book as borrowed.
    public void MarkBorrowed()
    {
        if (!IsAvailable)
            throw new LibraryException($"Book {Id} is already borrowed.");

        IsAvailable = false;
    }

    // Marks a borrowed book as available again.
    public void MarkReturned()
    {
        if (IsAvailable)
            throw new LibraryException($"Book {Id} is not currently borrowed.");

        IsAvailable = true;
    }
}