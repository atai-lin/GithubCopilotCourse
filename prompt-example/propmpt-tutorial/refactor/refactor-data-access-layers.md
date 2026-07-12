# 重構資料存取層

Copilot Chat 可以建議如何把資料存取程式碼與業務邏輯分離，讓應用程式更容易維護與擴充。

把 SQL 查詢Hard Code，或讓資料存取程式碼與其他邏輯緊密耦合，會讓資料庫擴充或切換變得困難，也經常造成邏輯重複。

Copilot Chat 可以建議你使用 repository pattern 或資料存取層來抽離資料庫互動，讓程式碼更模組化並減少重複。它也能協助你把查詢重構成更佳的版本，以提升效能與可維護性。

> [!NOTE]
> 本文提到的回應僅為範例。
> Copilot Chat 的回答並非固定，因此你看到的結果可能與此處不同。

## 範例情境

以下 ASP.NET Core 程式碼會直接連線到 SQLite 資料庫、讀取使用者紀錄，然後回傳使用者資料。但它把 SQL 寫死在方法中，而且使用字串插值建立查詢，容易受到 SQL injection 攻擊。

```csharp id=database-connection
using Microsoft.Data.Sqlite;

public sealed class UserService
{
    private readonly string _connectionString = "Data Source=database.db";

    public async Task<string?> GetUserDisplayNameAsync(int userId)
    {
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();

        var command = connection.CreateCommand();
        command.CommandText = $"SELECT display_name FROM users WHERE id = {userId}";

        return (string?)await command.ExecuteScalarAsync();
    }
}
```

## 範例提示詞 1

一開始可以先問 Copilot 一個較一般性的問題，請它說明如何改進這段程式碼。

```copilot copy prompt ref=database-connection
How can I improve this code to make it safe and easier to update and expand? List possible improvements but don't show revised code.
```

## 範例回應 1

Copilot 可能會提出以下改進建議：

* 抽象化資料庫存取細節。
* 使用參數化查詢或 ORM，防止 SQL injection。
* 把資料存取邏輯從服務層拆開。
* 加入錯誤處理與取消權杖支援。

## 範例提示詞 2

接著可以根據第一個提示詞的回應，再提出更具體的要求。

```copilot copy prompt ref=database-connection
Rewrite this code to make it more scalable and easier to maintain in ASP.NET Core. Avoid hardcoded SQL queries and tightly coupled data access code. Use a repository pattern with Entity Framework Core, include error handling, and make sure the code is not vulnerable to SQL injection.
```

## 範例回應 2

Copilot 可能會建議把程式碼拆成不同檔案，每個檔案各自負責特定用途，並提供一套用來取得使用者資料的範例。

這些建議修改實作了 repository pattern，並透過 EF Core 與參數化查詢機制避免 SQL injection。

```csharp
// AppDbContext.cs
using Microsoft.EntityFrameworkCore;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
}

public sealed class User
{
    public int Id { get; set; }
    public string DisplayName { get; set; } = string.Empty;
}

// IUserRepository.cs
public interface IUserRepository
{
    Task<User?> GetByIdAsync(int userId, CancellationToken cancellationToken = default);
}

// UserRepository.cs
using Microsoft.EntityFrameworkCore;

public sealed class UserRepository(AppDbContext dbContext) : IUserRepository
{
    public async Task<User?> GetByIdAsync(int userId, CancellationToken cancellationToken = default)
    {
        return await dbContext.Users
            .AsNoTracking()
            .SingleOrDefaultAsync(user => user.Id == userId, cancellationToken);
    }
}

// UserService.cs
using Microsoft.Extensions.Logging;

public sealed class UserService(IUserRepository userRepository, ILogger<UserService> logger)
{
    public async Task<string?> GetUserDisplayNameAsync(int userId, CancellationToken cancellationToken = default)
    {
        try
        {
            var user = await userRepository.GetByIdAsync(userId, cancellationToken);
            return user?.DisplayName;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to retrieve user {UserId}.", userId);
            throw;
        }
    }
}
```

修改後的程式碼相較於原始版本，有以下改善：

* 程式碼現在具備清楚的資料存取層。
* `AppDbContext` 專門處理資料庫連線與實體映射。
* `UserRepository` 封裝了存取使用者資料的查詢。
* `UserService` 不再直接依賴 SQL，改由 repository 取得資料。
* 查詢透過 EF Core 產生參數化 SQL，可降低 SQL injection 風險。
