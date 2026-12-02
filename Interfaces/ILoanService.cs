using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Interfaces;

// Defines borrowing, returning, and borrowing records.
public interface ILoanService
{
    Task<BorrowRecord> BorrowAsync(
        Account actor,
        string bookId,
        CancellationToken cancellationToken = default);

    Task<BorrowRecord> ReturnAsync(
        Account actor,
        string bookId,
        CancellationToken cancellationToken = default);

    IReadOnlyList<BorrowRecord> GetMyRecords(Account actor);

    IReadOnlyList<BorrowRecord> GetAllRecords(Account actor);
}