---
title: "10 · TypeScript: базовая теория"
lang: ru
track: vue
kind: module
doc: basics
slug: 10-typescript
part: 2
tags: [vue, typescript, generics, type-checking, vue-tsc]
versions: "Vue 3.5; TypeScript 6.0; vue-tsc 3.4"
status: draft
updated: 2027-01-01
---

# 10 · TypeScript: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [компоненты](../04-components/overview.ru.md), [основы типов](../../../typescript/modules/02-basic-types/overview.ru.md) · **Время:** ~50 мин

## О чём этот модуль

Карточке товара передали цену строкой, событие переименовали, а слушатель остался прежним. Без типов это найдёт покупатель. После модуля читатель умеет:

- описать props и события типами;
- задать тип данных там, где он не выводится;
- запустить проверку и понять её сообщения.

## Модель: разъём

Тип props — форма разъёма. Вилка другой формы не войдёт, и это видно при сборке, а не после включения. Но разъём проверяет форму, а не напряжение: что именно придёт по проводу от сервера, он не знает.

```mermaid
flowchart LR
  P["родитель: :product, @buy"] --> T{"vue-tsc сверяет с defineProps и defineEmits"}
  T -->|совпало| OK["сборка"]
  T -->|нет| E["ошибка с номером строки"]
```

## Карточка с типами

`src/product.ts`:

```ts
export type Product = {
  id: number
  name: string
  price: number
  tag?: 'new' | 'sale'
}
```

`src/ProductCard.vue`:

```vue
<script setup lang="ts">
import type { Product } from './product'

const { product, currency = '€' } = defineProps<{ product: Product; currency?: string }>()
const emit = defineEmits<{ buy: [id: number, count: number] }>()
</script>

<template>
  <p>
    {{ product.name }}, {{ product.price }} {{ currency }}
    <b v-if="product.tag">{{ product.tag }}</b>
    <button @click="emit('buy', product.id, 1)">Buy</button>
  </p>
</template>
```

`src/App.vue`:

```vue
<script setup lang="ts">
import { computed, ref } from 'vue'
import type { Product } from './product'
import ProductCard from './ProductCard.vue'

const products: Product[] = [
  { id: 1, name: 'Tea', price: 5, tag: 'new' },
  { id: 2, name: 'Cup', price: 12 },
]
const cart = ref<Product[]>([])
const total = computed(() => cart.value.reduce((sum, item) => sum + item.price, 0))

function add(id: number, count: number) {
  const product = products.find((item) => item.id === id)
  if (product) cart.value.push(...Array<Product>(count).fill(product))
}
</script>

<template>
  <ProductCard v-for="item in products" :key="item.id" :product="item" @buy="add" />
  <p>Total: {{ total }} €</p>
</template>
```

```text
Tea, 5 € new (Buy)
Cup, 12 € (Buy)
Total: 0 €
> click Buy
Tea, 5 € new (Buy)
Cup, 12 € (Buy)
Total: 12 €
```

- `Product` описан один раз и используется всюду. `import type` исчезает при сборке.
- `tag?: 'new' | 'sale'` — необязательное поле с двумя допустимыми значениями.
- `currency = '€'` — значение по умолчанию; внутри `currency` уже точно строка.
- `buy: [id: number, count: number]` — имя события и его данные.
- `ref<Product[]>([])` — тип указан, потому что из пустого массива его не вывести. У `total` он выводится сам.
- `find` может ничего не найти, поэтому без `if (product)` код не пройдёт проверку.

## Что находит проверка

`src/ProductCard.vue`:

```vue
<script setup lang="ts">
defineProps<{ name: string; price: number }>()
defineEmits<{ buy: [count: number] }>()
</script>

<template><p>{{ name.toUpperCase() }}: {{ price.toUpperCase() }}</p></template>
```

`src/App.vue`:

```vue
<script setup lang="ts">
import { ref } from 'vue'
import ProductCard from './ProductCard.vue'

const count = ref(1)
count.value = 'two'
const add = (text: string) => console.log(text)
</script>

<template>
  <ProductCard name="Tea" price="5" @buy="add" />
  <ProductCard name="Cup" />
</template>
```

