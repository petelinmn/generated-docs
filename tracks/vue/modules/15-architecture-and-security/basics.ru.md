---
title: "15 · Архитектура и безопасность: базовая теория"
lang: ru
track: vue
kind: module
doc: basics
slug: 15-architecture-and-security
part: 3
tags: [vue, architecture, security, xss, csp, deployment, code-review]
versions: "Vue 3.5; Vite 8; DOMPurify 3"
status: draft
updated: 2027-01-01
---

# 15 · Архитектура и безопасность: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [общее состояние](../08-state/overview.ru.md), [данные с сервера](../09-data-and-async/overview.ru.md) · **Время:** ~1 ч

## О чём этот модуль

В магазине сто компонентов, и чтобы изменить скидку, правят шесть папок. А в отзывах кто-то оставил не текст, а скрипт. После модуля читатель умеет:

- разложить приложение по областям;
- отделить правила от страниц;
- назвать места, где Vue не защищает от чужого кода.

## Модель: торговый центр

В торговом центре магазины стоят отдельно: у каждого свой склад, касса и одна дверь для покупателей. Никто не ходит к соседу через подсобку. Переехал склад — дверь та же. Так же устроены области приложения: внутри что угодно, наружу — одна дверь.

```mermaid
flowchart TD
  P["pages: страницы"] --> C["features/cart"]
  P --> K["features/catalog"]
  C --> S["shared: кнопки, запросы, форматы"]
  K --> S
```

Стрелки идут только вниз: общее не знает об областях, области не знают друг о друге, собирает их страница.

## Папка области

```text
src/
├── pages/            страницы маршрутов
├── features/
│   ├── cart/         CartPanel.vue, useCart.ts, price.ts, index.ts, тесты
│   └── catalog/
├── shared/           ui, http, format
└── main.ts
```

`src/features/cart/price.ts`:

```ts
export type Line = { id: number; name: string; price: number; count: number }

export function total(lines: Line[], coupon = ''): number {
  const sum = lines.reduce((all, line) => all + line.price * line.count, 0)
  return coupon === 'TEA10' ? Math.round(sum * 90) / 100 : sum
}
```

`src/features/cart/useCart.ts`:

```ts
import { computed, ref } from 'vue'
import { defineStore } from 'pinia'
import { total, type Line } from './price'

export const useCart = defineStore('cart', () => {
  const lines = ref<Line[]>([])
  const coupon = ref('')
  const sum = computed(() => total(lines.value, coupon.value))
  function add(product: Omit<Line, 'count'>) {
    const line = lines.value.find((item) => item.id === product.id)
    if (line) line.count++
    else lines.value.push({ ...product, count: 1 })
  }
  return { lines, coupon, sum, add }
})
```

`src/features/cart/CartPanel.vue`:

```vue
<script setup lang="ts">
import { useCart } from './useCart'

const cart = useCart()
</script>

<template>
  <p v-for="line in cart.lines" :key="line.id">{{ line.name }} × {{ line.count }}</p>
  <input v-model="cart.coupon" placeholder="Coupon">
  <p>Total: {{ cart.sum }} €</p>
</template>
```

`src/features/cart/index.ts`:

```ts
export { default as CartPanel } from './CartPanel.vue'
export { useCart } from './useCart'
```

`src/App.vue`:

```vue
<script setup lang="ts">
import { CartPanel, useCart } from './features/cart'

const cart = useCart()
</script>

<template>
  <button @click="cart.add({ id: 1, name: 'Tea', price: 5 })">Buy tea</button>
  <CartPanel />
</template>
```

- `price.ts` ничего не знает о Vue: правило скидки проверяется простым тестом.
- `useCart.ts` хранит состояние и зовёт правило.
- `CartPanel.vue` только показывает.
- Страница импортирует из `features/cart`, а не из файлов внутри.

Изменить скидку — значит открыть один файл. Окончательную цену всё равно считает сервер: код в браузере покупатель может поменять.

