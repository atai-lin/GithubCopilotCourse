using BasicWebApiSample.Data;
using BasicWebApiSample.Models;
using Microsoft.EntityFrameworkCore;

namespace BasicWebApiSample.Services;

public class TodoService(AppDbContext dbContext) : ITodoService
{
    public async Task<IEnumerable<TodoItem>> GetAllAsync()
    {
        return await dbContext.TodoItems
            .AsNoTracking()
            .OrderBy(x => x.Id)
            .ToListAsync();
    }

    public async Task<TodoItem?> GetByIdAsync(int id)
    {
        return await dbContext.TodoItems
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<TodoItem> CreateAsync(TodoItem todoItem)
    {
        dbContext.TodoItems.Add(todoItem);
        await dbContext.SaveChangesAsync();

        return todoItem;
    }

    public async Task<bool> UpdateAsync(int id, TodoItem todoItem)
    {
        var existingTodo = await dbContext.TodoItems.FirstOrDefaultAsync(x => x.Id == id);

        if (existingTodo is null)
        {
            return false;
        }

        existingTodo.Title = todoItem.Title;
        existingTodo.IsCompleted = todoItem.IsCompleted;

        await dbContext.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var existingTodo = await dbContext.TodoItems.FirstOrDefaultAsync(x => x.Id == id);

        if (existingTodo is null)
        {
            return false;
        }

        dbContext.TodoItems.Remove(existingTodo);
        await dbContext.SaveChangesAsync();
        return true;
    }
}
