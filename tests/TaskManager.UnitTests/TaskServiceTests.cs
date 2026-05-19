using FluentAssertions;
using Moq;
using TaskManager.Application.DTOs;
using TaskManager.Application.Exceptions;
using TaskManager.Application.Services;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Interfaces;

namespace TaskManager.UnitTests;

public class TaskServiceTests
{
    private readonly Mock<ITaskRepository> _repo = new();
    private readonly Mock<IUnitOfWork> _uow = new();
    private readonly TaskService _sut;

    public TaskServiceTests() => _sut = new TaskService(_repo.Object, _uow.Object);

    [Fact]
    public async Task CreateAsync_Should_Set_New_Status_And_Save()
    {
        var dto = new CreateTaskDto("Title", "Desc", DateTime.UtcNow.AddDays(1), 1);

        var result = await _sut.CreateAsync(dto);

        result.Status.Should().Be(TaskItemStatus.New);
        _repo.Verify(r => r.AddAsync(It.Is<TaskItem>(t => t.Title == "Title")), Times.Once);
        _uow.Verify(u => u.SaveChangesAsync(default), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_Should_Throw_When_Title_Empty()
    {
        var act = async () => await _sut.CreateAsync(new CreateTaskDto("", "", null, null));
        await act.Should().ThrowAsync<ValidationException>();
    }

    [Fact]
    public async Task UpdateAsync_Should_Persist_Status_Change()
    {
        var existing = new TaskItem { Id = 1, Title = "T", Status = TaskItemStatus.New };
        _repo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(existing);

        var result = await _sut.UpdateAsync(1,
            new UpdateTaskDto("T", "D", TaskItemStatus.Done, null, null));

        result.Status.Should().Be(TaskItemStatus.Done);
        _repo.Verify(r => r.Update(It.IsAny<TaskItem>()), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_Should_Throw_When_Task_NotFound()
    {
        _repo.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((TaskItem?)null);
        var act = async () => await _sut.DeleteAsync(99);
        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task GetAllAsync_Should_Return_Mapped_DTOs()
    {
        _repo.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<TaskItem>
        {
            new() { Id = 1, Title = "A" },
            new() { Id = 2, Title = "B" }
        });

        var result = await _sut.GetAllAsync();
        result.Should().HaveCount(2);
        result.Select(t => t.Title).Should().Equal("A", "B");
    }
}
