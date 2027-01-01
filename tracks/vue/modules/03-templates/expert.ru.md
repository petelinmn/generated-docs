---
title: "03 · Шаблоны: экспертная теория"
lang: ru
track: vue
kind: module
doc: expert
slug: 03-templates
part: 1
tags: [vue, templates, directives, lists, events]
versions: "Vue 3.5"
status: draft
updated: 2027-01-01
---

# 03 · Шаблоны: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~45 мин

## Справочник директив

| Директива | Назначение |
|---|---|
| `v-text`, `v-html` | текст или HTML целиком вместо содержимого |
| `v-show` | видимость через `display` |
| `v-if`, `v-else-if`, `v-else` | создание и удаление |
| `v-for` | массив, объект, число, строка, любой итерируемый объект |
| `v-on` (`@`) | событие; объект `v-on="{ click: f }"` |
| `v-bind` (`:`) | атрибут; модификаторы `.prop`, `.attr`, `.camel`; сокращение `:id` для `:id="id"` |
| `v-model` | двусторонняя связь, [модуль 06](../06-forms/overview.ru.md) |
| `v-slot` (`#`) | содержимое слота |
| `v-pre` | не компилировать содержимое |
| `v-once` | вывести один раз |
| `v-memo` | не обновлять, пока список значений прежний |
| `v-cloak` | скрыть до компиляции; нужна без сборки |

Если `v-if` и `v-for` стоят на одном элементе, `v-if` имеет приоритет и не видит переменной цикла.

## Что делает `key`

При обновлении списка Vue сравнивает ключи: совпавшие элементы переставляет, исчезнувшие удаляет, новые создаёт. Без ключа элементы обновляются на месте. Ключ полезен и вне списка — чтобы заставить создать элемент заново:

```vue
<script setup lang="ts">
import { ref } from 'vue'

const client = ref(1)
</script>

<template>
  <button @click="client++">Next client</button>
  <p>same element: <input class="a"></p>
  <p>new element: <input :key="client" class="b"></p>
</template>
```

```text
> type Ann
> type Ann
(Next client)
same element: [Ann]
new element: [Ann]
> click Next client
(Next client)
same element: [Ann]
new element: []
```

Поле с ключом очистилось: смена ключа означает «это другой элемент». Так сбрасывают форму при переходе к другому клиенту.

## `v-memo`

```vue
<script setup lang="ts">
import { ref } from 'vue'

const rows = ref(Array.from({ length: 3 }, (_, i) => ({ id: i, name: `Product ${i}` })))
const selected = ref(0)
const draws: Record<string, number> = { plain: 0, memo: 0 }
function label(kind: string, name: string) {
  draws[kind]!++
  return name
}
</script>

<template>
  <p v-for="row in rows" :key="row.id" @click="selected = row.id">
    {{ label('plain', row.name) }} {{ row.id === selected }}
  </p>
  <p v-for="row in rows" :key="row.id" v-memo="[row.id === selected, row.name]">
    {{ label('memo', row.name) }} {{ row.id === selected }}
  </p>
  <button @click="console.log(JSON.stringify(draws))">Count</button>
</template>
```

```text
> select row 1
> click Count
{"plain":6,"memo":5}
```

При смене выбранной строки обычный список перерисован целиком (3 + 3 вызова), а в списке с `v-memo` — только две изменившиеся строки. Смысл есть при сотнях и тысячах строк; при забытой зависимости строка перестанет обновляться.

## Атрибуты и значения

```vue
<script setup lang="ts">
const count = 0
const matrix = [[1, 2], [3]]
</script>

<template>
  <p v-if="count">never shown for zero</p>
  <p :title="undefined" :hidden="false" :data-count="0">attributes</p>
  <p v-for="n in 3" :key="n">{{ n }}</p>
  <template v-for="(row, i) in matrix" :key="i">
    <span v-for="cell in row" :key="cell">[{{ cell }}]</span>
  </template>
  <p v-for="(value, name) in { tea: 250, cup: 90 }" :key="name">{{ name }}={{ value }}</p>
</template>
```

