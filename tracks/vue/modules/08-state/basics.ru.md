---
title: "08 · Общее состояние: базовая теория"
lang: ru
track: vue
kind: module
doc: basics
slug: 08-state
part: 2
tags: [vue, state-management, pinia, provide-inject, store]
versions: "Vue 3.5; Pinia 4.1"
status: draft
updated: 2027-01-01
---

# 08 · Общее состояние: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [composables](../05-lifecycle-and-composables/overview.ru.md), [маршрутизация](../07-routing/overview.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Корзина нужна значку в меню, каталогу и странице оформления. Передавать её через props сквозь все компоненты утомительно. После модуля читатель умеет:

- выбрать место для данных;
- передать значение вглубь дерева без props;
- сделать общее хранилище.

## Модель: карман, полка, склад

Личные вещи лежат в кармане — это `ref` компонента. Общее для семьи — на полке в прихожей: её видят все, кто живёт ниже (`provide`). То, что нужно всему дому, — на складе с учётом: что взяли и кто (хранилище). Нести всё на склад неудобно: за каждой мелочью придётся ходить далеко.

```mermaid
flowchart TD
  Q{"кому нужны данные?"}
  Q -->|одному компоненту| A["ref внутри"]
  Q -->|соседям| B["общий предок: props и события"]
  Q -->|ветке дерева| C["provide и inject"]
  Q -->|всему приложению| D["хранилище Pinia"]
```

## `provide` и `inject`

`src/theme.ts`:

```ts
import { inject, readonly, ref, provide, type InjectionKey, type Ref } from 'vue'

type Theme = { name: Readonly<Ref<string>>; toggle: () => void }
const key: InjectionKey<Theme> = Symbol('theme')

export function provideTheme() {
  const name = ref('light')
  const toggle = () => { name.value = name.value === 'light' ? 'dark' : 'light' }
  provide(key, { name: readonly(name), toggle })
}

export function useTheme() {
  const theme = inject(key)
  if (!theme) throw new Error('provideTheme() was not called above')
  return theme
}
```

`src/ThemeButton.vue`:

```vue
<script setup lang="ts">
import { useTheme } from './theme'

const { name, toggle } = useTheme()
</script>

<template><button @click="toggle">theme: {{ name }}</button></template>
```

`src/PageHeader.vue`:

```vue
<script setup lang="ts">
import ThemeButton from './ThemeButton.vue'
</script>

<template><header>Shop <ThemeButton /></header></template>
```

`src/App.vue`:

```vue
<script setup lang="ts">
import PageHeader from './PageHeader.vue'
import { provideTheme } from './theme'

provideTheme()
</script>

<template><PageHeader /></template>
```

```text
Shop (theme: light)
> click theme
Shop (theme: dark)
```

`PageHeader` ничего не знает о теме, а кнопка внутри её получила. Три приёма:

- ключ — `Symbol` с типом `InjectionKey`: имена не совпадут, тип известен;
- наружу отдаётся `readonly` и функция изменения — менять тему можно только так;
- если предка с `provide` нет, понятная ошибка сразу, а не `undefined` потом.

## Хранилище корзины

Pinia — официальное хранилище Vue (`npm install pinia`).

`src/stores/cart.ts`:

```ts
import { computed, ref } from 'vue'
import { defineStore } from 'pinia'

export type Product = { id: number; name: string; price: number }
type Line = Product & { count: number }

export const useCartStore = defineStore('cart', () => {
  const lines = ref<Line[]>([])
  const count = computed(() => lines.value.reduce((sum, line) => sum + line.count, 0))
  const total = computed(() => lines.value.reduce((sum, line) => sum + line.price * line.count, 0))

  function add(product: Product) {
    const line = lines.value.find((item) => item.id === product.id)
    if (line) line.count++
    else lines.value.push({ ...product, count: 1 })
  }
  function remove(id: number) {
    lines.value = lines.value.filter((line) => line.id !== id)
  }

  return { lines, count, total, add, remove }
})
```

Внутри всё знакомо: `ref` — состояние, `computed` — вычисляемое, функции — действия. `defineStore` делает из этого один общий экземпляр с именем `cart`.

`src/main.ts`:

```ts
import { createApp } from 'vue'
import { createPinia } from 'pinia'
import App from './App.vue'

createApp(App).use(createPinia()).mount('#app')
```

`src/CartBadge.vue`:

