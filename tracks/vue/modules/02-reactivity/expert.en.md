---
title: "02 · Reactivity: expert"
lang: en
track: vue
kind: module
doc: expert
slug: 02-reactivity
part: 1
tags: [vue, reactivity, computed, watchers]
versions: "Vue 3.5"
status: draft
updated: 2027-01-01
---

# 02 · Reactivity: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~1 h

## Reference

| Function | Purpose |
|---|---|
| `ref`, `shallowRef` | a value; the shallow version watches only `.value` |
| `reactive`, `shallowReactive` | an object; the shallow version watches only first-level fields |
| `readonly`, `shallowReadonly` | protection from writing with a warning |
| `computed` | a formula; the second parameter is `onTrack`, `onTrigger` for debugging |
| `watch`, `watchEffect`, `watchPostEffect`, `watchSyncEffect` | watchers; they return a stop function with `pause` and `resume` |
| `onWatcherCleanup` | cleaning before the next run |
| `toRef`, `toRefs`, `toValue`, `unref` | a link to a field, uniform access to a `ref`, a function and a value |
| `isRef`, `isReactive`, `isProxy`, `isReadonly` | checks |
| `toRaw`, `markRaw` | the original object; a ban on turning into a proxy |
| `customRef`, `triggerRef` | your own behavior; a forced notification |
| `effectScope`, `getCurrentScope`, `onScopeDispose` | groups of effects |

## Large data: `shallowRef`

```vue
<script setup lang="ts">
import { markRaw, shallowRef, triggerRef } from 'vue'

const rows = shallowRef([{ id: 1, price: 100 }])
const chart = markRaw({ draw: () => 'picture' })   // a library object: never a proxy

function inside() {
  rows.value[0]!.price = 200                       // not noticed
}
function whole() {
  rows.value = [{ id: 1, price: 300 }]             // noticed
}
function force() {
  rows.value[0]!.price = 400
  triggerRef(rows)
}
</script>

<template>
  <p>{{ rows[0]!.price }} {{ chart.draw() }}</p>
  <button @click="inside">Inside</button>
  <button @click="whole">Whole</button>
  <button @click="force">Force</button>
</template>
```

```text
> click Inside
100 picture
> click Whole
300 picture
> click Force
400 picture
```

Deep reactivity wraps every nested object on access. For a table of tens of thousands of rows that is replaced as a whole this is extra work: `shallowRef` watches only the replacement. Instances of other people's classes (maps, charts) are marked with `markRaw`: a wrapper breaks private fields and slows them down.

## Your own behavior: `customRef`

```vue
<script setup lang="ts">
import { customRef, watch } from 'vue'

function debouncedRef<T>(value: T, delay: number) {
  let timer: ReturnType<typeof setTimeout>
  return customRef<T>((track, trigger) => ({
    get() {
      track()
      return value
    },
    set(next) {
      clearTimeout(timer)
      timer = setTimeout(() => {
        value = next
        trigger()
      }, delay)
    },
  }))
}

const text = debouncedRef('', 30)
watch(text, (value) => console.log('search:', value))
</script>

<template>
  <input v-model="text">
</template>
```

```text
> type t
> type te
> type tea
search: tea
```

`track` remembers the reader, `trigger` notifies. Three key presses give one search.

## Effect scopes

`scope.ts`:

```ts
import { computed, effectScope, nextTick, ref, watch } from 'vue'

const count = ref(1)
const scope = effectScope()
const double = scope.run(() => {
  watch(count, (value) => console.log('watch:', value))
  return computed(() => count.value * 2)
})!

count.value = 2
await nextTick()
console.log('double:', double.value)
scope.stop()
count.value = 3
await nextTick()
console.log('after stop:', count.value)
```

```text
watch: 2
double: 4
after stop: 3
```

Watchers inside `setup` are bound to the component and stop together with it. Outside a component they are stopped by hand or gathered in an `effectScope`. Pinia is built this way. A watcher created after an `await` in an ordinary function or in `setTimeout` is not bound to the component and leaks.

## Gotchas

`gotchas.ts`:

