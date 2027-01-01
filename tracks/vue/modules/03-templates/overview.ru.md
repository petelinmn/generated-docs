---
title: "03 · Шаблоны"
lang: ru
track: vue
kind: module
doc: overview
slug: 03-templates
part: 1
levels: [1, 2, 3, 4]
tags: [vue, templates, directives, lists, events]
versions: "Vue 3.5"
status: draft
updated: 2027-01-01
---

# 03 · Шаблоны

🌐 **Русский** · [English](overview.en.md)

> Директивы — атрибуты с приставкой `v-`: показать по условию, повторить для списка, связать с данными, обработать событие.

## Коротко

Модуль о языке шаблонов: условия, списки, события, классы и стили — всё, из чего собирается каталог товаров.

## Ключевые идеи

- `v-if` создаёт и удаляет элемент, `v-show` только прячет.
- `v-for` повторяет элемент; `:key` — устойчивый идентификатор записи, не номер.
- `@событие.модификатор` заменяет `preventDefault` и проверку клавиш.
- `:class` и `:style` принимают объекты.
- Сложную логику из шаблона выносят в `computed`.

## Минимальный пример

```vue
<script setup lang="ts">
const products = [
  { id: 1, name: 'Green tea', stock: 7 },
  { id: 2, name: 'Cup', stock: 0 },
]
</script>

<template>
  <ul>
    <li v-for="product in products" :key="product.id">
      {{ product.name }}
      <strong v-if="product.stock === 0">sold out</strong>
    </li>
  </ul>
</template>
```

```text
• Green tea
• Cup sold out
```

## Когда использовать и когда нет

| Задача | Средство |
|---|---|
| показать или убрать часть страницы | `v-if` |
| часто переключать видимость | `v-show` |
| список | `v-for` с `:key` |
| вывести готовый HTML из своей системы | `v-html` |
| отфильтровать и отсортировать | `computed`, а не шаблон |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | `v-if`, `v-for` и `key`, события, классы и стили |
| [2. Продвинутая теория](advanced.ru.md) | модификаторы, `v-show`, `v-html`, свои директивы, динамические имена |
| [3. Экспертная теория](expert.ru.md) | справочник директив, что делает `key`, `v-memo`, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn vue 03-templates level 5` |
| 6. Тесты | пока не создан — `/learn vue 03-templates level 6` |

## Связанные материалы

- [02 · Реактивность](../02-reactivity/overview.ru.md)
- [React: списки и ключи](../../../react/modules/04-lists-and-keys/overview.ru.md)
