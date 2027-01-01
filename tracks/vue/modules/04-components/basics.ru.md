---
title: "04 · Компоненты: базовая теория"
lang: ru
track: vue
kind: module
doc: basics
slug: 04-components
part: 1
tags: [vue, components, props, slots, component-events]
versions: "Vue 3.5"
status: draft
updated: 2027-01-01
---

# 04 · Компоненты: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [шаблоны](../03-templates/overview.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Карточка товара нужна в каталоге, в избранном и в рекомендациях. Копия разметки в трёх местах разойдётся при первой же правке. После модуля читатель умеет:

- вынести часть страницы в компонент и передать ему данные;
- сообщить родителю о действии;
- вставить внутрь компонента свою разметку;
- сделать поле с `v-model`.

## Модель: начальник и исполнитель

Родитель — начальник: он хранит данные и выдаёт исполнителю карточку с заданием (**props**). Исполнитель не переписывает карточку, а докладывает: «покупатель нажал „Купить“» (**событие**). Решение и изменение данных — за начальником.

```mermaid
flowchart TB
  P["App: products, inCart"] -->|"props: name, price, stock"| C["ProductCard"]
  C -->|"событие buy"| P
```

Поэтому всегда понятно, где искать причину изменения: у владельца данных.

## Props и события

`src/components/ProductCard.vue`:

```vue
<script setup lang="ts">
defineProps<{ name: string; price: number; stock: number }>()
const emit = defineEmits<{ buy: [count: number] }>()
</script>

<template>
  <article>
    <h2>{{ name }}</h2>
    <p>{{ price }}</p>
    <button :disabled="stock === 0" @click="emit('buy', 1)">Buy</button>
  </article>
</template>
```

`src/App.vue`:

```vue
<script setup lang="ts">
import { ref } from 'vue'
import ProductCard from './components/ProductCard.vue'

const products = ref([
  { id: 1, name: 'Green tea', price: 250, stock: 2 },
  { id: 2, name: 'Cup', price: 90, stock: 0 },
])
const inCart = ref(0)

function buy(product: { stock: number }, count: number) {
  product.stock -= count
  inCart.value += count
}
</script>

<template>
  <p>In the cart: {{ inCart }}</p>
  <ProductCard
    v-for="product in products"
    :key="product.id"
    :name="product.name"
    :price="product.price"
    :stock="product.stock"
    @buy="(count) => buy(product, count)"
  />
</template>
```

```text
In the cart: 0
Green tea
250
(Buy)
Cup
90
(Buy, disabled)
> click Buy
> click Buy
In the cart: 2
Green tea
250
(Buy, disabled)
Cup
90
(Buy, disabled)
```

- `defineProps<{…}>()` перечисляет параметры с типами. Импортировать функцию не нужно: это подсказка компилятору.
- `defineEmits` объявляет события и данные при них: `buy` приходит с числом.
- Карточка не знает о корзине, поэтому годится и для избранного.
- После второй покупки родитель уменьшил `stock` до нуля, и кнопка в карточке стала недоступна: новые props пришли сами.

Имя компонента пишут в PascalCase, чтобы отличать от тегов HTML.

### Менять props нельзя

`src/components/BadStepper.vue`:

```vue
<script setup lang="ts">
const props = defineProps<{ count: number }>()

function add() {
  // @ts-expect-error a prop is read-only
  props.count++
}
</script>

<template>
  <button @click="add">{{ count }}</button>
</template>
```

`src/App.vue`:

```vue
<script setup lang="ts">
import BadStepper from './components/BadStepper.vue'
</script>

<template>
  <BadStepper :count="1" />
</template>
```

```text
> click 1
[Vue warn] Set operation on key "count" failed: target is readonly. { count: 1 }
(1)
```

Vue предупредил и оставил значение прежним. TypeScript сообщает об этом ещё в редакторе; здесь его ошибка подавлена специально. Нужно сообщить о желании изменить — событием или через `v-model`.

## `v-model` у своего компонента

Связка «получить значение и сообщить о новом» встречается у каждого поля. Для неё есть `defineModel`:

`src/components/QuantityStepper.vue`:

```vue
<script setup lang="ts">
const count = defineModel<number>({ required: true })
</script>

<template>
  <button :disabled="count <= 1" @click="count--">−</button>
  {{ count }}
  <button @click="count++">+</button>
</template>
```

