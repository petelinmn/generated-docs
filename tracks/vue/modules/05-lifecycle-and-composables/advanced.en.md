---
title: "05 · Lifecycle and composables: advanced"
lang: en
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

# 05 · Lifecycle and composables: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~1 h

## Arguments that change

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

`MaybeRefOrGetter` lets you pass a string, a `ref` or a function, `toValue` takes the value out. Reading inside the source of `watch` makes the dependency tracked: when the client changed, their note was loaded. The call `useStorage(client.value)` would pass a string, and the link would be lost.

## Shared state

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

`items` is declared outside the function, so there is one for the application. `readonly` forbids changing it bypassing `add`. This is enough for a small application; developer tools and structure are given by [Pinia](../../overview.en.md). On a server this must not be done: the state would become common for all visitors.

## The order of hooks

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

The preparation goes from top to bottom, `mounted` and `updated` from bottom to top: when the hook of the parent works, the children are already on the page.

## Conventions

- The name starts with `use`, the call is synchronous in `<script setup>`.
- Return an ordinary object with refs.
- Clean up side effects inside.
- Access the DOM only in `onMounted`: the code may run on a server too.

Ready composables are collected in the VueUse library: `useLocalStorage`, `useEventListener`, `useIntersectionObserver` and hundreds of others. Your own code is needed when there is no ready one or for understanding.

## Common mistakes

| Mistake | Consequence | The right way |
|---|---|---|
| `useStorage(client.value)` | the link to the `ref` is lost | `() => client.value` |
| a composable with one use and two lines | an extra jump when reading | leave it in the component |
| state at the module level by mistake | components affect each other | declare it inside the function |
| a hook inside `if` after `await` | it is not registered | call it before `await` |

## Related materials

- [02 · Reactivity](../02-reactivity/overview.en.md)
- [04 · Components](../04-components/overview.en.md)
- [React: custom hooks](../../../react/modules/09-custom-hooks/overview.en.md)

## Sources

- [Composables: Conventions and Best Practices](https://vuejs.org/guide/reusability/composables.html#conventions-and-best-practices)
- [toValue](https://vuejs.org/api/reactivity-utilities.html#tovalue)
- [VueUse](https://vueuse.org/guide/)
