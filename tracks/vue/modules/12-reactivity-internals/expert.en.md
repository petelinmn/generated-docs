---
title: "12 · Reactivity internals: expert"
lang: en
track: vue
kind: module
doc: expert
slug: 12-reactivity-internals
part: 3
tags: [vue, reactivity, proxy, dependency-tracking, scheduler]
versions: "Vue 3.5"
status: draft
updated: 2027-01-01
---

# 12 · Reactivity internals: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~50 min

## What is more complex than in the simplified version

| Part | In the real Vue |
|---|---|
| keeping subscriptions | a `WeakMap` from an object to a map of properties: the object is not held in memory |
| the link of a source and a subscriber | a node that belongs to two doubly linked lists at once; nodes are reused on a repeated run |
| the check "is it outdated" | a version counter of a source; a global counter lets a `computed` see at once that nothing changed |
| nested objects | wrapped on a read, the wrapper is remembered |
| arrays | special versions of `push`, `includes`, `map` and other methods |
| `Map`, `Set` | intercepting methods and not properties |
| iterating over keys | a separate subscription to "the composition of the object" |

The lists and versions appeared in Vue 3.5. In version 3.6, which is still being prepared for release, the core is rewritten after the library alien-signals; the behaviour for an application is the same.

The order of the queue: `pre` watchers → rendering from parents to children (by the increasing number of a component) → `post` and the `updated` hooks. If an update causes itself more than a hundred times, Vue stops with the warning "Maximum recursive updates exceeded".

## The limits of a proxy

`limits.ts`:

```ts
import { isReactive, markRaw, reactive, readonly, shallowReactive, toRaw } from 'vue'

const source = { list: [{ id: 1 }], chart: markRaw({ draw() {} }) }
const state = reactive(source)
console.log(state === source, toRaw(state) === source, reactive(source) === state)
console.log(isReactive(state.list), isReactive(state.chart), isReactive(shallowReactive(source).list))
console.log(state.list.includes(source.list[0]!), state.list[0] === source.list[0])

const date = reactive({ at: new Date(0) })
console.log(date.at.getTime(), isReactive(date.at))

class Counter { #n = 0; add() { return ++this.#n } }
try { reactive(new Counter()).add() } catch (error) { console.log((error as Error).name) }
// @ts-expect-error writing is forbidden
readonly(state).list = []
```

```text
false true true
true false false
true false
0 false
TypeError
```

- A proxy does not equal the original object, but one object always gets one wrapper.
- `markRaw` excludes an object from wrapping, `shallowReactive` does not touch nested ones.
- `includes` finds the original item too, since the array method is remade; a direct `===` does not.
- A `Date` stays ordinary: a call of `setHours` notifies nobody. Replace the date as a whole.
- A class with a private field `#n` does not work through a proxy: the original object has the field and not the wrapper.
- A write to a `readonly` is a warning in development.

## Your own reference

`custom.ts`:

```ts
import { customRef, watchEffect } from 'vue'

function debouncedRef<T>(value: T, pause: number) {
  let timer: ReturnType<typeof setTimeout> | undefined
  return customRef<T>((track, trigger) => ({
    get() { track(); return value },
    set(next) {
      clearTimeout(timer)
      timer = setTimeout(() => { value = next; trigger() }, pause)
    },
  }))
}

const text = debouncedRef('', 20)
watchEffect(() => console.log('search:', JSON.stringify(text.value)))
text.value = 't'
text.value = 'te'
text.value = 'tea'
await new Promise((resolve) => setTimeout(resolve, 50))
```

```text
search: ""
search: "tea"
```

`customRef` gives control: when to subscribe and when to notify. Three writes, one notification after a pause.

## An effect scope

`scope.ts`:

```ts
import { effectScope, onScopeDispose, ref, watchEffect } from 'vue'

const count = ref(0)
const scope = effectScope()
scope.run(() => {
  watchEffect(() => console.log('first', count.value), { flush: 'sync' })
  watchEffect(() => console.log('second', count.value), { flush: 'sync' })
  onScopeDispose(() => console.log('cleaned'))
})
count.value = 1
scope.stop()
count.value = 2
```

```text
first 0
second 0
first 1
second 1
cleaned
```

Every component has such a scope: `watch`, `computed` and `watchEffect` created in `setup` stop together with it. Those created later, in a `setTimeout` or after an `await` in an ordinary function, do not, and they are stopped by hand.

## Reference

| Function | Purpose |
|---|---|
| `toRaw` | the original object |
| `markRaw` | never wrap |
| `shallowRef`, `shallowReactive`, `shallowReadonly` | only the top level |
| `triggerRef` | notify by hand |
| `customRef` | your own read and write |
| `effectScope`, `getCurrentScope`, `onScopeDispose` | groups of effects and a cleanup |
| `onWatcherCleanup` (3.5) | a cleanup before a repeated run |
| `watch(…, { once, deep: 2 })` | once; the depth as a number |
| `handle.pause()`, `resume()` | suspend a watcher |

## Interview questions

<details>
<summary>How does Vue know what to update?</summary>


During rendering, reads of properties subscribe the component; a write runs the subscribers.


</details>

<details>
<summary>Why `ref` if there is `reactive`?</summary>


A primitive cannot be intercepted, a wrapper with `value` is needed. Besides, a `ref` can be replaced as a whole and passed.


</details>

<details>
<summary>Why does destructuring a `reactive` break reactivity?</summary>


The read happened once; the variable keeps the value and not access to the property.


</details>

<details>
<summary>How does Vue 3 differ from Vue 2 in reactivity?</summary>


`Proxy` instead of `Object.defineProperty`: new and deleted properties, array indexes, `Map` and `Set` are visible; wrapping is lazy.


</details>

<details>
<summary>How does `computed` work?</summary>


It remembers the result, is marked as outdated when a source changes, is recomputed on a read.


</details>

<details>
<summary>What is `nextTick`?</summary>


A promise that is fulfilled after the next processing of the queue, when the DOM is updated.


</details>

<details>
<summary>Why does changing data three times render the page once?</summary>


The rendering work is put into the queue once and runs in a microtask.


</details>

<details>
<summary>When is `shallowRef` needed?</summary>


For large data replaced as a whole and for objects of foreign libraries.


</details>

<details>
<summary>Why is `state.list[0] === item` false?</summary>


There is a wrapper on the left and the original object on the right. Compare the `id` or `toRaw`.


</details>

<details>
<summary>When does a watcher not stop by itself?</summary>


If it was created outside the scope of a component: asynchronously or at the level of a module.


</details>

## Code review checklist

- There are no side effects in `computed`.
- `watch` does not replace `computed`.
- Foreign instances are in `shallowRef` or `markRaw`.
- `deep` is used only when necessary.
- The original object is not changed bypassing the proxy.
- Watchers created asynchronously are stopped.
- Objects are compared by `id`.

## Related materials

- [02 · Reactivity](../02-reactivity/overview.en.md)
- [JavaScript: metaprogramming](../../../javascript/modules/18-metaprogramming/overview.en.md)

## Sources

- [Reactivity API: Advanced](https://vuejs.org/api/reactivity-advanced.html)
- [Reactivity in Depth](https://vuejs.org/guide/extras/reactivity-in-depth.html)
- [vuejs/core: dep.ts](https://github.com/vuejs/core/blob/main/packages/reactivity/src/dep.ts)
- [Announcing Vue 3.5](https://blog.vuejs.org/posts/vue-3-5)
