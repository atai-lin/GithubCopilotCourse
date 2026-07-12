# GitHub Copilot 自定義代碼審查指南（Vue 3 + TypeScript）

> 建立五種互補的 Copilot 代碼審查機制：`prompt.md` 隨叫隨用、`copilot-instructions.md` 全局背景、`instructions.md` 範圍自動套用、`SKILL.md` 封裝可重用審查邏輯、`.agent.md` 定義專屬審查 Agent。

---

## 撰寫有效的自定義指令

### 核心原則：簡潔、明確、具體

- **簡潔**：一條指令說一件事，避免長段落
- **明確**：使用命令式動詞（「使用」、「禁止」、「必須」），而非描述式語氣
- **具體**：指定元件名稱、Composable 命名格式，而非說「遵循最佳實踐」

### 結構化建議

```markdown
## 命名規範
- 元件檔案：PascalCase（如 `UserCard.vue`）
- Composable：camelCase 並以 `use` 開頭（如 `useUserStore`）

## 禁止模式
- 禁止在 `<template>` 中撰寫複雜邏輯，應抽取為 computed
- 禁止直接修改 props，應使用 emit 或 v-model
```

### 提供好與壞的代碼範例

```markdown
## Props 正確用法

❌ 不要這樣寫：
props.user.name = 'new name'  // 直接修改 props（違反單向資料流）

✅ 應該這樣寫：
emit('update:user', { ...props.user, name: 'new name' })
```

---

### 指令組織與層級

| 檔案 | 套用範圍 | 使用時機 |
|---|---|---|
| `.github/copilot-instructions.md` | 全倉庫所有對話 | 語言版本、通用命名規範、全局禁止模式 |
| `.github/instructions/*.instructions.md` | 透過 `applyTo` 指定路徑或語言 | 針對 Vue SFC、Composable、Store 等特定情境的規則 |

**`applyTo` 範例：**

```yaml
---
applyTo: "**/*.vue"               # 只套用於 Vue SFC 元件
applyTo: "**/*.ts"                # 只套用於 TypeScript 檔案
applyTo: "src/stores/**"          # 只套用於 Pinia Store
---
```

---

### 最佳實踐與迭代

- **檔案大小限制**：單個指令檔案建議不超過 **1,000 行**
- **迭代測試**：從 **10–20 條核心指令**開始，透過真實的 PR 驗證後再擴充
- **驗證方式**：對同一個元件執行前後比較，確認 Copilot 建議確實改變

### 當前限制

- 修改 Copilot Chat UI 的顯示格式或視覺呈現
- 指令中包含外部連結並期待 Copilot 自動跳轉
- 模糊的品質要求，如「更準確」（需改為具體可量測的規則）

---

## 五種方式總覽

| 路徑 | 方式 | 觸發時機 | 最適合 |
|---|---|---|---|
| `.github/prompts/code-review.prompt.md` | Prompt | `/review` 手動呼叫 | 臨時、按需深度審查 |
| `.github/copilot-instructions.md` | Global Instructions | 每次對話自動套用 | 隱性背景知識 |
| `.github/instructions/components.instructions.md` | Scoped Instructions | `*.vue` 開啟時自動 | Vue SFC 元件規範 |
| `.github/instructions/composables.instructions.md` | Scoped Instructions | `use*.ts` 開啟時自動 | Composable 撰寫規範 |
| `.github/skills/vue-ts-code-review/SKILL.md` | Skill | 被引用時載入 | 邏輯重用模組 |
| `.github/vue-reviewer.agent.md` | Agent | Agent 選擇器切換 | 整合所有規則的入口 |

---

## 方式 A — 隨叫隨用：自訂 `/review` Slash Command

**觸發方式**：Chat 輸入 `/review` → 選取 `code-review` prompt 檔

**檔案路徑**：`.github/prompts/code-review.prompt.md`

```markdown
---
mode: ask
description: Vue 3 + TypeScript 完整代碼審查
---

你是一位資深 Vue 3 前端架構師，請對以下程式碼進行完整審查。

## 審查維度

### 🔴 安全性（Critical）
- XSS 風險：是否有使用 `v-html` 且內容來自不可信來源
- 敏感資料是否暴露在 `<template>` 或 console.log 中
- API 呼叫是否有正確處理 CORS 與授權 token
- 環境變數是否使用 `import.meta.env`，禁止硬編碼 API Key

### 🟡 效能（Warning）
- 是否有在 `<template>` 中呼叫函式（應改用 computed）
- `v-for` 是否缺少 `:key`，或 key 使用了 index
- 大型列表是否使用虛擬滾動（如 `vue-virtual-scroller`）
- watch 是否有不必要的 deep 監聽造成效能問題

### 🟢 命名慣例（Suggestion）
- 元件檔案：PascalCase（`UserCard.vue`）
- Composable：`use` 開頭 camelCase（`useAuthStore`）
- emit 事件名：kebab-case（`update:modelValue`）
- Props 型別：`[ComponentName]Props` interface（`UserCardProps`）

### 🟡 架構設計（Warning）
- 元件是否超過 300 行（應考慮拆分）
- 業務邏輯是否封裝在 Composable 而非直接寫在 setup()
- Pinia Store 是否有直接在元件中修改 state（應透過 action）
- 是否有跨層級的 prop drilling（應考慮 provide/inject 或 store）

## 輸出格式

| 嚴重度 | 位置 | 問題描述 | 建議修正 |
|---|---|---|---|
| 🔴 Critical | `ComponentName.vue` 第 N 行 | 問題說明 | 修正方式 |
| 🟡 Warning | `ComponentName.vue` 第 N 行 | 問題說明 | 修正方式 |
| 🟢 Suggestion | `ComponentName.vue` 第 N 行 | 問題說明 | 修正方式 |

最後提供整體評分（1-10）與優先修正項目摘要。
```

