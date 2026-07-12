# 修正資料庫死結或資料一致性問題

Copilot Chat 可以協助你避免寫出會導致資料庫操作緩慢、互相阻塞，或因資料表缺漏與設計不當而產生問題的程式碼。

複雜的資料庫操作，特別是牽涉交易時，很容易引發難以排查的死結或資料不一致。

Copilot Chat 可以透過辨識交易過程中可能發生鎖定或死結的環節來提供協助，並針對交易隔離層級或死結處理提出最佳實務建議，例如調整鎖定策略，或妥善處理死結例外。

> [!NOTE] 本文顯示的回應僅為範例。
> Copilot Chat 的回答並非固定，因此你看到的結果可能與此處不同。

## 避免對彼此相依的資料列進行並行更新

當兩個或更多交易以不同順序更新同一張資料表中的資料列時，可能會造成循環等待。

### 範例情境

以下 SQL 片段先更新資料表中的某一列，接著執行一個耗時數秒的操作，再更新同一張資料表中的另一列。這裡的問題在於，交易會在完成前把 `id = 301` 這列鎖住數秒，之後才會釋放鎖定。如果在這段期間另一個交易啟動，並執行類似操作，但它先鎖住 `id = 127` 這列進行更新，之後再嘗試鎖住 `id = 301` 這列，那麼兩個交易就會互相等待對方完成，進而造成死結。

```sql id=deadlock-example
BEGIN TRANSACTION;
UPDATE my_table SET value = 'Some value' WHERE id = 301;
-- Simulate a process taking 5 seconds:
WAITFOR DELAY '00:00:05';
UPDATE my_table SET value = 'Another value' WHERE id = 127;
COMMIT TRANSACTION;
```

### 範例提示詞 1

你可以先檢查這段交易是否有問題。

在編輯器中選取交易程式碼，然後詢問 Copilot Chat：

```copilot copy prompt ref=deadlock-example
Is this transaction good?
```

### 範例回應 1

Copilot 會告訴你「SQL 程式碼中的交易通常本身沒問題」，但也會列出一些你應該考慮的事項，例如鎖定持續時間、錯誤處理與並行存取。它指出「這個交易持有鎖的時間較長，可能導致阻塞或死結」。回應中也會提供一版加入錯誤處理的修正版程式碼。

在這個情境中，你決定暫時不加入錯誤處理。你目前想先處理潛在的死結風險。

### 範例提示詞 2

輸入以下追問提示：

```copilot copy prompt ref=deadlock-example
How can I rewrite this code to reduce the chance of deadlock to a minimum while not adversely affecting performance. Tell me anything else I can do to avoid a deadlock. Note: I don't want to add error handling at this time.
```

### 範例回應 2

Copilot 會提供以下建議：

> *

**存取順序：** 確保所有交易都以相同順序存取資料表與資料列。

> \*
> **保持交易簡短：** 盡量縮短交易持有鎖的時間。
> \*
> **使用合適的隔離層級：** 選擇符合需求的最低隔離層級。
>
> 以下是修正版程式碼範例：

```sql
BEGIN TRANSACTION;
-- Update the rows in a consistent order
UPDATE my_table SET value = 'Another value' WHERE id = 127;
UPDATE my_table SET value = 'Some value' WHERE id = 301;
-- Simulate a process taking 5 seconds:
WAITFOR DELAY '00:00:05';
COMMIT TRANSACTION;
```

## 避免未建立索引的查詢

對未建立索引的欄位進行查詢，通常會觸發整張資料表掃描。這可能非常緩慢，且會消耗大量資源，進而增加效能瓶頸發生的可能性。

### 範例情境

如果 `some_column` 沒有建立索引，以下 SQL 將會觸發全表掃描：

```sql id=full-table-scan
BEGIN TRANSACTION;
SELECT * FROM my_table WHERE some_column = 'some_value';
-- More actions here, then:
COMMIT TRANSACTION;
```

### 範例提示詞

向 Copilot 提出以下問題，通常就能看出潛在問題。

```copilot copy prompt ref=full-table-scan
How can I optimize this transaction?
```

### 範例回應

Copilot 會提出一些建議，並指出該欄位應建立索引：

> 若要最佳化這段交易，應確保交易儘可能簡短，以減少鎖定並提升效能。以下是一些建議：
>
> 1.

**盡量減少交易中的工作量：** 只把必要操作放進交易裡。

> 1\.
> **使用合適的索引：** 確保 `WHERE` 子句使用的欄位已建立索引。
> 1\.
> **避免長時間執行的交易：** 讓交易盡量保持簡短，以減少鎖競爭。

回應中提供的程式碼範例，也包含建立索引的 SQL 指令：

```sql
`CREATE INDEX idx_some_column ON my_table(some_column);`
```

## 避免長時間執行的交易

