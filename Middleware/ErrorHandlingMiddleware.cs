using System.Collections.Generic;
using System;
using System.Net;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using MyItemService.Dtos;

namespace MyItemService.Middleware;

/// <summary>
/// Middleware для перехвата исключений и преобразования их в единый формат ошибок
/// </summary>
public class ErrorHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ErrorHandlingMiddleware> _logger;
    private readonly IWebHostEnvironment _env;

    public ErrorHandlingMiddleware(
        RequestDelegate next,
        ILogger<ErrorHandlingMiddleware> logger,
        IWebHostEnvironment env)
    {
        _next = next;
        _logger = logger;
        _env = env;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);

            // Обработка случаев, когда ответ уже имеет статус ошибки (например, 404 от контроллера)
            if (context.Response.StatusCode >= 400 && !context.Response.HasStarted)
            {
                await HandleNonSuccessStatusCode(context);
            }
        }
        catch (Exception exception)
        {
            await HandleExceptionAsync(context, exception);
        }
    }

    private async Task HandleNonSuccessStatusCode(HttpContext context)
    {
        var requestId = context.TraceIdentifier;
        var statusCode = context.Response.StatusCode;

        var errorResponse = new ErrorResponse
        {
            RequestId = requestId,
            Timestamp = DateTime.UtcNow,
            Path = $"{context.Request.Method} {context.Request.Path}",
            ErrorCode = statusCode switch
            {
                400 => "BAD_REQUEST",
                401 => "UNAUTHORIZED",
                403 => "FORBIDDEN",
                404 => "NOT_FOUND",
                405 => "METHOD_NOT_ALLOWED",
                409 => "CONFLICT",
                415 => "UNSUPPORTED_MEDIA_TYPE",
                422 => "UNPROCESSABLE_ENTITY",
                _ => "HTTP_ERROR"
            },
            Message = GetDefaultMessageForStatusCode(statusCode)
        };

        context.Response.ContentType = "application/json";

        var jsonResponse = JsonSerializer.Serialize(errorResponse, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = _env.IsDevelopment()
        });

        await context.Response.WriteAsync(jsonResponse);
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var requestId = context.TraceIdentifier;

        _logger.LogError(exception, "Исключение для запроса {RequestId}: {Message}",
            requestId, exception.Message);

        var response = context.Response;
        response.ContentType = "application/json";

        var errorResponse = new ErrorResponse
        {
            RequestId = requestId,
            Timestamp = DateTime.UtcNow,
            Path = $"{context.Request.Method} {context.Request.Path}"
        };

        // Определяем HTTP статус-код и код ошибки в зависимости от типа исключения
        (response.StatusCode, errorResponse.ErrorCode, errorResponse.Message) = exception switch
        {
            // Ошибки валидации
            ArgumentException argEx when argEx.ParamName == "id" =>
                (400, "INVALID_ID", argEx.Message),

            ArgumentNullException argNullEx =>
                (400, "INVALID_ARGUMENT", argNullEx.Message),

            KeyNotFoundException notFoundEx =>
                (404, "RESOURCE_NOT_FOUND", notFoundEx.Message ?? "Ресурс не найден"),

            UnauthorizedAccessException _ =>
                (401, "UNAUTHORIZED", "Недостаточно прав для выполнения операции"),

            InvalidOperationException invalidOpEx when invalidOpEx.Message.Contains("conflict") =>
                (409, "CONFLICT", invalidOpEx.Message),

            InvalidOperationException invalidOpEx =>
                (400, "INVALID_OPERATION", invalidOpEx.Message),

            // Ошибки валидации FluentValidation (если используете)
            // ValidationException validationEx => 
            //     (400, "VALIDATION_FAILED", validationEx.Message),

            // Ошибки базы данных и т.д.
            _ => (500, "INTERNAL_SERVER_ERROR",
                _env.IsDevelopment() ? exception.Message : "Внутренняя ошибка сервера")
        };

        // В режиме разработки добавляем stack trace
        if (_env.IsDevelopment())
        {
            errorResponse.ValidationErrors = new Dictionary<string, string[]>
            {
                ["stackTrace"] = new[] { exception.StackTrace ?? "N/A" }
            };
        }

        var jsonResponse = JsonSerializer.Serialize(errorResponse, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = _env.IsDevelopment()
        });

        await response.WriteAsync(jsonResponse);
    }

    private static string GetDefaultMessageForStatusCode(int statusCode)
    {
        return statusCode switch
        {
            400 => "Некорректный запрос",
            401 => "Требуется авторизация",
            403 => "Доступ запрещен",
            404 => "Ресурс не найден",
            405 => "Метод не поддерживается",
            409 => "Конфликт данных",
            415 => "Неподдерживаемый формат данных",
            422 => "Ошибка валидации",
            500 => "Внутренняя ошибка сервера",
            _ => $"Ошибка HTTP {statusCode}"
        };
    }
}