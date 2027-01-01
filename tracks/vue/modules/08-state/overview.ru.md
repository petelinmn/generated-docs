---
title: "08 · Общее состояние"
lang: ru
track: vue
kind: module
doc: overview
slug: 08-state
part: 2
levels: [1, 2, 3, 4]
tags: [vue, state-management, pinia, provide-inject, store]
versions: "Vue 3.5; Pinia 4.1"
status: draft
updated: 2027-01-01
---

# 08 · Общее состояние

🌐 **Русский** · [English](overview.en.md)

> Держите состояние как можно ближе к месту, где оно нужно. В хранилище — только то, что нужно далёким частям приложения.

## Коротко

Модуль о том, где хранить данные: в компоненте, у общего предка, через `provide` и `inject` или в хранилище Pinia.

## Ключевые идеи

- Сначала `ref` в компоненте, затем общий предок, затем `provide`, и лишь потом хранилище.
- Хранилище — composable с одним экземпляром на приложение: состояние, вычисляемые значения, действия.
- Меняют состояние через действия: видно, что и почему произошло.
- Деструктурировать хранилище — только через `storeToRefs`.
- Ответы сервера — это кеш, а не состояние: для них есть отдельные средства.

## Минимальный пример

`mini.ts`:

```ts
import { computed, ref } from 'vue'
import { createPinia, defineStore, setActivePinia } from 'pinia'

const useCart = defineStore('cart', () => {
  const count = ref(0)
  const empty = computed(() => count.value === 0)
  const add = () => { count.value++ }
  return { count, empty, add }
})

setActivePinia(createPinia())
const cart = useCart()
cart.add()
console.log(cart.count, cart.empty, useCart() === cart)
```

```text
1 false true
```

## Когда использовать и когда нет

| Данные | Место |
|---|---|
| открыт ли список | `ref` в компоненте |
| форма из нескольких полей | компонент формы |
| тема, язык | `provide` или хранилище |
| корзина, пользователь | Pinia |
| поиск, страница списка | адрес |
| товары с сервера | запрос с кешем |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | где хранить данные, `provide` и `inject`, хранилище Pinia |
| [2. Продвинутая теория](advanced.ru.md) | сохранение, действия с сервером, откат, связи хранилищ |
| [3. Экспертная теория](expert.ru.md) | справочник Pinia, плагины, SSR, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn vue 08-state level 5` |
| 6. Тесты | пока не создан — `/learn vue 08-state level 6` |

## Связанные материалы

- [05 · Жизненный цикл и composables](../05-lifecycle-and-composables/overview.ru.md)
- [React: контекст и редьюсеры](../../../react/modules/08-context-and-reducers/overview.ru.md)
- [React: Zustand](../../../react/libraries/zustand/overview.ru.md)
