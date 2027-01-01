---
title: "02 · Реактивность"
lang: ru
track: vue
kind: module
doc: overview
slug: 02-reactivity
part: 1
levels: [1, 2, 3, 4]
tags: [vue, reactivity, computed, watchers]
versions: "Vue 3.5"
status: draft
updated: 2027-01-01
---

# 02 · Реактивность

🌐 **Русский** · [English](overview.en.md)

> Реактивные данные помнят, кто их читал, и при изменении сообщают об этом. Поэтому страница, суммы и побочные действия обновляются сами.

## Коротко

Модуль о четырёх инструментах: `ref` и `reactive` хранят состояние, `computed` вычисляет производное, `watch` выполняет действие в ответ на изменение.

## Ключевые идеи

- `ref` подходит для любого значения; в коде — `.value`.
- `computed` пересчитывается, только когда изменились его источники, и хранит результат.
- Вложенные изменения тоже отслеживаются.
- `watch` — для действий: сохранить, запросить, записать в журнал. Для вычислений — `computed`.
- Страница обновляется не сразу, а одной порцией после всех изменений.

## Минимальный пример

```vue
<script setup lang="ts">
import { computed, ref } from 'vue'

const count = ref(2)
const price = 250
const total = computed(() => count.value * price)
</script>

<template>
  <p>{{ count }} × {{ price }} = {{ total }}</p>
  <button @click="count++">Add</button>
</template>
```

```text
2 × 250 = 500
(Add)
> click Add
3 × 250 = 750
(Add)
```

## Когда использовать и когда нет

| Задача | Средство |
|---|---|
| значение, которое меняется и видно на странице | `ref` |
| значение, которое выводится из других | `computed` |
| действие при изменении | `watch` |
| константа | обычная переменная |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | `ref`, `reactive`, `computed`, `watch` |
| [2. Продвинутая теория](advanced.ru.md) | `watchEffect`, источники и параметры `watch`, отмена, момент обновления |
| [3. Экспертная теория](expert.ru.md) | справочник, `shallowRef`, `customRef`, области эффектов, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn vue 02-reactivity level 5` |
| 6. Тесты | пока не создан — `/learn vue 02-reactivity level 6` |

## Связанные материалы

- [01 · Первое приложение](../01-first-app/overview.ru.md)
- [React: состояние и события](../../../react/modules/03-state-and-events/overview.ru.md)
- [RxJS](../../../rxjs/overview.ru.md)
