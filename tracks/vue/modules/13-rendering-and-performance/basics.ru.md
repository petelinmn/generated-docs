---
title: "13 · Рендеринг и производительность: базовая теория"
lang: ru
track: vue
kind: module
doc: basics
slug: 13-rendering-and-performance
part: 3
tags: [vue, performance, virtual-dom, compiler, lazy-loading, virtualization]
versions: "Vue 3.5"
status: draft
updated: 2027-01-01
---

# 13 · Рендеринг и производительность: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [устройство реактивности](../12-reactivity-internals/overview.ru.md) · **Время:** ~50 мин

## О чём этот модуль

Реактивность сообщила: данные изменились. Что дальше? После модуля читатель умеет:

- назвать шаги от шаблона до страницы;
- предсказать, какие компоненты обновятся;
- найти медленное место до того, как его чинить.

## Модель: план квартиры

Рабочим не дают команду «переделай всё». Дизайнер рисует новый план, сравнивает со старым и отдаёт список отличий: «перевесить лампу». План дешёвый — это обычные объекты JavaScript, работа в квартире дорогая — это DOM.

```mermaid
flowchart LR
  T["шаблон"] -->|при сборке| R["функция render"]
  R -->|при запуске| V["описание: виртуальный DOM"]
  V --> P{"сравнить с прежним"}
  P --> D["изменить только отличия в DOM"]
  S["реактивные данные"] -->|изменились| R
```

Виртуальный DOM — дерево лёгких объектов «какой элемент, какие атрибуты, какие дети».

## Описание и DOM

`mini.ts`:

```ts
import { compileTemplate } from 'vue/compiler-sfc'

const source = '<p>Price: <b>{{ price }}</b></p>'
const { code } = compileTemplate({ source, filename: 'App.vue', id: 'app' })
console.log(code.slice(code.indexOf('return (')).replace(/\n}\s*$/, ''))
```

```text
return (_openBlock(), _createElementBlock("p", null, [
    _cache[0] || (_cache[0] = _createTextVNode("Price: ", -1 /* CACHED */)),
    _createElementVNode("b", null, _toDisplayString(_ctx.price), 1 /* TEXT */)
  ]))
```

Вот что сделал компилятор с `<p>Price: <b>{{ price }}</b></p>`. Это функция, которая создаёт описание. Комментарий `/* TEXT */` — подсказка: меняться здесь может только текст.

То же можно написать руками и увидеть сравнение:

`src/main.ts`:

```ts
import { h, render } from 'vue'

const box = document.querySelector('#app')!
const view = (price: number) => h('p', { class: 'price' }, ['Price: ', h('b', price)])

render(view(5), box)
const before = box.querySelector('b')
render(view(6), box)
console.log(box.innerHTML, box.querySelector('b') === before)
```

```text
<p class="price">Price: <b>6</b></p> true
```

Описаний было два, а элемент `<b>` остался тем же: изменён только текст внутри.

## Кто обновляется

`src/CartRow.vue`:

```vue
<script setup lang="ts">
import { onUpdated } from 'vue'

const props = defineProps<{ name: string; count: number }>()
onUpdated(() => console.log('updated row', props.name))
</script>

<template><p>{{ name }} × {{ count }}</p></template>
```

`src/App.vue`:

```vue
<script setup lang="ts">
import { onUpdated, ref } from 'vue'
import CartRow from './CartRow.vue'

const rows = ref([{ name: 'Tea', count: 1 }, { name: 'Cup', count: 1 }])
const note = ref('')
onUpdated(() => console.log('updated App'))
</script>

<template>
  <input v-model="note">
  <CartRow v-for="row in rows" :key="row.name" v-bind="row" />
  <button @click="rows[0]!.count++">More tea</button>
</template>
```

```text
> click More tea
updated row Tea
updated App
> type call me
updated App
```

- При покупке чая обновились `App`, где прочитан `rows`, и строка «Tea». Строка «Cup» получила прежние props — её не трогали.
- При вводе заметки обновился только `App`.

Порядок «дочерний, затем родитель» — так вызываются хуки `updated`. Отсюда два вывода: компонент — граница обновления, а частое изменение лучше держать в маленьком компоненте.

## Сначала измерить

1. **Открытие страницы** — Lighthouse и вкладка Network: сколько загружено и что задерживает показ ([Web Vitals](../../../web-platform/modules/14-web-vitals/overview.ru.md)).
2. **Отклик** — вкладка Performance: запись во время действия. `app.config.performance = true` добавит туда имена компонентов.
3. **Лишние обновления** — Vue DevTools: какие компоненты обновляются.

Измеряют рабочую сборку (`npm run build`, `npm run preview`): при разработке Vue медленнее из-за проверок.

## Когда использовать

Ускорять **стоит**, если замер показал задержку, которую заметит человек: больше 200 мс после нажатия, больше 2,5 с до показа главного.

**Не стоит**, лучше взять другое: «на всякий случай» оборачивать всё в `v-memo` — чаще понятный код.

| | Vue | React | Svelte, Solid, Vapor Mode |
|---|---|---|---|
| Что выполняется при изменении | читавший компонент | компонент и потомки | отдельный узел |
| Виртуальный DOM | да, с подсказками компилятора | да | нет |
| Ручная оптимизация | редко | `memo` или React Compiler | редко |

## Попробуйте сами

<details>
<summary>Передайте в каждый `CartRow` ещё и `:total="rows.length"`. Кто обновится при покупке чая?</summary>


По-прежнему только «Tea»: длина не изменилась.


</details>

<details>
<summary>А если передать `:note="note"`?</summary>


Каждая буква обновит обе строки: их props изменились.


</details>

<details>
<summary>Уберите `:key`. Изменится ли вывод?</summary>


Здесь нет: порядок прежний. Но при перестановке строк Vue станет переписывать содержимое вместо перемещения.


</details>

## Ошибки новичка

- ❌ Ускорять без замера → ✅ сначала запись в Performance.
- ❌ Мерить режим разработки → ✅ рабочая сборка.
- ❌ Считать в шаблоне `rows.filter(…).sort(…)` → ✅ `computed`.

## Итоги

- Шаблон → функция → описание → отличия → DOM.
- Обновляется тот, кто прочитал.
- Компонент — граница обновления.

**Дальше:** пока страница пуста, пока не загрузится JavaScript. Готовый HTML с сервера — в [модуле 14](../14-ssr-and-nuxt/overview.ru.md).

## Связанные материалы

- [12 · Устройство реактивности](../12-reactivity-internals/overview.ru.md)
- [React: производительность](../../../react/modules/11-performance/overview.ru.md)
- [Веб-платформа: Web Vitals](../../../web-platform/modules/14-web-vitals/overview.ru.md)

## Источники

- [Rendering Mechanism](https://vuejs.org/guide/extras/rendering-mechanism.html)
- [Performance](https://vuejs.org/guide/best-practices/performance.html)
