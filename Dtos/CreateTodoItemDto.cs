using System.ComponentModel.DataAnnotations;

namespace MyItemService.Dtos;

public class CreateTodoItemDto
{
    // Только два простых правила
    [Required(ErrorMessage = "Название обязательно")]
    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "Цена не может быть отрицательной")]
    public decimal? Price { get; set; }

    // Убрали Priority и лишние атрибуты
}