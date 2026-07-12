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
```vue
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
```
