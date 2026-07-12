namespace TodoMcpServer.Models;

public class CreateTodoRequest
{
    public string Title { get; set; } = string.Empty;

    public bool IsCompleted { get; set; }
}
