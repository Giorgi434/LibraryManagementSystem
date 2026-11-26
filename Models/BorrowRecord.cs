using System.Text.Json.Serialization;

namespace LibraryManagementSystem.Models;

// Links a user to a book for one borrowing period.
public class BorrowRecord
{
    // The unique borrowing record ID.
    public string Id { get; }

    // The ID of the borrowing user.
    public string UserId { get; }

    // The ID of the borrowed book.
    public string BookId { get; }

    // The title at borrowing time, so history stays readable if the book is deleted.
    public string BookTitle { get; }

    // When the book was borrowed (UTC).
    public DateTime BorrowedAt { get; }

    // When the book was returned (UTC), or null if it is still out.
    public DateTime? ReturnedAt { get; private set; }

    // True while the book has not been returned.
    [JsonIgnore]
    public bool IsActive => ReturnedAt is null;

    // Creates a borrowing record.
    [JsonConstructor]
    public BorrowRecord(string id, string userId, string bookId, string bookTitle,
                        DateTime borrowedAt, DateTime? returnedAt = null)
    {
        Id = Guard.Text(id, "Record ID", 20);
        UserId = Guard.Text(userId, "User ID", 20);
        BookId = Guard.Text(bookId, "Book ID", 20);
        BookTitle = Guard.Text(bookTitle, "Book title");
        BorrowedAt = borrowedAt;
        ReturnedAt = returnedAt;
    }

    // Closes an active record with the return time.
    public void Close(DateTime returnedAt)
    {
        if (!IsActive)
            throw new LibraryException($"Record {Id} is already closed.");

        ReturnedAt = returnedAt;
    }

    // Reopens a record when saving a return fails.
    public void Reopen() => ReturnedAt = null;
}