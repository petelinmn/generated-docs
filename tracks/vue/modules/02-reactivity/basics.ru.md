---
title: "02 · Реактивность: базовая теория"
lang: ru
track: vue
kind: module
doc: basics
slug: 02-reactivity
part: 1
tags: [vue, reactivity, computed, watchers]
versions: "Vue 3.5"
status: draft
updated: 2027-01-01
---

# 02 · Реактивность: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [первое приложение](../01-first-app/overview.ru.md) · **Время:** ~1 ч

## О чём этот модуль

В корзине меняется количество, вслед за ним — сумма, доставка, итог и сохранённая копия в браузере. Вызывать всё это вручную после каждого изменения — верный способ что-то забыть. После модуля читатель умеет:

- хранить состояние в `ref` и `reactive`;
- вычислять производные значения через `computed`;
- выполнять действия при изменении через `watch`.

## Модель: таблица с формулами

В электронной таблице ячейка `C1 = A1 * B1` пересчитывается сама, как только меняется `A1`. Реактивность Vue — то же самое для переменных:

- `ref` — ячейка со значением;
- `computed` — ячейка с формулой;
- шаблон — лист, который показывает ячейки;
- `watch` — помощник, которому велено что-то сделать, когда ячейка изменилась.

```mermaid
flowchart LR
  A["ref: count"] --> C["computed: total"]
  B["ref: cart"] --> C
  C --> T["шаблон"]
  A --> W["watch: сохранить"]
```

Связи создавать не нужно: Vue запоминает, какие ячейки прочитала формула.

## `ref`: состояние

```vue
<script setup lang="ts">
import { ref } from 'vue'

const count = ref(1)
const cart = ref([{ name: 'Green tea', count: 1 }])
const client = ref({ name: 'Ann', address: { city: 'Riga' } })

function change() {
  count.value = 5
  cart.value.push({ name: 'Cup', count: 2 })
  client.value.address.city = 'Tartu'
}
</script>

<template>
  <p>count: {{ count }}</p>
  <p>cart: {{ cart.map((item) => item.name).join(', ') }}</p>
  <p>{{ client.name }}, {{ client.address.city }}</p>
  <button @click="change">Change</button>
</template>
```

```text
count: 1
cart: Green tea
Ann, Riga
(Change)
> click Change
count: 5
cart: Green tea, Cup
Ann, Tartu
(Change)
```

- `ref` принимает число, строку, массив, объект.
- В коде всегда `.value`, в шаблоне — без него.
- Добавление в массив и изменение вложенного поля замечены: реактивность проникает внутрь.

## `computed`: производное значение

```vue
<script setup lang="ts">
import { computed, ref } from 'vue'

const cart = ref([
  { name: 'Green tea', price: 250, count: 2 },
  { name: 'Cup', price: 90, count: 1 },
])

const total = computed(() => {
  console.log('computing the total')
  return cart.value.reduce((sum, item) => sum + item.price * item.count, 0)
})
const delivery = computed(() => (total.value >= 1000 ? 0 : 150))
</script>

<template>
  <p>Goods: {{ total }}</p>
  <p>Delivery: {{ delivery }}</p>
  <p>To pay: {{ total + delivery }}</p>
  <button @click="cart[0]!.count++">One more tea</button>
</template>
```

```text
computing the total
Goods: 590
Delivery: 150
To pay: 740
(One more tea)
> click One more tea
computing the total
> click One more tea
computing the total
Goods: 1090
Delivery: 0
To pay: 1090
(One more tea)
```

- Сумма читается в трёх местах, но считается один раз: сообщение из функции появилось по одному разу на изменение.
- `delivery` зависит от `total`, цепочка строится сама.
- Функция внутри `computed` ничего не меняет, а только возвращает значение.

Хранить `total` в отдельном `ref` и обновлять его вручную — ошибка: рано или поздно число разойдётся с корзиной. **Храните минимум, остальное вычисляйте.**

## `reactive`: объект целиком

```vue
<script setup lang="ts">
import { reactive } from 'vue'

const filter = reactive({ text: '', onlyInStock: false })

function reset() {
  filter.text = ''
  filter.onlyInStock = false
}
</script>

<template>
  <input v-model="filter.text" placeholder="Search">
  <label><input v-model="filter.onlyInStock" type="checkbox"> in stock</label>
  <p>{{ filter }}</p>
  <button @click="reset">Reset</button>
</template>
```

