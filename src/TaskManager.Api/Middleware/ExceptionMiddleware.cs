using System.Net;
using System.Text.Json;
using TaskManager.Application.Exceptions;

namespace TaskManager.Api.Middleware;

public class ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> log)
{
    public async Task InvokeAsync(HttpContext ctx)
    {
        try { await next(ctx); }
        catch (NotFoundException ex)     { await Write(ctx, HttpStatusCode.NotFound,     ex.Message); }
        catch (ValidationException ex)   { await Write(ctx, HttpStatusCode.BadRequest,   ex.Message); }
        catch (UnauthorizedException ex) { await Write(ctx, HttpStatusCode.Unauthorized, ex.Message); }
        catch (Exception ex)
        {
            log.LogError(ex, "Unhandled exception");
            await Write(ctx, HttpStatusCode.InternalServerError, "Internal server error.");
        }
    }

    private static Task Write(HttpContext ctx, HttpStatusCode code, string message)
    {
        ctx.Response.StatusCode = (int)code;
        ctx.Response.ContentType = "application/json";
        return ctx.Response.WriteAsync(JsonSerializer.Serialize(new { error = message }));
    }
}
