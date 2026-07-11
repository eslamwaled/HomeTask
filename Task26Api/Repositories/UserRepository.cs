using Microsoft.EntityFrameworkCore;
using Task26Api.Data;
using Task26Api.Entities;

namespace Task26Api.Repositories;

public class UserRepository : IUserRepository
{
    private readonly AppDbContext _context;

    public UserRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<User?> GetByEmailAsync(string email)
        => _context.Users.FirstOrDefaultAsync(u => u.Email == email);

    public Task<User?> GetByIdAsync(int id)
        => _context.Users.FirstOrDefaultAsync(u => u.Id == id);

    public Task<bool> ExistsByEmailAsync(string email)
        => _context.Users.AnyAsync(u => u.Email == email);

    public async Task AddAsync(User user)
        => await _context.Users.AddAsync(user);

    public Task SaveChangesAsync()
        => _context.SaveChangesAsync();
}