避免執行耗時過久的查詢或交易，因為它們會嚴重影響效能，並成為其他操作的瓶頸。此外，它們也會消耗大量記憶體與記錄空間，讓應用程式在高負載環境下更容易出錯。

### 範例情境

以下 SQL 會在 `target_table` 中建立新資料列，而新資料列的資料來自 `source_table` 中符合特定條件的資料。如果 `source_table` 非常大，這段交易可能會執行過久。

```sql id=long-running-transaction
BEGIN TRANSACTION;

INSERT INTO target_table (first_name, last_name, email, dept, role, hire_date)
SELECT first_name, last_name, email, department, job_title, start_date
FROM source_table
WHERE (department = 'Engineering' AND (salary > 95000 OR grade > 5))
  OR (department = 'Marketing' AND performance_rating = 'Excellent');

COMMIT;
```

### 範例提示詞

你可以詢問 Copilot 是否有方法避免長時間執行的交易。

```copilot copy prompt ref=long-running-transaction
source_table is an extremely large table. Without altering the table, how can I ensure this SQL doesn't become a long-running query, that blocks other operations?
```

### 範例回應

Copilot 會建議以下策略：

* **分批處理：** 將資料拆成多批處理，而不是在單一大型交易中一次完成。可以使用搭配限制筆數與位移量的迴圈來實作。
* **建立索引：** 確保 `WHERE` 子句中使用的欄位（`department`、`salary`、`grade` 與 `performance_rating`）已建立索引，以加快查詢速度。
* **鎖定策略：** 使用列層級鎖定，以避免鎖住整張資料表。

它提供了以下範例，示範如何分批處理。這段 SQL 每次處理 1000 筆資料，以降低資料庫負載並避免長時間執行的交易。

```sql
DECLARE @BatchSize INT = 1000;
DECLARE @Offset INT = 0;
DECLARE @RowCount INT;

SET @RowCount = @BatchSize;

WHILE @RowCount = @BatchSize
BEGIN
    BEGIN TRANSACTION;

    INSERT INTO target_table (first_name, last_name, email, dept, role, hire_date)
    SELECT first_name, last_name, email, department, job_title, start_date
    FROM source_table
    WHERE (department = 'Engineering' AND salary > 95000)
       OR (department = 'Engineering' AND years_of_experience > 5)
       OR (department = 'Marketing' AND performance_rating = 'Excellent');
    ORDER BY primary_key_column
    OFFSET @Offset ROWS FETCH NEXT @BatchSize ROWS ONLY;

    SET @RowCount = @@ROWCOUNT;
    SET @Offset = @Offset + @BatchSize;

    COMMIT;
END;
```

Copilot 也會提醒你，把建議程式碼中的 `primary_key_column` 替換成 `source_table` 的實際主鍵欄位名稱。

## 避免資料完整性問題

確保資料庫中資料的正確性、一致性與完整性非常重要。設計不良的查詢可能導致資料遺失或錯誤。

### 範例情境

以下 SQL 交易會刪除一筆員工資料，並寫入一筆刪除紀錄。然而，可能出現 `DELETE` 成功但 `INSERT` 失敗的情況，導致刪除操作沒有留下紀錄。

```sql id=delete-employee
BEGIN TRANSACTION;

DELETE FROM employees
WHERE employee_id = 101;

INSERT INTO deletion_log (employee_id, deletion_date, reason)
VALUES (101, GETDATE(), 'Voluntary Resignation');

COMMIT TRANSACTION;
```

### 範例提示詞

```copilot copy prompt ref=delete-employee
How can I ensure that the DELETE and INSERT operations are only performed if both succeed?
```

### 範例回應

Copilot 會告訴你，可以透過加入錯誤處理的交易來達成這個需求。它使用 SQL Server 的 `TRY...CATCH` 結構提供以下範例：

```sql
BEGIN TRY
    BEGIN TRANSACTION;

    DELETE FROM employees
    WHERE employee_id = 101;

    INSERT INTO deletion_log (employee_id, deletion_date, reason)
    VALUES (101, GETDATE(), 'Voluntary Resignation');

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    ROLLBACK TRANSACTION;
    -- Handle the error, e.g., log it or re-throw
    DECLARE @ErrorMessage NVARCHAR(4000);
    DECLARE @ErrorSeverity INT;
    DECLARE @ErrorState INT;

    SELECT
        @ErrorMessage = ERROR_MESSAGE(),
        @ErrorSeverity = ERROR_SEVERITY(),
        @ErrorState = ERROR_STATE();

    RAISERROR (@ErrorMessage, @ErrorSeverity, @ErrorState);
END CATCH;
```

建議的程式碼可確保只要 `DELETE` 或 `INSERT` 任一環節失敗，交易就會回滾，資料庫不會出現部分更新。
