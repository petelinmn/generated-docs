---
title: "03 · Шаблоны: базовая теория"
lang: ru
track: vue
kind: module
doc: basics
slug: 03-templates
part: 1
tags: [vue, templates, directives, lists, events]
versions: "Vue 3.5"
status: draft
updated: 2027-01-01
---

# 03 · Шаблоны: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [реактивность](../02-reactivity/overview.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Каталог — это список карточек. У одних есть кнопка «Купить», у других — «Нет в наличии», выбранная подсвечена, на нажатие что-то происходит. После модуля читатель умеет:

- показывать часть страницы по условию;
- выводить список и правильно задавать `key`;
- обрабатывать события и менять оформление по данным.

## Модель: штамп с указаниями

Обычный HTML описывает готовый отпечаток. Шаблон — штамп, на котором стоят указания: «повтори для каждого товара», «пропусти, если нет в наличии». Такие указания называются **директивами**: это атрибуты с приставкой `v-`.

```mermaid
flowchart LR
  D["3 товара"] --> F["v-for: повторить"]
  F --> I{"v-if: есть в наличии?"}
  I -->|да| B["кнопка Купить"]
  I -->|нет| S["надпись"]
```

Две директивы встречаются так часто, что получили сокращения: `:` вместо `v-bind:` и `@` вместо `v-on:`.

## Условие

```vue
<script setup lang="ts">
import { ref } from 'vue'

const stock = ref(7)
</script>

<template>
  <p v-if="stock === 0">Sold out</p>
  <p v-else-if="stock < 5">Only {{ stock }} left</p>
  <p v-else>In stock</p>

  <template v-if="stock > 0">
    <label>Quantity <input type="number" value="1"></label>
    <button @click="stock -= 4">Buy 4</button>
  </template>
</template>
```

```text
In stock
Quantity [1]
(Buy 4)
> click Buy 4
Only 3 left
Quantity [1]
(Buy 4)
```

- Срабатывает первая подходящая ветка. `v-else-if` и `v-else` стоят сразу после элемента с `v-if`.
- `<template v-if>` объединяет несколько элементов без лишней обёртки: самого тега на странице не будет.
- Элемента, не прошедшего условие, на странице нет вовсе.

## Список

```vue
<script setup lang="ts">
import { computed, ref } from 'vue'

const products = ref([
  { id: 1, name: 'Green tea', price: 250 },
  { id: 2, name: 'Black tea', price: 200 },
  { id: 3, name: 'Cup', price: 90 },
])
const onlyCheap = ref(false)
const shown = computed(() => products.value.filter((p) => !onlyCheap.value || p.price < 220))

function remove(id: number) {
  products.value = products.value.filter((product) => product.id !== id)
}
</script>

<template>
  <label><input v-model="onlyCheap" type="checkbox"> cheaper than 220</label>
  <ol>
    <li v-for="(product, index) in shown" :key="product.id">
      {{ index + 1 }}. {{ product.name }}, {{ product.price }}
      <button @click="remove(product.id)">Remove</button>
    </li>
  </ol>
  <p v-if="shown.length === 0">Nothing found</p>
</template>
```

```text
[ ] cheaper than 220
• 1. Green tea, 250 (Remove)
• 2. Black tea, 200 (Remove)
• 3. Cup, 90 (Remove)
> click cheaper than 220
• 1. Black tea, 200 (Remove)
• 2. Cup, 90 (Remove)
> click Remove
> click Remove
[x] cheaper than 220
Nothing found
```

- `v-for="(product, index) in shown"` даёт запись и её номер.
- Фильтр вынесен в `computed`: шаблон только показывает готовое.
- `remove(product.id)` передаёт аргумент обработчику.
- Пустой список — отдельный случай, о нём стоит сказать пользователю.

### Зачем `key`

`key` — имя записи, по которому Vue узнаёт её после изменения списка. Если дать номер строки, имена «поедут»:

```vue
<script setup lang="ts">
import { ref } from 'vue'

const products = ref(['Green tea', 'Cup'])
</script>

<template>
  <button @click="products.unshift('Teapot')">Add to the start</button>
  <p v-for="(product, index) in products" :key="index">
    {{ product }}: <input placeholder="note">
  </p>
</template>
```

```text
> type a gift
(Add to the start)
Green tea: [a gift]
Cup: […note]
> click Add to the start
(Add to the start)
Teapot: [a gift]
Green tea: […note]
Cup: […note]
```

