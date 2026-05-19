using TaskManager.Domain.Entities;

namespace TaskManager.Application.Services;

public interface IJwtTokenGenerator
{
    (string Token, DateTime ExpiresAt) Generate(User user);
}