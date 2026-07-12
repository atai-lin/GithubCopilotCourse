using BasicWebApiSample.Models;

namespace BasicWebApiSample.Services;

public interface ITodoService
{
    Task<IEnumerable<TodoItem>> GetAllAsync();

    Task<TodoItem?> GetByIdAsync(int id);

    Task<TodoItem> CreateAsync(TodoItem todoItem);

    Task<bool> UpdateAsync(int id, TodoItem todoItem);

    Task<bool> DeleteAsync(int id);
}