`src/App.vue`:

```vue
<script setup lang="ts">
import { ref } from 'vue'
import QuantityStepper from './components/QuantityStepper.vue'

const tea = ref(1)
</script>

<template>
  <QuantityStepper v-model="tea" />
  <p>To pay: {{ tea * 250 }}</p>
</template>
```

```text
(−, disabled) 1 (+)
To pay: 250
> click +
> click +
(−) 3 (+)
To pay: 750
```

`count` внутри компонента читается и меняется как `ref`. При записи Vue отправляет событие, и меняется `tea` у родителя.

## Слоты

`src/components/BasePanel.vue`:

```vue
<script setup lang="ts">
defineProps<{ title: string }>()
</script>

<template>
  <section>
    <h2>{{ title }}</h2>
    <slot>Nothing here yet</slot>
    <footer v-if="$slots.footer"><slot name="footer" /></footer>
  </section>
</template>
```

`src/App.vue`:

```vue
<script setup lang="ts">
import BasePanel from './components/BasePanel.vue'
</script>

<template>
  <BasePanel title="Cart">
    <p>Green tea × 2</p>
    <template #footer>
      <button>Checkout</button>
    </template>
  </BasePanel>
  <BasePanel title="Favorites" />
</template>
```

```text
Cart
Green tea × 2
(Checkout)
Favorites
Nothing here yet
```

- Разметка между тегами попадает на место `<slot>`. Текст внутри `<slot>` — запасной.
- У именованного слота есть `name`; родитель пишет `<template #footer>`.
- Содержимое слота принадлежит родителю и видит его переменные.

## Когда использовать

**Подходит:** повторяющаяся часть интерфейса; самостоятельная часть большой страницы; общая рамка: окно, панель, поле.

**Не подходит, лучше взять другое:**

- повторяется логика без разметки → [composable](../../overview.ru.md);
- данные проходят через много уровней → `provide` и `inject` или [общее состояние](../../overview.ru.md);
- кусок встречается один раз и мал → оставить на месте.

| Способ связи | Направление | Пример |
|---|---|---|
| props | вниз | цена в карточку |
| событие | вверх | нажали «Купить» |
| `v-model` | в обе стороны | поле, счётчик |
| слот | разметка вниз | содержимое окна |

В [React](../../../react/modules/02-props-and-composition/overview.ru.md) событию соответствует функция в props, слоту — `children`.

## Попробуйте сами

<details>
<summary>Забудьте передать `price`. Что произойдёт?</summary>


Редактор и `vue-tsc` покажут ошибку, в консоли будет предупреждение `Missing required prop`, на странице — пустое место.


</details>

<details>
<summary>Напишите `@Buy` или `@buy-now` для события `buyNow`. Сработает ли?</summary>


`@buy-now` сработает: kebab-case соответствует camelCase. `@Buy` для события `buy` — нет.


</details>

<details>
<summary>Вставьте в панель слот без `<template>`, а кнопку — с `#footer`. Можно ли так?</summary>


Да: всё без имени попадает в слот по умолчанию. Так и сделано в примере.


</details>

## Ошибки новичка

- ❌ `props.count++` → ✅ событие или `defineModel`.
- ❌ `count="5"` для числа → ✅ `:count="5"`.
- ❌ Передавать функцию-обработчик через props → ✅ `defineEmits`.
- ❌ Компонент с двадцатью параметрами → ✅ слоты или разделение.

## Итоги

- Вниз — props, вверх — события, внутрь — слоты.
- Меняет данные только владелец.
- `defineModel` связывает значение в обе стороны.

**Дальше:** как выполнить код при появлении компонента и вынести общую логику — [модуль 05](../05-lifecycle-and-composables/overview.ru.md).

## Связанные материалы

- [03 · Шаблоны](../03-templates/overview.ru.md)
- [React: props и композиция](../../../react/modules/02-props-and-composition/overview.ru.md)

## Источники

- [Props](https://vuejs.org/guide/components/props.html)
- [Component Events](https://vuejs.org/guide/components/events.html)
- [Component v-model](https://vuejs.org/guide/components/v-model.html)
- [Slots](https://vuejs.org/guide/components/slots.html)
