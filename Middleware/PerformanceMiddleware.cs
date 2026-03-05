using System.Diagnostics;
using System.Threading.Tasks;

namespace MyItemService.Middleware;

public class PerformanceMiddleware
{
	private readonly RequestDelegate _next;
	private readonly ILogger<PerformanceMiddleware> _logger;

	public PerformanceMiddleware(RequestDelegate next, ILogger<PerformanceMiddleware> logger)
	{
		_next = next;
		_logger = logger;
	}

	public async Task InvokeAsync(HttpContext context)
	{
		var stopwatch = Stopwatch.StartNew();
		var requestId = context.TraceIdentifier;

		await _next(context);

		stopwatch.Stop();

		// Простое логирование времени без эмодзи
		_logger.LogInformation("Request {RequestId}: {Method} {Path} executed in {ElapsedMs}ms",
			requestId,
			context.Request.Method,
			context.Request.Path,
			stopwatch.ElapsedMilliseconds);
	}
}