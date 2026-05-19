using TaskManager.Domain.Entities;

namespace TaskManager.Domain.Interfaces;

public interface ITaskRepository
{
    Task<TaskItem?> GetByIdAsync(int id);
    Task<IReadOnlyList<TaskItem>> GetAllAsync();
    Task<IReadOnlyList<TaskItem>> GetByUserIdAsync(int userId);
    Task AddAsync(TaskItem task);
    void Update(TaskItem task);
    void Remove(TaskItem task);
}