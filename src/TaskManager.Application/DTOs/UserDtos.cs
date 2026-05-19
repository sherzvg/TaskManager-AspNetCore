namespace TaskManager.Application.DTOs;

public record UserDto(int Id, string Username, string Email, string Role);

public record CreateUserDto(string Username, string Email, string Password, string Role);

public record UpdateUserDto(string Username, string Email);