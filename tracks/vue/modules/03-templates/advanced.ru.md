---
title: "03 · Шаблоны: продвинутая теория"
lang: ru
track: vue
kind: module
doc: advanced
slug: 03-templates
part: 1
tags: [vue, templates, directives, lists, events]
versions: "Vue 3.5"
status: draft
updated: 2027-01-01
---

# 03 · Шаблоны: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~1 ч

## `v-show` и `v-if` изнутри

```vue
<script setup lang="ts">
import { ref } from 'vue'

const open = ref(false)
</script>

<template>
  <button @click="open = !open">Details</button>
  <p v-show="open">v-show</p>
  <p v-if="open">v-if</p>
</template>
```

```text
<button>Details</button><p style="display: none;">v-show</p><!--v-if-->
> click Details
<button>Details</button><p style="">v-show</p><p>v-if</p>
```

`v-show` оставил элемент со стилем, `v-if` поставил на его место комментарий-метку. Для редко нужного тяжёлого содержимого выгоднее `v-if`, для вкладок и меню, которые щёлкают туда-сюда, — `v-show`.

## Модификаторы событий

```vue
<script setup lang="ts">
import { ref } from 'vue'

const log = ref<string[]>([])
</script>

<template>
  <div @click.self="log.push('background')" @click="log.push('card')">
    <button @click.stop="log.push('button, stop')">Buy</button>
    <a href="/tea" @click.prevent="log.push('link, prevent')">About</a>
    <button @click.once="log.push('once')">Once</button>
  </div>
  <input @keydown.ctrl.enter="log.push('ctrl+enter')" @keydown.exact.enter="log.push('enter')">
  <p>{{ log }}</p>
</template>
```

```text
> click Buy
> click About
> click Once
> click Once
> press Enter
> press Enter
[ "button, stop", "link, prevent", "card", "once", "card", "card", "enter", "ctrl+enter" ]
```

Нажатие «Buy» не дошло до карточки: `stop`. Ссылка не открылась, но событие всплыло. `once` сработал один раз, хотя карточка получила оба нажатия. `exact` не пропускает сочетания с Ctrl.

| Модификатор | Действие |
|---|---|
| `.stop`, `.prevent` | `stopPropagation`, `preventDefault` |
| `.self` | только если нажат сам элемент |
| `.once` | один раз |
| `.capture`, `.passive` | фаза перехвата; обещание не отменять прокрутку |
| `.enter`, `.esc`, `.tab`, `.space`, `.up` … | клавиша; подходит любое имя `key` в kebab-case |
| `.ctrl`, `.alt`, `.shift`, `.meta`, `.exact` | сочетания |
| `.left`, `.right`, `.middle` | кнопка мыши |

Порядок важен: `@click.prevent.self` отменит действие при любом нажатии, `@click.self.prevent` — только при нажатии на сам элемент.

## Готовый HTML: `v-html`

```vue
<script setup lang="ts">
const fromEditor = '<b>Fresh</b> tea'
const fromVisitor = '<img src=x onerror="steal()">'
</script>

<template>
  <p v-html="fromEditor"></p>
  <p>{{ fromVisitor }}</p>
</template>
```

```text
<p><b>Fresh</b> tea</p><p>&lt;img src=x onerror="steal()"&gt;</p>
```

`{{ }}` экранирует, `v-html` вставляет как есть. Текст посетителя через `v-html` — прямая дорога к [XSS](../../overview.ru.md). Годится только для доверенного или очищенного (DOMPurify) содержимого. Стили `scoped` на вставленное не действуют.

## Своя директива

```vue
<script setup lang="ts">
import { ref, type Directive } from 'vue'

const vFocus: Directive<HTMLInputElement> = {
  mounted: (element) => element.focus(),
}
const vMoney: Directive<HTMLElement, number> = (element, { value, modifiers }) => {
  element.textContent = value.toFixed(modifiers.round ? 0 : 2) + ' RUB'
}
const price = ref(249.5)
</script>

<template>
  <input v-focus class="search">
  <p v-money="price"></p>
  <p v-money.round="price"></p>
  <button @click="price *= 2">Double</button>
</template>
```

```text
focused: search
[]
249.50 RUB
250 RUB
(Double)
> click Double
[]
499.00 RUB
499 RUB
(Double)
```

Директива нужна, когда требуется прямая работа с элементом: фокус, измерение, подключение библиотеки. Переменная `vFocus` в `<script setup>` становится директивой `v-focus`. Функция вместо объекта вызывается при создании и при каждом обновлении. Если задачу решает компонент или composable, берут их.

Хуки директивы: `created`, `beforeMount`, `mounted`, `beforeUpdate`, `updated`, `beforeUnmount`, `unmounted`.

## Динамические имена

```vue
<script setup lang="ts">
import { ref } from 'vue'

const attribute = 'title'
const event = 'click'
const all = { id: 'buy', type: 'button', 'data-product': 5 } as const
const level = ref(2)
</script>

<template>
  <button v-bind="all" :[attribute]="'Add to the cart'" @[event]="level++">Buy</button>
  <component :is="`h${level}`">Heading</component>
</template>
```

```text
<button id="buy" type="button" data-product="5" title="Add to the cart">Buy</button><h2>Heading</h2>
> click Buy
<button id="buy" type="button" data-product="5" title="Add to the cart">Buy</button><h3>Heading</h3>
```

`v-bind="объект"` раскладывает все поля в атрибуты. В квадратных скобках — имя из переменной. `<component :is>` выбирает тег или компонент.

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| `:key="Math.random()"` | элементы создаются заново при каждом обновлении | устойчивый `id` |
| функция с тяжёлым расчётом в `{{ }}` | выполняется при каждом рендеринге | `computed` |
| `<div @click>` вместо кнопки | недоступно с клавиатуры | `<button type="button">` |
| `v-html` с данными пользователя | выполнение чужого кода | `{{ }}` или очистка |

## Связанные материалы

- [02 · Реактивность](../02-reactivity/overview.ru.md)
- [React: списки и ключи](../../../react/modules/04-lists-and-keys/overview.ru.md)

## Источники

- [Event Modifiers](https://vuejs.org/guide/essentials/event-handling.html#event-modifiers)
- [Custom Directives](https://vuejs.org/guide/reusability/custom-directives.html)
- [Built-in Directives](https://vuejs.org/api/built-in-directives.html)