```ts
import { computed, isReactive, reactive, ref, toRaw } from 'vue'

const source = { name: 'tea' }
const proxy = reactive(source)
console.log(proxy === source, toRaw(proxy) === source, reactive(source) === proxy)

const list = ref([source])
console.log(list.value[0] === source, list.value.includes(source), isReactive(list.value[0]))

const sorted = ref([3, 1, 2])
const wrong = computed(() => sorted.value.sort())          // changes the source
console.log(wrong.value.join(), sorted.value.join())
const right = computed(() => [...sorted.value].sort((a, b) => b - a))
console.log(right.value.join(), sorted.value.join())

const now = computed(() => Date.now())
const first = now.value
await new Promise((resolve) => setTimeout(resolve, 20))
console.log('the time is cached:', now.value === first)
```

```text
false true true
false true true
1,2,3 1,2,3
3,2,1 1,2,3
the time is cached: true
```

- A proxy and the original object are different values for `===`. The array methods `includes`, `indexOf` take this into account.
- `sort` and `reverse` change the array in place: in `computed` a copy `[...list]` is needed, or `toSorted` (then `tsconfig` needs `"lib": ["ES2023", "DOM"]`).
- `computed` keeps the result even if the function reads the time or a random number.
- `computed` is lazy: while nobody reads it, the function does not run.
- Since Vue 3.4 watchers do not run if a `computed` was recomputed but the value is the same.

Deeper, about proxies and the update queue, in [module 12](../12-reactivity-internals/overview.en.md).

## Interview questions

<details>
<summary>How does `ref` differ from `reactive`?</summary>


`ref` keeps any value in `.value`, it can be replaced as a whole and passed to a function. `reactive` is a proxy of an object without `.value`, but without replacement and with a loss of the link on destructuring.


</details>

<details>
<summary>Why is `.value` needed?</summary>


JavaScript cannot watch the reading of a variable. The reading of an object property can be intercepted.


</details>

<details>
<summary>`computed` or a method?</summary>


A method runs at every rendering, `computed` only when the sources change.


</details>

<details>
<summary>`watch` or `watchEffect`?</summary>


`watch`: explicit sources, the previous value, a lazy start. `watchEffect`: sources by reading, an immediate start.


</details>

<details>
<summary>Why was the DOM not updated right after the assignment?</summary>


Updates are combined and performed in a microtask. Wait with `nextTick`.


</details>

<details>
<summary>Why did the watcher of an object not work?</summary>


For a `ref` with an object without `deep` only a replacement is tracked, or a value was passed instead of a function.


</details>

<details>
<summary>How to avoid a race of requests?</summary>


Cancel the previous request with an `AbortController` in `onWatcherCleanup` or compare the number of the request.


</details>

<details>
<summary>What does `toValue` do?</summary>


It returns the value from a `ref`, a function or an ordinary value. It is needed in composables that accept any of the variants.


</details>

<details>
<summary>When `shallowRef`?</summary>


Large immutable data, objects of external libraries, optimization.


</details>

<details>
<summary>How does the reactivity of Vue differ from the state of React?</summary>


Vue tracks reading and updates only what depends on it. React reruns the whole component, and the dependencies of `useMemo` and `useEffect` are listed by hand.


</details>

## Code review checklist

- Derived values are `computed`, not a `ref` with a watcher.
- There are no changes, requests or DOM reads in `computed`.
- Asynchronous watchers cancel the previous work.
- `deep` is justified by the size of the data.
- A `reactive` is not destructured or replaced.
- Instances of libraries do not get into deep reactivity.
- Watchers outside `setup` are stopped.

## Related materials

- [01 · The first application](../01-first-app/overview.en.md)
- [React: state and events](../../../react/modules/03-state-and-events/overview.en.md)
- [RxJS](../../../rxjs/overview.en.md)

## Sources

- [Reactivity API: Advanced](https://vuejs.org/api/reactivity-advanced.html)
- [Reactivity API: Utilities](https://vuejs.org/api/reactivity-utilities.html)
- [Reactivity in Depth](https://vuejs.org/guide/extras/reactivity-in-depth.html)
