# 處理 API 速率限制

Copilot Chat 可以透過建議偵測 API 速率限制並實作重試邏輯的程式碼，協助你處理 API 速率限制。

對 API 發出請求時，常會遇到速率限制，也就是限制你在特定時間內可發出的呼叫次數。
GitHub Copilot Chat 可以協助你處理這類限制，方式是建議能偵測速率限制回應，並在延遲後自動重試請求的程式碼。

## 範例情境

以下 ASP.NET Core C# 程式碼會從外部 API 擷取天氣資料。如果 API 有速率限制，當超過上限時，請求可能失敗，而你的應用程式可能需要透過實作重試邏輯來妥善處理這些回應。

```csharp id=rate-limit-example
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddHttpClient();

var app = builder.Build();

const string WeatherApiUrl = "https://api.example.com/weather";

app.MapGet("/get_weather", async (
    [FromQuery] string city,
    IHttpClientFactory httpClientFactory) =>
{
    var httpClient = httpClientFactory.CreateClient();

    // Simulate an API request to the external weather service
    var response = await httpClient.GetAsync($"{WeatherApiUrl}?city={city}");
    var weatherData = await response.Content.ReadAsStringAsync();

    return Results.Content(weatherData, "application/json");
});

app.Run();
```

## 範例提示詞

```copilot copy prompt ref=rate-limit-example
How can I handle API rate limits within /get_weather?
```

## 範例回應

> [!NOTE]
> 以下回應僅為範例。Copilot Chat 的回答並非固定，因此你看到的結果可能與此處不同。

Copilot 可能會建議使用指數退避的重試機制，以限制重試發生的頻率。

例如：

```csharp
using Microsoft.AspNetCore.Mvc;
using Polly;
using Polly.Extensions.Http;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHttpClient("WeatherApi")
    .AddPolicyHandler(GetRetryPolicy());

var app = builder.Build();

const string WeatherApiUrl = "https://api.example.com/weather";

app.MapGet("/get_weather", async (
    [FromQuery] string city,
    IHttpClientFactory httpClientFactory) =>
{
    var httpClient = httpClientFactory.CreateClient("WeatherApi");

    try
    {
        var response = await httpClient.GetAsync($"{WeatherApiUrl}?city={city}");
        response.EnsureSuccessStatusCode();

        var weatherData = await response.Content.ReadAsStringAsync();
        return Results.Content(weatherData, "application/json");
    }
    catch (HttpRequestException ex)
    {
        return Results.Json(new { error = ex.Message }, statusCode: 500);
    }
});

app.Run();

static IAsyncPolicy<HttpResponseMessage> GetRetryPolicy()
{
    return HttpPolicyExtensions
        .HandleTransientHttpError()
        .OrResult(response => (int)response.StatusCode == 429)
        .WaitAndRetryAsync(
            retryCount: 3,
            sleepDurationProvider: retryAttempt =>
                TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)));
}
```

在這個範例中，Copilot 建議透過 `HttpClientFactory` 搭配 Polly 設定重試原則，讓程式在遇到暫時性錯誤或 `429 Too Many Requests` 時自動重試請求。
`WaitAndRetryAsync` 會使用指數退避逐步拉長每次重試之間的等待時間，有助於避免進一步觸發 API 的速率限制。
