---
title: "12 · Reactivity internals: advanced"
lang: en
track: vue
kind: module
doc: advanced
slug: 12-reactivity-internals
part: 3
tags: [vue, reactivity, proxy, dependency-tracking, scheduler]
versions: "Vue 3.5"
status: draft
updated: 2027-01-01
---

# 12 · Reactivity internals: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~1 h

## `computed`: lazy and with a memory

`computed.ts`:

```ts
import { computed, ref, watchEffect } from 'vue'

const price = ref(5)
const expensive = computed(() => { console.log('  compute'); return price.value > 100 })
console.log('created')
console.log(expensive.value, expensive.value)

watchEffect(() => console.log('effect:', expensive.value), { flush: 'sync' })
price.value = 6
price.value = 200
```

```text
created
  compute
false false
effect: false
  compute
  compute
effect: true
```

- Nothing is computed on creation.
- Two reads, one computation.
- `price` became 6: the `computed` was recomputed, but the result is the same (`false`), and the effect was not run. It worked only when the answer changed.

A `computed` is both a subscriber (to `price`) and a source (for the effect). On a write it is only marked as outdated, and it is computed on a read.

## The queue

`queue.ts`:

```ts
import { nextTick, ref, watch } from 'vue'

const count = ref(0)
watch(count, (now, before) => console.log(`watch: ${before} -> ${now}`))
watch(count, (now) => console.log('sync:', now), { flush: 'sync' })

count.value = 1
count.value = 2
count.value = 3
console.log('the code is over')
await nextTick()
```

```text
sync: 1
sync: 2
sync: 3
the code is over
watch: 0 -> 3
```

Three changes in a row: an ordinary watcher is called once and sees the initial and the final values. A write puts work into a queue, the queue runs in a microtask after the current code. The same work gets into the queue once. Page updates are joined the same way.

`flush: 'sync'` turns the queue off: it is useful for debugging and rare cases, but there is a separate call for every change.

## When a watcher runs

```vue
<script setup lang="ts">
import { nextTick, onUpdated, ref, watch } from 'vue'

const text = ref('old')
const inDom = () => document.querySelector('p')?.textContent

watch(text, () => console.log('pre: ', inDom()))
watch(text, () => console.log('post:', inDom()), { flush: 'post' })
onUpdated(() => console.log('updated'))

async function change() {
  text.value = 'new'
  console.log('now: ', inDom())
  await nextTick()
  console.log('tick:', inDom())
}
</script>

<template><p>{{ text }}</p><button @click="change">Change</button></template>
```

```text
> click Change
now:  old
pre:  old
post: new
updated
tick: new
```

| Option | When | What is in the DOM |
|---|---|---|
| `pre` (the default) | before the update of the owner component | the old |
| `post` | after the update | the new |
| `sync` | at once on a write | the old |

If the size or the scroll position of the new content is needed, use `flush: 'post'` or `await nextTick()`.

## Debugging

`debug.ts`:

```ts
import { reactive, watchEffect } from 'vue'

const cart = reactive({ price: 5, count: 1, note: '' })
watchEffect(() => console.log(cart.price * cart.count), {
  flush: 'sync',
  onTrack: (event) => console.log('track  ', event.type, event.key),
  onTrigger: (event) => console.log('trigger', event.type, event.key, event.oldValue, '->', event.newValue),
})
cart.note = 'x'
cart.count = 2
```

```text
track   get price
track   get count
5
trigger set count 1 -> 2
track   get price
track   get count
10
```

`onTrack` shows what was subscribed to, `onTrigger` shows what caused a repeated run. `note` was not read and caused nothing. These options work only in development. `watch` and `computed` have the same options. For a component there are `onRenderTracked` and `onRenderTriggered`, and the general picture is in Vue DevTools.

## Deep and shallow

`memory.ts`:

```ts
import { reactive, ref, shallowRef, triggerRef, watchEffect } from 'vue'

const big = Array.from({ length: 200_000 }, (_, id) => ({ id, price: id }))
const sum = (list: { price: number }[]) => list.reduce((total, item) => total + item.price, 0)
const timed = (name: string, work: () => void) => {
  const start = performance.now()
  work()
  return [name, performance.now() - start] as const
}
sum(big)
const [, plain] = timed('plain', () => sum(big))
const proxied = reactive(big)
const [, deep] = timed('deep', () => watchEffect(() => { sum(proxied) }, { flush: 'sync' }))
const shallow = shallowRef(big)
const [, flat] = timed('shallow', () => watchEffect(() => { sum(shallow.value) }, { flush: 'sync' }))
console.log('deep is at least 10 times slower than plain:', deep > plain * 10)
console.log('shallow is at least 10 times faster than deep:', flat * 10 < deep)

const list = shallowRef([1])
watchEffect(() => console.log('size', list.value.length), { flush: 'sync' })
list.value.push(2)
triggerRef(list)
console.log(ref(list) === list)
```

```text
deep is at least 10 times slower than plain: true
shallow is at least 10 times faster than deep: true
size 1
size 2
true
```

A read through a proxy costs a function call and a subscription record for every field. For large lists that change as a whole there is `shallowRef`: it watches only a replacement of `.value`. If the content was changed in place, tell about it through `triggerRef`. The exact numbers depend on the machine, so the example compares orders of magnitude.

## Common mistakes

| Mistake | Consequence | The right way |
|---|---|---|
| a write or side effects in a `computed` | a circle of updates | `watch` |
| measuring the DOM in an ordinary `watch` | old sizes | `flush: 'post'` |
| an instance of a map or a chart in a `ref` | slow, breaks | `shallowRef`, `markRaw` |
| `deep: true` on a large object | a full traversal | watch the needed field |
| `sync` "to make it work" | extra calls | find the cause |

## Related materials

- [02 · Reactivity](../02-reactivity/overview.en.md)
- [JavaScript: metaprogramming](../../../javascript/modules/18-metaprogramming/overview.en.md)

## Sources

- [Computed: Best Practices](https://vuejs.org/guide/essentials/computed.html#best-practices)
- [Callback Flush Timing](https://vuejs.org/guide/essentials/watchers.html#callback-flush-timing)
- [Reactivity Debugging](https://vuejs.org/guide/extras/reactivity-in-depth.html#reactivity-debugging)
