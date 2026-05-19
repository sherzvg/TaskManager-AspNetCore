using Microsoft.EntityFrameworkCore;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Interfaces;
using TaskManager.Infrastructure.Data;

namespace TaskManager.Infrastructure.Repositories;

public class TaskRepository(AppDbContext db) : ITaskRepository
{
    public Task<TaskItem?> GetByIdAsync(int id) =>
        db.Tasks.FirstOrDefaultAsync(t => t.Id == id);

    public async Task<IReadOnlyList<TaskItem>> GetAllAsync() =>
        await db.Tasks.AsNoTracking().OrderByDescending(t => t.CreatedAt).ToListAsync();

    public async Task<IReadOnlyList<TaskItem>> GetByUserIdAsync(int userId) =>
        await db.Tasks.AsNoTracking().Where(t => t.AssignedUserId == userId).ToListAsync();

    public async Task AddAsync(TaskItem task) => await db.Tasks.AddAsync(task);
    public void Update(TaskItem task) => db.Tasks.Update(task);
    public void Remove(TaskItem task) => db.Tasks.Remove(task);
}
