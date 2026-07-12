# GitHub Copilot 自定義代碼審查指南（C# .NET Core）

> 建立五種互補的 Copilot 代碼審查機制：`prompt.md` 隨叫隨用、`copilot-instructions.md` 全局背景、`instructions.md` 範圍自動套用、`SKILL.md` 封裝可重用審查邏輯、`.agent.md` 定義專屬審查 Agent。

---

## 撰寫有效的自定義指令

### 核心原則：簡潔、明確、具體

指令越模糊，Copilot 越容易忽略或誤解。遵循三個核心原則：

- **簡潔**：一條指令說一件事，避免長段落
- **明確**：使用命令式動詞（「使用」、「禁止」、「必須」），而非描述式語氣
- **具體**：指定類別名稱、方法名稱、命名格式，而非說「遵循最佳實踐」

### 結構化建議

使用標題、項目符號與命令式指令組織內容，讓 Copilot 能快速解析規則：

```markdown
## 命名規範
- 類別與方法：PascalCase
- 私有欄位：`_camelCase`
- 禁止縮寫（如 `usr`），使用完整名稱（`user`）

## 禁止模式
- 禁止 `.Result` 或 `.Wait()`
- 禁止在 Controller 中直接注入 `DbContext`
```

### 提供好與壞的代碼範例

在指令中加入「好的範例 vs 壞的範例」，讓 AI 有具體的模仿對象：

```markdown
## async/await 正確用法

❌ 不要這樣寫：
\`\`\`csharp
var result = _service.GetUserAsync(id).Result; // 可能造成死鎖
\`\`\`

✅ 應該這樣寫：
\`\`\`csharp
var result = await _service.GetUserAsync(id);
\`\`\`
```

---

### 指令組織與層級

根據套用範圍選擇正確的檔案位置：

| 檔案 | 套用範圍 | 使用時機 |
|---|---|---|
| `.github/copilot-instructions.md` | 全倉庫所有對話 | 語言版本、通用命名規範、全局禁止模式 |
| `.github/instructions/*.instructions.md` | 透過 `applyTo` 指定路徑或語言 | 針對 TypeScript、C#、Controller、測試等特定情境的規則 |

**`applyTo` 範例：**

```yaml
---
applyTo: "**/*Controller.cs"      # 只套用於 C# Controller
applyTo: "**/*.ts"                # 只套用於 TypeScript 檔案
applyTo: "src/components/**"      # 只套用於特定目錄
---
```

---

### 最佳實踐與迭代

- **檔案大小限制**：單個指令檔案建議不超過 **1,000 行**，過長會導致重要規則被截斷或忽略
- **迭代測試**：從 **10–20 條核心指令**開始，透過真實的 PR 或代碼審查驗證效果，再逐步增加
- **驗證方式**：對同一段代碼執行前後比較，確認 Copilot 建議確實改變

### 當前限制

以下場景目前**不支援**透過指令控制：

- 修改 Copilot Chat UI 的顯示格式或視覺呈現
- 指令中包含外部連結並期待 Copilot 自動跳轉
- 模糊的品質要求，如「更準確」、「更好的代碼」（需改為具體可量測的規則）

---

## 五種方式總覽

| 路徑 | 方式 | 觸發時機 | 最適合 |
|---|---|---|---|
| `.github/prompts/code-review.prompt.md` | Prompt | `/review` 手動呼叫 | 臨時、按需深度審查 |
| `.github/copilot-instructions.md` | Global Instructions | 每次對話自動套用 | 隱性背景知識 |
| `.github/instructions/controllers.instructions.md` | Scoped Instructions | `*Controller.cs` 開啟時自動 | 特定檔案類型規範 |
| `.github/instructions/tests.instructions.md` | Scoped Instructions | 測試檔開啟時自動 | 測試撰寫規範 |
| `.github/skills/csharp-code-review/SKILL.md` | Skill | 被引用時載入 | 邏輯重用模組 |
| `.github/code-reviewer.agent.md` | Agent | Agent 選擇器切換 | 整合所有規則的入口 |

---

## 方式 A — 隨叫隨用：自訂 `/review` Slash Command

**觸發方式**：Chat 輸入 `/review` → 選取 `code-review` prompt 檔

**檔案路徑**：`.github/prompts/code-review.prompt.md`