Заметка «a gift» относилась к чаю, а оказалась у чайника. При добавлении в начало номера сдвинулись: Vue решил, что первый абзац остался первым и в нём сменился только текст. С `:key="product.id"` поле переехало бы вместе с товаром. Поэтому ключ — **идентификатор из данных**, одинаковый для записи всегда.

## Классы и стили

```vue
<script setup lang="ts">
import { ref } from 'vue'

const selected = ref(false)
const discount = 30
</script>

<template>
  <button
    class="card"
    :class="{ selected, sale: discount > 20 }"
    :style="{ width: discount + '%' }"
    @click="selected = !selected"
  >
    Green tea
  </button>
</template>
```

```text
<button class="card sale" style="width: 30%;"> Green tea </button>
> click Green tea
<button class="card selected sale" style="width: 30%;"> Green tea </button>
```

В объекте ключ — имя класса, значение — включён ли он. Обычный `class` остаётся. Имена свойств стиля пишут в camelCase: `fontSize`.

## События

```vue
<script setup lang="ts">
import { ref } from 'vue'

const log = ref<string[]>([])

function search(event: Event) {
  const input = event.target as HTMLInputElement
  log.value.push(`input: ${input.value}`)
}
</script>

<template>
  <form @submit.prevent="log.push('submitted')">
    <input @input="search" @keydown.esc="log.push('escape')">
    <button>Find</button>
  </form>
  <p>{{ log.join(', ') }}</p>
</template>
```

```text
> type tea
> press Escape
> submit
input: tea, escape, submitted
```

- `@input="search"` — передаётся имя функции, она получает событие.
- `@submit.prevent` — с модификатором `prevent` браузер не перезагружает страницу.
- `@keydown.esc` срабатывает только на нужную клавишу.

## Когда использовать

**Подходит:** простые условия, списки, привязка событий прямо в разметке.

**Не подходит, лучше взять другое:**

- длинное выражение в шаблоне → `computed` с понятным именем;
- `v-for` вместе с `v-if` на одном элементе → отфильтровать заранее в `computed`;
- повторяющийся кусок разметки → [компонент](../../overview.ru.md).

| | `v-if` | `v-show` |
|---|---|---|
| Когда скрыто | элемента нет | `display: none` |
| Первый показ | дешевле, если скрыто | всегда создаётся |
| Переключение | дороже | дёшево |
| Состояние внутри | теряется | сохраняется |

## Попробуйте сами

<details>
<summary>Поставьте в примере со списком и заметками `:key="product"`. Что изменится?</summary>


Заметка останется у чая: строка названия у каждого товара своя. Но одинаковые названия дали бы одинаковые ключи, поэтому надёжнее `id`.


</details>

<details>
<summary>Напишите `@click="remove"` вместо `@click="remove(product.id)"`. Что получит функция?</summary>


Объект события. Ни один товар не удалится, а проверка типов сообщит об ошибке.


</details>

<details>
<summary>Уберите `.prevent` у формы. Что произойдёт?</summary>


Браузер отправит форму и перезагрузит страницу: всё состояние пропадёт.


</details>

## Ошибки новичка

- ❌ `:key="index"` → ✅ `:key="item.id"`.
- ❌ `v-if` и `v-for` на одном элементе → ✅ фильтр в `computed`.
- ❌ `@click="add()"` для передачи события → ✅ `@click="add"` или `add($event)`.
- ❌ Собирать строку классов вручную → ✅ объект в `:class`.

## Итоги

- `v-if` — условие, `v-for` — список, `@` — событие, `:` — привязка.
- `key` связывает элемент с записью, а не с местом.
- В шаблоне — простое, остальное в `computed`.

**Дальше:** карточка повторяется на трёх страницах — как сделать из неё деталь, в [модуле 04](../04-components/overview.ru.md).

## Связанные материалы

- [02 · Реактивность](../02-reactivity/overview.ru.md)
- [React: списки и ключи](../../../react/modules/04-lists-and-keys/overview.ru.md)

## Источники

- [Conditional Rendering](https://vuejs.org/guide/essentials/conditional.html)
- [List Rendering](https://vuejs.org/guide/essentials/list.html)
- [Event Handling](https://vuejs.org/guide/essentials/event-handling.html)
- [Class and Style Bindings](https://vuejs.org/guide/essentials/class-and-style.html)
