namespace TodoMcpServer.Configuration;

public class TodoApiOptions
{
    public const string SectionName = "TodoApi";

    public string BaseUrl { get; set; } = "http://localhost:5280";
}
