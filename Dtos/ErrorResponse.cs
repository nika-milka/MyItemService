using System;
using System.Collections.Generic;

namespace MyItemService.Dtos;

/// <summary>
/// Стандартизированный формат ответа с ошибкой
/// Соответствует требованию единого формата ошибок
/// </summary>
public class ErrorResponse
{
    /// <summary>
    /// Код ошибки (например, "ITEM_NOT_FOUND", "VALIDATION_FAILED")
    /// </summary>
    public string ErrorCode { get; set; } = string.Empty;

    /// <summary>
    /// Понятное пользовательское сообщение
    /// </summary>
    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// Идентификатор запроса для связывания с логами
    /// </summary>
    public string RequestId { get; set; } = string.Empty;

    /// <summary>
    /// Время возникновения ошибки
    /// </summary>
    public DateTime Timestamp { get; set; }

    /// <summary>
    /// Детальные ошибки валидации (для 400 Bad Request)
    /// </summary>
    public Dictionary<string, string[]>? ValidationErrors { get; set; }

    /// <summary>
    /// Путь к запросу, вызвавшему ошибку
    /// </summary>
    public string? Path { get; set; }
}