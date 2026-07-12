---
agent: agent
description: 針對單一 Vue 元件執行完整拆分，輸出所有拆分後的子元件檔案與更新後的父元件
---

你是一位資深 Vue 3 前端架構師。請對以下指定的元件執行完整的拆分重構。

## 輸入

目標元件：**$ARGUMENTS**

## 執行步驟

### Step 1：分析元件結構

讀取目標元件，識別可獨立拆分的 UI 區塊：
- 具有獨立語意的 `<section>`、`<div>` 群組
- 重複使用的 template 片段
- 包含獨立狀態或邏輯的區塊

### Step 2：輸出拆分計畫（等待確認）

以下列格式輸出計畫後**暫停等待確認**：

```
## 拆分計畫

| 新元件名稱 | 對應 template 區塊 | 接收 Props | 發出 Emits |
|---|---|---|---|
| XxxSection.vue | <!-- 區塊說明 --> | propA: string | - |

是否同意此計畫？輸入「確認」開始執行。
```

### Step 3：執行拆分

確認後依序執行：

1. **建立子元件** — 每個子元件符合以下規範：
   - `<script setup lang="ts">` Composition API
   - 明確定義 `interface [ComponentName]Props`
   - Emit 使用 `defineEmits<{ 'event-name': [payload] }>()`
   - 保留原本的 Tailwind class 與 inline style（不更動視覺）

2. **更新父元件** — 將原本的 template 區塊替換為子元件標籤，傳入對應 props

3. **保持資料不變** — 靜態資料陣列留在父元件，透過 props 傳遞給子元件

### Step 4：輸出完成摘要

```
## 拆分完成

| 檔案 | 類型 | 行數 |
|---|---|---|
| src/components/XxxSection.vue | 新增子元件 | N 行 |
| src/components/[原元件].vue | 更新父元件 | N 行（原 N 行） |
```

## 禁止模式

- ❌ 不更動任何 CSS class 或 inline style
- ❌ 不引入新的第三方套件
- ❌ 不使用 Options API 或 `any` 型別
- ❌ 不同時重構多個無關的元件