```text
src/App.vue(6,1): error TS2322: Type 'string' is not assignable to type 'number'.
src/App.vue(11,27): error TS2322: Type 'string' is not assignable to type 'number'.
src/App.vue(11,38): error TS2322: Type '(text: string) => void' is not assignable to type '(count: number) => any'.
  Types of parameters 'text' and 'count' are incompatible.
    Type 'number' is not assignable to type 'string'.
src/App.vue(12,4): error TS2345: Argument of type '{ name: string; }' is not assignable to parameter of type '{ readonly name: string; readonly price: number; readonly onBuy?: ((count: number) => any) | undefined; } & VNodeProps & AllowedComponentProps & ComponentCustomProps & Record<...>'.
  Property 'price' is missing in type '{ name: string; }' but required in type '{ readonly name: string; readonly price: number; readonly onBuy?: ((count: number) => any) | undefined; }'.
src/ProductCard.vue(6,49): error TS2339: Property 'toUpperCase' does not exist on type 'number'.
```

Пять ошибок, и четыре из них — в шаблонах:

- в коде числу присвоили строку;
- обработчик ждёт текст, а событие передаёт число;
- `price="5"` — строка: для числа нужно `:price="5"`;
- у второй карточки нет обязательной цены;
- у числа нет `toUpperCase`.

Браузер и Vite показали бы такую страницу без возражений: сборщик просто удаляет типы. Проверку запускают отдельно: `npm run type-check` (внутри `vue-tsc`), обязательно и на сервере сборки. Редактору нужно расширение Vue (Official).

## Элементы и события браузера

```vue
<script setup lang="ts">
import { nextTick, ref, useTemplateRef } from 'vue'

const text = ref('')
const input = useTemplateRef('field')

function onInput(event: Event) {
  text.value = (event.target as HTMLInputElement).value
}
async function reset() {
  text.value = ''
  await nextTick()
  input.value?.focus()
}
</script>

<template>
  <input ref="field" :value="text" @input="onInput">
  <button @click="reset">Clear</button>
</template>
```

```text
> type tea
[tea] (Clear)
> click Clear
[] (Clear)
focused: input
```

- `useTemplateRef('field')` сам знает, что это `<input>`. До появления на странице там `null`, поэтому `?.`.
- У `event.target` общий тип: для значения поля нужно уточнение `as HTMLInputElement`. Чаще хватает `v-model`.

## Когда использовать

**Подходит:** любое приложение, которое проживёт больше месяца; библиотека; работа в команде.

**Не подходит, лучше взять другое:** страница без сборки → JavaScript с подсказками JSDoc.

| | TypeScript | JavaScript и JSDoc | Проверка props во время работы |
|---|---|---|---|
| Когда находит | при сборке | в редакторе | в браузере при разработке |
| Шаблоны | да, `vue-tsc` | частично | только props |
| Данные сервера | нет | нет | да, но лишь предупреждение |

## Попробуйте сами

<details>
<summary>Добавьте в `Product` обязательное поле `stock`. Что покажет проверка?</summary>


Ошибки у обоих товаров в массиве: поле не задано. Так типы находят все места для правки.


</details>

<details>
<summary>Напишите `emit('bought', 1)`. Что будет?</summary>


Ошибка: такого события нет в `defineEmits`.


</details>

<details>
<summary>Запустите `npm run dev` с ошибкой типов. Откроется ли страница?</summary>


Да: Vite не проверяет типы.


</details>

## Ошибки новичка

- ❌ `any`, чтобы замолчало → ✅ точный тип или `unknown` с проверкой.
- ❌ `price="5"` для числа → ✅ `:price="5"`.
- ❌ `ref([])` без типа → ✅ `ref<Product[]>([])`.
- ❌ Проверка только в редакторе → ✅ `vue-tsc` в сборке.

## Итоги

- Props и события — типизированный договор.
- Явный тип нужен пустым значениям.
- Проверяет `vue-tsc`, а не Vite.

**Дальше:** типы не скажут, верна ли сумма. Это проверяют тесты — [модуль 11](../11-testing/overview.ru.md).

## Связанные материалы

- [04 · Компоненты](../04-components/overview.ru.md)
- [TypeScript: обобщения](../../../typescript/modules/06-generics/overview.ru.md)
- [TypeScript: ошибки и проверка данных](../../../typescript/modules/13-errors-and-validation/overview.ru.md)

## Источники

- [TypeScript with Composition API](https://vuejs.org/guide/typescript/composition-api.html)
- [Using Vue with TypeScript](https://vuejs.org/guide/typescript/overview.html)
