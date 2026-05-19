using TaskManager.Application.DTOs;

namespace TaskManager.Application.Services;

public interface ITaskService
{
    Task<TaskDto> CreateAsync(CreateTaskDto dto);
    Task<TaskDto> GetByIdAsync(int id);
    Task<IReadOnlyList<TaskDto>> GetAllAsync();
    Task<TaskDto> UpdateAsync(int id, UpdateTaskDto dto);
    Task DeleteAsync(int id);
}