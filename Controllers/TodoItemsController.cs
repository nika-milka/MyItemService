using Microsoft.AspNetCore.Mvc;
using MyItemService.Dtos;
using MyItemService.Models;
using MyItemService.Services;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;

namespace MyItemService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TodoItemsController : ControllerBase
{
    private readonly ITodoRepository _repository;
    private readonly ILogger<TodoItemsController> _logger;

    public TodoItemsController(ITodoRepository repository, ILogger<TodoItemsController> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    // GET /api/todoitems - список всех задач
    [HttpGet]
    public async Task<ActionResult<IEnumerable<TodoItemDto>>> GetAll()
    {
        var items = await _repository.GetAllAsync();
        var itemDtos = items.Select(MapToDto);
        return Ok(itemDtos);
    }

    // GET /api/todoitems/{id} - задача по ID
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<TodoItemDto>> GetById(Guid id)
    {
        var item = await _repository.GetByIdAsync(id);
        if (item == null)
        {
            throw new KeyNotFoundException($"Задача с ID '{id}' не найдена");
        }
        return Ok(MapToDto(item));
    }

    // POST /api/todoitems - создать задачу
    [HttpPost]
    public async Task<ActionResult<TodoItemDto>> Create(CreateTodoItemDto createDto)
    {
        // Базовая проверка
        if (string.IsNullOrWhiteSpace(createDto.Title))
        {
            throw new ArgumentException("Название обязательно");
        }

        var newItem = new TodoItem
        {
            Title = createDto.Title.Trim(),
            Description = createDto.Description?.Trim(),
            Price = createDto.Price
        };

        var createdItem = await _repository.AddAsync(newItem);

        return CreatedAtAction(nameof(GetById), new { id = createdItem.Id }, MapToDto(createdItem));
    }

    // PUT /api/todoitems/{id} - обновить задачу
    [HttpPut("{id:guid}")]
    public async Task<ActionResult<TodoItemDto>> Update(Guid id, CreateTodoItemDto updateDto)
    {
        var existingItem = await _repository.GetByIdAsync(id);
        if (existingItem == null)
        {
            throw new KeyNotFoundException($"Задача с ID '{id}' не найдена");
        }

        existingItem.Title = updateDto.Title.Trim();
        existingItem.Description = updateDto.Description?.Trim();
        existingItem.Price = updateDto.Price;
        existingItem.UpdatedAt = DateTime.UtcNow;

        var updatedItem = await _repository.UpdateAsync(existingItem);
        return Ok(MapToDto(updatedItem!));
    }

    // DELETE /api/todoitems/{id} - удалить задачу
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var deleted = await _repository.DeleteAsync(id);
        if (!deleted)
        {
            throw new KeyNotFoundException($"Задача с ID '{id}' не найдена");
        }
        return NoContent();
    }

    // PATCH /api/todoitems/{id}/complete - отметить выполненной
    [HttpPatch("{id:guid}/complete")]
    public async Task<ActionResult<TodoItemDto>> Complete(Guid id)
    {
        var item = await _repository.GetByIdAsync(id);
        if (item == null)
        {
            throw new KeyNotFoundException($"Задача с ID '{id}' не найдена");
        }

        item.IsCompleted = true;
        item.UpdatedAt = DateTime.UtcNow;

        var updatedItem = await _repository.UpdateAsync(item);
        return Ok(MapToDto(updatedItem!));
    }

    // УДАЛЕН метод Search - фильтрация и сортировка убраны

    private static TodoItemDto MapToDto(TodoItem item)
    {
        return new TodoItemDto
        {
            Id = item.Id,
            Title = item.Title,
            Description = item.Description,
            Price = item.Price,
            IsCompleted = item.IsCompleted,
            CreatedAt = item.CreatedAt,
            UpdatedAt = item.UpdatedAt
        };
    }
}