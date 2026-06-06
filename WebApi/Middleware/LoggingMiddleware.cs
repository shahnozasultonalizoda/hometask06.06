namespace WebApi.Middleware;

public class LoggingMiddleware(RequestDelegate next, ILogger<LoggingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        logger.LogInformation("Request: {Method} {Path} | Time: {Time}",
            context.Request.Method,
            context.Request.Path,
            DateTime.UtcNow);

        await next(context);

        logger.LogInformation("Response: {StatusCode}", context.Response.StatusCode);
    }
}