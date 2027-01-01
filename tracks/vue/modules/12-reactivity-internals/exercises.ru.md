---
title: "Упражнения: 12 · Устройство реактивности"
lang: ru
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

# Упражнения: 12 · Устройство реактивности

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Очередь

**Задача:** функция `queueJob`: одна и та же работа, поставленная трижды, выполняется один раз после текущего кода.

<details>
<summary>Подсказка</summary>


`Set` и `queueMicrotask`.


</details>

<details>
<summary>Решение</summary>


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

## 2. Сосчитайте пересчёты

**Задача:** сколько раз выполнится функция `found`? Сначала ответьте, потом запустите.

<details>
<summary>Подсказка</summary>


Считается только при чтении, если источники менялись.


</details>

<details>
<summary>Решение</summary>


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

Три: первое чтение, чтение после двух изменений текста, чтение после добавления.


</details>

## 3. Число в границах

**Задача:** `limitedRef(1, 1, 5)` не выходит за границы и не оповещает без изменений.

<details>
<summary>Подсказка</summary>


`customRef`.


</details>

<details>
<summary>Решение</summary>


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

Запись 7 после 9 ничего не вывела: значение уже 5.


</details>

## 4. Какие наблюдатели сработают

**Задача:** предскажите вывод для шести наблюдателей.

<details>
<summary>Подсказка</summary>


Что прочитано и сменился ли результат.


</details>

<details>
<summary>Решение</summary>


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

Первый следит за числом, а не за источником, — Vue предупреждает об этом в консоли. Четвёртый прочитал только ссылку на список, она прежняя. Пятый обходит содержимое, шестой каждый раз создаёт новый массив.


</details>