```text
<!--v-if--><p data-count="0">attributes</p><p>1</p><p>2</p><p>3</p><span>[1]</span><span>[2]</span><span>[3]</span><p>tea=250</p><p>cup=90</p>
```

- `0` ложно: `v-if="count"` скроет ноль.
- `undefined` и `null` убирают атрибут. `false` убирает логические атрибуты (`hidden`, `disabled`), но для `data-*` и `aria-*` выводится строка `"false"`.
- `v-for="n in 3"` считает с единицы.
- Вложенный список: ключ на `<template v-for>`.
- У объекта порядок параметров — значение, имя, номер.

## Область видимости выражений

Выражение видит переменные `<script setup>` и список разрешённых глобальных имён (`Math`, `Date`, `JSON`, `Intl`, `console` и другие). Дополнить его можно через `app.config.globalProperties`. `$event` — событие в обработчике, `$el`, `$refs`, `$slots`, `$attrs` — встроенные поля.

Встроенный обработчик с вызовом `add(1)` компилируется в стрелочную функцию; имя `add` передаётся как есть и получает событие.

## Вопросы с собеседований

<details>
<summary>Зачем `key` и почему не номер?</summary>


Чтобы сопоставить элементы с записями. При вставке, удалении и сортировке номера меняют владельца, и состояние элементов достаётся чужим записям.


</details>

<details>
<summary>`v-if` или `v-show`?</summary>


`v-if` — редкие изменения и тяжёлое содержимое; `v-show` — частые переключения.


</details>

<details>
<summary>Почему `v-if` с `v-for` на одном элементе — ошибка?</summary>


Приоритет у `v-if`, переменная цикла ему недоступна. Фильтруют в `computed` или оборачивают в `<template v-for>`.


</details>

<details>
<summary>Чем `@click="f"` отличается от `@click="f()"`?</summary>


Первый передаёт событие, второй вызывает без аргументов; событие доступно как `$event`.


</details>

<details>
<summary>Как сбросить состояние дочернего компонента?</summary>


Сменить ему `key`.


</details>

<details>
<summary>Когда нужна своя директива?</summary>


Для повторяемой низкоуровневой работы с элементом. Для разметки — компонент, для логики — composable.


</details>

<details>
<summary>Безопасен ли `v-html` с текстом из своей базы?</summary>


Только если текст туда попал от доверенных авторов или очищен. Иначе это хранимый XSS.


</details>

<details>
<summary>Что такое `<template>` внутри шаблона?</summary>


Невидимая группа для `v-if`, `v-for` и слотов. Исключение: без директив это обычный элемент HTML `<template>`.


</details>

<details>
<summary>Как назначить класс по условию вместе с постоянным?</summary>


`class="card"` и `:class="{ active: isActive }"` объединяются.


</details>

<details>
<summary>Почему тяжёлая функция в шаблоне вредна?</summary>


Она выполняется при каждом обновлении компонента, даже если её данные не менялись.


</details>

## Чек-лист code review

- Ключи устойчивы и уникальны.
- Фильтрация и сортировка — в `computed`.
- Пустой список и загрузка показаны.
- Нажимаемые элементы — кнопки и ссылки.
- `v-html` обоснован, источник назван.
- Директивы убирают за собой в `unmounted`.
- Формы отправляются через `@submit.prevent`.

## Связанные материалы

- [02 · Реактивность](../02-reactivity/overview.ru.md)
- [React: списки и ключи](../../../react/modules/04-lists-and-keys/overview.ru.md)

## Источники

- [Built-in Directives](https://vuejs.org/api/built-in-directives.html)
- [Built-in Special Attributes: key](https://vuejs.org/api/built-in-special-attributes.html)
- [v-memo](https://vuejs.org/api/built-in-directives.html#v-memo)
