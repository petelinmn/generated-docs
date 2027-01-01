---
title: "04 · Компоненты: экспертная теория"
lang: ru
track: vue
kind: module
doc: expert
slug: 04-components
part: 1
tags: [vue, components, props, slots, component-events]
versions: "Vue 3.5"
status: draft
updated: 2027-01-01
---

# 04 · Компоненты: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~1 ч

## Справочник макросов

| Макрос | Назначение |
|---|---|
| `defineProps`, `withDefaults` | параметры; второй — значения по умолчанию без деструктуризации |
| `defineEmits` | события и их данные |
| `defineModel` | `v-model`: параметр и событие `update:имя` |
| `defineSlots` | типы слотов |
| `defineExpose` | что доступно родителю через `ref` |
| `defineOptions` | имя, `inheritAttrs` |
| `useAttrs`, `useSlots` | то же, что `$attrs`, `$slots`, в коде (обычные функции) |

`v-model="x"` на компоненте — это `:modelValue="x" @update:modelValue="v => x = v"`.

## `KeepAlive`: не терять состояние

`src/components/NoteTab.vue`:

```vue
<script setup lang="ts">
import { onActivated, onDeactivated, onUnmounted, ref } from 'vue'

const note = ref('')
onActivated(() => console.log('activated'))
onDeactivated(() => console.log('deactivated'))
onUnmounted(() => console.log('removed'))
</script>

<template>
  <input v-model="note" placeholder="Note">
</template>
```

`src/App.vue`:

```vue
<script setup lang="ts">
import { ref } from 'vue'
import NoteTab from './components/NoteTab.vue'

const open = ref(true)
</script>

<template>
  <button @click="open = !open">Switch</button>
  <KeepAlive><NoteTab v-if="open" /></KeepAlive>
</template>
```

```text
activated
> type call Ann
> click Switch
deactivated
> click Switch
activated
(Switch) [call Ann]
```

Компонент убран со страницы, но не уничтожен: текст сохранился. Параметры `include`, `exclude`, `max` ограничивают кеш. Активация срабатывает и при первом показе.

## `Teleport` и асинхронный компонент

`src/components/ConfirmDialog.vue`:

```vue
<script setup lang="ts">
const open = defineModel<boolean>('open', { default: false })
const emit = defineEmits<{ confirm: [] }>()

function confirm() {
  emit('confirm')
  open.value = false
}
</script>

<template>
  <Teleport to="body">
    <div v-if="open" role="dialog" aria-modal="true">
      <p><slot /></p>
      <button @click="confirm">Yes</button>
      <button @click="open = false">No</button>
    </div>
  </Teleport>
</template>
```

`src/App.vue`:

```vue
<script setup lang="ts">
import { defineAsyncComponent, ref } from 'vue'

const ConfirmDialog = defineAsyncComponent(() => import('./components/ConfirmDialog.vue'))
const open = ref(false)
const cleared = ref(false)
</script>

<template>
  <button @click="open = true">Clear the cart</button>
  <ConfirmDialog v-if="open" v-model:open="open" @confirm="cleared = true">Remove everything?</ConfirmDialog>
  <p>{{ cleared ? 'empty' : '2 products' }}</p>
</template>
```

```text
> click Clear the cart
(Clear the cart)
2 products
Remove everything?
(Yes) (No)
inside #app: false
> click Yes
(Clear the cart)
empty
```

- `Teleport` выводит разметку в `body`: окно не обрежет `overflow` и не перекроет `z-index` предка. Логически компонент остаётся на месте, props и события работают.
- `defineAsyncComponent` загружает код окна при первом показе. Можно задать `loadingComponent`, `errorComponent`, `delay`, `timeout`.
- Настоящему окну нужны ещё удержание фокуса и закрытие по Esc; элемент `<dialog>` с `showModal()` даёт их сам.

`Transition` и `TransitionGroup` добавляют классы для анимации появления, `Suspense` ждёт асинхронный `setup` (экспериментальный).

## Подвохи

`src/components/GoodsItem.vue`:

