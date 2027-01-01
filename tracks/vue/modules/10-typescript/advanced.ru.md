---
title: "10 · TypeScript: продвинутая теория"
lang: ru
track: vue
kind: module
doc: advanced
slug: 10-typescript
part: 2
tags: [vue, typescript, generics, type-checking, vue-tsc]
versions: "Vue 3.5; TypeScript 6.0; vue-tsc 3.4"
status: draft
updated: 2027-01-01
---

# 10 · TypeScript: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md), [обобщения](../../../typescript/modules/06-generics/overview.ru.md) · **Время:** ~1 ч

## Обобщённый компонент

Список выбора для городов, товаров, людей:

`src/SelectList.vue`:

```vue
<script setup lang="ts" generic="T extends { id: number }">
defineProps<{ items: T[]; label: (item: T) => string }>()
const selected = defineModel<T>()
</script>

<template>
  <ul>
    <li v-for="item in items" :key="item.id">
      <button :disabled="item.id === selected?.id" @click="selected = item">{{ label(item) }}</button>
    </li>
  </ul>
</template>
```

`src/App.vue`:

```vue
<script setup lang="ts">
import { ref } from 'vue'
import SelectList from './SelectList.vue'

const cities = [
  { id: 1, name: 'Riga', zip: 'LV-1001' },
  { id: 2, name: 'Tartu', zip: '50050' },
]
const city = ref(cities[0])
</script>

<template>
  <SelectList v-model="city" :items="cities" :label="(item) => item.name" />
  <p>Zip: {{ city?.zip }}</p>
</template>
```

```text
• (Riga, disabled)
• (Tartu)
Zip: LV-1001
> click Tartu
• (Riga)
• (Tartu, disabled)
Zip: 50050
```

`generic="T extends { id: number }"` объявляет параметр типа. Vue выводит его из `items`: в `label` элемент уже город, а в `v-model` нельзя передать товар. Без обобщения пришлось бы писать `any` и терять подсказки.

## Props, зависящие друг от друга

`src/AppLink.vue`:

```vue
<script setup lang="ts">
type Props = { text: string } & (
  | { kind: 'link'; href: string }
  | { kind: 'button'; disabled?: boolean }
)
const props = defineProps<Props>()
</script>

<template>
  <a v-if="props.kind === 'link'" :href="props.href">{{ text }}</a>
  <button v-else :disabled="props.disabled">{{ text }}</button>
</template>
```

`src/App.vue`:

```vue
<script setup lang="ts">
import AppLink from './AppLink.vue'
</script>

<template>
  <AppLink kind="link" text="Catalog" href="/" />
  <AppLink kind="link" text="Cart" />
</template>
```

```text
src/App.vue(7,4): error TS2345: Argument of type '{ kind: "link"; text: string; }' is not assignable to parameter of type '((({ readonly text: string; readonly kind: "link"; readonly href: string; } | { readonly text: string; readonly kind: "button"; readonly disabled?: boolean | undefined; }) & VNodeProps) & AllowedComponentProps & ComponentCustomProps) & Record<...>'.
  Type '{ kind: "link"; text: string; }' is not assignable to type '{ readonly text: string; readonly kind: "link"; readonly href: string; } & VNodeProps & AllowedComponentProps & ComponentCustomProps & Record<...>'.
    Property 'href' is missing in type '{ kind: "link"; text: string; }' but required in type '{ readonly text: string; readonly kind: "link"; readonly href: string; }'.
```

У ссылки обязателен `href`, у кнопки его нет. Размеченное объединение выражает это точно, а набор необязательных полей позволил бы бессмысленные сочетания. В шаблоне используется `props.kind`: так TypeScript сужает весь объект.

## Слоты

`src/DataTable.vue`:

```vue
<script setup lang="ts" generic="Row extends Record<string, unknown>">
defineProps<{ rows: Row[] }>()
defineSlots<{
  row(props: { row: Row; index: number }): unknown
  empty?(): unknown
}>()
</script>

<template>
  <slot v-if="!rows.length" name="empty">Nothing here</slot>
  <p v-for="(row, index) in rows" :key="index"><slot name="row" :row :index /></p>
</template>
```

`src/App.vue`:

