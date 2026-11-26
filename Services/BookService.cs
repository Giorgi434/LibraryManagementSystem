using LibraryManagementSystem.Data;
using LibraryManagementSystem.Interfaces;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Services;

// Handles viewing, searching, and managing books.
public class BookService : ServiceBase, IBookService
{
    // Creates the book service.
    public BookService(LibraryContext context) : base(context) { }

    // Returns the whole collection in ID order.
    public IReadOnlyList<Book> GetAll(Account actor)
    {
        Authorize(actor, Permission.ViewBooks);

        // Sorting by length first keeps BK-10000 after BK-9999.
        return Context.Data.Books.OrderBy(b => b.Id.Length).ThenBy(b => b.Id).ToList();
    }

    // Returns books that are not borrowed.
    public IReadOnlyList<Book> GetAvailable(Account actor) =>
        GetAll(actor).Where(b => b.IsAvailable).ToList();

    // Returns books whose details contain the search text.
    public IReadOnlyList<Book> Search(Account actor, string term)
    {
        string text = Guard.Text(term, "Search text");

        return GetAll(actor).Where(b =>
            b.Id.Contains(text, StringComparison.OrdinalIgnoreCase) ||
            b.Title.Contains(text, StringComparison.OrdinalIgnoreCase) ||
            b.Author.Contains(text, StringComparison.OrdinalIgnoreCase) ||
            b.PublicationYear.ToString() == text).ToList();
    }

    // Finds one book or reports that it does not exist.
    public Book GetById(Account actor, string bookId)
    {
        Authorize(actor, Permission.ViewBooks);
        string id = (bookId ?? string.Empty).Trim();

        return Context.Data.Books.FirstOrDefault(b => b.Id.Equals(id, StringComparison.OrdinalIgnoreCase))
               ?? throw new LibraryException($"No book was found with ID '{id}'.");
    }

    // Creates a new book with a new unique ID.
    public Book Add(Account actor, string title, string author, int year)
    {
        Authorize(actor, Permission.ManageBooks);

        // Validate before issuing an ID, then check for a duplicate book.
        Book candidate = new("NEW", title, author, year);
        EnsureNotDuplicate(candidate.Title, candidate.Author, candidate.PublicationYear, null);

        string id = IdGenerator.Next(Context.Data, IdGenerator.Book);
        Book book = new(id, candidate.Title, candidate.Author, candidate.PublicationYear);

        Context.Data.Books.Add(book);
        Context.SaveOrRollback(() => Context.Data.Books.Remove(book));
        return book;
    }

    // Changes a book's details without changing its ID or status.
    public void Update(Account actor, string bookId, string title, string author, int year)
    {
        Authorize(actor, Permission.ManageBooks);
        Book book = GetById(actor, bookId);
        EnsureNotDuplicate((title ?? string.Empty).Trim(), (author ?? string.Empty).Trim(), year, book);

        var (oldTitle, oldAuthor, oldYear) = (book.Title, book.Author, book.PublicationYear);
        book.UpdateDetails(title!, author!, year);
        Context.SaveOrRollback(() => book.UpdateDetails(oldTitle, oldAuthor, oldYear));
    }

    // Removes a book, but only when it is not borrowed.
    public void Delete(Account actor, string bookId)
    {
        Authorize(actor, Permission.ManageBooks);
        Book book = GetById(actor, bookId);

        if (!book.IsAvailable)
            throw new LibraryException("A borrowed book cannot be deleted. It must be returned first.");

        int index = Context.Data.Books.IndexOf(book);
        Context.Data.Books.RemoveAt(index);
        Context.SaveOrRollback(() => Context.Data.Books.Insert(index, book));
    }

    // Prevents two entries with the same title, author, and year.
    private void EnsureNotDuplicate(string title, string author, int year, Book? ignore)
    {
        bool exists = Context.Data.Books.Any(b => !ReferenceEquals(b, ignore) &&
            b.PublicationYear == year &&
            b.Title.Equals(title, StringComparison.OrdinalIgnoreCase) &&
            b.Author.Equals(author, StringComparison.OrdinalIgnoreCase));

        if (exists)
            throw new LibraryException("This book is already in the library.");
    }
}