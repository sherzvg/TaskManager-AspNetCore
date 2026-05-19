using TaskManager.Application.DTOs;

namespace TaskManager.Application.Services;

public interface IUserService
{
    Task<UserDto> CreateAsync(CreateUserDto dto);
    Task<UserDto> GetByIdAsync(int id);
    Task<IReadOnlyList<UserDto>> GetAllAsync();
    Task<UserDto> UpdateAsync(int id, UpdateUserDto dto);
    Task DeleteAsync(int id);
}