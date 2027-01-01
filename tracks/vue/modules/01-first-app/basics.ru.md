---
title: "01 · Первое приложение: базовая теория"
lang: ru
track: vue
kind: module
doc: basics
slug: 01-first-app
part: 1
tags: [vue, sfc, vite, components]
versions: "Vue 3.5; Vite 8; create-vue (December 2026)"
status: draft
updated: 2027-01-01
---

# 01 · Первое приложение: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** функции, объекты и [модули JavaScript](../../../javascript/modules/09-modules/overview.ru.md), основы HTML · **Время:** ~1 ч

## О чём этот модуль

Покупатель нажимает «В корзину», и число в шапке, итог и надпись на кнопке должны измениться вместе. Без фреймворка каждое место страницы находят и правят вручную, и однажды одно забывают. Vue берёт эту работу на себя. После модуля читатель умеет:

- создать проект и запустить его;
- написать компонент: данные, разметка, стили;
- вывести значение и обработать нажатие.

## Модель: бланк с окошками

**Шаблон** — бланк, в котором оставлены окошки: «В корзине: ▢». Рядом лежат **данные**. Vue вписывает данные в окошки и следит за ними: изменилось число — обновилось окошко. Код меняет только данные и никогда не трогает страницу напрямую.

```mermaid
flowchart LR
  D["данные<br/>count = 1"] -->|Vue вписывает| P["страница<br/>В корзине: 1"]
  P -->|нажатие кнопки| F["функция add"]
  F -->|меняет| D
```

**Компонент** — бланк вместе со своими данными и оформлением. Страница собирается из компонентов, как из деталей.

## Создание проекта

Нужен Node.js 22.18+ или 24.12+.

```bash
npm create vue@latest shop -- --ts   # the project with TypeScript in the shop folder
cd shop
npm install                          # download the libraries
npm run dev                          # start: http://localhost:5173
```

Без флагов команда спросит, какие возможности добавить. Внутри важны три файла:

| Файл | Роль |
|---|---|
| `index.html` | страница с пустым `<div id="app">` |
| `src/main.ts` | создаёт приложение и помещает его в этот блок |
| `src/App.vue` | главный компонент |

Сервер разработки следит за файлами: после сохранения страница обновляется сама. Примеры трека — содержимое `src/App.vue`: его заменяют целиком.

## Первый компонент

```vue
<script setup lang="ts">
const shop = 'Tea & Cups'
const product = { name: 'Green tea', price: 250 }
const today = new Date(2027, 0, 15)
</script>

<template>
  <h1>{{ shop }}</h1>
  <p>{{ product.name }} costs {{ product.price }}</p>
  <p>Two packs: {{ product.price * 2 }}</p>
  <p>{{ product.name.toUpperCase() }}, {{ today.getFullYear() }}</p>
</template>
```

```text
Tea & Cups
Green tea costs 250
Two packs: 500
GREEN TEA, 2027
```

Под примером показан текст страницы. В файле две части:

- `<script setup>` — обычный код JavaScript или TypeScript. Все переменные верхнего уровня видны в шаблоне.
- `<template>` — HTML с окошками `{{ }}`. Внутри — любое выражение: умножение, вызов метода. Оператор `if` или объявление переменной туда не поместить.

Знак `&` в названии выведен как есть: Vue экранирует текст, поэтому строка из данных не превратится в разметку.

## Нажатие и состояние

```vue
<script setup lang="ts">
import { ref } from 'vue'

const count = ref(0)

function add() {
  count.value++
}
</script>

<template>
  <h1>Green tea</h1>
  <p>In the cart: {{ count }}</p>
  <button @click="add">Add</button>
  <button @click="count = 0">Clear</button>
</template>

<style scoped>
h1 {
  color: seagreen;
}
</style>
```

```text
Green tea
In the cart: 0
(Add) (Clear)
> click Add
> click Add
Green tea
In the cart: 2
(Add) (Clear)
> click Clear
Green tea
In the cart: 0
(Add) (Clear)
```

Строки с `>` — действия пользователя, скобки — кнопки.

- `ref(0)` создаёт **реактивную** переменную: за ней Vue следит.
- В коде значение лежит в `count.value`, в шаблоне `.value` не пишут.
- `@click="add"` вызывает функцию при нажатии; короткое действие можно написать сразу: `count = 0`.
- Кнопки меняют только `count`, строка «In the cart» обновляется сама.
- `<style scoped>` действует только на этот компонент: чужие `h1` не позеленеют.

Что будет без `ref`:

```vue
<script setup lang="ts">
let count = 0

function add() {
  count++
  console.log('count is', count)
}
</script>

<template>
  <p>In the cart: {{ count }}</p>
  <button @click="add">Add</button>
</template>
```

