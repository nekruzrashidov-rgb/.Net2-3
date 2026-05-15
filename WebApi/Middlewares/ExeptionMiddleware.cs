using System.Text.Json;
using Npgsql;
using Serilog;

namespace WebApi.Middlewares;

public class ExeptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExeptionMiddleware> _logger;

    public ExeptionMiddleware
    (
        RequestDelegate next,
        ILogger<ExeptionMiddleware> logger
    )
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning(ex.Message);

            context.Response.StatusCode = 400;

            await context.Response.WriteAsync(JsonSerializer.Serialize(
                new
                {
                    Error = ex.Message
                }
            ));
        }

        catch(NpgsqlException ex)
        {
            _logger.LogError(ex, "Database Error");

            context.Response.StatusCode = 500;

            await context.Response.WriteAsync(
                JsonSerializer.Serialize(
                    new
                    {
                        Error = "Database Error"
                    }
                )
            );
        }

        catch(Exception ex)
        {
            _logger.LogError(ex, "Unhandled Exeption");

            context.Response.StatusCode = 500;

            await context.Response.WriteAsync(
                JsonSerializer.Serialize(
                    new
                    {
                        Error = "Internal server error"
                    }
                )
            );
        }
    }
}