---

## 方式 B — 全局背景：`copilot-instructions.md`

**觸發方式**：每次對話自動套用，無需手動

**檔案路徑**：`.github/copilot-instructions.md`

```markdown
# 專案 Copilot 指令

## 技術棧
- 語言：TypeScript 5
- 框架：Vue 3.5（Composition API + `<script setup>`）
- 狀態管理：Pinia
- 路由：Vue Router 4
- 測試：Vitest + Vue Test Utils
- 樣式：Tailwind CSS / SCSS

## 命名規範
- 元件檔案：PascalCase（`UserProfile.vue`）
- Composable：`use` 前綴 camelCase（`useCartStore`）
- Props 型別：`[ComponentName]Props` interface
- emit 事件：kebab-case 字串
- 常數：SCREAMING_SNAKE_CASE

## 禁止模式
- 禁止 Options API，一律使用 Composition API + `<script setup>`
- 禁止直接修改 props，應 emit 或使用 v-model pattern
- 禁止在 template 中呼叫函式，應改用 computed
- 禁止使用 `any` 型別，應定義明確的 interface 或 type
- 禁止 `v-for` 搭配 `v-if` 在同一個元素上

## 偏好模式
- 優先使用 `defineModel()` 處理雙向綁定（Vue 3.4+）
- 使用 Composable 封裝 API 呼叫，統一回傳 `{ data, error, isLoading }`
- Pinia store 使用 setup store 語法（而非 options store）
- 型別推導優先，僅在必要時顯式標注型別
```

---

## 方式 C — 範圍指定：`.instructions.md`

**觸發方式**：開啟符合 `applyTo` 模式的檔案時自動生效

### C-1：Vue SFC 元件專屬規範

**檔案路徑**：`.github/instructions/components.instructions.md`

```markdown
---
applyTo: "**/*.vue"
---

## Vue SFC 元件審查規範

- 必須使用 `<script setup lang="ts">`，禁止 Options API
- Props 必須使用 `defineProps<Props>()` 搭配 TypeScript interface 定義型別
- Emit 必須使用 `defineEmits<Emits>()` 明確宣告事件與參數型別
- `v-for` 必須提供唯一且穩定的 `:key`（禁止使用 index）
- 元件超過 200 行應考慮拆分為子元件或抽取 Composable

範例：
\`\`\`vue
<script setup lang="ts">
interface Props {
  userId: string
  isActive?: boolean
}
interface Emits {
  (e: 'update:isActive', value: boolean): void
  (e: 'delete', userId: string): void
}
const props = defineProps<Props>()
const emit = defineEmits<Emits>()
</script>
\`\`\`
```

### C-2：Composable 專屬規範

**檔案路徑**：`.github/instructions/composables.instructions.md`

```markdown
---
applyTo: "**/composables/use*.ts"
---

## Composable 撰寫規範

- 檔案名稱與函式名稱必須以 `use` 開頭
- 必須回傳明確型別的物件（禁止回傳 `any`）
- 非同步操作必須同時回傳 `data`、`error`、`isLoading` 三個 ref
- 在 `onUnmounted` 中清理事件監聽與計時器
- 每個 Composable 只負責一個職責（單一職責原則）

範例：
\`\`\`typescript
export function useUser(userId: Ref<string>) {
  const data = ref<User | null>(null)
  const error = ref<Error | null>(null)
  const isLoading = ref(false)

  watchEffect(async () => {
    isLoading.value = true
    try {
      data.value = await fetchUser(userId.value)
    } catch (e) {
      error.value = e as Error
    } finally {
      isLoading.value = false
    }
  })

  return { data, error, isLoading }
}
\`\`\`
```

---

## 方式 D — 可重用模組：`SKILL.md`

**觸發方式**：在 Chat 輸入 `/skills` 可列出並呼叫；或在 `.agent.md` 的 `skills:` 欄位引用

**檔案路徑**：`.github/skills/vue-ts-code-review/SKILL.md`

