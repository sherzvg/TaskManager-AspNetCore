using TaskManager.Application.DTOs;
using TaskManager.Application.Exceptions;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Interfaces;

namespace TaskManager.Application.Services;

public class UserService(IUserRepository userRepo, IUnitOfWork uow) : IUserService
{
    public async Task<UserDto> CreateAsync(CreateUserDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Username) || dto.Password.Length < 6)
            throw new ValidationException("Username обязателен; пароль не короче 6 символов.");

        var existing = await userRepo.GetByUsernameAsync(dto.Username);
        if (existing is not null)
            throw new ValidationException($"Пользователь '{dto.Username}' уже существует.");

        var roleId = dto.Role.Equals("Admin", StringComparison.OrdinalIgnoreCase) ? 1 : 2;

        var user = new User
        {
            Username = dto.Username,
            Email = dto.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            RoleId = roleId
        };

        await userRepo.AddAsync(user);
        await uow.SaveChangesAsync();

        return new UserDto(user.Id, user.Username, user.Email, dto.Role);
    }

    public async Task<UserDto> GetByIdAsync(int id)
    {
        var user = await userRepo.GetByIdAsync(id)
            ?? throw new NotFoundException($"User {id} не найден.");
        return new UserDto(user.Id, user.Username, user.Email, user.Role?.Name ?? "User");
    }

    public async Task<IReadOnlyList<UserDto>> GetAllAsync()
    {
        var users = await userRepo.GetAllAsync();
        return users.Select(u => new UserDto(u.Id, u.Username, u.Email, u.Role?.Name ?? "User")).ToList();
    }

    public async Task<UserDto> UpdateAsync(int id, UpdateUserDto dto)
    {
        var user = await userRepo.GetByIdAsync(id)
            ?? throw new NotFoundException($"User {id} не найден.");
        user.Username = dto.Username;
        user.Email = dto.Email;
        userRepo.Update(user);
        await uow.SaveChangesAsync();
        return new UserDto(user.Id, user.Username, user.Email, user.Role?.Name ?? "User");
    }

    public async Task DeleteAsync(int id)
    {
        var user = await userRepo.GetByIdAsync(id)
            ?? throw new NotFoundException($"User {id} не найден.");
        userRepo.Remove(user);
        await uow.SaveChangesAsync();
    }
}