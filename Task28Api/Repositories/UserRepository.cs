using Microsoft.EntityFrameworkCore;
using Task28Api.Data;
using Task28Api.Entities;

namespace Task28Api.Repositories;

/// <summary>
/// EF Core implementation of <see cref="IUserRepository"/>.
/// </summary>
public class UserRepository : IUserRepository
{
    private readonly AppDbContext _context;

    /// <summary>
    /// Initializes a new instance of the <see cref="UserRepository"/> class.
    /// </summary>
    public UserRepository(AppDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public Task<User?> GetByEmailAsync(string email)
        => _context.Users.FirstOrDefaultAsync(u => u.Email == email);

    /// <inheritdoc />
    public Task<User?> GetByIdAsync(int id)
        => _context.Users.FirstOrDefaultAsync(u => u.Id == id);

    /// <inheritdoc />
    public Task<bool> ExistsByEmailAsync(string email)
        => _context.Users.AnyAsync(u => u.Email == email);

    /// <inheritdoc />
    public async Task AddAsync(User user)
        => await _context.Users.AddAsync(user);

    /// <inheritdoc />
    public Task SaveChangesAsync()
        => _context.SaveChangesAsync();
}
