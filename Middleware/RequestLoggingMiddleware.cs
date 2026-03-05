using System;
using System.Text;
using System.Threading.Tasks;

namespace MyItemService.Middleware;

public class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestLoggingMiddleware> _logger;

    public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Генерируем ID запроса
        var requestId = Guid.NewGuid().ToString();
        context.TraceIdentifier = requestId;
        context.Response.Headers["X-Request-Id"] = requestId;

        // Логируем запрос
        _logger.LogInformation("Request started: {RequestId} {Method} {Path}",
            requestId,
            context.Request.Method,
            context.Request.Path);

        await _next(context);

        // Логируем ответ
        _logger.LogInformation("Request completed: {RequestId} {Method} {Path} - {StatusCode}",
            requestId,
            context.Request.Method,
            context.Request.Path,
            context.Response.StatusCode);
    }
}