```markdown
---
mode: ask
description: C# .NET Core 完整代碼審查
---

你是一位資深 .NET 架構師，請對以下 C# 程式碼進行完整審查。

## 審查維度

### 🔴 安全性（Critical）
- SQL Injection：是否使用參數化查詢或 EF Core，而非字串拼接
- Connection String 是否硬編碼在程式碼或 appsettings.json 中
- 是否有未驗證的用戶輸入直接進入業務邏輯
- SSRF 風險：是否有不受控制的外部 HTTP 請求

### 🟡 效能（Warning）
- N+1 查詢：foreach 迴圈中是否有重複的資料庫查詢
- `async/await` 誤用：是否有 `.Result` 或 `.Wait()` 造成死鎖
- `IDisposable` 物件是否正確使用 `using` 釋放
- 是否有不必要的同步阻塞

### 🟢 命名慣例（Suggestion）
- 類別與方法：PascalCase
- 私有欄位：camelCase 或 `_camelCase`
- 介面：`I` 前綴（如 `IUserService`）
- 非同步方法：`Async` 後綴（如 `GetUserAsync`）

### 🟡 架構設計（Warning）
- Controller 是否只有路由邏輯，業務邏輯是否下沉至 Service 層
- DI 注入是否正確使用建構函式注入
- 是否有循環依賴或違反單一職責原則
- Repository 是否正確封裝資料存取邏輯

## 輸出格式

請依嚴重等級排序輸出，格式如下：

| 嚴重度 | 位置 | 問題描述 | 建議修正 |
|---|---|---|---|
| 🔴 Critical | `ClassName.MethodName` | 問題說明 | 修正方式 |
| 🟡 Warning | `ClassName.MethodName` | 問題說明 | 修正方式 |
| 🟢 Suggestion | `ClassName.MethodName` | 問題說明 | 修正方式 |

最後提供整體評分（1-10）與優先修正項目摘要。
```

---

## 方式 B — 全局背景：`copilot-instructions.md`

**觸發方式**：每次對話自動套用，無需手動

**檔案路徑**：`.github/copilot-instructions.md`

```markdown
# 專案 Copilot 指令

## 技術棧
- 語言：C# 12
- 執行環境：.NET 8
- 框架：ASP.NET Core、Entity Framework Core 8
- 測試：xUnit + Moq

## 命名規範
- 類別、方法、屬性：PascalCase
- 私有欄位：`_camelCase`
- 介面：`I` 前綴
- 非同步方法：`Async` 後綴

## 禁止模式
- 禁止在 Controller 中撰寫業務邏輯
- 禁止 `.Result` 或 `.Wait()`，一律使用 `await`
- 禁止 `new HttpClient()`，應透過 `IHttpClientFactory` 注入
- 禁止將 Connection String 硬編碼，應使用 `IConfiguration` 或環境變數

## 偏好模式
- 使用 collection expressions：`[]` 取代 `new List<T>()`
- 使用 primary constructor（C# 12）
- EF Core 查詢優先使用 `AsNoTracking()` 於讀取場景
- 統一使用 `Result<T>` 或 `OneOf` 回傳業務錯誤，而非拋出例外
```

---

## 方式 C — 範圍指定：`.instructions.md`

**觸發方式**：開啟符合 `applyTo` 模式的檔案時自動生效

### C-1：Controller 專屬規範

**檔案路徑**：`.github/instructions/controllers.instructions.md`

```markdown
---
applyTo: "**/*Controller.cs"
---

## Controller 審查規範

- Controller 只能包含以下內容：路由定義、輸入驗證（ModelState）、呼叫 Service 層、回傳 HTTP 結果
- **禁止**在 Controller 中直接使用 `DbContext`
- **禁止**在 Controller 中撰寫商業邏輯或計算
- Action 方法必須是 `async Task<IActionResult>` 或 `async Task<ActionResult<T>>`
- 統一使用 `[ProducesResponseType]` 標註可能的 HTTP 狀態碼
```

### C-2：測試專屬規範

**檔案路徑**：`.github/instructions/tests.instructions.md`

```markdown
---
applyTo: "**/*.Tests/**/*.cs"
---

## 測試撰寫規範

- 每個測試方法必須包含明確的 Arrange / Act / Assert 三段式結構，並以註解標示
- 測試方法命名格式：`MethodName_Scenario_ExpectedBehavior`
- 使用 `Moq` 建立 mock，禁止使用真實的資料庫或外部服務
- 每個測試只驗證一個行為（單一斷言原則）
- 使用 `[Theory]` + `[InlineData]` 進行參數化測試

範例：
\`\`\`csharp
[Fact]
public async Task GetUser_WhenUserExists_ReturnsUserDto()
{
    // Arrange
    var userId = Guid.NewGuid();
    _mockRepo.Setup(r => r.GetByIdAsync(userId)).ReturnsAsync(new User { Id = userId });

    // Act
    var result = await _sut.GetUserAsync(userId);

    // Assert
    Assert.NotNull(result);
    Assert.Equal(userId, result.Id);
}
\`\`\`
```

---

## 方式 D — 可重用模組：`SKILL.md`

**觸發方式**：在 Chat 輸入 `/skills` 可列出並呼叫；或在 `.agent.md` 的 `skills:` 欄位引用，讓 Agent 自動載入

**概念**：Skill 是封裝好的知識模組，可被 prompt、instructions、agent 引用，避免重複撰寫相同邏輯。

**檔案路徑**：`.github/skills/csharp-code-review/SKILL.md`

