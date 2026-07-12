using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using ModelContextProtocol.Server;
using TodoMcpServer.Configuration;
using TodoMcpServer.Services;
using TodoMcpServer.Tools;

var builder = Host.CreateApplicationBuilder(new HostApplicationBuilderSettings
{
    Args = args,
    ContentRootPath = AppContext.BaseDirectory
});

builder.Services.Configure<TodoApiOptions>(
    builder.Configuration.GetSection(TodoApiOptions.SectionName));

builder.Services.AddSingleton<TodoApiClient>();

builder.Services
    .AddMcpServer(options =>
    {
        options.ServerInfo = new()
        {
            Name = "todo-mcp-server",
            Version = "1.0.0"
        };
    })
    .WithStdioServerTransport()
    .WithTools<TodoTools>();

await builder.Build().RunAsync();
