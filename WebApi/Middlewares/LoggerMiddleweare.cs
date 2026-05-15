namespace WebApi.Middlewares;

public class LoggerMiddleware
{
    private readonly RequestDelegate _next;

    public LoggerMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        Console.WriteLine($"Request shud {context.Request.Method} {context.Request.Path}");

        await _next(context);

        Console.WriteLine($"Response shud {context.Response.StatusCode}");
    }
}