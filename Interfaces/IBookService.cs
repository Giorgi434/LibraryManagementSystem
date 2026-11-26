using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Interfaces;

// Defines how the book collection is viewed and managed.
public interface IBookService
{
    // Returns all books, ordered by ID.
    IReadOnlyList<Book> GetAll(Account actor);

    // Returns only the books that can be borrowed.
    IReadOnlyList<Book> GetAvailable(Account actor);

    // Finds books by ID, title, author, or year.
    IReadOnlyList<Book> Search(Account actor, string term);

    // Returns one book by its ID.
    Book GetById(Account actor, string bookId);

    // Adds a new book (administrators only).
    Book Add(Account actor, string title, string author, int year);

    // Edits an existing book (administrators only).
    void Update(Account actor, string bookId, string title, string author, int year);

    // Deletes a book that is not borrowed (administrators only).
    void Delete(Account actor, string bookId);
}