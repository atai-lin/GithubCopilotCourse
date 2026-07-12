# Vue 3 AI 工具鏈使用說明

> 本文件說明專案中所有 GitHub Copilot 自訂工具的觸發方式與使用情境。

---

## 工具鏈全貌

```
.github/
├── agents/                              # 互動式 Agent（Chat 輸入框選取 @）
│   ├── vue-refactor.agent.md            # 元件重構 Agent
│   ├── vue-reviewer.agent.md            # 程式碼審查 Agent
│   └── vue-test.agent.md                # 單元測試 Agent
├── prompts/                             # 一次性 Prompt（輸入 / 叫出）
│   ├── vue-split-component.prompt.md    # 快速拆分元件
│   ├── code-review.prompt.md            # 完整程式碼審查
│   └── commit-message.prompt.md         # 產生 commit message
├── skills/                              # 知識庫（Agent 自動載入）
│   ├── vue-refactor/SKILL.md            # 重構工作流程規則
│   └── vue-ts-code-review/SKILL.md      # 審查規則庫
└── instructions/                        # 自動套用規範（無需手動觸發）
    ├── components.instructions.md       # 套用對象：**/*.vue
    ├── composables.instructions.md      # 套用對象：**/composables/use*.ts
    ├── refactor.instructions.md         # 套用對象：**/*.vue
    └── session-lifecycle.instructions.md  # 套用對象：**
```

---

## Agent 使用方式

> 在 Chat 輸入框點選 `@`，選取對應 Agent 後輸入指令。

### `Vue Refactor Agent` — 元件重構

**使用情境**：元件超過 300 行、邏輯混亂、需要拆分

```
重構 src/components/HomePage.vue
這個元件太大了，幫我拆
幫我把 ProductListing.vue 的 sidebar 邏輯抽成 composable
```

**流程**：自動分析 → 輸出拆分計畫表 → 等待確認 → 逐步建立新檔案

---

### `vue-reviewer` — 程式碼審查

**使用情境**：PR 前審查、找潛在 Bug、檢查 TypeScript 型別

```
審查 src/components/HomePage.vue
找 bug，檢查 Vue 程式碼品質
@vue-reviewer
```

**輸出**：依 🔴 Critical / 🟡 Warning / 🟢 Suggestion 分級的問題清單 + 整體評分（1–10）

---

### `Vue Test Agent` — 單元測試

**使用情境**：重構完成後補充 Vitest 測試

```
幫我寫 HeroSection.vue 的測試
補 src/composables/useProducts.ts 的 unit test
幫我寫 spec
```

**輸出**：自動建立 `__tests__/Xxx.spec.ts`，覆蓋 Props、Emits、Composable 邏輯

---

## Prompt 使用方式

> 在 Chat 輸入框輸入 `/`，從清單選取對應 Prompt。

### `/vue-split-component` — 快速拆分單一元件

**使用情境**：明確知道要拆哪個元件，要最快完成拆分

```
/vue-split-component src/components/HomePage.vue
```

**流程**：分析 → 計畫確認 → 直接執行建檔

---

### `/code-review` — 完整程式碼審查

**使用情境**：需要一份完整的表格式審查報告

```
/code-review
```

---

### `/commit-message` — 產生 commit message

```
/commit-message
```

---

## Instructions 自動套用規範

> 無需手動觸發，修改符合條件的檔案時自動生效。

| 檔案 | 套用時機 | 作用 |
|---|---|---|
| `components.instructions.md` | 修改任何 `.vue` 時 | 強制 Composition API、Props 型別規範 |
| `composables.instructions.md` | 修改 `use*.ts` 時 | 強制統一回傳 `{ data, error, isLoading }` |
| `refactor.instructions.md` | 修改任何 `.vue` 時 | 自動套用拆分門檻與禁止模式 |
| `session-lifecycle.instructions.md` | 所有對話開始/結束時 | 提示後續行動（測試、commit、review） |

---

## 推薦工作流程

```
新功能開發完成
       │
       ▼
  /code-review  或  @vue-reviewer
  ──── 找出問題 ────
       │
  發現元件過大？
       │
       ▼
  @Vue Refactor Agent    ← 輸出計畫 → 確認 → 執行拆分
       │
       ▼
  @Vue Test Agent        ← 為新元件補充 Vitest 測試
       │
       ▼
  /commit-message        ← 產生語意化 commit message
       │
       ▼
     Push / PR
```

---

## 快速觸發詞備忘

| 想做什麼 | 說什麼 |
|---|---|
| 審查程式碼 | 「審查元件」、「找 bug」、「@vue-reviewer」 |
| 重構元件 | 「元件太大」、「拆 component」、「重構」 |
| 拆分特定元件 | `/vue-split-component 路徑` |
| 補單元測試 | 「寫測試」、「補 spec」、「unit test」 |
| 寫日報 | 「日報」、「進度總結」、「寫日報」 |
| 產生 commit message | `/commit-message` |

---

## Skill 知識庫說明

Skills 不需要手動載入，Agent 判斷情境後會自動讀取：

| Skill | 自動觸發條件 |
|---|---|
| `vue-refactor` | 提到重構、拆分、元件太大 |
| `vue-ts-code-review` | 提到 code review、找 bug、審查 |
| `daily-report` | 提到日報、進度總結 |
