using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Services;

// Base class that gives services shared data access and permission checks.
public abstract class ServiceBase
{
    // The shared library data.
    protected LibraryContext Context { get; }

    // Stores the shared context.
    protected ServiceBase(LibraryContext context) => Context = context;

    // Confirms that the account is a real stored account.
    protected void RequireRegistered(Account actor)
    {
        bool registered = actor is not null &&
            (Context.Data.Users.Any(u => ReferenceEquals(u, actor)) ||
             Context.Data.Administrators.Any(a => ReferenceEquals(a, actor)));

        if (!registered)
            throw new LibraryException("You must be logged in with a registered account.");
    }

    // Confirms that the account is registered and has the needed permission.
    protected void Authorize(Account actor, Permission permission)
    {
        RequireRegistered(actor);

        if (!actor.Can(permission))
            throw new LibraryException("Access denied: your role does not allow this action.");
    }
}