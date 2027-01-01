---
title: "12 · Reactivity internals: basics"
lang: en
track: vue
kind: module
doc: basics
slug: 12-reactivity-internals
part: 3
tags: [vue, reactivity, proxy, dependency-tracking, scheduler]
versions: "Vue 3.5"
status: draft
updated: 2027-01-01
---

# 12 · Reactivity internals: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [reactivity](../02-reactivity/overview.en.md), [Proxy](../../../javascript/modules/18-metaprogramming/overview.en.md) · **Time:** ~50 min

## What this module is about

`count.value++`, and the page changes. How does Vue know what to update? The answer fits into forty lines. After the module the reader can:

- explain how a subscription is collected;
- write a simplified reactivity;
- understand why a change was not noticed.

## The model: a library journal

You take a book, and the librarian writes your name on its card. A new edition came out, and they call everybody written on the card. Those who did not take the book get no call. If next time you take another book, the record is moved.

```mermaid
flowchart LR
  E["an effect runs"] -->|reads| G["get: write the effect down"]
  G --> S["the list of subscribers of the property"]
  W["writing a new value"] --> T["set: call the subscribers"]
  S --> T
  T -->|run again| E
```

An effect is a function that has to be repeated on changes: rendering a component, `watchEffect`, `computed`.

## Your own reactivity

`reactivity.ts`:

```ts
type Effect = { run: () => void; deps: Set<Set<Effect>> }
let active: Effect | undefined

function track(subs: Set<Effect>) {
  if (!active) return
  subs.add(active)
  active.deps.add(subs)
}
function trigger(subs: Set<Effect>) {
  for (const effect of [...subs]) effect.run()
}

export function ref<T>(value: T) {
  const subs = new Set<Effect>()
  return {
    get value() { track(subs); return value },
    set value(next: T) {
      if (Object.is(next, value)) return
      value = next
      trigger(subs)
    },
  }
}

export function reactive<T extends object>(target: T): T {
  const all = new Map<PropertyKey, Set<Effect>>()
  const subsOf = (key: PropertyKey) => {
    let subs = all.get(key)
    if (!subs) all.set(key, (subs = new Set()))
    return subs
  }
  return new Proxy(target, {
    get(object, key, receiver) {
      track(subsOf(key))
      return Reflect.get(object, key, receiver)
    },
    set(object, key, next, receiver) {
      const old = Reflect.get(object, key, receiver)
      const done = Reflect.set(object, key, next, receiver)
      if (!Object.is(old, next)) trigger(subsOf(key))
      return done
    },
  })
}

export function effect(work: () => void) {
  const self: Effect = {
    deps: new Set(),
    run() {
      self.deps.forEach((subs) => subs.delete(self))
      self.deps.clear()
      const outer = active
      active = self
      try { work() } finally { active = outer }
    },
  }
  self.run()
}
```

`main.ts`:

```ts
import { effect, reactive, ref } from './reactivity.ts'

const cart = reactive({ price: 5, note: '' })
const count = ref(1)
const discount = ref(false)

effect(() => console.log('total:', cart.price * count.value * (discount.value ? 0.9 : 1)))
count.value = 2
cart.note = 'call me'
cart.price = 6
count.value = 2
```

```text
total: 5
total: 10
total: 12
```

Three key places:

1. **`active`** is who is running now. Before running the function the effect writes itself there.
2. **`track`**: on a read the current effect gets into the list of subscribers of exactly this property.
3. **`trigger`**: on a write the subscribers of this property are run.

There are three lines in the output. A change of `note` ran nothing: the effect did not read it. Neither did the last write `count.value = 2`: the value is the same.

In `ref` the interception is made through `get` and `set` of the property `value`, and this is why `.value` is needed: JavaScript does not let intercept an ordinary variable. In `reactive` it is made through a `Proxy`, which intercepts any property.

## A subscription changes

`branch.ts`:

```ts
import { ref, watchEffect } from 'vue'

const open = ref(false)
const text = ref('a')
watchEffect(() => console.log(open.value ? `open: ${text.value}` : 'closed'), { flush: 'sync' })

text.value = 'b'
open.value = true
text.value = 'c'
```

```text
closed
open: b
open: c
```

While `open` is false, `text` was not read, and its change is not noticed. When it was opened, the effect read `text` and subscribed. So before every run the former subscriptions are removed.

Hence the rule: a dependency is what **was read during the run** and not what is written in the code.

## Why "it did not update"

| Code | What happened |
|---|---|
| `const { price } = reactive(…)` | read once, further it is an ordinary number |
| `let state = reactive(…); state = another` | the variable was replaced, and the subscription is to the former object |
| a read after an `await` in `watchEffect` | the effect is no longer "current" |
| the original object was changed and not the proxy | the write went past the interception |

## When to use it

Knowing the internals is **suitable** for finding a cause, your own composables, large data.

**Not suitable, take something else:** writing your own reactivity in an application; take `vue` or the separate package `@vue/reactivity`.

| | Vue | React | Angular and Solid |
|---|---|---|---|
| How a change is learned | intercepting a read and a write | a call of `setState` | signals: the same read and write |
| What runs again | the component that read the value | the component and its descendants | the component or a separate node |
| An array of dependencies | not needed | needed, or React Compiler | not needed |
| Changing an object in place | possible | not possible | usually not possible |

## Try it yourself

<details>
<summary>Write `discount.value = true` in `tinyUse`. How many lines are added?</summary>


One: the effect reads `discount`, although at first it was false.


</details>

<details>
<summary>Remove the `Object.is` check from `ref`. What changes?</summary>


Writing the same number runs the effect for nothing.


</details>

<details>
<summary>Put an object into `cart` and change its field. Does our reactivity notice?</summary>


No: only the top level is intercepted. Vue wraps nested objects at the moment of reading.


</details>

## Beginner mistakes

- ❌ "Vue watches variables" → ✅ it watches reads of properties.
- ❌ Destructuring a `reactive` → ✅ `toRefs` or `ref`.
- ❌ Keeping both the original object and the proxy → ✅ work only with the proxy.

## Summary

- A read subscribes, a write notifies.
- Subscriptions are collected on every run.
- `.value` is needed to have something to intercept.

**Next:** rendering is an effect too. What exactly it does and how to speed it up is in [module 13](../13-rendering-and-performance/overview.en.md).

## Related materials

- [02 · Reactivity](../02-reactivity/overview.en.md)
- [JavaScript: metaprogramming](../../../javascript/modules/18-metaprogramming/overview.en.md)

## Sources

- [Reactivity in Depth](https://vuejs.org/guide/extras/reactivity-in-depth.html)
- [MDN: Proxy](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Global_Objects/Proxy)
