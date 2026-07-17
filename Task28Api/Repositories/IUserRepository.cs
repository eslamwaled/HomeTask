using Task28Api.Entities;

namespace Task28Api.Repositories;

/// <summary>
/// Data access operations for <see cref="User"/> entities.
/// </summary>
public interface IUserRepository
{
    /// <summary>Retrieves a user by email address, or <c>null</c> if none exists.</summary>
    Task<User?> GetByEmailAsync(string email);

    /// <summary>Retrieves a user by identifier, or <c>null</c> if none exists.</summary>
    Task<User?> GetByIdAsync(int id);

    /// <summary>Returns whether a user with the given email address already exists.</summary>
    Task<bool> ExistsByEmailAsync(string email);

    /// <summary>Adds a new user to the context.</summary>
    Task AddAsync(User user);

    /// <summary>Persists pending changes to the database.</summary>
    Task SaveChangesAsync();
}
