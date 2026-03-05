using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading.Tasks;
using MyItemService.Models;

namespace MyItemService.Services;

public class TodoRepository : ITodoRepository
{
    // Простой словарь, но не потокобезопасный!
    // Для простоты оставляем так, но в реальности нужно ConcurrentDictionary
    private readonly Dictionary<Guid, TodoItem> _items = new();
    private readonly object _lock = new(); // Для синхронизации

    public Task<IEnumerable<TodoItem>> GetAllAsync()
    {
        lock (_lock)
        {
            return Task.FromResult(_items.Values.ToList().AsEnumerable());
        }
    }

    public Task<TodoItem?> GetByIdAsync(Guid id)
    {
        lock (_lock)
        {
            _items.TryGetValue(id, out var item);
            return Task.FromResult(item);
        }
    }

    public Task<TodoItem> AddAsync(TodoItem item)
    {
        lock (_lock)
        {
            item.Id = Guid.NewGuid();
            item.CreatedAt = DateTime.UtcNow;

            _items[item.Id] = item;
            return Task.FromResult(item);
        }
    }

    public Task<TodoItem?> UpdateAsync(TodoItem item)
    {
        lock (_lock)
        {
            if (!_items.ContainsKey(item.Id))
                return Task.FromResult<TodoItem?>(null);

            item.UpdatedAt = DateTime.UtcNow;
            _items[item.Id] = item;
            return Task.FromResult<TodoItem?>(item);
        }
    }

    public Task<bool> DeleteAsync(Guid id)
    {
        lock (_lock)
        {
            return Task.FromResult(_items.Remove(id));
        }
    }
}