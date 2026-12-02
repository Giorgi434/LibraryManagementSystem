using LibraryManagementSystem.Interfaces;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Data;

// Holds library data in memory and coordinates asynchronous saving.
public class LibraryContext
{
    private readonly IDataStore _store;

    public LibraryData Data { get; }

    public bool IsFirstRun { get; }

    // Initializes the context with already loaded data.
    private LibraryContext(
        IDataStore store,
        LibraryData data,
        bool isFirstRun)
    {
        _store = store;
        Data = data;
        IsFirstRun = isFirstRun;
    }

    // Creates the context and loads data asynchronously.
    public static async Task<LibraryContext> CreateAsync(
        IDataStore store,
        IPasswordHasher hasher,
        CancellationToken cancellationToken = default)
    {
        LibraryData? saved = await store.LoadAsync(
            cancellationToken);

        bool isFirstRun = saved is null;

        LibraryData data = saved ?? DataSeeder.Create(hasher);

        DataValidator.Validate(data);

        LibraryContext context = new(
            store,
            data,
            isFirstRun);

        if (isFirstRun)
        {
            await store.SaveAsync(
                data,
                cancellationToken);
        }

        return context;
    }

    // Saves changes and restores the previous state if saving fails.
    public async Task SaveOrRollbackAsync(
        Action undo,
        CancellationToken cancellationToken = default)
    {
        try
        {
            await _store.SaveAsync(
                Data,
                cancellationToken);
        }
        catch
        {
            undo();
            throw;
        }
    }
}