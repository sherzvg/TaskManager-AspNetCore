using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TaskManager.Application.DTOs;
using TaskManager.Infrastructure.Data;

namespace TaskManager.IntegrationTests;

public class TasksApiTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public TasksApiTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory.WithWebHostBuilder(b => b.ConfigureServices(services =>
        {
            var desc = services.SingleOrDefault(d => d.ServiceType == typeof(DbContextOptions<AppDbContext>));
            if (desc != null) services.Remove(desc);

            services.AddDbContext<AppDbContext>(opt => opt.UseInMemoryDatabase("IntegrationTestsDb"));

            using var sp = services.BuildServiceProvider();
            using var scope = sp.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            db.Database.EnsureCreated();
        }));
    }

    [Fact]
    public async Task Register_And_Login_Should_Return_Token()
    {
        var client = _factory.CreateClient();

        var reg = await client.PostAsJsonAsync("/api/Auth/register",
            new CreateUserDto($"u_{Guid.NewGuid():N}", "e@l", "password1", "User"));
        reg.StatusCode.Should().BeOneOf(HttpStatusCode.Created, HttpStatusCode.OK);

        var created = await reg.Content.ReadFromJsonAsync<UserDto>();

        var login = await client.PostAsJsonAsync("/api/Auth/login",
            new LoginDto(created!.Username, "password1"));
        login.StatusCode.Should().Be(HttpStatusCode.OK);

        var auth = await login.Content.ReadFromJsonAsync<AuthResponseDto>();
        auth!.Token.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task GetTasks_Without_Auth_Should_Return_401()
    {
        var client = _factory.CreateClient();
        var resp = await client.GetAsync("/api/Tasks");
        resp.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task FullFlow_Create_And_Get_Task()
    {
        var client = _factory.CreateClient();

        var uname = $"u_{Guid.NewGuid():N}";
        await client.PostAsJsonAsync("/api/Auth/register", new CreateUserDto(uname, "e", "password1", "User"));
        var login = await client.PostAsJsonAsync("/api/Auth/login", new LoginDto(uname, "password1"));
        var auth = await login.Content.ReadFromJsonAsync<AuthResponseDto>();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", auth!.Token);

        var create = await client.PostAsJsonAsync("/api/Tasks",
            new CreateTaskDto("Integration test", "Desc", null, null));
        create.StatusCode.Should().Be(HttpStatusCode.Created);
        var created = await create.Content.ReadFromJsonAsync<TaskDto>();

        var all = await client.GetAsync("/api/Tasks");
        all.StatusCode.Should().Be(HttpStatusCode.OK);
        var list = await all.Content.ReadFromJsonAsync<List<TaskDto>>();
        list.Should().Contain(t => t.Id == created!.Id);
    }
}
