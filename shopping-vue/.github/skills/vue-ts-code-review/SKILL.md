---
name: vue-ts-code-review
description: >
  執行結構化的 Vue 3 + TypeScript 程式碼審查，涵蓋安全性、效能、命名規範與元件架構。
  觸發時機：code review、審查元件、檢查 Vue 程式碼、@vue-reviewer、
  找 bug、檢查 TypeScript 型別、審查架構、程式碼品質、vue 審查。
  回傳依嚴重程度分類的問題清單與可執行的修正建議。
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

```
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
```
