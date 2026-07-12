<script setup lang="ts">
import { storeToRefs } from 'pinia'
import { useCounterStore } from './stores/counter'

const counterStore = useCounterStore()
const { count, doubleCount, label } = storeToRefs(counterStore)
</script>

<template>
  <main class="page">
    <section class="panel">
      <p class="eyebrow">Vue 3 + Composition API + TypeScript + Pinia</p>
      <h1>{{ label }}</h1>
      <p class="description">
        這是一個可直接擴充的起始專案，已經完成 Pinia 設定與範例 store。
      </p>

      <div class="stats">
        <article class="stat-card">
          <span class="stat-label">目前計數</span>
          <strong>{{ count }}</strong>
        </article>
        <article class="stat-card">
          <span class="stat-label">雙倍結果</span>
          <strong>{{ doubleCount }}</strong>
        </article>
      </div>

      <div class="actions">
        <button type="button" class="ghost" @click="counterStore.decrement()">-1</button>
        <button type="button" class="primary" @click="counterStore.increment()">+1</button>
        <button type="button" class="ghost" @click="counterStore.reset()">重設</button>
      </div>
    </section>
  </main>
</template>