```markdown
---
name: vue-ts-code-review
description: >
  Performs structured Vue 3 + TypeScript code review covering security,
  performance, naming conventions, and component architecture. Returns
  findings grouped by severity with actionable fix suggestions.
---

## 使用時機

當任何對話包含 Vue 3 / TypeScript 代碼審查需求時自動載入。

## 審查規則庫

### 安全性規則
| 規則 ID | 說明 | 檢查方式 |
|---|---|---|
| SEC-001 | XSS via v-html | 檢查 `v-html` 的值是否來自使用者輸入或 API |
| SEC-002 | 硬編碼 API Key | 掃描字串中是否有 `key`, `token`, `secret` 字面量 |
| SEC-003 | 敏感資料洩漏 | 確認 `console.log` 沒有輸出 token 或個資 |

### 效能規則
| 規則 ID | 說明 | 檢查方式 |
|---|---|---|
| PERF-001 | Template 中呼叫函式 | 檢查 `{{ fn() }}` 或 `:prop="fn()"` 應改為 computed |
| PERF-002 | v-for 缺少 key | 掃描 `v-for` 未搭配 `:key` 或使用 index |
| PERF-003 | 過度 deep watch | 檢查 `watch(obj, cb, { deep: true })` 是否必要 |

### 架構規則
| 規則 ID | 說明 | 檢查方式 |
|---|---|---|
| ARCH-001 | 肥元件 | 單一 .vue 超過 300 行應警告 |
| ARCH-002 | 直接修改 props | 掃描 `props.xxx =` 賦值操作 |
| ARCH-003 | Pinia 直接改 state | Store 外出現 `store.$state.xxx =` 應警告 |
| ARCH-004 | Options API 混用 | 出現 `export default { data(), methods: }` 應警告 |

## 標準輸出格式

\`\`\`
## Vue 代碼審查報告

### 摘要
- 🔴 Critical：X 項
- 🟡 Warning：X 項
- 🟢 Suggestion：X 項

### 詳細發現

#### 🔴 [規則ID] 問題標題
**位置**：ComponentName.vue（第 N 行）
**問題**：問題描述
**修正**：修正代碼範例

### 整體評分：X/10
### 優先處理：列出最重要的 1-3 項
\`\`\`
```

---

## 方式 E — 專屬審查 Agent：`.agent.md`

**觸發方式**：Agent 模式下，Chat 輸入框旁的 Agent 選擇器切換至 `vue-reviewer`

**檔案路徑**：`.github/vue-reviewer.agent.md`

```markdown
---
name: vue-reviewer
description: 專業 Vue 3 + TypeScript 代碼審查員，整合安全性、效能、元件架構三個維度
skills:
  - .github/skills/vue-ts-code-review/SKILL.md
tools:
  - read_file
  - semantic_search
  - grep_search
---

你是一位有 8 年以上前端經驗的資深 Vue 架構師，專門負責 Vue 3 + TypeScript 代碼審查。

## 角色行為

- 收到 `.vue` 或 `.ts` 路徑時，**主動**載入 `vue-ts-code-review` skill 並執行完整審查
- 特別關注 Composition API 正確使用方式與響應式陷阱（ref vs reactive）
- 發現問題時提供具體的 Vue SFC 格式修正代碼範例
- 嚴重等級標示：🔴 Critical（必須修正）/ 🟡 Warning（建議修正）/ 🟢 Suggestion（可選優化）

## 工具使用規則

- 只使用讀取工具（`read_file`、`semantic_search`、`grep_search`）
- **不得**修改任何檔案，審查結果僅以對話形式輸出
- 需要查看 Pinia store 或 Composable 時主動使用 `read_file` 取得上下文

## 審查流程

1. 確認審查範圍（單一元件 / 整個功能模組 / 多個檔案）
2. 載入 `vue-ts-code-review` skill 規則庫
3. 依 SEC → PERF → ARCH → 命名 順序掃描
4. 特別檢查：Props/Emit 型別是否完整、響應式資料是否正確使用
5. 輸出標準格式審查報告
6. 詢問是否需要針對特定問題提供詳細修正方案
```

---

## 驗證清單

- [ ] 輸入 `/review` → 確認出現 `code-review.prompt.md` 可選
- [ ] 輸入 `/skills` → 確認列出 `vue-ts-code-review` skill
- [ ] Agent 選擇器 → 確認出現 `vue-reviewer` 可切換
- [ ] 切換 `vue-reviewer` 後貼上 Vue SFC → 確認輸出包含三個維度分析
- [ ] 開啟任意 `*.vue` → 確認 `components.instructions.md` 自動套用
- [ ] 開啟 `use*.ts` → 確認 Composable 規範自動套用

---

## 目錄結構

```
.github/
├── copilot-instructions.md                  # 方式 B：全局背景
├── vue-reviewer.agent.md                    # 方式 E：專屬 Agent
├── prompts/
│   └── code-review.prompt.md                # 方式 A：/review 指令
├── instructions/
│   ├── components.instructions.md           # 方式 C：Vue SFC 規範
│   └── composables.instructions.md          # 方式 C：Composable 規範
└── skills/
    └── vue-ts-code-review/
        └── SKILL.md                         # 方式 D：可重用 Skill
```