---
title: "09 · Данные с сервера: базовая теория"
lang: ru
track: vue
kind: module
doc: basics
slug: 09-data-and-async
part: 2
tags: [vue, data-fetching, async, abort-controller, tanstack-query, suspense]
versions: "Vue 3.5; TanStack Query 5"
status: draft
updated: 2027-01-01
---

# 09 · Данные с сервера: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [жизненный цикл и composables](../05-lifecycle-and-composables/overview.ru.md), [промисы](../../../javascript/modules/12-promises-and-async-await/overview.ru.md) · **Время:** ~50 мин

## О чём этот модуль

Товары лежат на сервере. Сеть бывает медленной, сервер — недоступным, список — пустым. После модуля читатель умеет:

- получить данные и показать их;
- показать загрузку, ошибку и пустой список;
- дать пользователю повторить попытку.

## Модель: заказ по почте

Письмо отправлено — ответа пока нет, жизнь продолжается. Потом приходит посылка, письмо «товара нет» или не приходит ничего. Страница должна знать, что показать в каждом случае.

```mermaid
stateDiagram-v2
  [*] --> loading
  loading --> ready: данные пришли
  loading --> failed: ошибка
  failed --> loading: ещё раз
  ready --> [*]
```

## Каталог с сервера

Функция запроса отдельно от компонента:

`src/api.ts`:

```ts
export type Product = { id: number; name: string; price: number }

export async function getProducts(): Promise<Product[]> {
  const response = await fetch('/api/products')
  if (!response.ok) throw new Error(`Server answered ${response.status}`)
  return response.json()
}
```

`fetch` отклоняет промис, только если соединения нет. Ответ 404 или 503 для него — успешная доставка, поэтому `response.ok` проверяется явно.

`src/App.vue`:

```vue
<script setup lang="ts">
import { onMounted, ref } from 'vue'
import { getProducts, type Product } from './api'

const products = ref<Product[]>([])
const status = ref<'loading' | 'ready' | 'failed'>('loading')

async function load() {
  status.value = 'loading'
  try {
    products.value = await getProducts()
    status.value = 'ready'
  } catch (error) {
    console.log('log:', (error as Error).message)
    status.value = 'failed'
  }
}
onMounted(load)
</script>

<template>
  <p v-if="status === 'loading'">Loading…</p>
  <p v-else-if="status === 'failed'">Could not load. <button @click="load">Try again</button></p>
  <p v-else-if="!products.length">No products yet</p>
  <ul v-else>
    <li v-for="product in products" :key="product.id">{{ product.name }}, {{ product.price }} €</li>
  </ul>
</template>
```

```text
Loading…
log: Server answered 503
Could not load. (Try again)
> click Try again
Loading…
No products yet
```

- До ответа — «Loading…», а не пустая страница.
- Первый ответ — 503: показаны текст и кнопка. Подробность ушла в журнал, пользователю она не нужна.
- Второй ответ — пустой список: это не ошибка, и текст другой.
- `status` — одно значение из трёх. Отдельные `loading` и `error` могли бы одновременно оказаться включёнными.

Тип `Product[]` — обещание, а не проверка: если сервер пришлёт другое, TypeScript не узнает. Важные ответы проверяют [схемой](../06-forms/advanced.ru.md).

## Когда использовать

**Подходит:** каталог, профиль, отчёт — всё, что меняется без новой сборки.

**Не подходит, лучше взять другое:**

- список стран, который не меняется → файл в проекте;
- одни и те же данные на многих экранах → кеш запросов ([продвинутая теория](advanced.ru.md)).

| | `fetch` в компоненте | Свой `useFetch` | TanStack Query | Nuxt `useFetch` |
|---|---|---|---|---|
| Отмена | вручную | один раз | есть | есть |
| Кеш и повторы | нет | писать | есть | частично |
| Серверный рендеринг | нет | нет | с настройкой | есть |
| Размер | 0 | малый | средний | в составе Nuxt |

## Попробуйте сами

<details>
<summary>Уберите проверку `response.ok`. Что будет при ответе 503?</summary>


Разбор пустого тела как JSON упадёт с непонятной ошибкой; а если сервер пришлёт JSON с описанием сбоя, он попадёт в список товаров.


</details>

<details>
<summary>Уберите ветку с пустым списком. Что увидит покупатель?</summary>


Пустой `ul` — ничего. Неясно, сломалось или товаров нет.


</details>

<details>
<summary>Вызовите `load()` прямо в `setup`, без `onMounted`. Будет ли работать?</summary>


Да, в браузере разницы почти нет. При серверном рендеринге `onMounted` на сервере не выполняется, а вызов в `setup` — выполнится.


</details>

## Ошибки новичка

- ❌ Нет `response.ok` → ✅ бросать ошибку самим.
- ❌ Только удачный случай → ✅ четыре исхода.
- ❌ Показывать `error.message` покупателю → ✅ понятный текст и кнопка.
- ❌ `fetch` в `computed` → ✅ `watch` или обработчик.

## Итоги

- Запрос — это состояние, а не только данные.
- `fetch` считает ошибкой лишь отсутствие связи.
- «Пусто» и «сбой» — разные экраны.

**Дальше:** типы уже помогали не раз; как описать ими props, события и обобщённые компоненты — в [модуле 10](../10-typescript/overview.ru.md).

## Связанные материалы

- [08 · Общее состояние](../08-state/overview.ru.md)
- [React: TanStack Query](../../../react/libraries/tanstack-query/overview.ru.md)
- [JavaScript: промисы и async/await](../../../javascript/modules/12-promises-and-async-await/overview.ru.md)

## Источники

- [MDN: Using the Fetch API](https://developer.mozilla.org/en-US/docs/Web/API/Fetch_API/Using_Fetch)
- [Vue: Watchers](https://vuejs.org/guide/essentials/watchers.html)
