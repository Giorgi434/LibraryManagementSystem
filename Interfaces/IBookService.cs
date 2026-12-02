using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Interfaces;

// Defines how the book collection is viewed and managed.
public interface IBookService
{
    IReadOnlyList<Book> GetAll(Account actor);

    IReadOnlyList<Book> GetAvailable(Account actor);

    IReadOnlyList<Book> Search(Account actor, string term);

    Book GetById(Account actor, string bookId);

    Task<Book> AddAsync(
        Account actor,
        string title,
        string author,
        int year,
        CancellationToken cancellationToken = default);

    Task UpdateAsync(
        Account actor,
        string bookId,
        string title,
        string author,
        int year,
        CancellationToken cancellationToken = default);

    Task DeleteAsync(
        Account actor,
        string bookId,
        CancellationToken cancellationToken = default);
}