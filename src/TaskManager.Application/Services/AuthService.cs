using TaskManager.Application.DTOs;
using TaskManager.Application.Exceptions;
using TaskManager.Domain.Interfaces;

namespace TaskManager.Application.Services;

public class AuthService(IUserRepository userRepo, IJwtTokenGenerator tokenGen) : IAuthService
{
    public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
    {
        var user = await userRepo.GetByUsernameAsync(dto.Username)
            ?? throw new UnauthorizedException("Неверный логин или пароль.");

        if (!BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
            throw new UnauthorizedException("Неверный логин или пароль.");

        var (token, exp) = tokenGen.Generate(user);
        return new AuthResponseDto(token, user.Username, user.Role?.Name ?? "User", exp);
    }
}