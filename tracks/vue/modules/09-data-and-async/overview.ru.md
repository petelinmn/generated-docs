---
title: "09 · Данные с сервера"
lang: ru
track: vue
kind: module
doc: overview
slug: 09-data-and-async
part: 2
levels: [1, 2, 3, 4]
tags: [vue, data-fetching, async, abort-controller, tanstack-query, suspense]
versions: "Vue 3.5; TanStack Query 5"
status: draft
updated: 2027-01-01
---

# 09 · Данные с сервера

🌐 **Русский** · [English](overview.en.md)

> У запроса четыре исхода: загрузка, ошибка, пусто, данные. Покажите каждый.

## Коротко

Модуль о получении данных: состояния запроса, отмена устаревших ответов, кеш и изменение данных на сервере.

## Ключевые идеи

- `fetch` не считает ответ 500 ошибкой: проверяйте `response.ok`.
- Ответы приходят не в том порядке, в котором отправлены запросы: прежний отменяют.
- Данные сервера в браузере — копия с ограниченным сроком годности.
- После изменения копию обновляют.
- Независимые запросы запускают одновременно.

## Минимальный пример

```vue
<script setup lang="ts">
import { onMounted, ref } from 'vue'

const names = ref<string[]>()
onMounted(async () => {
  const response = await fetch('/api/names')
  names.value = await response.json()
})
</script>

<template><p>{{ names ? names.join(', ') : 'Loading…' }}</p></template>
```

```text
Loading…
> the answer came
Tea, Cup
```

## Когда использовать и когда нет

| Задача | Средство |
|---|---|
| один-два запроса на странице | `fetch` и свой composable |
| много экранов с общими данными | TanStack Query, Pinia Colada |
| готовый HTML с данными | Nuxt: `useFetch` |
| постоянный поток событий | `EventSource`, WebSocket |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | запрос, загрузка, ошибка, пусто |
| [2. Продвинутая теория](advanced.ru.md) | гонки и отмена, composable, кеш TanStack Query, изменение данных |
| [3. Экспертная теория](expert.ru.md) | `Suspense`, стратегии загрузки, повторы, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn vue 09-data-and-async level 5` |
| 6. Тесты | пока не создан — `/learn vue 09-data-and-async level 6` |

## Связанные материалы

- [08 · Общее состояние](../08-state/overview.ru.md)
- [React: TanStack Query](../../../react/libraries/tanstack-query/overview.ru.md)
- [JavaScript: промисы и async/await](../../../javascript/modules/12-promises-and-async-await/overview.ru.md)
