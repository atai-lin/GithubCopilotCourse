# 透過設計模式進行重構

Copilot Chat 可以建議適合用來改善程式碼的設計模式。

如果前端程式碼沒有遵循既有模式，例如 factory、module 或 observer，可能會導致緊密耦合、缺乏彈性或大量重複程式碼。

Copilot Chat 可以協助你套用合適的設計模式，讓程式碼更有彈性且更容易維護。在 Vue 3 中，這通常會體現在把狀態與行為抽成 composable，或把物件建立邏輯抽成工廠函式。

> [!NOTE]
> 本文提到的回應僅為範例。
> Copilot Chat 的回答並非固定，因此你看到的結果可能與此處不同。

## 範例情境

以下 Vue 3 Composition API 元件會建立並管理多個 `Person` 物件。它把資料結構、建立流程與查詢邏輯都寫在同一個元件裡。

```vue id=person-module
<script setup lang="ts">
class Person {
  constructor(
    public name: string,
    public age: number
  ) {}
}

const people: Record<string, Person> = {}

function addPerson(name: string, age: number) {
  people[name] = new Person(name, age)
}

function getAge(name: string) {
  if (people[name]) {
    console.log(`${name} is ${people[name].age} years old.`)
  } else {
    console.log('Person not found.')
  }
}

addPerson('Ana', 30)
addPerson('Mario', 25)
addPerson('Louise', 40)

getAge('Mario')
</script>
```

## 範例提示詞 1

```copilot copy prompt ref=person-module
What design patterns could improve this Vue 3 Composition API code? Don't show me code examples.
```

## 範例回應 1

Copilot 可能會建議以下模式：

* **Factory pattern：** 把 `Person` 物件建立流程抽成工廠函式。
* **Composable / module pattern：** 把 `people` 集合與相關操作封裝成 composable。
* **Observer pattern：** 若多個元件都要同步接收更新，可考慮用事件或狀態管理工具處理。

## 範例提示詞 2

接著你可以要求 Copilot 實作你認為最適合的模式。

```copilot copy prompt ref=person-module
Refactor this code using a Vue 3 composable module pattern
```

## 範例回應 2

```typescript
// usePeopleDirectory.ts
import { reactive } from 'vue'

type Person = {
  name: string
  age: number
}

function createPerson(name: string, age: number): Person {
  return { name, age }
}

const people = reactive<Record<string, Person>>({})

export function usePeopleDirectory() {
  function addPerson(name: string, age: number) {
    people[name] = createPerson(name, age)
  }

  function getAge(name: string) {
    return people[name]?.age ?? null
  }

  return {
    people,
    addPerson,
    getAge
  }
}
```

```vue
<script setup lang="ts">
import { usePeopleDirectory } from './usePeopleDirectory'

const { addPerson, getAge } = usePeopleDirectory()

addPerson('Ana', 30)
addPerson('Mario', 25)
addPerson('Louise', 40)

console.log(getAge('Mario'))
</script>
```

這種 composable module pattern 可以改善程式碼組織、提升封裝性，並降低元件之間的耦合。
