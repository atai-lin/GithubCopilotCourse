using System.Net;
using System.Net.Http.Json;
using Microsoft.Extensions.Options;
using TodoMcpServer.Configuration;
using TodoMcpServer.Models;

namespace TodoMcpServer.Services;

public class TodoApiClient(IOptions<TodoApiOptions> options)
{
    private readonly HttpClient _httpClient = CreateHttpClient(options.Value);

    public async Task<IReadOnlyList<TodoItem>> GetTodosAsync(CancellationToken cancellationToken)
    {
        try
        {
            var todos = await _httpClient.GetFromJsonAsync<List<TodoItem>>("api/todos", cancellationToken);
            return todos ?? [];
        }
        catch (HttpRequestException ex)
        {
            throw CreateUnavailableException(ex);
        }
    }

    public async Task<TodoItem> GetTodoAsync(int id, CancellationToken cancellationToken)
    {
        using var response = await SendAsync(() => new HttpRequestMessage(HttpMethod.Get, $"api/todos/{id}"), cancellationToken);

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            throw new InvalidOperationException($"Todo item {id} was not found.");
        }

        return await ReadRequiredAsync<TodoItem>(response, cancellationToken);
    }

    public async Task<TodoItem> CreateTodoAsync(CreateTodoRequest request, CancellationToken cancellationToken)
    {
        using var response = await SendAsync(() =>
        {
            var message = new HttpRequestMessage(HttpMethod.Post, "api/todos");
            message.Content = JsonContent.Create(request);
            return message;
        }, cancellationToken);

        return await ReadRequiredAsync<TodoItem>(response, cancellationToken);
    }

    public async Task UpdateTodoAsync(int id, UpdateTodoRequest request, CancellationToken cancellationToken)
    {
        using var response = await SendAsync(() =>
        {
            var message = new HttpRequestMessage(HttpMethod.Put, $"api/todos/{id}");
            message.Content = JsonContent.Create(request);
            return message;
        }, cancellationToken);

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            throw new InvalidOperationException($"Todo item {id} was not found.");
        }
    }

    public async Task DeleteTodoAsync(int id, CancellationToken cancellationToken)
    {
        using var response = await SendAsync(() => new HttpRequestMessage(HttpMethod.Delete, $"api/todos/{id}"), cancellationToken);

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            throw new InvalidOperationException($"Todo item {id} was not found.");
        }
    }

    private async Task<HttpResponseMessage> SendAsync(
        Func<HttpRequestMessage> requestFactory,
        CancellationToken cancellationToken)
    {
        try
        {
            var response = await _httpClient.SendAsync(requestFactory(), cancellationToken);

            if (!response.IsSuccessStatusCode && response.StatusCode != HttpStatusCode.NotFound)
            {
                var body = await response.Content.ReadAsStringAsync(cancellationToken);
                throw new InvalidOperationException(
                    $"Todo API request failed with status {(int)response.StatusCode} ({response.ReasonPhrase}). Endpoint: {response.RequestMessage?.RequestUri}. Body: {body}");
            }

            return response;
        }
        catch (HttpRequestException ex)
        {
            throw CreateUnavailableException(ex);
        }
    }

    private static async Task<T> ReadRequiredAsync<T>(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        var model = await response.Content.ReadFromJsonAsync<T>(cancellationToken);

        if (model is null)
        {
            throw new InvalidOperationException(
                $"Todo API returned an empty response. Endpoint: {response.RequestMessage?.RequestUri}");
        }

        return model;
    }

    private static HttpClient CreateHttpClient(TodoApiOptions options)
    {
        if (string.IsNullOrWhiteSpace(options.BaseUrl))
        {
            throw new InvalidOperationException("TodoApi:BaseUrl is required.");
        }

        return new HttpClient
        {
            BaseAddress = new Uri(AppendTrailingSlash(options.BaseUrl)),
            Timeout = TimeSpan.FromSeconds(30)
        };
    }

    private static Exception CreateUnavailableException(HttpRequestException ex)
    {
        return new InvalidOperationException(
            "Unable to reach BasicWebApiSample. Start the Web API first, then retry the MCP tool call.",
            ex);
    }

    private static string AppendTrailingSlash(string value)
    {
        return value.EndsWith("/", StringComparison.Ordinal) ? value : $"{value}/";
    }
}
