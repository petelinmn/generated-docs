---
title: "14 · SSR и Nuxt: базовая теория"
lang: ru
track: vue
kind: module
doc: basics
slug: 14-ssr-and-nuxt
part: 3
tags: [vue, ssr, hydration, nuxt, ssg]
versions: "Vue 3.5; Nuxt 4.7"
status: draft
updated: 2027-01-01
---

# 14 · SSR и Nuxt: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [маршрутизация](../07-routing/overview.ru.md), [данные с сервера](../09-data-and-async/overview.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Покупатель открыл магазин с телефона и несколько секунд смотрит на белый экран: сначала загрузится JavaScript, потом данные. После модуля читатель умеет:

- объяснить, что присылает сервер и что делает браузер;
- сделать страницу товара на Nuxt;
- выбрать способ показа для своего сайта.

## Модель: мебель в сборе

Обычное приложение — коробка с деталями и инструкцией: пока не соберёшь, сидеть не на чем. SSR привозит готовый стул: сесть можно сразу, осталось подключить подогрев. Это подключение и есть гидратация (hydration).

```mermaid
sequenceDiagram
  participant B as Браузер
  participant S as Сервер
  B->>S: GET /products/1
  S->>S: данные и renderToString
  S-->>B: готовый HTML
  Note over B: содержимое видно
  B->>S: JavaScript
  Note over B: гидратация: кнопки работают
```

## Рендеринг и гидратация

В этих примерах шаблон записан строкой, чтобы всё поместилось в один файл; в проекте это обычные `.vue`.

`src/app.ts`:

```ts
import { createSSRApp, onMounted, ref } from 'vue'

export const createShop = () =>
  createSSRApp({
    setup() {
      const count = ref(1)
      onMounted(() => console.log('mounted in the browser'))
      console.log('setup')
      return { count }
    },
    template: '<button @click="count++">In the cart: {{ count }}</button>',
  })
```

`src/main.ts`:

```ts
import { renderToString } from 'vue/server-renderer'
import { createShop } from './app'

const box = document.querySelector('#app')!
box.innerHTML = await renderToString(createShop())
const button = box.querySelector('button')
console.log('from the server:', box.innerHTML)

createShop().mount(box)
console.log('the same element:', box.querySelector('button') === button)
```

```text
setup
from the server: <button>In the cart: 1</button>
setup
mounted in the browser
the same element: true
> click the button
(In the cart: 2)
```

- `setup` выполнен дважды: на сервере и в браузере.
- `onMounted` — только в браузере: на сервере страницы нет.
- Кнопка осталась той же самой, Vue лишь добавил обработчик.

## Страница товара на Nuxt

Собрать всё вручную долго: маршруты, данные, состояние, сборка двух версий. Это делает Nuxt (`npm create nuxt@latest`).

`app/app.vue`:

```vue
<template>
  <NuxtPage />
</template>
```

`app/pages/index.vue`:

```vue
<template>
  <h1>Catalog</h1>
  <NuxtLink to="/products/1">Tea</NuxtLink>
</template>
```

`server/api/products/[id].get.ts`:

```ts
const products = [
  { id: 1, name: 'Tea', price: 5 },
  { id: 2, name: 'Cup', price: 12 },
]

export default defineEventHandler((event) => {
  const id = Number(getRouterParam(event, 'id'))
  const product = products.find((item) => item.id === id)
  if (!product) throw createError({ statusCode: 404, statusMessage: 'No such product' })
  return product
})
```

`app/pages/products/[id].vue`:

```vue
<script setup lang="ts">
const route = useRoute('products-id')
const { data: product, error } = await useFetch(() => `/api/products/${route.params.id}`)
if (error.value) throw createError({ statusCode: 404, statusMessage: 'No such product', fatal: true })
useSeoMeta({ title: () => product.value?.name ?? '' })
</script>

<template>
  <h1>{{ product?.name }}, {{ product?.price }} €</h1>
</template>
```

- Файл `pages/products/[id].vue` — это маршрут `/products/:id`. Таблицу писать не нужно.
- Файл `server/api/products/[id].get.ts` — обработчик на сервере.
- `ref`, `useRoute`, `useFetch` импортируются сами.
- `useFetch` на сервере зовёт обработчик напрямую, а результат кладёт в страницу. Браузер берёт его оттуда и не запрашивает второй раз.

Сборка и запуск:

```bash
npx nuxt build
node .output/server/index.mjs
```

Ответ на `GET /products/1` (сокращён):

```html
<title>Tea</title>
<div id="__nuxt"><h1>Tea, 5 €</h1></div>
<script type="application/json" id="__NUXT_DATA__">[… "Tea", 5 …]</script>
```

Название и цена есть в самом HTML: их увидят и покупатель до загрузки JavaScript, и поисковая система. Для `/products/9` сервер отвечает настоящим кодом 404.

## Когда использовать

**Подходит:** магазин, новости, страницы из поиска и соцсетей, медленные телефоны.

**Не подходит, лучше взять другое:**

- кабинет за входом → приложение в браузере;
- содержимое меняется раз в неделю → готовые файлы.

| | В браузере (SPA) | SSR | Готовые файлы (SSG) |
|---|---|---|---|
| HTML создаётся | в браузере | на каждый запрос | при сборке |
| Первый показ | поздно | рано | раньше всех |
| Свежесть | всегда | всегда | до следующей сборки |
| Нужен сервер Node.js | нет | да | нет |
| Поисковые системы | хуже | хорошо | хорошо |

Аналог в React — [Next.js и серверные компоненты](../../../react/modules/14-server-rendering/overview.ru.md).

## Попробуйте сами

<details>
<summary>Напишите в `setup` страницы `window.innerWidth`. Что случится?</summary>


На сервере ошибка: `window` не существует. Такой код — в `onMounted`.


</details>

<details>
<summary>Отключите JavaScript в браузере и откройте `/products/1`.</summary>


Название и цена видны, ссылки работают как обычные. Кнопки с `@click` — нет.


</details>

<details>
<summary>Замените `useFetch` на `await $fetch(…)` прямо в `setup`. Сколько будет запросов?</summary>


Два: на сервере и ещё раз при гидратации — результат не передан в страницу.


</details>

## Ошибки новичка

- ❌ `window`, `localStorage` в `setup` → ✅ `onMounted`.
- ❌ `$fetch` в `setup` → ✅ `useFetch` или `useAsyncData`.
- ❌ SSR для панели администратора → ✅ обычное приложение.
- ❌ «SSR ускорит всё» → ✅ ускорит показ; кнопки ждут JavaScript по-прежнему.

## Итоги

- Сервер присылает HTML, браузер его оживляет.
- `setup` работает в двух местах, `onMounted` — в одном.
- Nuxt берёт на себя маршруты, данные и сборку.

**Дальше:** приложение растёт, его пишут несколько человек — как разложить код и не впустить чужой, в [модуле 15](../15-architecture-and-security/overview.ru.md).

## Связанные материалы

- [07 · Маршрутизация](../07-routing/overview.ru.md)
- [09 · Данные с сервера](../09-data-and-async/overview.ru.md)
- [React: серверный рендеринг](../../../react/modules/14-server-rendering/overview.ru.md)

## Источники

- [Vue: Server-Side Rendering](https://vuejs.org/guide/scaling-up/ssr.html)
- [Nuxt: Data Fetching](https://nuxt.com/docs/4.x/getting-started/data-fetching)
- [Nuxt: Rendering Modes](https://nuxt.com/docs/4.x/guide/concepts/rendering)
