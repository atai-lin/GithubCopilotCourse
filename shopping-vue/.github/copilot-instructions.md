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
