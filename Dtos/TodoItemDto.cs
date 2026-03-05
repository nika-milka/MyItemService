using System;

namespace MyItemService.Dtos;

/// <summary>
/// DTO для ответа API с данными задачи
/// Не содержит чувствительных полей
/// </summary>
public class TodoItemDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal? Price { get; set; }
    public bool IsCompleted { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public int Priority { get; set; }
}