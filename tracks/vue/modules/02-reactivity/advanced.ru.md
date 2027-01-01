---
title: "02 · Реактивность: продвинутая теория"
lang: ru
track: vue
kind: module
doc: advanced
slug: 02-reactivity
part: 1
tags: [vue, reactivity, computed, watchers]
versions: "Vue 3.5"
status: draft
updated: 2027-01-01
---

# 02 · Реактивность: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~1 ч

## `watchEffect`: источники определяются сами

```vue
<script setup lang="ts">
import { ref, watchEffect } from 'vue'

const product = ref('tea')
const city = ref('Riga')

watchEffect(() => {
  document.title = `${product.value} in ${city.value}`
  console.log('title:', document.title)
})
</script>

<template>
  <button @click="city = 'Tartu'">Change the city</button>
</template>
```

```text
title: tea in Riga
> click Change the city
title: tea in Tartu
```

Функция выполняется сразу и повторяется, когда меняется всё, что она прочитала. Отслеживается только чтение до первого `await`. `watch` яснее, когда нужны прежнее значение или точный список источников; `watchEffect` — короче.

## Связанные материалы

- [01 · Первое приложение](../01-first-app/overview.ru.md)
- [React: состояние и события](../../../react/modules/03-state-and-events/overview.ru.md)
- [RxJS](../../../rxjs/overview.ru.md)

## Источники и параметры `watch`

```vue
<script setup lang="ts">
import { reactive, ref, watch } from 'vue'

const filter = reactive({ text: '', page: 1 })
const cart = ref([{ name: 'tea', count: 1 }])

watch(() => filter.text, (text) => {
  filter.page = 1
  console.log('search:', text)
})
watch([() => filter.text, () => filter.page], ([text, page]) => {
  console.log('load:', text, page)
}, { immediate: true })
watch(cart, () => console.log('the cart changed'), { deep: true })
watch(cart, () => console.log('never: the array itself is the same'))
</script>

<template>
  <button @click="filter.page = 3">Page 3</button>
  <button @click="filter.text = 'cup'">Search for a cup</button>
  <button @click="cart[0]!.count++">Add</button>
</template>
```

```text
load:  1
> click Page 3
load:  3
> click Search for a cup
search: cup
load: cup 1
> click Add
the cart changed
```

Порядок вывода: при создании сработал `immediate`; «Page 3» не затронул первый наблюдатель; поиск сбросил страницу, и второй наблюдатель сработал один раз со значениями `cup 1`.

| Источник | Как записать |
|---|---|
| `ref`, `computed` | `watch(count, …)` |
| поле объекта | `watch(() => filter.text, …)` |
| несколько | `watch([a, b], …)` |
| объект `reactive` целиком | `watch(filter, …)`, глубоко по умолчанию |

| Параметр | Значение |
|---|---|
| `immediate` | выполнить сразу |
| `deep` | следить за вложенным; число ограничивает глубину |
| `once` | только один раз |
| `flush` | `'pre'` (по умолчанию), `'post'`, `'sync'` |

`ref` с массивом без `deep` сообщает только о замене массива. При `deep` новое и прежнее значения — один и тот же объект.

## Отмена устаревшей работы

```vue
<script setup lang="ts">
import { onWatcherCleanup, ref, watch } from 'vue'

const text = ref('')
const found = ref('')

watch(text, async (value) => {
  const controller = new AbortController()
  onWatcherCleanup(() => controller.abort())
  try {
    const response = await fetch(`/search?q=${value}`, { signal: controller.signal })
    found.value = await response.text()
  } catch (error) {
    if (!controller.signal.aborted) throw error
    console.log('cancelled:', value)
  }
})
</script>

<template>
  <input v-model="text">
  <p>{{ found }}</p>
</template>
```

```text
> type t
> type tea
cancelled: t
[tea]
results for tea
```

Пока шёл запрос по «t», пользователь дописал слово. `onWatcherCleanup` (Vue 3.5) вызывает функцию перед следующим запуском и при удалении компонента. Без отмены поздний ответ затёр бы свежий. Вызывать её нужно до первого `await`.

## Когда обновляется страница

```vue
<script setup lang="ts">
import { nextTick, ref, watch } from 'vue'

const messages = ref(['Hello'])

watch(messages, () => {
  console.log('before the update:', document.querySelectorAll('li').length)
}, { deep: true })
watch(messages, () => {
  console.log('after the update:', document.querySelectorAll('li').length)
}, { deep: true, flush: 'post' })

async function add() {
  messages.value.push('One')
  messages.value.push('Two')
  console.log('right after the change:', document.querySelectorAll('li').length)
  await nextTick()
  console.log('after nextTick:', document.querySelectorAll('li').length)
}
</script>

<template>
  <ul><li v-for="message in messages" :key="message">{{ message }}</li></ul>
  <button @click="add">Add two</button>
</template>
```

```text
> click Add two
right after the change: 1
before the update: 1
after the update: 3
after nextTick: 3
```

Два `push` дали одно обновление. Vue складывает изменения в очередь и применяет их в ближайшей микрозадаче. Обычный наблюдатель видит старый DOM, `flush: 'post'` — новый. После `await nextTick()` DOM тоже обновлён.

## Потеря реактивности

```vue
<script setup lang="ts">
import { reactive, ref, toRefs } from 'vue'

let filter = reactive({ text: 'tea' })
const { text } = filter                            // an ordinary string
const { text: linked } = toRefs(filter)            // stays connected
const numbers = reactive([ref(1)])

function change() {
  filter.text = 'cup'
  console.log(text, linked.value, filter.text, numbers[0]!.value)
}
function replace() {
  filter = reactive({ text: 'pot' })               // the template watches the old object
}
</script>

<template>
  <p>{{ filter.text }}</p>
  <button @click="change">Change</button>
  <button @click="replace">Replace</button>
</template>
```

```text
> click Change
tea cup cup 1
cup
> click Replace
cup
```

- Деструктуризация `reactive` копирует значение. `toRefs` сохраняет связь.
- Замена переменной создаёт новый объект, о котором шаблон не знает: на странице остался `cup`.
- `ref` внутри реактивного массива не разворачивается, нужен `.value`.

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| `watch(filter.text, …)` | передано значение, а не источник | `() => filter.text` |
| `deep: true` на больших данных | обход всей структуры при каждом изменении | следить за нужным полем |
| `watch` меняет свой источник | бесконечный цикл | условие или `computed` |
| асинхронный наблюдатель без отмены | гонка ответов | `onWatcherCleanup` |

## Источники

- [Watchers: Deep, Eager, Cleanup](https://vuejs.org/guide/essentials/watchers.html)
- [Reactivity API: Core](https://vuejs.org/api/reactivity-core.html)
- [nextTick](https://vuejs.org/api/general.html#nexttick)
