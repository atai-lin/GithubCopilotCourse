# 修正資料庫死結或資料一致性問題

Copilot Chat 可以協助你避免寫出會讓資料庫操作變慢、互相阻塞，或導致資料缺漏與錯誤的程式碼。

複雜的資料庫操作，特別是牽涉交易時，很容易引發難以排查的死結或資料不一致問題。

Copilot Chat 可以協助辨識交易流程中可能發生鎖定或死結的環節，並針對交易隔離層級或死結處理提出最佳實務建議，例如調整鎖定策略，或妥善處理死結例外。

> [!NOTE]
> 本文顯示的回應僅為範例。
> Copilot Chat 的回答並非固定，因此你看到的結果可能與此處不同。

## 避免對彼此相依的資料列進行並行更新

當兩個或更多交易以不同順序更新同一批資料時，可能會造成循環等待。

### 範例情境

以下 ASP.NET Core / EF Core 範例會在同一個交易中更新兩筆帳戶資料，中間還刻意停頓數秒。若另一個要求用相反順序更新同一批資料，就很容易形成死結。

```csharp id=deadlock-example
public async Task TransferFlagsAsync(int firstAccountId, int secondAccountId, CancellationToken cancellationToken)
{
    await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);

    var firstAccount = await dbContext.Accounts.SingleAsync(
        account => account.Id == firstAccountId,
        cancellationToken);

    firstAccount.Status = "Processing";
    await dbContext.SaveChangesAsync(cancellationToken);

    await Task.Delay(TimeSpan.FromSeconds(5), cancellationToken);

    var secondAccount = await dbContext.Accounts.SingleAsync(
        account => account.Id == secondAccountId,
        cancellationToken);

    secondAccount.Status = "Completed";
    await dbContext.SaveChangesAsync(cancellationToken);

    await transaction.CommitAsync(cancellationToken);
}
```

### 範例提示詞 1

你可以先檢查這段交易是否有問題。

在編輯器中選取交易程式碼，然後詢問 Copilot Chat：

```copilot copy prompt ref=deadlock-example
Is this transaction good?
```

### 範例回應 1

Copilot 通常會指出這段程式碼在同一個交易中持有鎖太久，而且資料讀取順序不固定，可能導致阻塞或死結。

### 範例提示詞 2

接著輸入以下追問提示：

```copilot copy prompt ref=deadlock-example
How can I rewrite this code to reduce the chance of deadlock to a minimum while not adversely affecting performance. Tell me anything else I can do to avoid a deadlock. Note: I don't want to add error handling at this time.
```

### 範例回應 2

Copilot 常見會提出以下建議：

* **固定存取順序：** 先排序 ID，讓所有要求都依相同順序讀寫資料。
* **縮短交易時間：** 避免在交易內做等待或非必要工作。
* **降低鎖範圍：** 只在真正需要寫入時才開啟交易。

例如：

```csharp
public async Task TransferFlagsAsync(int firstAccountId, int secondAccountId, CancellationToken cancellationToken)
{
    var orderedIds = new[] { firstAccountId, secondAccountId }.OrderBy(id => id).ToArray();

    var accounts = await dbContext.Accounts
        .Where(account => orderedIds.Contains(account.Id))
        .OrderBy(account => account.Id)
        .ToListAsync(cancellationToken);

    await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);

    accounts[0].Status = "Processing";
    accounts[1].Status = "Completed";

    await dbContext.SaveChangesAsync(cancellationToken);
    await transaction.CommitAsync(cancellationToken);
}
```

## 避免未建立索引的查詢

對未建立索引的欄位進行查詢，通常會觸發整張資料表掃描。這類查詢可能非常緩慢，也會消耗大量資源，進一步提高效能瓶頸發生的機率。

### 範例情境

以下查詢會在交易中依 `ExternalCode` 搜尋產品。如果這個欄位沒有建立索引，資料量一大時就可能拖慢整個交易。

```csharp id=full-table-scan
public async Task<Product?> GetProductAsync(string externalCode, CancellationToken cancellationToken)
{
    await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);

    var product = await dbContext.Products
        .SingleOrDefaultAsync(product => product.ExternalCode == externalCode, cancellationToken);

    await transaction.CommitAsync(cancellationToken);
    return product;
}
```

### 範例提示詞

向 Copilot 詢問以下問題，通常就能找出潛在問題。

```copilot copy prompt ref=full-table-scan
How can I optimize this transaction?
```

### 範例回應

Copilot 通常會建議：

* 只有在需要寫入時才開啟交易。
* 確保 `ExternalCode` 有索引。
* 若只是讀取，可加上 `AsNoTracking()` 降低追蹤成本。

它也可能建議你在 EF Core 模型中明確建立索引：

```csharp
protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    modelBuilder.Entity<Product>()
        .HasIndex(product => product.ExternalCode);
}
```

