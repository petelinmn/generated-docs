---
title: "12 · Reactivity internals"
lang: en
track: vue
kind: module
doc: overview
slug: 12-reactivity-internals
part: 3
levels: [1, 2, 3, 4]
tags: [vue, reactivity, proxy, dependency-tracking, scheduler]
versions: "Vue 3.5"
status: draft
updated: 2027-01-01
---

# 12 · Reactivity internals

🌐 [Русский](overview.ru.md) · **English**

> A read remembers who is reading. A write tells everybody who has read.

## In brief

The module is about what happens inside `ref`, `reactive`, `computed` and watchers, and why some updates do not work.

## Key ideas

- The whole system rests on intercepting reads and writes.
- A subscription is collected anew on every run of an effect.
- `computed` is lazy and remembers the result.
- Changes pile up in a queue, the DOM is updated once.
- A proxy is another object, not the original; almost all gotchas come from this.

## Minimal example

`mini.ts`:

```ts
import { ref, watchEffect } from 'vue'

const price = ref(5)
const count = ref(1)
watchEffect(() => console.log('total', price.value * count.value), { flush: 'sync' })
count.value = 3
```

```text
total 5
total 15
```

## When to use it and when not

| Task | Knowing the internals |
|---|---|
| an ordinary component | not required |
| an update does not work | helps to find the reason |
| large data on a page | suggests `shallowRef` and `markRaw` |
| your own library of composables | necessary |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | your own reactivity in forty lines: a read, a write, a subscription |
| [2. Advanced](advanced.en.md) | a lazy `computed`, the update queue, `flush`, debugging |
| [3. Expert](expert.en.md) | versions and links, scopes, `customRef`, the limits of a proxy, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn vue 12-reactivity-internals level 5` |
| 6. Tests | not created yet — `/learn vue 12-reactivity-internals level 6` |

## Related materials

- [02 · Reactivity](../02-reactivity/overview.en.md)
- [JavaScript: metaprogramming](../../../javascript/modules/18-metaprogramming/overview.en.md)
