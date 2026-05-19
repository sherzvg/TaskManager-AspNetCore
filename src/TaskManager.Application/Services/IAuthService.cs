using TaskManager.Application.DTOs;

namespace TaskManager.Application.Services;

public interface IAuthService
{
    Task<AuthResponseDto> LoginAsync(LoginDto dto);
}