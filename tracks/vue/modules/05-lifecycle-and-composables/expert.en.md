---
title: "05 · Lifecycle and composables: expert"
lang: en
track: vue
kind: module
doc: expert
slug: 05-lifecycle-and-composables
part: 1
tags: [vue, lifecycle, composables, template-refs]
versions: "Vue 3.5"
status: draft
updated: 2027-01-01
---

# 05 · Lifecycle and composables: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~45 min

## A reference of hooks

| Hook | When |
|---|---|
| `onBeforeMount`, `onMounted` | before and after inserting the elements |
| `onBeforeUpdate`, `onUpdated` | before and after updating the DOM |
| `onBeforeUnmount`, `onUnmounted` | before and after the removal; in the first the elements still exist |
| `onActivated`, `onDeactivated` | showing and hiding inside `KeepAlive` |
| `onErrorCaptured` | an error of a descendant |
| `onRenderTracked`, `onRenderTriggered` | debugging: what was read and what caused an update; only in development |
| `onServerPrefetch` | waiting for data in server rendering |
| `onScopeDispose` | cleanup in a composable that may work outside a component |

There are no hooks "before creation": the code of `setup` itself plays their role. In server rendering `onMounted` and `onUnmounted` are not called.

## Catching errors

`src/components/BrokenPart.vue`:

```vue
<script setup lang="ts">
defineProps<{ user: { name: string } | null }>()
</script>

<template>
  <p>{{ user!.name }}</p>
</template>
```

`src/components/ErrorBoundary.vue`:

```vue
<script setup lang="ts">
import { onErrorCaptured, ref } from 'vue'

const message = ref('')
onErrorCaptured((error) => {
  message.value = error.message
  return false                                     // the error goes no further
})
</script>

<template>
  <p v-if="message" role="alert">This block is broken: {{ message }}</p>
  <slot v-else />
</template>
```

`src/App.vue`:

```vue
<script setup lang="ts">
import BrokenPart from './components/BrokenPart.vue'
import ErrorBoundary from './components/ErrorBoundary.vue'
</script>

<template>
  <h1>Shop</h1>
  <ErrorBoundary><BrokenPart :user="null" /></ErrorBoundary>
  <p>The rest of the page works</p>
</template>
```

```text
Shop
This block is broken: Cannot read properties of null (reading 'name')
The rest of the page works
```

An error in showing one block did not destroy the page. `return false` stops the bubbling; without it `app.config.errorHandler` receives the error too. Errors in `setTimeout` and in promises that Vue does not wait for do not get here.

## A lost component

```vue
<script setup lang="ts">
import { onMounted } from 'vue'

async function init() {
  await Promise.resolve()
  onMounted(() => console.log('never called'))     // no current component any more
}
init()
</script>

<template><p>Ready</p></template>
```

```text
[Vue warn]: onMounted is called when there is no active component instance to be associated with. Lifecycle injection APIs can only be used during execution of setup(). If you are using async setup(), make sure to register lifecycle hooks before the first await statement.
Ready
```

Hooks find the component through the "current instance", and it is known only during the synchronous execution of `setup`. The exception is `await` at the top level of `<script setup>`: the compiler restores the instance after it. Such a component becomes asynchronous and needs a `<Suspense>` parent (experimental).

## References to elements in a list

`ref` inside `v-for` gives an array of elements, and its order is not guaranteed. A function `:ref="(el) => …"` is called on appearance and with `null` on removal. For a component `useTemplateRef` returns what `defineExpose` opened.

Before Vue 3.5 a reference was declared as `const input = ref(null)` with the same name as in the template; such code works.

## Interview questions

<details>
<summary>Where to load data: in `setup` or `onMounted`?</summary>


Right in `setup` is possible: it starts earlier. `onMounted` is needed if the DOM is required or the code must not run on a server.


</details>

<details>
<summary>In which order does `mounted` work for a parent and a child?</summary>


First for the child.


</details>

<details>
<summary>What has to be cleaned up by hand?</summary>


Timers, `addEventListener` handlers, subscriptions, connections, instances of libraries. Watchers from `setup` are removed by themselves.


</details>

<details>
<summary>Why is a composable better than a mixin?</summary>


It is visible where a name came from; there are no conflicts; arguments can be passed and it can be called twice.


</details>

<details>
<summary>How does a composable differ from a React hook?</summary>


It runs once, does not depend on the order of calls, needs no lists of dependencies. But it has to be called synchronously in `setup` if there are hooks inside.


</details>

<details>
<summary>Why is an element `null` right after a change of the condition?</summary>


The DOM is updated in the next microtask: `nextTick` is needed.


</details>

<details>
<summary>When to use `onUpdated`?</summary>


Almost never: for work with the DOM after any update. For particular data there is `watch` with `flush: 'post'`.


</details>

<details>
<summary>How to make an error boundary?</summary>


A component with `onErrorCaptured` that returns `false` and shows fallback markup.


</details>

<details>
<summary>Why is shared state in a module dangerous with SSR?</summary>


A module lives longer than a request, and the data of one visitor is seen by another.


</details>

<details>
<summary>How to test a composable?</summary>


Without hooks call it directly; with hooks, inside a small component.


</details>

## Code review checklist

- Every subscription has an unsubscription.
- Hooks are called synchronously.
- A composable accepts a `ref` or a function where the argument changes.
- The state of a module is shared on purpose.
- The DOM is not touched outside `onMounted` and handlers.
- `onUpdated` does not change data.
- Unreliable blocks are closed with an error boundary.

## Related materials

- [02 · Reactivity](../02-reactivity/overview.en.md)
- [04 · Components](../04-components/overview.en.md)
- [React: custom hooks](../../../react/modules/09-custom-hooks/overview.en.md)

## Sources

- [Composition API: Lifecycle Hooks](https://vuejs.org/api/composition-api-lifecycle.html)
- [onErrorCaptured](https://vuejs.org/api/composition-api-lifecycle.html#onerrorcaptured)
- [Composition API: Helpers](https://vuejs.org/api/composition-api-helpers.html)
