---
name: vue-refactor
description: >
  Vue 3 + TypeScript 元件重構工作流程，涵蓋肥元件拆分、邏輯抽離為 Composable、
  Props/Emit 介面重整、Template 精簡化。
  觸發時機：重構元件、拆分元件、元件太大、抽 composable、整理 setup、
  vue refactor、重整架構、邏輯抽離、拆 component、提取邏輯。
  回傳重構計畫與逐步可執行的修改建議。
argument-hint: '指定要重構的元件路徑，例如：src/components/HomePage.vue'
---

# Vue 3 元件重構工作流程

## 重構觸發條件（任一條件成立即建議重構）

| 條件 | 門檻 |
|---|---|
| 元件行數 | 超過 300 行 |
| `<script setup>` 中的邏輯區塊 | 超過 3 個不相關的功能群組 |
| Template 巢狀深度 | 超過 5 層 |
| Props 數量 | 超過 8 個 |
| 重複出現的邏輯片段 | 同樣的資料擷取模式出現 2 次以上 |

---

## 重構流程

### 步驟 1：分析現狀

閱讀目標元件，識別以下四類問題：

1. **肥元件** — 多個獨立 UI 區塊混在同一個 `.vue` 中
2. **邏輯污染** — API 呼叫、狀態管理直接寫在 `<script setup>`，未封裝
3. **Props 設計不良** — 過多 props、缺少型別、props drilling 跨多層
4. **Template 臃腫** — 條件邏輯複雜、函式直接在 template 中呼叫

### 步驟 2：制定拆分計畫

輸出以下格式的計畫表：

```
## 重構計畫：[元件名稱]

### 拆出的子元件
| 新元件名稱 | 負責區塊 | 接收 Props | 發出 Emits |
|---|---|---|---|
| XxxSection.vue | ... | ... | ... |

### 抽離的 Composable
| 新檔案名稱 | 封裝邏輯 | 回傳值 |
|---|---|---|
| useXxx.ts | ... | { data, error, isLoading } |

### 保留在原元件的內容
- 頁面路由入口邏輯
- 組合子元件的 template 骨架
```

### 步驟 3：執行重構（依優先序）

#### 3a. 拆分子元件

遵循以下規則：

```vue
<!-- ✅ 正確：子元件只負責自己的 UI 區塊 -->
<script setup lang="ts">
interface HeroSectionProps {
  title: string
  subtitle: string
}
defineProps<HeroSectionProps>()
defineEmits<{ 'cta-click': [] }>()
</script>
```

- 檔案命名：PascalCase（`HeroSection.vue`）
- Props 型別命名：`[ComponentName]Props`
- Emit 事件名：kebab-case

#### 3b. 抽離 Composable

適合抽離為 Composable 的邏輯：
- API 資料擷取（統一回傳 `{ data, error, isLoading }`）
- 表單狀態管理
- 分頁 / 篩選 / 排序邏輯
- 共用的 computed 計算

```ts
// ✅ 正確：useXxx.ts 標準結構
import { ref, computed } from 'vue'

export function useProducts() {
  const data = ref<Product[]>([])
  const error = ref<Error | null>(null)
  const isLoading = ref(false)

  async function fetchProducts() {
    isLoading.value = true
    try {
      // fetch logic
    } catch (e) {
      error.value = e as Error
    } finally {
      isLoading.value = false
    }
  }

  return { data, error, isLoading, fetchProducts }
}
```

#### 3c. 清理 Template

- 將 `{{ fn() }}` 改為 `computed`
- 將複雜條件邏輯抽為 computed boolean（`isVisible`、`hasError`）
- `v-for` 一律搭配穩定的 `:key`（非 index）

#### 3d. 整理 Props / Emits

- 使用 `defineProps<XxxProps>()` 泛型語法（禁止 runtime 宣告）
- 需要雙向綁定時使用 `defineModel()`
- 移除 prop drilling，改用 `provide/inject` 或 Pinia store

### 步驟 4：驗證重構結果

完成後逐一確認：

- [ ] 原元件行數降至 300 行以下（或已有明確理由保留）
- [ ] 所有新元件均有 Props 型別介面
- [ ] Composable 檔案命名以 `use` 開頭
- [ ] 無 `any` 型別
- [ ] Template 無直接函式呼叫（已改為 computed）
- [ ] 所有 `v-for` 有非 index 的 `:key`
- [ ] 執行 `npm run type-check` 無錯誤

---

## 禁止模式（重構中不得引入）

```vue
<!-- ❌ Options API -->
export default { data() {}, methods: {} }

<!-- ❌ Props 直接賦值 -->
props.value = newValue

<!-- ❌ v-for + v-if 同元素 -->
<li v-for="item in list" v-if="item.active">

<!-- ❌ Template 呼叫函式 -->
{{ formatPrice(product.price) }}  <!-- 改用 computed -->

<!-- ❌ 使用 any -->
const data: any = await fetch(...)
```

---

## 輸出範例

重構完成後輸出摘要：

```
## 重構完成摘要

| 項目 | 重構前 | 重構後 |
|---|---|---|
| 原元件行數 | 449 行 | 87 行 |
| 子元件數量 | 0 | 4 |
| Composable 數量 | 0 | 2 |
| TypeScript 錯誤 | 2 | 0 |

### 新增檔案
- src/components/HeroSection.vue
- src/components/BestsellersSection.vue
- src/composables/useProducts.ts
```