```vue
<script setup lang="ts">
import DataTable from './DataTable.vue'

const orders = [{ number: 7, sum: 17 }, { number: 8, sum: 5 }]
</script>

<template>
  <DataTable :rows="orders">
    <template #row="{ row, index }">{{ index + 1 }}. Order {{ row.number }}: {{ row.sum.toFixed(2) }} €</template>
  </DataTable>
  <DataTable :rows="[]" />
</template>
```

```text
1. Order 7: 17.00 €
2. Order 8: 5.00 €
Nothing here
```

`defineSlots` описывает, что получит содержимое слота: в шаблоне родителя у `row` есть `number` и `sum`. Во время работы `defineSlots` ничего не делает.

## Типы composable

`src/useStorage.ts`:

```ts
import { ref, toValue, watch, type MaybeRefOrGetter, type Ref } from 'vue'

export function useStorage<T>(key: MaybeRefOrGetter<string>, initial: T, check: (value: unknown) => value is T): Ref<T> {
  const read = (): T => {
    try {
      const value: unknown = JSON.parse(localStorage.getItem(toValue(key)) ?? 'null')
      return check(value) ? value : initial
    } catch {
      return initial
    }
  }
  const state = ref(read()) as Ref<T>
  watch(state, (value) => localStorage.setItem(toValue(key), JSON.stringify(value)), { deep: true })
  return state
}
```

`src/App.vue`:

```vue
<script setup lang="ts">
import { useStorage } from './useStorage'

const size = useStorage('size', 20, (value) => typeof value === 'number')
</script>

<template><button @click="size += 10">{{ size }} per page</button></template>
```

```text
(20 per page)
> click size
(30 per page)
30
```

- `MaybeRefOrGetter<string>` принимает значение, `ref` или функцию.
- Прочитанное — `unknown`, а проверку даёт вызывающий: `value is T`. С версии 5.5 TypeScript выводит такой предикат из `typeof value === 'number'` сам.
- `as Ref<T>` нужен потому, что `ref` от обобщённого типа возвращает `Ref<UnwrapRef<T>>`.

## Где типы не помогают

`src/ProductCard.vue`:

```vue
<script setup lang="ts">
defineProps<{ name: string; price: number }>()
</script>

<template><p>{{ name }}: {{ price.toFixed(2) }}</p></template>
```

`src/App.vue`:

```vue
<script setup lang="ts">
import { ref } from 'vue'
import ProductCard from './ProductCard.vue'

type Product = { name: string; price: number }
const product = ref<Product>()
fetch('/api/product')
  .then((response) => response.json())
  .then((data: Product) => { product.value = data })
  .catch(() => {})
</script>

<template><ProductCard v-if="product" v-bind="product" /></template>
```

```text
[Vue warn]: Invalid prop: type check failed for prop "price". Expected Number with value 0, got Null  at <ProductCard key=0 name="Tea" price=null >  at <App>
[Vue warn]: Unhandled error during execution of render function  at <ProductCard key=0 name="Tea" price=null >  at <App>
[Vue warn]: Unhandled error during execution of component update  at <App>
Cannot read properties of null (reading 'toFixed')
page: ""
```

Тип обещал число, сервер прислал `null`: сначала предупреждение Vue о props, затем ошибка при отрисовке, страница пуста. `(data: Product)` — не проверка, а слово разработчика. На границе ставят схему — см. упражнение 4.

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| `as` вместо проверки данных | сбой далеко от причины | схема на границе |
| десяток необязательных props | невозможные сочетания | объединение вариантов |
| типы скопированы из сервера вручную | расхождение | генерация из OpenAPI |
| `!` после `find` | падение на отсутствующем | явная ветка |

## Связанные материалы

- [04 · Компоненты](../04-components/overview.ru.md)
- [TypeScript: обобщения](../../../typescript/modules/06-generics/overview.ru.md)
- [TypeScript: ошибки и проверка данных](../../../typescript/modules/13-errors-and-validation/overview.ru.md)

## Источники

- [Generics](https://vuejs.org/api/sfc-script-setup.html#generics)
- [defineSlots](https://vuejs.org/api/sfc-script-setup.html#defineslots)
- [MaybeRefOrGetter](https://vuejs.org/api/utility-types.html#maybereforgetter)
