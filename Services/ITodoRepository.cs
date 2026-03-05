using MyItemService.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;

namespace MyItemService.Services;

public interface ITodoRepository
{
    Task<IEnumerable<TodoItem>> GetAllAsync();
    Task<TodoItem?> GetByIdAsync(Guid id);
    Task<TodoItem> AddAsync(TodoItem item);
    Task<TodoItem?> UpdateAsync(TodoItem item);
    Task<bool> DeleteAsync(Guid id);
}