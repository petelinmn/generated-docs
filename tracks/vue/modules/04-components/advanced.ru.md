---
title: "04 · Компоненты: продвинутая теория"
lang: ru
track: vue
kind: module
doc: advanced
slug: 04-components
part: 1
tags: [vue, components, props, slots, component-events]
versions: "Vue 3.5"
status: draft
updated: 2027-01-01
---

# 04 · Компоненты: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~1 ч

## Значения по умолчанию и проверка

`src/components/PriceTag.vue`:

```vue
<script setup lang="ts">
const { currency = 'RUB', tags = [] } = defineProps<{
  amount: number
  currency?: string
  tags?: string[]
  large?: boolean
}>()
</script>

<template>
  <p>{{ amount }} {{ currency }}, tags: {{ tags.length }}, large: {{ large }}</p>
</template>
```

`src/App.vue`:

```vue
<script setup lang="ts">
import PriceTag from './components/PriceTag.vue'

const fromServer: any = { amount: '250' }
</script>

<template>
  <PriceTag :amount="250" />
  <PriceTag :amount="90" currency="USD" large />
  <PriceTag :amount="fromServer.amount" />
</template>
```

```text
[Vue warn]: Invalid prop: type check failed for prop "amount". Expected Number with value 250, got String with value "250".  at <PriceTag amount="250" >  at <App>
250 RUB, tags: 0, large: false
90 USD, tags: 0, large: true
250 RUB, tags: 0, large: false
```

- С Vue 3.5 деструктуризация `defineProps` остаётся реактивной, а `=` задаёт значение по умолчанию.
- Логический параметр без значения равен `false`, а не `undefined`.
- Третий случай: с сервера пришла строка. Тип TypeScript обманут через `any`, но Vue в разработке проверил значение и предупредил.

Деструктурированное имя в `watch` и при передаче в функцию оборачивают: `watch(() => currency, …)`.

Правила сложнее типа записывают объектом: `defineProps({ size: { type: Number, validator: (v) => v > 0 } })`.

## Атрибуты, которых нет в props

`src/components/BaseField.vue`:

```vue
<script setup lang="ts">
defineOptions({ inheritAttrs: false })
defineProps<{ label: string }>()
const text = defineModel<string>()
</script>

<template>
  <label>
    {{ label }}
    <input v-model="text" v-bind="$attrs">
  </label>
</template>
```

`src/App.vue`:

```vue
<script setup lang="ts">
import { ref } from 'vue'
import BaseField from './components/BaseField.vue'

const phone = ref('')
</script>

<template>
  <BaseField v-model="phone" label="Phone" type="tel" maxlength="12" class="wide" />
</template>
```

```text
<label>Phone <input type="tel" maxlength="12" class="wide"></label>
```

Всё, что не объявлено в props и событиях (`class`, `type`, `maxlength`, `@click`), попадает на корневой элемент. Если поле обёрнуто в `label`, атрибуты нужны полю: `inheritAttrs: false` отключает перенос, `v-bind="$attrs"` ставит их на место.

## Слоты с данными

`src/components/DataList.vue`:

```vue
<script setup lang="ts" generic="T extends { id: number }">
defineProps<{ items: T[] }>()
defineSlots<{
  default(props: { item: T; index: number }): unknown
  empty(): unknown
}>()
</script>

<template>
  <slot v-if="items.length === 0" name="empty" />
  <ul v-else>
    <li v-for="(item, index) in items" :key="item.id">
      <slot :item="item" :index="index" />
    </li>
  </ul>
</template>
```

`src/App.vue`:

```vue
<script setup lang="ts">
import DataList from './components/DataList.vue'

const products = [{ id: 1, name: 'Green tea' }, { id: 2, name: 'Cup' }]
</script>

<template>
  <DataList :items="products" v-slot="{ item, index }">
    {{ index + 1 }}) {{ item.name }}
  </DataList>
  <DataList :items="[]">
    <template #empty>No orders</template>
  </DataList>
</template>
```

```text
• 1) Green tea
• 2) Cup
No orders
```

Компонент отдаёт слоту `item` и `index`, родитель решает, как их показать. `generic` сохраняет тип: редактор знает, что у `item` есть `name`. Так строят таблицы, списки, выпадающие меню.

## Несколько `v-model` и преобразование

`src/components/PriceRange.vue`:

```vue
<script setup lang="ts">
const from = defineModel<number>('from', { default: 0 })
const [to, modifiers] = defineModel<number, 'round'>('to', {
  default: 1000,
  set: (value) => (modifiers.round ? Math.round(value / 100) * 100 : value),
})
</script>

<template>
  <input v-model.number="from">
  <input v-model.number="to">
</template>
```

`src/App.vue`:

```vue
<script setup lang="ts">
import { ref } from 'vue'
import PriceRange from './components/PriceRange.vue'

const from = ref(100)
const to = ref(500)
</script>

<template>
  <PriceRange v-model:from="from" v-model:to.round="to" />
  <p>{{ from }} to {{ to }}</p>
</template>
```

```text
> type 150
> type 680
150 to 700
```

Имя после двоеточия различает модели, `set` преобразует записываемое, модификатор `.round` включает округление.

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| менять поле объекта из props | родитель меняется незаметно | событие |
| `default: []` в объектной записи | ошибка компиляции | `default: () => []` |
| `defineModel({ default: 1 })` и `undefined` у родителя | значения расходятся | задать значение у родителя |
| `class` на компоненте с двумя корнями | класс пропадёт с предупреждением | `v-bind="$attrs"` |

## Связанные материалы

- [03 · Шаблоны](../03-templates/overview.ru.md)
- [React: props и композиция](../../../react/modules/02-props-and-composition/overview.ru.md)

## Источники

- [Props: Validation](https://vuejs.org/guide/components/props.html#prop-validation)
- [Fallthrough Attributes](https://vuejs.org/guide/components/attrs.html)
- [Scoped Slots](https://vuejs.org/guide/components/slots.html#scoped-slots)