```vue
<script setup lang="ts">
import { ref } from 'vue'

const props = defineProps<{ initial: number; sale?: boolean }>()
const count = ref(props.initial)
const secret = ref(42)
defineExpose({ reset: () => (count.value = 0) })
</script>

<template>
  <p>{{ count }}, sale: {{ sale }}, secret: {{ secret }}</p>
</template>
```

`src/App.vue`:

```vue
<script setup lang="ts">
import { ref, useTemplateRef } from 'vue'
import GoodsItem from './components/GoodsItem.vue'

const start = ref(5)
const item = useTemplateRef('item')
</script>

<template>
  <GoodsItem ref="item" :initial="start" @click="console.log('a native click')" />
  <button @click="start = 10">Change the prop</button>
  <button @click="item?.reset()">Reset</button>
  <button @click="console.log(Object.keys(item!).join())">Keys</button>
</template>
```

```text
5, sale: false, secret: 42
> click Change the prop
5, sale: false, secret: 42
> click Reset
0, sale: false, secret: 42
> click the text
a native click
```

- `ref(props.initial)` копирует значение один раз: изменение параметра не видно. Если нужна связь — `computed` или `watch`.
- Компонент со `<script setup>` закрыт: снаружи доступно только то, что в `defineExpose`.
- `@click` на компоненте без события `click` в `defineEmits` вешается на корневой элемент.

## Вопросы с собеседований

<details>
<summary>Почему поток данных односторонний?</summary>


Чтобы изменение имело одного владельца и его было легко найти.


</details>

<details>
<summary>Как работает `v-model` на компоненте?</summary>


Параметр `modelValue` и событие `update:modelValue`; `defineModel` создаёт оба.


</details>

<details>
<summary>Можно ли менять объект, пришедший в props?</summary>


Технически вложенные поля меняются, и предупреждения не будет. Так делать не стоит: родитель не знает об изменении.


</details>

<details>
<summary>Что такое слот с областью видимости?</summary>


Слот, которому дочерний компонент передаёт данные для разметки родителя.


</details>

<details>
<summary>Что происходит с неизвестными атрибутами?</summary>


Переносятся на единственный корневой элемент, если не отключено `inheritAttrs`.


</details>

<details>
<summary>Как вызвать метод дочернего компонента?</summary>


`useTemplateRef` и `defineExpose`. Сначала стоит проверить, не хватит ли props.


</details>

<details>
<summary>Зачем `Teleport`?</summary>


Вывести окно или подсказку вне контейнера с обрезкой и своим порядком слоёв.


</details>

<details>
<summary>Чем `KeepAlive` отличается от `v-show`?</summary>


Убирает DOM со страницы, но хранит экземпляр; работает с компонентами и имеет хуки `onActivated` и `onDeactivated`.


</details>

<details>
<summary>Когда объявлять событие в `defineEmits`?</summary>


Всегда: это документация, проверка типов, и слушатель не попадёт на корневой элемент второй раз.


</details>

<details>
<summary>Как передать данные через много уровней?</summary>


`provide` и `inject` для поддерева, Pinia — для всего приложения, слоты — чтобы убрать промежуточные уровни.


</details>

## Чек-лист code review

- Props не изменяются, в том числе вложенные поля.
- События объявлены и названы по случившемуся.
- Необязательные параметры имеют значения по умолчанию.
- Базовые компоненты пропускают атрибуты к полю.
- `defineExpose` минимален.
- Локальная копия props сделана намеренно.
- Тяжёлые и редкие части загружаются асинхронно.

## Связанные материалы

- [03 · Шаблоны](../03-templates/overview.ru.md)
- [React: props и композиция](../../../react/modules/02-props-and-composition/overview.ru.md)

## Источники

- [script setup: макросы](https://vuejs.org/api/sfc-script-setup.html)
- [KeepAlive](https://vuejs.org/guide/built-ins/keep-alive.html)
- [Teleport](https://vuejs.org/guide/built-ins/teleport.html)
- [Async Components](https://vuejs.org/guide/components/async.html)