```vue
<script setup lang="ts">
import { storeToRefs } from 'pinia'
import { useCartStore } from './stores/cart'

const { count, total } = storeToRefs(useCartStore())
</script>

<template><p>In the cart: {{ count }}, {{ total }} €</p></template>
```

`src/App.vue`:

```vue
<script setup lang="ts">
import CartBadge from './CartBadge.vue'
import { useCartStore } from './stores/cart'

const cart = useCartStore()
const products = [
  { id: 1, name: 'Tea', price: 5 },
  { id: 2, name: 'Cup', price: 12 },
]
</script>

<template>
  <CartBadge />
  <p v-for="product in products" :key="product.id">
    {{ product.name }} <button @click="cart.add(product)">Buy</button>
  </p>
  <ul>
    <li v-for="line in cart.lines" :key="line.id">
      {{ line.name }} × {{ line.count }} <button @click="cart.remove(line.id)">Remove</button>
    </li>
  </ul>
</template>
```

```text
In the cart: 0, 0 €
Tea (Buy)
Cup (Buy)
> click Buy
> click Buy
> click Buy
In the cart: 3, 22 €
Tea (Buy)
Cup (Buy)
• Tea × 2 (Remove)
• Cup × 1 (Remove)
> click Remove
In the cart: 1, 12 €
```

Значок и список берут данные из одного хранилища, поэтому обновляются вместе. В `CartBadge` значения достали через `storeToRefs`: обычная деструктуризация скопировала бы числа, и они перестали бы меняться. Действия доставать можно напрямую.

## Когда использовать

**Подходит для хранилища:** корзина, вошедший пользователь, настройки, уведомления.

**Не подходит, лучше взять другое:**

- открытая вкладка, текст поля → `ref`;
- фильтры каталога → адрес ([модуль 07](../07-routing/overview.ru.md));
- список товаров с сервера → запрос с кешем ([модуль 09](../09-data-and-async/overview.ru.md)).

| | `ref` и props | `provide` | `ref` в модуле | Pinia |
|---|---|---|---|---|
| Область | компонент и дети | ветка дерева | всё приложение | всё приложение |
| Инструменты разработчика | да | да | нет | да, с историей |
| Серверный рендеринг | да | да | опасно: одно на всех | да |
| Тесты | просто | нужен предок | сброс вручную | новый экземпляр |

Аналоги: в React — [контекст](../../../react/modules/08-context-and-reducers/overview.ru.md), [Redux](../../../react/libraries/redux/overview.ru.md) и [Zustand](../../../react/libraries/zustand/overview.ru.md). Прежнее хранилище Vue, Vuex, больше не развивается.

## Попробуйте сами

<details>
<summary>Замените `storeToRefs(useCartStore())` на `useCartStore()` с той же деструктуризацией. Что покажет значок?</summary>


Навсегда 0: скопированы числа на момент создания.


</details>

<details>
<summary>Вызовите `useCartStore()` в трёх компонентах. Сколько будет корзин?</summary>


Одна: функция возвращает тот же экземпляр.


</details>

<details>
<summary>Обновите страницу. Что с корзиной?</summary>


Пуста: память очистилась. Сохранение — в [продвинутой теории](advanced.ru.md).


</details>

## Ошибки новичка

- ❌ Всё в хранилище → ✅ только общее.
- ❌ `const { count } = useCartStore()` → ✅ `storeToRefs`.
- ❌ Сумма в `ref`, которую обновляют вручную → ✅ `computed`.
- ❌ Одно хранилище на всё → ✅ по одному на область: корзина, пользователь.

## Итоги

- Место данных зависит от того, кому они нужны.
- `provide` передаёт вглубь ветки, Pinia — всему приложению.
- Хранилище: состояние, вычисляемое, действия.

**Дальше:** товары пока записаны в коде. Как получить их с сервера и показать загрузку и ошибку — в [модуле 09](../09-data-and-async/overview.ru.md).

## Связанные материалы

- [05 · Жизненный цикл и composables](../05-lifecycle-and-composables/overview.ru.md)
- [React: контекст и редьюсеры](../../../react/modules/08-context-and-reducers/overview.ru.md)
- [React: Zustand](../../../react/libraries/zustand/overview.ru.md)

## Источники

- [Provide / Inject](https://vuejs.org/guide/components/provide-inject.html)
- [State Management](https://vuejs.org/guide/scaling-up/state-management.html)
- [Pinia: Defining a Store](https://pinia.vuejs.org/core-concepts/)
