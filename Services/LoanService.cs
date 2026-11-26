using LibraryManagementSystem.Data;
using LibraryManagementSystem.Interfaces;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Services;

// Handles borrowing, returning, and borrowing history.
public class LoanService : ServiceBase, ILoanService
{
    // The service used to find books.
    private readonly IBookService _books;

    // Creates the loan service.
    public LoanService(LibraryContext context, IBookService books) : base(context) => _books = books;

    // Marks a book as borrowed and creates its record.
    public BorrowRecord Borrow(Account actor, string bookId)
    {
        // Only registered users with a profile may borrow.
        Authorize(actor, Permission.BorrowBooks);
        if (actor.Profile is null)
            throw new LibraryException("Create a profile before borrowing books.");

        Book book = _books.GetById(actor, bookId);
        if (!book.IsAvailable)
            throw new LibraryException($"'{book.Title}' is already borrowed.");

        // Update the status and the record together.
        book.MarkBorrowed();
        BorrowRecord record = new(IdGenerator.Next(Context.Data, IdGenerator.Record),
                                  actor.Id, book.Id, book.Title, DateTime.UtcNow);
        Context.Data.BorrowRecords.Add(record);

        Context.SaveOrRollback(() =>
        {
            Context.Data.BorrowRecords.Remove(record);
            book.MarkReturned();
        });
        return record;
    }

    // Closes the user's active record and makes the book available.
    public BorrowRecord Return(Account actor, string bookId)
    {
        Authorize(actor, Permission.ReturnBooks);
        Book book = _books.GetById(actor, bookId);

        // A user can return only a book that they currently hold.
        BorrowRecord record = Context.Data.BorrowRecords.FirstOrDefault(
                r => r.IsActive && r.BookId == book.Id && r.UserId == actor.Id)
            ?? throw new LibraryException("You have not borrowed this book, so you cannot return it.");

        book.MarkReturned();
        record.Close(DateTime.UtcNow);

        Context.SaveOrRollback(() =>
        {
            record.Reopen();
            book.MarkBorrowed();
        });
        return record;
    }

    // Returns the current user's records, newest first.
    public IReadOnlyList<BorrowRecord> GetMyRecords(Account actor)
    {
        Authorize(actor, Permission.BorrowBooks);
        return Context.Data.BorrowRecords.Where(r => r.UserId == actor.Id)
            .OrderByDescending(r => r.BorrowedAt).ToList();
    }

    // Returns all records, newest first, for an administrator.
    public IReadOnlyList<BorrowRecord> GetAllRecords(Account actor)
    {
        Authorize(actor, Permission.ViewAllRecords);
        return Context.Data.BorrowRecords.OrderByDescending(r => r.BorrowedAt).ToList();
    }
}