```text
In the cart: 0
(Add)
> click Add
count is 1
In the cart: 0
(Add)
```

Переменная изменилась — это видно в консоли, — а страница нет: за обычной переменной никто не следит. Почему это так — тема [модуля 02](../02-reactivity/overview.ru.md).

## Атрибуты

Фигурные скобки работают только в тексте. Чтобы связать атрибут, перед ним ставят двоеточие:

```vue
<script setup lang="ts">
const image = '/tea.png'
const name = 'Green tea'
const soldOut = true
</script>

<template>
  <img :src="image" :alt="name">
  <button :disabled="soldOut">Buy {{ name }}</button>
</template>
```

```text
<img src="/tea.png" alt="Green tea"><button disabled="">Buy Green tea</button>
```

Это HTML страницы. `:disabled="true"` превратился в атрибут, при `false` он исчезнет. Без двоеточия `src="image"` было бы просто строкой «image».

## Компонент из компонентов

`src/components/ProductCard.vue`:

```vue
<script setup lang="ts">
defineProps<{ name: string; price: number }>()
</script>

<template>
  <section>
    <h2>{{ name }}</h2>
    <p>{{ price }}</p>
  </section>
</template>
```

`src/App.vue`:

```vue
<script setup lang="ts">
import ProductCard from './components/ProductCard.vue'
</script>

<template>
  <h1>Shop</h1>
  <ProductCard name="Green tea" :price="250" />
  <ProductCard name="Cup" :price="90" />
</template>
```

```text
Shop
Green tea
250
Cup
90
```

Карточка описана один раз и использована дважды. Данные приходят снаружи через **props** — параметры компонента. У `:price` стоит двоеточие: это число, а не строка. Подробно — в [модуле 04](../04-components/overview.ru.md).

## Когда использовать

**Подходит:** приложения, где много связанного состояния: корзина, фильтры, формы, личный кабинет.

**Не подходит, лучше взять другое:**

- страница из текста без взаимодействия → обычный HTML или генератор сайтов;
- один выпадающий список на готовом сайте → несколько строк JavaScript;
- важны поисковики и быстрый первый экран → Nuxt.

| | Vue | [React](../../../react/overview.ru.md) | [Angular](../../../angular/overview.ru.md) |
|---|---|---|---|
| Разметка | шаблон HTML | JSX внутри JavaScript | шаблон HTML |
| Обновление данных | меняют значение | вызывают функцию `set…` | сигналы |
| Маршруты, общее состояние | официальные библиотеки | выбирают сами | встроено |
| Порог входа | низкий | средний | высокий |

## Попробуйте сами

<details>
<summary>Напишите в шаблоне `{{ if (count) 'yes' }}`. Что будет?</summary>


Ошибка компиляции: `if` — оператор, а не выражение. Работает `{{ count ? 'yes' : 'no' }}`.


</details>

<details>
<summary>Замените `:price="250"` на `price="250"`. Изменится ли страница?</summary>


Текст тот же, но придёт строка: редактор и `npm run type-check` сообщат об ошибке типа, а в консоли браузера появится предупреждение.


</details>

<details>
<summary>Уберите `scoped` у стилей `App.vue`. Что изменится?</summary>


Правило для `h1` начнёт действовать на всю страницу, включая другие компоненты.


</details>

## Ошибки новичка

- ❌ Менять `count` вместо `count.value` в коде → ✅ `.value` в `<script>`, без него в шаблоне.
- ❌ `src="{{ image }}"` → ✅ `:src="image"`.
- ❌ Искать элемент через `document.querySelector` и править текст → ✅ менять данные.
- ❌ Открыть `index.html` двойным щелчком → ✅ запустить `npm run dev`.

## Итоги

- Компонент — файл `.vue` с логикой, шаблоном и стилями.
- `{{ }}` — текст, `:` — атрибут, `@` — событие.
- Страница обновляется вслед за реактивными данными.
- Компоненты вкладываются друг в друга и получают данные через props.

**Дальше:** что такое реактивность и какие у неё инструменты — [модуль 02](../02-reactivity/overview.ru.md).

## Связанные материалы

- [React: компоненты и JSX](../../../react/modules/01-components-and-jsx/overview.ru.md)
- [DOM и события](../../../javascript/modules/17-browser-dom-and-events/overview.ru.md)

## Источники

- [Vue: Quick Start](https://vuejs.org/guide/quick-start.html)
- [Template Syntax](https://vuejs.org/guide/essentials/template-syntax.html)
- [Single-File Components](https://vuejs.org/guide/scaling-up/sfc.html)