## Что Vue защищает, а что нет

Если на страницу попал чужой скрипт, он действует от имени покупателя: читает данные, отправляет заказы. Это межсайтовый скриптинг (cross-site scripting, XSS).

```vue
<script setup lang="ts">
const review = '<b>Good tea</b><img src="x" onerror="alert(1)">'
const site = 'javascript:alert(1)'
</script>

<template>
  <p>{{ review }}</p>
  <p v-html="review"></p>
  <a :href="site" :title="review">author</a>
</template>
```

```text
<p>&lt;b&gt;Good tea&lt;/b&gt;&lt;img src="x" onerror="alert(1)"&gt;</p><p><b>Good tea</b><img src="x" onerror="alert(1)"></p><a href="javascript:alert(1)" title="&lt;b&gt;Good tea&lt;/b&gt;&lt;img src=&quot;x&quot; onerror=&quot;alert(1)&quot;&gt;">author</a>
```

- `{{ review }}` — безопасно: теги превратились в текст.
- `v-html` вставил всё как есть вместе с `onerror`, который выполнится.
- `:title` безопасен: значение атрибута экранировано.
- `:href` принял `javascript:` — сработает при нажатии.

Правило: данные пользователя — через `{{ }}`. Если нужна разметка или ссылка — очистка и проверка ([продвинутая теория](advanced.ru.md)).

## Когда использовать

Папки по областям **подходят**, когда приложение правят несколько человек или дольше полугода.

**Не подходит, лучше взять другое:** маленькое приложение — обычные `components` и `pages`; делить начинают, когда неудобство заметно.

| | По видам файлов | По областям | Микрофронтенды |
|---|---|---|---|
| Правка одной функции | много папок | одна папка | один проект |
| Начать | просто | просто | дорого |
| Выпуск | вместе | вместе | отдельно |
| Дублирование | мало | мало | много, общие версии |

## Попробуйте сами

<details>
<summary>Сделайте корзину, которая показывает товары из каталога. Где их соединить?</summary>


На странице: она берёт товар из каталога и передаёт в `cart.add`. Области остаются независимыми.


</details>

<details>
<summary>Положите в `.env` строку `VITE_API_KEY=secret` и соберите проект. Найдите её в `dist`.</summary>


Она в файле сборки открытым текстом. Всё с приставкой `VITE_` видно любому посетителю.


</details>

<details>
<summary>Вставьте `review` с `<script>` через `v-html`. Выполнится?</summary>


Нет: браузер не запускает `<script>`, вставленный так. Но `onerror` у картинки выполнится — защитой это считать нельзя.


</details>

## Ошибки новичка

- ❌ Правила скидок в шаблоне → ✅ функция в области.
- ❌ `v-html` для отзывов → ✅ `{{ }}`.
- ❌ Ключ API в коде → ✅ запрос через свой сервер.
- ❌ Скрытая кнопка как защита → ✅ проверка прав на сервере.

## Итоги

- Область — папка с одной дверью.
- Правила, состояние и показ разделены.
- `{{ }}` безопасно, `v-html` и адреса — нет.

Это последний модуль трека. Дальше — [React](../../../react/overview.ru.md) для сравнения подходов и [безопасность приложений](../../../application-security/overview.ru.md).

## Связанные материалы

- [08 · Общее состояние](../08-state/overview.ru.md)
- [React: архитектура](../../../react/modules/16-architecture/overview.ru.md)
- [React: безопасность](../../../react/modules/15-security/overview.ru.md)
- [Веб-платформа: безопасность браузера](../../../web-platform/modules/17-browser-security/overview.ru.md)

## Источники

- [Vue: Security](https://vuejs.org/guide/best-practices/security.html)
- [Vue: Style Guide](https://vuejs.org/style-guide/)
- [Vite: Env Variables](https://vite.dev/guide/env-and-mode)