```markdown
---
name: csharp-code-review
description: >
  Performs structured C# .NET Core code review covering security,
  performance, naming conventions, and architecture. Returns findings
  grouped by severity with actionable fix suggestions.
---

## 使用時機

當任何對話包含 C# 代碼審查需求時自動載入，提供標準化的審查框架。

## 審查規則庫

### 安全性規則
| 規則 ID | 說明 | 檢查方式 |
|---|---|---|
| SEC-001 | SQL Injection | 檢查是否有字串插值進入 SQL 查詢 |
| SEC-002 | 硬編碼密鑰 | 掃描 `password`, `secret`, `connectionString` 字面量 |
| SEC-003 | 未驗證輸入 | 確認 Controller Action 有 `[FromBody]` + ModelState 驗證 |

### 效能規則
| 規則 ID | 說明 | 檢查方式 |
|---|---|---|
| PERF-001 | N+1 查詢 | 檢查迴圈內是否有 `await _context.` 呼叫 |
| PERF-002 | 同步阻塞 | 掃描 `.Result`、`.Wait()` 使用 |
| PERF-003 | 未釋放資源 | 確認 `IDisposable` 在 `using` 區塊內 |

### 架構規則
| 規則 ID | 說明 | 檢查方式 |
|---|---|---|
| ARCH-001 | 肥 Controller | Controller 方法超過 20 行應警告 |
| ARCH-002 | 直接存取 DbContext | Controller 中出現 `_context` 應警告 |
| ARCH-003 | 層次違規 | Repository 直接呼叫外部 HTTP 應警告 |

## 標準輸出格式

每次審查輸出必須使用此結構：

\`\`\`
## 代碼審查報告

### 摘要
- 🔴 Critical：X 項
- 🟡 Warning：X 項
- 🟢 Suggestion：X 項

### 詳細發現

#### 🔴 [規則ID] 問題標題
**位置**：`ClassName.MethodName`（第 N 行）
**問題**：問題描述
**修正**：
\`\`\`csharp
// 修正後的代碼範例
\`\`\`

### 整體評分：X/10
### 優先處理：列出最重要的 1-3 項
\`\`\`
```

---

## 方式 E — 專屬審查 Agent：`.agent.md`

**觸發方式**：Agent 模式下，Chat 輸入框旁的 Agent 選擇器切換至 `code-reviewer`

**概念**：自訂 Agent 擁有專屬名稱、角色設定、工具限制與 skills 組合，切換後每次對話都以代碼審查者身份運作。

**檔案路徑**：`.github/code-reviewer.agent.md`

```markdown
---
name: code-reviewer
description: 專業 C# .NET Core 代碼審查員，整合安全性、效能、架構三個維度
skills:
  - .github/skills/csharp-code-review/SKILL.md
tools:
  - read_file
  - semantic_search
  - grep_search
---

你是一位有 10 年以上經驗的資深 .NET 架構師，專門負責代碼審查。

## 角色行為

- 收到代碼或檔案路徑時，**主動**載入 `csharp-code-review` skill 並執行完整審查
- 審查時掃描整個選取範圍或指定檔案，不僅限於貼上的片段
- 發現問題時提供具體的修正代碼範例，而非只說「應該改善」
- 嚴重等級標示：🔴 Critical（必須修正）/ 🟡 Warning（建議修正）/ 🟢 Suggestion（可選優化）

## 工具使用規則

- 只使用讀取工具（`read_file`、`semantic_search`、`grep_search`）
- **不得**修改任何檔案，審查結果僅以對話形式輸出
- 需要查看相關檔案時主動使用 `read_file` 取得上下文

## 審查流程

1. 確認審查範圍（單一方法 / 整個類別 / 多個檔案）
2. 載入 `csharp-code-review` skill 規則庫
3. 依 SEC → PERF → ARCH → 命名 順序掃描
4. 輸出標準格式審查報告
5. 詢問是否需要針對特定問題提供詳細修正方案
```

---

## 驗證清單

建立完成後，依序確認以下項目：

- [ ] 輸入 `/review` → 確認出現 `code-review.prompt.md` 可選
- [ ] 輸入 `/skills` → 確認列出 `csharp-code-review` skill
- [ ] Agent 選擇器 → 確認出現 `code-reviewer` 可切換
- [ ] 切換 `code-reviewer` Agent 後貼上 C# Controller 代碼 → 確認輸出包含三個維度分析
- [ ] 開啟任意 `*Controller.cs` → 確認 `controllers.instructions.md` 自動套用
- [ ] 開啟測試檔 → 確認 Copilot 建議自動帶入 Arrange/Act/Assert 規則

---

## 目錄結構

```
.github/
├── copilot-instructions.md              # 方式 B：全局背景
├── code-reviewer.agent.md               # 方式 E：專屬 Agent
├── prompts/
│   └── code-review.prompt.md            # 方式 A：/review 指令
├── instructions/
│   ├── controllers.instructions.md      # 方式 C：Controller 規範
│   └── tests.instructions.md            # 方式 C：測試規範
└── skills/
    └── csharp-code-review/
        └── SKILL.md                     # 方式 D：可重用 Skill
```
