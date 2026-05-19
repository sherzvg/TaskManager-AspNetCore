using TaskManager.Application.DTOs;
using TaskManager.Application.Exceptions;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Interfaces;

namespace TaskManager.Application.Services;

public class TaskService(ITaskRepository taskRepo, IUnitOfWork uow) : ITaskService
{
    public async Task<TaskDto> CreateAsync(CreateTaskDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Title))
            throw new ValidationException("Title обязателен.");

        var task = new TaskItem
        {
            Title = dto.Title,
            Description = dto.Description,
            DueDate = dto.DueDate,
            AssignedUserId = dto.AssignedUserId,
            Status = TaskItemStatus.New
        };

        await taskRepo.AddAsync(task);
        await uow.SaveChangesAsync();
        return Map(task);
    }

    public async Task<TaskDto> GetByIdAsync(int id)
    {
        var task = await taskRepo.GetByIdAsync(id)
            ?? throw new NotFoundException($"Task {id} не найдена.");
        return Map(task);
    }

    public async Task<IReadOnlyList<TaskDto>> GetAllAsync()
    {
        var tasks = await taskRepo.GetAllAsync();
        return tasks.Select(Map).ToList();
    }

    public async Task<TaskDto> UpdateAsync(int id, UpdateTaskDto dto)
    {
        var task = await taskRepo.GetByIdAsync(id)
            ?? throw new NotFoundException($"Task {id} не найдена.");
        task.Title = dto.Title;
        task.Description = dto.Description;
        task.Status = dto.Status;
        task.DueDate = dto.DueDate;
        task.AssignedUserId = dto.AssignedUserId;
        taskRepo.Update(task);
        await uow.SaveChangesAsync();
        return Map(task);
    }

    public async Task DeleteAsync(int id)
    {
        var task = await taskRepo.GetByIdAsync(id)
            ?? throw new NotFoundException($"Task {id} не найдена.");
        taskRepo.Remove(task);
        await uow.SaveChangesAsync();
    }

    private static TaskDto Map(TaskItem t) =>
        new(t.Id, t.Title, t.Description, t.Status, t.DueDate, t.AssignedUserId, t.CreatedAt);
}