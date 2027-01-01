---
title: "07 · Маршрутизация: базовая теория"
lang: ru
track: vue
kind: module
doc: basics
slug: 07-routing
part: 2
tags: [vue, vue-router, routing, navigation-guard, lazy-loading]
versions: "Vue 3.5; Vue Router 5.7"
status: draft
updated: 2027-01-01
---

# 07 · Маршрутизация: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [компоненты](../04-components/overview.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Пока магазин — одна страница: ссылку на чашку не отправить другу, кнопка «Назад» уводит с сайта. После модуля читатель умеет:

- дать каждому экрану свой адрес;
- передать в страницу параметр из адреса;
- показать страницу «не найдено».

## Модель: регистратура

Посетитель называет адрес, регистратура смотрит в таблицу и отправляет в нужный кабинет. Здание при этом не перестраивается: меняется только содержимое одного места на странице.

```mermaid
flowchart LR
  A["адрес /products/2"] --> R["таблица маршрутов"]
  R --> C["ProductPage, id = 2"]
  C --> V["место RouterView"]
  L["RouterLink"] -->|меняет без перезагрузки| A
```

Приложение, которое меняет экраны без загрузки новой страницы, называют одностраничным (single-page application, SPA).

## Магазин с адресами

Установка: `npm install vue-router` (или выбор Router при создании проекта).

`src/products.ts`:

```ts
export const products = [
  { id: '1', name: 'Tea', price: 5 },
  { id: '2', name: 'Cup', price: 12 },
]
```

Таблица маршрутов:

`src/router.ts`:

```ts
import { createRouter, createWebHistory } from 'vue-router'
import CatalogPage from './pages/CatalogPage.vue'
import ProductPage from './pages/ProductPage.vue'
import NotFound from './pages/NotFound.vue'

export const router = createRouter({
  history: createWebHistory(),
  routes: [
    { path: '/', name: 'catalog', component: CatalogPage },
    { path: '/products/:id', name: 'product', component: ProductPage, props: true },
    { path: '/:rest(.*)*', component: NotFound },
  ],
})
```

Страницы:

`src/pages/CatalogPage.vue`:

```vue
<script setup lang="ts">
import { products } from '../products'
</script>

<template>
  <h1>Catalog</h1>
  <p v-for="product in products" :key="product.id">
    <RouterLink :to="{ name: 'product', params: { id: product.id } }">{{ product.name }}</RouterLink>
  </p>
</template>
```

`src/pages/ProductPage.vue`:

```vue
<script setup lang="ts">
import { computed } from 'vue'
import { products } from '../products'

const props = defineProps<{ id: string }>()
const product = computed(() => products.find((item) => item.id === props.id))
</script>

<template>
  <h1>{{ product ? `${product.name}, ${product.price} €` : 'No such product' }}</h1>
</template>
```

`src/pages/NotFound.vue`:

```vue
<template><h1>Page not found</h1></template>
```

Подключение и общая рамка:

`src/main.ts`:

```ts
import { createApp } from 'vue'
import App from './App.vue'
import { router } from './router'

createApp(App).use(router).mount('#app')
```

`src/App.vue`:

```vue
<template>
  <nav><RouterLink to="/">Shop</RouterLink></nav>
  <main><RouterView /></main>
</template>
```

```text
address: /
Shop
Catalog
Tea
Cup
> click Cup
address: /products/2
Shop
Cup, 12 €
> back
address: /
Shop
Catalog
Tea
Cup
```

- `:id` — параметр: на его месте может быть любой текст. `props: true` передаёт его компоненту.
- `RouterLink` создаёт обычную ссылку `<a>`, но перехватывает нажатие: страница не перезагружается. Открыть её в новой вкладке можно как всегда.
- `RouterView` — место для найденной страницы; всё вокруг (меню) остаётся.
- «Назад» работает: каждый переход записан в историю браузера.
- `/:rest(.*)*` подходит к любому адресу и срабатывает, когда остальные не подошли.

Ссылка по имени (`name: 'product'`) не сломается, если путь когда-нибудь изменится.

## Что есть в адресе

`mini.ts`:

```ts
import { createMemoryHistory, createRouter } from 'vue-router'

const router = createRouter({
  history: createMemoryHistory(),
  routes: [{ path: '/products/:id', name: 'product', component: {} }],
})
await router.push('/products/2?size=m#reviews')
const { name, params, query, hash } = router.currentRoute.value
console.log(name, params, query, hash)
```

```text
product { id: '2' } { size: 'm' } #reviews
```

- `params` — части пути: какой объект открыт.
- `query` — то, что после `?`: фильтры, сортировка, страница.
- `hash` — то, что после `#`: место на странице.

Все значения — строки. В компоненте их даёт `useRoute()`, переход из кода делает `useRouter().push('/')`.

## Когда использовать

**Подходит:** кабинет, магазин, панель управления.

**Не подходит, лучше взять другое:**

- одна страница с виджетом → маршрутизатор не нужен;
- блог, документация → Nuxt или VitePress с готовым HTML ([модуль 14](../14-ssr-and-nuxt/overview.ru.md)).

| | Vue Router | Nuxt | Обычные страницы сервера |
|---|---|---|---|
| Переход | без перезагрузки | без перезагрузки | с перезагрузкой |
| Маршруты | таблица или файлы | файлы | на сервере |
| Первый показ | после загрузки JS | готовый HTML | готовый HTML |
| Поисковые системы | хуже | хорошо | хорошо |

В React ту же роль играет [React Router](../../../react/libraries/react-router/overview.ru.md).

## Попробуйте сами

<details>
<summary>Замените `RouterLink` на `<a href="/products/2">`. Что изменится?</summary>


Страница загрузится заново: переход станет медленнее, а состояние приложения пропадёт.


</details>

<details>
<summary>Откройте `/products/99`. Какая страница покажется?</summary>


`ProductPage` с текстом «No such product»: адрес подошёл к маршруту, а товара нет. Это разные случаи «не найдено».


</details>

<details>
<summary>Откройте `/cart`.</summary>


«Page not found» — сработал общий маршрут.


</details>

## Ошибки новичка

- ❌ `<a href>` внутри приложения → ✅ `RouterLink`.
- ❌ Сравнивать `route.params.id === 2` → ✅ параметр — строка.
- ❌ Нет маршрута «не найдено» → ✅ `/:rest(.*)*`.
- ❌ Сайт выдаёт 404 при обновлении `/products/2` → ✅ настроить сервер отдавать `index.html` ([продвинутая теория](advanced.ru.md)).

## Итоги

- Таблица маршрутов связывает адрес и страницу.
- `RouterLink` переходит, `RouterView` показывает.
- Параметр приходит через props.

**Дальше:** корзина нужна и в меню, и на странице товара, и при оформлении — где её хранить, в [модуле 08](../08-state/overview.ru.md).

## Связанные материалы

- [05 · Жизненный цикл и composables](../05-lifecycle-and-composables/overview.ru.md)
- [React Router](../../../react/libraries/react-router/overview.ru.md)

## Источники

- [Vue Router: Getting Started](https://router.vuejs.org/guide/)
- [Dynamic Route Matching](https://router.vuejs.org/guide/essentials/dynamic-matching.html)
- [Passing Props](https://router.vuejs.org/guide/essentials/passing-props.html)
