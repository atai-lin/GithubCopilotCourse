# 處理橫切關注點

Copilot Chat 可以協助你避免撰寫與目前方法或函式核心職責無關的程式碼。

橫切關注點是指會影響系統多個部分的程式面向，例如記錄、資安、資料驗證與錯誤處理。這些邏輯若散落在整個程式碼庫中，容易造成重複與維護困難。

Copilot Chat 可以透過建議使用 .NET 常見的 decorator、middleware 或 pipeline behavior，把這些關注點集中處理。

## 範例情境

假設你有一個 ASP.NET Core 專案，其中多個服務類別都各自處理記錄內容。每個服務都自行定義進入、成功與錯誤訊息。如果未來需要修改記錄格式，這種設計很容易造成不一致。

以下是範例專案中的三個檔案：註冊服務的 `Program.cs`、介面 `IOrderService.cs`，以及把記錄邏輯與業務邏輯混在一起的 `OrderService.cs`。

### Program.cs

```csharp
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddLogging();
builder.Services.AddScoped<IOrderService, OrderService>();

var app = builder.Build();

using var scope = app.Services.CreateScope();
var orderService = scope.ServiceProvider.GetRequiredService<IOrderService>();

await orderService.PlaceOrderAsync(new OrderRequest("Book", 1));
```

### IOrderService.cs

```csharp
public interface IOrderService
{
    Task PlaceOrderAsync(OrderRequest request);
}

public sealed record OrderRequest(string Item, int Quantity);
```

### OrderService.cs

```csharp
using Microsoft.Extensions.Logging;

public sealed class OrderService(ILogger<OrderService> logger) : IOrderService
{
    public async Task PlaceOrderAsync(OrderRequest request)
    {
        logger.LogInformation("Entering PlaceOrderAsync.");

        try
        {
            // Business logic for placing an order
            await Task.Delay(50);
            logger.LogInformation("Order placed successfully.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error in PlaceOrderAsync.");
            throw;
        }
        finally
        {
            logger.LogInformation("Exiting PlaceOrderAsync.");
        }
    }
}
```

## 範例提示詞

在 VS Code 或 Visual Studio 中開啟專案工作區，然後在 Copilot Chat 視窗輸入以下提示詞。

```copilot copy
@workspace Refactor this project so logging is handled as a cross-cutting concern in ASP.NET Core instead of being repeated in every service method.
```

## 範例回應

Copilot 的回應可能如下。

> [!NOTE]
> 以下回應僅為範例。Copilot Chat 的回答並非固定，因此你看到的結果可能與此處不同。
>
> 在 .NET 中，這類需求通常可透過 decorator pattern 處理，把記錄集中在包裝類別中，而不是散落在每個服務方法裡。
>
> 1. 建立 `LoggingOrderServiceDecorator.cs`：
>
>    ```csharp
>    using Microsoft.Extensions.Logging;
>
>    public sealed class LoggingOrderServiceDecorator(
>        IOrderService inner,
>        ILogger<LoggingOrderServiceDecorator> logger) : IOrderService
>    {
>        public async Task PlaceOrderAsync(OrderRequest request)
>        {
>            logger.LogInformation("Entering {MethodName}.", nameof(PlaceOrderAsync));
>
>            try
>            {
>                await inner.PlaceOrderAsync(request);
>                logger.LogInformation("{MethodName} completed successfully.", nameof(PlaceOrderAsync));
>            }
>            catch (Exception ex)
>            {
>                logger.LogError(ex, "Error in {MethodName}.", nameof(PlaceOrderAsync));
>                throw;
>            }
>            finally
>            {
>                logger.LogInformation("Exiting {MethodName}.", nameof(PlaceOrderAsync));
>            }
>        }
>    }
>    ```
>
> 2. 讓 `OrderService` 只保留業務邏輯：
>
>    ```csharp
>    public sealed class OrderService : IOrderService
>    {
>        public async Task PlaceOrderAsync(OrderRequest request)
>        {
>            // Business logic for placing an order
>            await Task.Delay(50);
>        }
>    }
>    ```
>
> 3. 在 `Program.cs` 註冊 decorator：
>
>    ```csharp
>    using Microsoft.Extensions.DependencyInjection;
>    using Microsoft.Extensions.Hosting;
>
>    var builder = Host.CreateApplicationBuilder(args);
>
>    builder.Services.AddLogging();
>    builder.Services.AddScoped<OrderService>();
>    builder.Services.AddScoped<IOrderService>(serviceProvider =>
>    {
>        var inner = serviceProvider.GetRequiredService<OrderService>();
>        var logger = serviceProvider.GetRequiredService<ILogger<LoggingOrderServiceDecorator>>();
>        return new LoggingOrderServiceDecorator(inner, logger);
>    });
>
>    var app = builder.Build();
>    ```

Copilot 接著會建議你，把其餘服務類別的記錄程式碼也用相同模式抽離。

在這個重構版本中，應用程式仍執行相同的記錄工作，但記錄邏輯被集中到單一 decorator 中管理。
