using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Interfaces;

// Defines borrowing, returning, and borrowing records.
public interface ILoanService
{
    // Lends an available book to a user.
    BorrowRecord Borrow(Account actor, string bookId);

    // Returns a book that the same user borrowed.
    BorrowRecord Return(Account actor, string bookId);

    // Returns the signed-in user's borrowing history.
    IReadOnlyList<BorrowRecord> GetMyRecords(Account actor);

    // Returns every borrowing record (administrators only).
    IReadOnlyList<BorrowRecord> GetAllRecords(Account actor);
}