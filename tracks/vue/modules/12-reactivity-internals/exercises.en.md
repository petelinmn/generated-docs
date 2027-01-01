---
title: "Exercises: 12 · Reactivity internals"
lang: en
track: vue
kind: module
doc: exercises
slug: 12-reactivity-internals
part: 3
tags: [vue, reactivity, proxy, dependency-tracking, scheduler]
versions: "Vue 3.5"
status: draft
updated: 2027-01-01
---

# Exercises: 12 · Reactivity internals

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; the hints and solutions are in spoilers.

## 1. A queue

**Task:** a function `queueJob`: the same work put three times runs once after the current code.

<details>
<summary>Hint</summary>


A `Set` and `queueMicrotask`.


</details>

<details>
<summary>Solution</summary>


`ex1.ts`:

```ts
type Job = () => void
const queue = new Set<Job>()
let planned = false

function queueJob(job: Job) {
  queue.add(job)
  if (planned) return
  planned = true
  queueMicrotask(() => {
    planned = false
    const jobs = [...queue]
    queue.clear()
    jobs.forEach((run) => run())
  })
}

const render = () => console.log('render')
queueJob(render); queueJob(render); queueJob(render)
console.log('end of the code')
```

```text
end of the code
render
```


</details>

## 2. Count the recomputations

**Task:** how many times does the function `found` run? Answer first, then run it.

<details>
<summary>Hint</summary>


It is computed only on a read if the sources changed.


</details>

<details>
<summary>Solution</summary>


`ex2.ts`:

```ts
import { computed, ref } from 'vue'

const names = ref(['Tea', 'Cup'])
const text = ref('')
let runs = 0
const found = computed(() => { runs++; return names.value.filter((name) => name.includes(text.value)) })

found.value; found.value
text.value = 'T'
text.value = 'Te'
found.value
names.value.push('Teapot')
console.log(found.value, 'runs:', runs)
```

```text
[ 'Tea', 'Teapot' ] runs: 3
```

Three: the first read, the read after two changes of the text, the read after the addition.


</details>

## 3. A number within bounds

**Task:** `limitedRef(1, 1, 5)` does not go out of bounds and does not notify without changes.

<details>
<summary>Hint</summary>


`customRef`.


</details>

<details>
<summary>Solution</summary>


`ex3.ts`:

```ts
import { customRef, watchEffect } from 'vue'

function limitedRef(value: number, min: number, max: number) {
  return customRef<number>((track, trigger) => ({
    get() { track(); return value },
    set(next) {
      const fixed = Math.min(max, Math.max(min, next))
      if (fixed === value) return
      value = fixed
      trigger()
    },
  }))
}

const count = limitedRef(1, 1, 5)
watchEffect(() => console.log(count.value), { flush: 'sync' })
count.value = 9
count.value = 7
count.value = -3
```

```text
1
5
1
```

Writing 7 after 9 printed nothing: the value is already 5.


</details>

## 4. Which watchers work

**Task:** predict the output for six watchers.

<details>
<summary>Hint</summary>


What was read and whether the result changed.


</details>

<details>
<summary>Solution</summary>


`ex4.ts`:

```ts
import { nextTick, reactive, toRef, watch } from 'vue'

const state = reactive({ count: 0, items: [1] })
const log = (name: string) => () => console.log(name)

// @ts-expect-error a number is not a source
watch(state.count, log('1: number'))
watch(() => state.count, log('2: getter'))
watch(toRef(state, 'count'), log('3: toRef'))
watch(() => state.items, log('4: getter of a list'))
watch(() => state.items, log('5: deep'), { deep: true })
watch(() => [...state.items], log('6: copy'))

state.count++
state.items.push(2)
await nextTick()
```

```text
2: getter
3: toRef
5: deep
6: copy
```

The first watches a number and not a source, and Vue warns about it in the console. The fourth read only the reference to the list, which is the same. The fifth traverses the content, the sixth creates a new array every time.


</details>
