using System.Text.Json.Serialization;

namespace LibraryManagementSystem.Models;

// Stores a book borrowing record, including its deadline and return date.
public class BorrowRecord
{
    // Unique borrowing record identifier.
    public string Id { get; }

    // Identifier of the user who borrowed the book.
    public string UserId { get; }

    // Identifier of the borrowed book.
    public string BookId { get; }

    // Title of the book at the time of borrowing.
    public string BookTitle { get; }

    // Date when the book was borrowed.
    public DateTime BorrowedAt { get; }

    // Deadline for returning the book.
    public DateTime DueAt { get; }

    // Actual return date; null while the book is still borrowed.
    public DateTime? ReturnedAt { get; private set; }

    // Indicates whether the book is currently borrowed.
    [JsonIgnore]
    public bool IsActive => ReturnedAt is null;

    // Indicates whether the active loan is overdue.
    [JsonIgnore]
    public bool IsOverdue => IsActive && DateTime.UtcNow > DueAt;

    // Number of days remaining before the deadline.
    [JsonIgnore]
    public int DaysRemaining =>
        IsActive
            ? Math.Max(0, (DueAt.Date - DateTime.UtcNow.Date).Days)
            : 0;

    // Number of days the return is late.
    [JsonIgnore]
    public int DaysLate =>
        ReturnedAt.HasValue
            ? Math.Max(0, (ReturnedAt.Value.Date - DueAt.Date).Days)
            : IsActive
                ? Math.Max(0, (DateTime.UtcNow.Date - DueAt.Date).Days)
                : 0;

    // Creates a borrowing record.
    [JsonConstructor]
    public BorrowRecord(
        string id,
        string userId,
        string bookId,
        string bookTitle,
        DateTime borrowedAt,
        DateTime? returnedAt = null,
        DateTime dueAt = default)
    {
        Id = id;
        UserId = userId;
        BookId = bookId;
        BookTitle = bookTitle;
        BorrowedAt = borrowedAt;
        ReturnedAt = returnedAt;

        // Uses a 14-day loan period for records without a deadline.
        DueAt = dueAt == default
            ? borrowedAt.AddDays(14)
            : dueAt;
    }

    // Closes the borrowing record when the book is returned.
    public void Close(DateTime returnedAt)
    {
        if (!IsActive)
            throw new InvalidOperationException(
                "This borrowing record is already closed.");

        ReturnedAt = returnedAt;
    }

    // Reopens the record if the return operation must be rolled back.
    public void Reopen()
    {
        ReturnedAt = null;
    }
}