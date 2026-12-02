using LibraryManagementSystem.Data;
using LibraryManagementSystem.Interfaces;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Services;

// Handles book borrowing, returns, deadlines, and borrowing history.
public class LoanService : ServiceBase, ILoanService
{
    // Standard borrowing period in days.
    private const int LoanPeriodDays = 14;

    // Provides access to book management operations.
    private readonly IBookService _books;

    // Initializes the loan service.
    public LoanService(
        LibraryContext context,
        IBookService books) : base(context)
    {
        _books = books;
    }

    // Borrows an available book and saves the loan asynchronously.
    public async Task<BorrowRecord> BorrowAsync(
        Account actor,
        string bookId,
        CancellationToken cancellationToken = default)
    {
        Authorize(actor, Permission.BorrowBooks);

        if (actor.Profile is null)
            throw new LibraryException(
                "Create a profile before borrowing books.");

        Book book = _books.GetById(actor, bookId);

        if (!book.IsAvailable)
            throw new LibraryException(
                $"'{book.Title}' is already borrowed.");

        DateTime borrowedAt = DateTime.UtcNow;
        DateTime dueAt = borrowedAt.AddDays(LoanPeriodDays);

        book.MarkBorrowed();

        BorrowRecord record = new(
            IdGenerator.Next(Context.Data, IdGenerator.Record),
            actor.Id,
            book.Id,
            book.Title,
            borrowedAt,
            dueAt: dueAt);

        Context.Data.BorrowRecords.Add(record);

        await Context.SaveOrRollbackAsync(
            () =>
            {
                Context.Data.BorrowRecords.Remove(record);
                book.MarkReturned();
            },
            cancellationToken);

        return record;
    }

    // Returns a borrowed book and saves the return asynchronously.
    public async Task<BorrowRecord> ReturnAsync(
        Account actor,
        string bookId,
        CancellationToken cancellationToken = default)
    {
        Authorize(actor, Permission.ReturnBooks);

        Book book = _books.GetById(actor, bookId);

        BorrowRecord record = Context.Data.BorrowRecords
            .FirstOrDefault(r =>
                r.IsActive &&
                r.BookId == book.Id &&
                r.UserId == actor.Id)
            ?? throw new LibraryException(
                "You have not borrowed this book, so you cannot return it.");

        DateTime returnedAt = DateTime.UtcNow;

        book.MarkReturned();
        record.Close(returnedAt);

        await Context.SaveOrRollbackAsync(
            () =>
            {
                record.Reopen();
                book.MarkBorrowed();
            },
            cancellationToken);

        return record;
    }

    // Returns the borrowing history of the signed-in user.
    public IReadOnlyList<BorrowRecord> GetMyRecords(Account actor)
    {
        Authorize(actor, Permission.BorrowBooks);

        return Context.Data.BorrowRecords
            .Where(r => r.UserId == actor.Id)
            .OrderByDescending(r => r.BorrowedAt)
            .ToList();
    }

    // Returns all borrowing records for administrators.
    public IReadOnlyList<BorrowRecord> GetAllRecords(Account actor)
    {
        Authorize(actor, Permission.ViewAllRecords);

        return Context.Data.BorrowRecords
            .OrderByDescending(r => r.BorrowedAt)
            .ToList();
    }
}