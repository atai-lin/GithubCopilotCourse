# 將業務邏輯自 UI 元件中拆開

Copilot Chat 可以協助你把業務邏輯與使用者介面程式碼分離，讓應用程式更容易維護與擴充。

在許多前端框架中，業務邏輯常會直接寫在 UI 元件裡，這會讓程式碼在應用程式逐漸成長時更難維護或延展。

Copilot Chat 可以協助你重構程式碼，把業務邏輯抽出到獨立的 composable、服務層或狀態管理方案中。這樣一來，業務邏輯就能在不同 UI 元件之間重複使用。透過職責分離與降低相依性，程式碼也會更容易擴充，而且因為業務邏輯可獨立於 UI 元件測試，單元測試也會更單純。

## 範例情境

以下 Vue 3 元件使用 Composition API，但 `CounterPanel` 仍同時包含狀態處理、驗證邏輯與畫面顯示，導致元件職責過多。

```javascript id=counter-component
<script setup>
import { ref } from 'vue'

const count = ref(0)

function increment() {
  if (count.value >= 10) {
    window.alert('Count cannot exceed 10')
    return
  }

  count.value += 1
}
</script>

<template>
  <div>
    <p>Count: {{ count }}</p>
    <button type="button" @click="increment">Increment</button>
  </div>
</template>
```

## 範例提示詞

```copilot copy prompt ref=counter-component
Use Vue 3 Composition API to separate the UI code from the CounterPanel component in this code.
```

## 範例回應

Copilot 會提供逐步的重構建議。

建議的修改通常會把計數狀態與遞增規則抽成獨立 composable，再讓元件只負責顯示與事件綁定。這樣可以把 UI 邏輯與狀態管理分開。

建議的修改可以拆成三個檔案。

> [!NOTE]
> Copilot Chat 的回答並非固定，因此你看到的結果可能與此處不同。

### useCounter.ts

```typescript
import { ref } from 'vue'

export function useCounter(maxCount = 10) {
  const count = ref(0)

  function increment() {
    if (count.value >= maxCount) {
      return {
        ok: false,
        message: 'Count cannot exceed 10'
      }
    }

    count.value += 1

    return { ok: true }
  }

  return {
    count,
    increment
  }
}
```

### CounterPanel.vue

```javascript
<script setup lang="ts">
import { useCounter } from './useCounter'

const { count, increment } = useCounter()

function handleIncrement() {
  const result = increment()

  if (!result.ok) {
    window.alert(result.message)
  }
}
</script>

<template>
  <div>
    <p>Count: {{ count }}</p>
    <button type="button" @click="handleIncrement">Increment</button>
  </div>
</template>
```

### App.vue

```javascript
<script setup lang="ts">
import CounterPanel from './CounterPanel.vue'
</script>

<template>
  <CounterPanel />
</template>
```