```text
> type tea
> click in stock
[tea]
[x] in stock
{ "text": "tea", "onlyInStock": true }
(Reset)
> click Reset
{ "text": "", "onlyInStock": false }
```

`reactive` делает реактивным сам объект, `.value` не нужен. Удобно для группы связанных полей. Ограничения: только объекты, и заменить его целиком (`filter = {…}`) нельзя — связь со страницей оборвётся. Поэтому документация советует `ref` как основной способ.

## `watch`: действие

```vue
<script setup lang="ts">
import { ref, watch } from 'vue'

const count = ref(Number(localStorage.getItem('count') ?? 0))

watch(count, (value, previous) => {
  localStorage.setItem('count', String(value))
  console.log(`saved: ${previous} -> ${value}`)
})
</script>

<template>
  <button @click="count++">In the cart: {{ count }}</button>
</template>
```

```text
> click In the cart: 0
saved: 0 -> 1
> click In the cart: 1
saved: 1 -> 2
localStorage: 2
```

Обработчик получает новое и прежнее значение. Он запускается после изменения, а не при создании.

## Когда использовать

**Подходит:** `computed` — фильтр, сумма, признак «кнопка доступна»; `watch` — запись в хранилище, запрос, аналитика, работа с библиотекой вне Vue.

**Не подходит, лучше взять другое:**

- `watch`, который записывает результат в другой `ref` → `computed`;
- реакция на нажатие → код в обработчике события, а не `watch`;
- значение никогда не меняется → обычная константа.

| | `ref` | `reactive` | `computed` | `watch` |
|---|---|---|---|---|
| Назначение | значение | объект | формула | действие |
| В коде | `.value` | поля напрямую | `.value` | — |
| Что внутри | всё | только объекты | результат функции | побочный эффект |
| В React | `useState` | `useState` с объектом | `useMemo` | `useEffect` |

## Попробуйте сами

<details>
<summary>Можно ли записать в `computed`? Сделайте цену с налогом, которую можно менять.</summary>


```vue
<script setup lang="ts">
import { computed, ref } from 'vue'

const price = ref(100)
const withTax = computed({
  get: () => price.value * 1.2,
  set: (value) => { price.value = value / 1.2 },
})
</script>

<template>
  <p>{{ price }} / {{ withTax }}</p>
  <button @click="withTax = 240">Set 240 with tax</button>
</template>
```

```text
100 / 120
(Set 240 with tax)
> click Set 240 with tax
200 / 240
(Set 240 with tax)
```

Обычный `computed` доступен только для чтения. С парой `get`/`set` запись меняет источник, а формула пересчитывается.


</details>

<details>
<summary>Добавьте в `total` обращение к `Date.now()`. Будет ли время идти?</summary>


Нет. Пересчёт происходит только при изменении реактивных источников, а время к ним не относится.


</details>

<details>
<summary>Уберите `.value` в строке `count.value = 5`. Что скажет редактор?</summary>


`count` — константа, присвоить нельзя. С `let` код выполнился бы, но переменная перестала бы быть `ref`, и страница не обновилась.


</details>

## Ошибки новичка

- ❌ Забыть `.value` в коде → ✅ `if (open.value)`: сам `ref` — объект, он всегда «истина».
- ❌ Сумма в отдельном `ref` с ручным обновлением → ✅ `computed`.
- ❌ Менять данные внутри `computed` → ✅ только вычислять.
- ❌ Читать DOM сразу после изменения → ✅ сначала `await nextTick()`.

## Итоги

- `ref` — состояние, `computed` — производное, `watch` — действие.
- Связи Vue находит сам, по чтению.
- `computed` хранит результат до изменения источников.

**Дальше:** как выводить списки, условия и обрабатывать события — [модуль 03](../03-templates/overview.ru.md).

## Связанные материалы

- [01 · Первое приложение](../01-first-app/overview.ru.md)
- [React: состояние и события](../../../react/modules/03-state-and-events/overview.ru.md)
- [RxJS](../../../rxjs/overview.ru.md)

## Источники

- [Reactivity Fundamentals](https://vuejs.org/guide/essentials/reactivity-fundamentals.html)
- [Computed Properties](https://vuejs.org/guide/essentials/computed.html)
- [Watchers](https://vuejs.org/guide/essentials/watchers.html)
