using LibraryManagementSystem.Interfaces;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Data;

// Holds the data in memory and coordinates saving it.
public class LibraryContext
{
    // The storage used to keep the data.
    private readonly IDataStore _store;

    // The data currently in use.
    public LibraryData Data { get; }

    // True when the data was created during this run.
    public bool IsFirstRun { get; }

    // Loads existing data, or creates and saves the starting data.
    public LibraryContext(IDataStore store, IPasswordHasher hasher)
    {
        _store = store;
        LibraryData? saved = store.Load();
        IsFirstRun = saved is null;
        Data = saved ?? DataSeeder.Create(hasher);

        DataValidator.Validate(Data);

        if (IsFirstRun)
            _store.Save(Data);
    }

    // Saves a change, and undoes it in memory if saving fails.
    public void SaveOrRollback(Action undo)
    {
        try
        {
            _store.Save(Data);
        }
        catch
        {
            undo();
            throw;
        }
    }
}