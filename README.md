# TaskManager — Web API на ASP.NET Core 8

Учебный прототип REST API для управления пользователями и задачами.
Контрольная точка 5П учебной практики (НИР), РУДН, 2026.

## Стек

- .NET 8 / ASP.NET Core 8 Web API
- Entity Framework Core 8 + PostgreSQL 16
- JWT (Bearer) аутентификация
- Clean Architecture (Domain / Application / Infrastructure / Presentation)
- xUnit + Moq + WebApplicationFactory

## Запуск

```bash
docker compose up -d
dotnet ef database update --project src/TaskManager.Infrastructure --startup-project src/TaskManager.Api
dotnet run --project src/TaskManager.Api --launch-profile https
```

Swagger UI: https://localhost:7195/swagger

## Структура

```
src/
  TaskManager.Domain          # Сущности и интерфейсы репозиториев
  TaskManager.Application     # Бизнес-сервисы, DTO, IJwtTokenGenerator
  TaskManager.Infrastructure  # AppDbContext, репозитории EF Core
  TaskManager.Api             # Controllers, JWT, Swagger, Middleware
tests/
  TaskManager.UnitTests       # xUnit + Moq на Application-слой
  TaskManager.IntegrationTests # WebApplicationFactory + InMemory EF Core
```