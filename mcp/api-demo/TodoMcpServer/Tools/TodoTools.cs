using System.ComponentModel;
using ModelContextProtocol.Server;
using TodoMcpServer.Models;
using TodoMcpServer.Services;

namespace TodoMcpServer.Tools;

public class TodoTools(TodoApiClient todoApiClient)
{
    [McpServerTool(Name = "list_todos")]
    [Description("List all todo items from the BasicWebApiSample API.")]
    public Task<IReadOnlyList<TodoItem>> ListTodos(CancellationToken cancellationToken)
    {
        return todoApiClient.GetTodosAsync(cancellationToken);
    }

    [McpServerTool(Name = "get_todo")]
    [Description("Get one todo item by id.")]
    public Task<TodoItem> GetTodo(
        [Description("The todo item id.")] int id,
        CancellationToken cancellationToken)
    {
        ValidateId(id);
        return todoApiClient.GetTodoAsync(id, cancellationToken);
    }

    [McpServerTool(Name = "create_todo")]
    [Description("Create a new todo item.")]
    public Task<TodoItem> CreateTodo(
        [Description("The todo title. Max length is 100 characters.")] string title,
        [Description("Whether the todo is completed. Defaults to false.")] bool isCompleted = false,
        CancellationToken cancellationToken = default)
    {
        ValidateTitle(title);

        return todoApiClient.CreateTodoAsync(
            new CreateTodoRequest
            {
                Title = title.Trim(),
                IsCompleted = isCompleted
            },
            cancellationToken);
    }

    [McpServerTool(Name = "update_todo")]
    [Description("Update an existing todo item.")]
    public async Task<object> UpdateTodo(
        [Description("The todo item id.")] int id,
        [Description("The updated todo title. Max length is 100 characters.")] string title,
        [Description("Whether the todo is completed.")] bool isCompleted,
        CancellationToken cancellationToken)
    {
        ValidateId(id);
        ValidateTitle(title);

        await todoApiClient.UpdateTodoAsync(
            id,
            new UpdateTodoRequest
            {
                Id = id,
                Title = title.Trim(),
                IsCompleted = isCompleted
            },
            cancellationToken);

        return new
        {
            success = true,
            message = $"Todo item {id} updated.",
            todo = new TodoItem
            {
                Id = id,
                Title = title.Trim(),
                IsCompleted = isCompleted
            }
        };
    }

    [McpServerTool(Name = "delete_todo")]
    [Description("Delete a todo item by id.")]
    public async Task<object> DeleteTodo(
        [Description("The todo item id.")] int id,
        CancellationToken cancellationToken)
    {
        ValidateId(id);
        await todoApiClient.DeleteTodoAsync(id, cancellationToken);

        return new
        {
            success = true,
            message = $"Todo item {id} deleted."
        };
    }

    private static void ValidateId(int id)
    {
        if (id <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(id), "Todo id must be greater than 0.");
        }
    }

    private static void ValidateTitle(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Title is required.", nameof(title));
        }

        if (title.Trim().Length > 100)
        {
            throw new ArgumentException("Title must be 100 characters or fewer.", nameof(title));
        }
    }
}
