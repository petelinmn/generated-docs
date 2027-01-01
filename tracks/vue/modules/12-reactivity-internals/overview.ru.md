---
title: "12 · Устройство реактивности"
lang: ru
track: vue
kind: module
doc: overview
slug: 12-reactivity-internals
part: 3
levels: [1, 2, 3, 4]
tags: [vue, reactivity, proxy, dependency-tracking, scheduler]
versions: "Vue 3.5"
status: draft
updated: 2027-01-01
---

# 12 · Устройство реактивности

🌐 **Русский** · [English](overview.en.md)

> Чтение запоминает, кто читает. Запись сообщает всем, кто читал.

## Коротко

Модуль о том, что происходит внутри `ref`, `reactive`, `computed` и наблюдателей, — и почему некоторые обновления не срабатывают.

## Ключевые идеи

- Вся система держится на перехвате чтения и записи.
- Подписка собирается заново при каждом запуске эффекта.
- `computed` ленив и помнит результат.
- Изменения копятся в очереди, DOM обновляется один раз.
- Proxy — другой объект, не исходный; отсюда почти все подвохи.

## Минимальный пример

`mini.ts`:

```ts
import { ref, watchEffect } from 'vue'

const price = ref(5)
const count = ref(1)
watchEffect(() => console.log('total', price.value * count.value), { flush: 'sync' })
count.value = 3
```

```text
total 5
total 15
```

## Когда использовать и когда нет

| Задача | Знание устройства |
|---|---|
| обычный компонент | не обязательно |
| обновление не срабатывает | помогает найти причину |
| большие данные на странице | подскажет `shallowRef` и `markRaw` |
| своя библиотека composables | необходимо |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | своя реактивность в сорок строк: чтение, запись, подписка |
| [2. Продвинутая теория](advanced.ru.md) | ленивый `computed`, очередь обновлений, `flush`, отладка |
| [3. Экспертная теория](expert.ru.md) | версии и связи, области, `customRef`, пределы proxy, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn vue 12-reactivity-internals level 5` |
| 6. Тесты | пока не создан — `/learn vue 12-reactivity-internals level 6` |

## Связанные материалы

- [02 · Реактивность](../02-reactivity/overview.ru.md)
- [JavaScript: метапрограммирование](../../../javascript/modules/18-metaprogramming/overview.ru.md)
