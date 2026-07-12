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
```typescript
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
```
