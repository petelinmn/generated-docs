---
title: "05 · Жизненный цикл и composables: продвинутая теория"
lang: ru
track: vue
kind: module
doc: advanced
slug: 05-lifecycle-and-composables
part: 1
tags: [vue, lifecycle, composables, template-refs]
versions: "Vue 3.5"
status: draft
updated: 2027-01-01
---

# 05 · Жизненный цикл и composables: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~1 ч

## Аргументы, которые меняются

`src/composables/useStorage.ts`:

```ts
import { ref, toValue, watch, type MaybeRefOrGetter, type Ref } from 'vue'

export function useStorage<T>(key: MaybeRefOrGetter<string>, fallback: T): Ref<T> {
  const data = ref(fallback) as Ref<T>
  watch(
    () => toValue(key),
    (name) => {
      const saved = localStorage.getItem(name)
      data.value = saved === null ? fallback : JSON.parse(saved)
    },
    { immediate: true },
  )
  watch(data, (value) => localStorage.setItem(toValue(key), JSON.stringify(value)), { deep: true })
  return data
}
```

`src/App.vue`:

```vue
<script setup lang="ts">
import { ref } from 'vue'
import { useStorage } from './composables/useStorage'

const client = ref('ann')
const note = useStorage(() => `note-${client.value}`, '')
</script>

<template>
  <button @click="client = client === 'ann' ? 'bob' : 'ann'">{{ client }}</button>
  <input v-model="note">
</template>
```

```text
> type likes green tea
> click ann
(bob) []
> click bob
(ann) [likes green tea]
```

`MaybeRefOrGetter` разрешает передать строку, `ref` или функцию, `toValue` достаёт значение. Чтение внутри источника `watch` делает зависимость отслеживаемой: при смене клиента загрузилась его заметка. Вызов `useStorage(client.value)` передал бы строку, и связь бы пропала.

## Общее состояние

`src/composables/useCart.ts`:

```ts
import { computed, readonly, ref } from 'vue'

const items = ref<string[]>([])                    // one for the whole application

export function useCart() {
  const count = computed(() => items.value.length)
  const add = (name: string) => items.value.push(name)
  return { items: readonly(items), count, add }
}
```

`src/components/CartBadge.vue`:

```vue
<script setup lang="ts">
import { useCart } from '../composables/useCart'

const { count } = useCart()
</script>

<template>
  <p>Cart: {{ count }}</p>
</template>
```

`src/App.vue`:

```vue
<script setup lang="ts">
import CartBadge from './components/CartBadge.vue'
import { useCart } from './composables/useCart'

const { add } = useCart()
</script>

<template>
  <CartBadge />
  <button @click="add('Green tea')">Add</button>
</template>
```

```text
> click Add
Cart: 1
(Add)
```

`items` объявлен вне функции, поэтому он один на приложение. `readonly` запрещает менять его в обход `add`. Для маленького приложения этого хватает; инструменты разработчика и структуру даёт [Pinia](../../overview.ru.md). На сервере так делать нельзя: состояние стало бы общим для всех посетителей.

## Порядок хуков

`src/components/ChildPart.vue`:

```vue
<script setup lang="ts">
import { onBeforeMount, onBeforeUpdate, onMounted, onUnmounted, onUpdated } from 'vue'

defineProps<{ value: number }>()
console.log('  child setup')
onBeforeMount(() => console.log('  child beforeMount'))
onMounted(() => console.log('  child mounted'))
onBeforeUpdate(() => console.log('  child beforeUpdate'))
onUpdated(() => console.log('  child updated'))
onUnmounted(() => console.log('  child unmounted'))
</script>

<template><i>{{ value }}</i></template>
```

`src/App.vue`:

```vue
<script setup lang="ts">
import { onBeforeMount, onMounted, onUpdated, ref } from 'vue'
import ChildPart from './components/ChildPart.vue'

const value = ref(1)
const shown = ref(true)
console.log('parent setup')
onBeforeMount(() => console.log('parent beforeMount'))
onMounted(() => console.log('parent mounted'))
onUpdated(() => console.log('parent updated'))
</script>

<template>
  <ChildPart v-if="shown" :value="value" />
  <button @click="value++">Change</button>
  <button @click="shown = false">Hide</button>
</template>
```

```text
parent setup
parent beforeMount
  child setup
  child beforeMount
  child mounted
parent mounted
> click Change
  child beforeUpdate
  child updated
parent updated
> click Hide
  child unmounted
parent updated
```

Подготовка идёт сверху вниз, `mounted` и `updated` — снизу вверх: когда сработал хук родителя, дети уже на странице.

## Соглашения

- Имя начинается с `use`, вызов — синхронно в `<script setup>`.
- Возвращайте обычный объект с `ref`.
- Побочные эффекты убирайте внутри.
- Доступ к DOM — только в `onMounted`: код может выполняться и на сервере.

Готовые composables собраны в библиотеке VueUse: `useLocalStorage`, `useEventListener`, `useIntersectionObserver` и сотни других. Свой код нужен, когда готового нет или ради понимания.

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| `useStorage(client.value)` | связь с `ref` потеряна | `() => client.value` |
| composable из одного использования и двух строк | лишний переход при чтении | оставить в компоненте |
| состояние на уровне модуля по ошибке | компоненты влияют друг на друга | объявлять внутри функции |
| хук внутри `if` после `await` | не зарегистрируется | вызвать до `await` |

## Связанные материалы

- [02 · Реактивность](../02-reactivity/overview.ru.md)
- [04 · Компоненты](../04-components/overview.ru.md)
- [React: свои хуки](../../../react/modules/09-custom-hooks/overview.ru.md)

## Источники

- [Composables: Conventions and Best Practices](https://vuejs.org/guide/reusability/composables.html#conventions-and-best-practices)
- [toValue](https://vuejs.org/api/reactivity-utilities.html#tovalue)
- [VueUse](https://vueuse.org/guide/)
