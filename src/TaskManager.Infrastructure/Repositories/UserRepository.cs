using Microsoft.EntityFrameworkCore;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Interfaces;
using TaskManager.Infrastructure.Data;

namespace TaskManager.Infrastructure.Repositories;

public class UserRepository(AppDbContext db) : IUserRepository
{
    public Task<User?> GetByIdAsync(int id) =>
        db.Users.Include(u => u.Role).FirstOrDefaultAsync(u => u.Id == id);

    public Task<User?> GetByUsernameAsync(string username) =>
        db.Users.Include(u => u.Role).FirstOrDefaultAsync(u => u.Username == username);

    public async Task<IReadOnlyList<User>> GetAllAsync() =>
        await db.Users.Include(u => u.Role).AsNoTracking().ToListAsync();

    public async Task AddAsync(User user) => await db.Users.AddAsync(user);
    public void Update(User user) => db.Users.Update(user);
    public void Remove(User user) => db.Users.Remove(user);
}
