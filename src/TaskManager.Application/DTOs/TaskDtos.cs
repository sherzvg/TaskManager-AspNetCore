using TaskManager.Domain.Entities;

namespace TaskManager.Application.DTOs;

public record TaskDto(
    int Id,
    string Title,
    string Description,
    TaskItemStatus Status,
    DateTime? DueDate,
    int? AssignedUserId,
    DateTime CreatedAt);

public record CreateTaskDto(string Title, string Description, DateTime? DueDate, int? AssignedUserId);

public record UpdateTaskDto(string Title, string Description, TaskItemStatus Status, DateTime? DueDate, int? AssignedUserId);