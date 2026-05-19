using FluentAssertions;
using Moq;
using TaskManager.Application.DTOs;
using TaskManager.Application.Exceptions;
using TaskManager.Application.Services;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Interfaces;

namespace TaskManager.UnitTests;

public class UserServiceTests
{
    private readonly Mock<IUserRepository> _repo = new();
    private readonly Mock<IUnitOfWork> _uow = new();
    private readonly UserService _sut;

    public UserServiceTests() => _sut = new UserService(_repo.Object, _uow.Object);

    [Fact]
    public async Task CreateAsync_Should_Hash_Password_And_Save()
    {
        _repo.Setup(r => r.GetByUsernameAsync("john")).ReturnsAsync((User?)null);
        var dto = new CreateUserDto("john", "j@l", "password1", "User");

        var result = await _sut.CreateAsync(dto);

        result.Username.Should().Be("john");
        _repo.Verify(r => r.AddAsync(It.Is<User>(u =>
            u.PasswordHash != "password1" && u.PasswordHash.Length > 20)), Times.Once);
        _uow.Verify(u => u.SaveChangesAsync(default), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_Should_Throw_When_Password_TooShort()
    {
        var act = async () => await _sut.CreateAsync(new CreateUserDto("a", "e", "123", "User"));
        await act.Should().ThrowAsync<ValidationException>();
    }

    [Fact]
    public async Task CreateAsync_Should_Throw_When_User_Exists()
    {
        _repo.Setup(r => r.GetByUsernameAsync("john"))
            .ReturnsAsync(new User { Id = 1, Username = "john" });

        var act = async () => await _sut.CreateAsync(new CreateUserDto("john", "e", "password1", "User"));
        await act.Should().ThrowAsync<ValidationException>()
            .WithMessage("*уже существует*");
    }

    [Fact]
    public async Task GetByIdAsync_Should_Throw_When_NotFound()
    {
        _repo.Setup(r => r.GetByIdAsync(42)).ReturnsAsync((User?)null);
        var act = async () => await _sut.GetByIdAsync(42);
        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task GetAllAsync_Should_Map_Roles()
    {
        _repo.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<User>
        {
            new() { Id = 1, Username = "a", Email = "a", Role = new Role { Name = "Admin" } },
            new() { Id = 2, Username = "b", Email = "b", Role = new Role { Name = "User" } }
        });

        var result = await _sut.GetAllAsync();

        result.Should().HaveCount(2);
        result[0].Role.Should().Be("Admin");
        result[1].Role.Should().Be("User");
    }
}
