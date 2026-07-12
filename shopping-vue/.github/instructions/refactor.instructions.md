---
applyTo: "**/*.vue"
---

# Vue 元件重構規範

當修改或建立 `.vue` 元件時，自動套用以下重構規範。

## 元件大小限制

- 單一 `.vue` 檔案**不得超過 300 行**
- 超過時，優先考慮拆分為子元件（UI 區塊）或抽離 Composable（邏輯）

## 子元件拆分原則

符合以下任一條件，應拆為獨立元件：

| 條件 | 說明 |
|---|---|
| 獨立語意區塊 | Hero、Sidebar、Footer 等具名功能區塊 |
| 重複渲染結構 | 同一 template 結構出現 2 次以上 |
| 獨立互動狀態 | 區塊有自己的 loading / error 狀態 |

## Composable 抽離原則

符合以下任一條件，應抽為 Composable：

| 條件 | 範例 |
|---|---|
| API 資料擷取 | `useFetchProducts()` |
| 表單狀態管理 | `useCheckoutForm()` |
| 篩選 / 排序邏輯 | `useProductFilter()` |
| 跨元件共用邏輯 | `usePagination()` |

所有 Composable 統一回傳格式：
```ts
return { data, error, isLoading }
```

## Props 設計規範

```ts
// ✅ 正確：泛型語法 + 明確介面
interface HeroSectionProps {
  title: string
  subtitle?: string
}
defineProps<HeroSectionProps>()

// ❌ 錯誤：runtime 宣告
defineProps({ title: String })
```

## Template 重構規則

| 問題 | 修正方式 |
|---|---|
| `{{ fn() }}` 直接呼叫函式 | 改為 `computed` |
| 複雜條件 `:class="a && b ? 'x' : 'y'"` | 抽為 computed boolean |
| `v-for` 使用 index key | 改用穩定的資料 id |
| `v-for` + `v-if` 同元素 | 改用 `computed` 過濾後再 `v-for` |

## 雙向綁定

- Vue 3.4+：使用 `defineModel()` 取代 `props + emit` pattern

## 禁止引入的模式

- Options API（`data()`、`methods:`）
- `props.xxx = value`（直接修改 props）
- `any` 型別
- 在 `<template>` 中直接呼叫函式