## 避免長時間執行的交易

避免執行耗時過久的查詢或交易，因為它們會嚴重影響效能，並成為其他操作的瓶頸。此外，它們也會消耗大量記憶體與交易記錄空間，讓應用程式在高負載環境下更容易出錯。

### 範例情境

以下 C# 程式碼會一次載入大量資料，並在單一交易中整批寫入目標資料表。如果來源資料非常大，這段交易可能會執行過久。

```csharp id=long-running-transaction
public async Task CopyEmployeesAsync(CancellationToken cancellationToken)
{
    await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);

    var employees = await dbContext.SourceEmployees
        .Where(employee =>
            (employee.Department == "Engineering" && (employee.Salary > 95000 || employee.Grade > 5)) ||
            (employee.Department == "Marketing" && employee.PerformanceRating == "Excellent"))
        .ToListAsync(cancellationToken);

    foreach (var employee in employees)
    {
        dbContext.TargetEmployees.Add(new TargetEmployee
        {
            FirstName = employee.FirstName,
            LastName = employee.LastName,
            Email = employee.Email,
            Department = employee.Department,
            Role = employee.JobTitle,
            HireDate = employee.StartDate
        });
    }

    await dbContext.SaveChangesAsync(cancellationToken);
    await transaction.CommitAsync(cancellationToken);
}
```

### 範例提示詞

```copilot copy prompt ref=long-running-transaction
SourceEmployees is an extremely large table. Without changing the table structure, how can I make sure this EF Core code doesn't become a long-running transaction that blocks other operations?
```

### 範例回應

Copilot 常見會建議以下策略：

* **分批處理：** 以固定批次讀取並寫入資料，而不是一次處理全部。
* **縮短交易範圍：** 每一批獨立提交。
* **降低記憶體壓力：** 讀取時使用 `AsNoTracking()`。

例如：

```csharp
public async Task CopyEmployeesAsync(CancellationToken cancellationToken)
{
    const int batchSize = 1000;
    var page = 0;

    while (true)
    {
        var employees = await dbContext.SourceEmployees
            .AsNoTracking()
            .Where(employee =>
                (employee.Department == "Engineering" && (employee.Salary > 95000 || employee.Grade > 5)) ||
                (employee.Department == "Marketing" && employee.PerformanceRating == "Excellent"))
            .OrderBy(employee => employee.Id)
            .Skip(page * batchSize)
            .Take(batchSize)
            .ToListAsync(cancellationToken);

        if (employees.Count == 0)
        {
            break;
        }

        await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);

        foreach (var employee in employees)
        {
            dbContext.TargetEmployees.Add(new TargetEmployee
            {
                FirstName = employee.FirstName,
                LastName = employee.LastName,
                Email = employee.Email,
                Department = employee.Department,
                Role = employee.JobTitle,
                HireDate = employee.StartDate
            });
        }

        await dbContext.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        dbContext.ChangeTracker.Clear();

        page++;
    }
}
```

## 避免資料完整性問題

確保資料庫中的資料正確、一致且完整非常重要。設計不良的查詢可能造成資料遺失或錯誤。

### 範例情境

以下 C# 程式碼會刪除一筆員工資料，並新增一筆刪除紀錄。不過，若中間任何一步失敗，就可能留下不一致狀態。

```csharp id=delete-employee
public async Task DeleteEmployeeAsync(int employeeId, CancellationToken cancellationToken)
{
    var employee = await dbContext.Employees.SingleAsync(
        employee => employee.Id == employeeId,
        cancellationToken);

    dbContext.Employees.Remove(employee);
    await dbContext.SaveChangesAsync(cancellationToken);

    dbContext.DeletionLogs.Add(new DeletionLog
    {
        EmployeeId = employeeId,
        DeletedAt = DateTimeOffset.UtcNow,
        Reason = "Voluntary resignation"
    });

    await dbContext.SaveChangesAsync(cancellationToken);
}
```

### 範例提示詞

```copilot copy prompt ref=delete-employee
How can I ensure that the employee delete and deletion log insert only happen if both succeed?
```

### 範例回應

Copilot 通常會建議使用明確交易，把兩個步驟包在同一個提交單位中：

```csharp
public async Task DeleteEmployeeAsync(int employeeId, CancellationToken cancellationToken)
{
    await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);

    try
    {
        var employee = await dbContext.Employees.SingleAsync(
            employee => employee.Id == employeeId,
            cancellationToken);

        dbContext.Employees.Remove(employee);

        dbContext.DeletionLogs.Add(new DeletionLog
        {
            EmployeeId = employeeId,
            DeletedAt = DateTimeOffset.UtcNow,
            Reason = "Voluntary resignation"
        });

        await dbContext.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }
    catch
    {
        await transaction.RollbackAsync(cancellationToken);
        throw;
    }
}
```
