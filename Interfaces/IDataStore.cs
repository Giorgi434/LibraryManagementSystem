using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Interfaces;

// Defines how library data is loaded and saved asynchronously.
public interface IDataStore
{
    // Loads saved data, or returns null when no data exists.
    Task<LibraryData?> LoadAsync(CancellationToken cancellationToken = default);

    // Saves all library data asynchronously.
    Task SaveAsync(
        LibraryData data,
        CancellationToken cancellationToken = default);
}