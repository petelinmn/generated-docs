---
title: "01 · Первое приложение: экспертная теория"
lang: ru
track: vue
kind: module
doc: expert
slug: 01-first-app
part: 1
tags: [vue, sfc, vite, components]
versions: "Vue 3.5; Vite 8; create-vue (December 2026)"
status: draft
updated: 2027-01-01
---

# 01 · Первое приложение: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~1 ч

## Во что превращается компонент

Браузер не знает файлов `.vue`. Плагин `@vitejs/plugin-vue` передаёт их компилятору. Его можно вызвать самому в папке проекта: `node compile.ts`.

`compile.ts`:

```ts
import { compileScript, parse } from 'vue/compiler-sfc'

const source = `<script setup>
import { ref } from 'vue'
const count = ref(0)
</script>
<template><button @click="count++">In the cart: {{ count }}</button></template>`

const { descriptor } = parse(source, { filename: 'App.vue' })
const result = compileScript(descriptor, { id: 'app', inlineTemplate: true })
console.log(result.content)
```

```text
import { toDisplayString as _toDisplayString, openBlock as _openBlock, createElementBlock as _createElementBlock } from "vue"

import { ref } from 'vue'

export default {
  __name: 'App',
  setup(__props) {

const count = ref(0)

return (_ctx, _cache) => {
  return (_openBlock(), _createElementBlock("button", {
    onClick: _cache[0] || (_cache[0] = $event => (count.value++))
  }, "In the cart: " + _toDisplayString(count.value), 1 /* TEXT */))
}
}

}
```

- `<script setup>` стал функцией `setup`, которую Vue вызывает один раз на экземпляр.
- Шаблон стал функцией, возвращающей описание элементов (виртуальный DOM). Её Vue вызывает при каждом обновлении.
- `count` в шаблоне превратился в `count.value`: поэтому там `.value` не пишут.
- Число `1` в конце — подсказка компилятора: «меняется только текст», остальное при обновлении не сравнивают. Подробнее — [модуль 13](../13-rendering-and-performance/overview.ru.md).
- Обработчик сохранён в `_cache`, чтобы не создавать его заново.

## Как работает `scoped`

`scoped.ts`:

```ts
import { compileStyle } from 'vue/compiler-sfc'

const style = (source: string) =>
  compileStyle({ source, filename: 'App.vue', id: 'data-v-7ba5bd90', scoped: true }).code

console.log(style('h1 { color: green }'))
console.log(style('.card :deep(p) { margin: 0 }'))
console.log(style(':slotted(a) { color: red }'))
```

```text
h1[data-v-7ba5bd90] { color: green
}
.card[data-v-7ba5bd90] p { margin: 0
}
a[data-v-7ba5bd90-s] { color: red
}
```

Каждому элементу компонента добавляется атрибут `data-v-…`, и тот же атрибут дописывается в селектор. Стиль не выходит наружу, но корневой элемент дочернего компонента доступен родителю. Вглубь проникает `:deep()`, в содержимое слота — `:slotted()`. Есть и другие варианты: `<style module>` с объектом `$style`, `v-bind(color)` прямо в CSS.

## Сборки Vue

| Файл | Где применяют |
|---|---|
| `vue.runtime.esm-bundler.js` | по умолчанию в проекте с Vite: без компилятора шаблонов |
| `vue.esm-bundler.js` | если шаблоны приходят строкой `template: '…'` |
| `vue.esm-browser.prod.js` | страница без сборки, модули |
| `vue.global.prod.js` | страница без сборки, тег `<script>` |
| `vue.cjs.js` | Node.js, серверный рендеринг |

Строковый шаблон с обычной сборкой даёт пустую страницу и предупреждение `runtime compilation is not supported`.

Флаги `__VUE_OPTIONS_API__`, `__VUE_PROD_DEVTOOLS__`, `__VUE_PROD_HYDRATION_MISMATCH_DETAILS__` задаются в `define` сборщика. Первый со значением `false` убирает код Options API — если им не пользуются и библиотеки.

## Options API

Тот же компонент в прежнем стиле, который часто встречается в существующих проектах:

```vue
<script>
export default {
  data() {
    return { count: 0 }
  },
  computed: {
    label() {
      return `In the cart: ${this.count}`
    },
  },
  methods: {
    add() {
      this.count++
    },
  },
}
</script>

<template>
  <button @click="add">{{ label }}</button>
</template>
```

```text
(In the cart: 0)
> click In the cart: 0
(In the cart: 1)
```

| | Composition API | Options API |
|---|---|---|
| Организация | код по задачам | код по видам: `data`, `methods` |
| Доступ | переменные | `this` |
| Повторное использование | функции (composables) | примеси, с конфликтами имён |
| TypeScript | вывод типов без усилий | нужен `defineComponent` |

Options API не устарел и работает поверх того же механизма. Для новых проектов документация советует Composition API с `<script setup>`.

## Версии

Vue 3 вышел в 2020 году, Vue 2 не поддерживается с 31 декабря 2023 года. Vue 3.6 готовит новую систему реактивности и режим **Vapor** — компиляцию без виртуального DOM; на конец 2026 года это release candidate.

> ⚠️ Проверить: состояние Vue 3.6 меняется; перед использованием сверьтесь со списком выпусков.

## Подвохи

```vue
<script setup lang="ts">
const price = undefined
const cart = { tea: 2 }
const html = '<b>bold</b>'
</script>

<template>
  <p>price: "{{ price }}"</p>
  <p>{{ cart }}</p>
  <p>{{ html }}</p>
  <p>{{ typeof window }}</p>
</template>
```

```text
[Vue warn]: Property "window" was accessed during render but is not defined on instance.  at <App>
price: ""
{ "tea": 2 }
<b>bold</b>
undefined
```

- `undefined` и `null` выводятся пустой строкой — опечатка в данных незаметна.
- Объект выводится как JSON.
- Разметка из строки не исполняется; для неё есть `v-html` с [риском XSS](../../overview.ru.md).
- Шаблон видит не все глобальные объекты: `Math`, `Date`, `JSON` доступны, `window` — нет.

## Вопросы с собеседований

<details>
<summary>Что такое SFC?</summary>


Однофайловый компонент: логика, шаблон и стили в одном `.vue`. Компилируется в обычный модуль JavaScript.


</details>

<details>
<summary>Чем `<script setup>` отличается от `setup()`?</summary>


Это сокращённая запись: не нужны `return` и регистрация компонентов, работают `defineProps`, `defineEmits`, шаблон компилируется внутрь `setup`. Экземпляр закрыт снаружи по умолчанию.


</details>

<details>
<summary>Сколько раз выполняется код в `<script setup>`?</summary>


Один раз на каждый экземпляр компонента. Код, нужный один раз на модуль, помещают в обычный `<script>` рядом.


</details>

<details>
<summary>Почему в шаблоне не нужен `.value`?</summary>


Компилятор и прокси контекста разворачивают `ref` верхнего уровня.


</details>

<details>
<summary>Почему Vite так быстро стартует?</summary>


В разработке он отдаёт исходные модули по запросу браузера, зависимости собраны заранее. Не нужно собирать всё приложение до запуска.


</details>

<details>
<summary>Как работает `scoped`?</summary>


Атрибут `data-v-…` на элементах и в селекторах. Это изоляция на этапе сборки, а не Shadow DOM.


</details>

<details>
<summary>Что произойдёт с `{{ userInput }}`, если там `<script>`?</summary>


Будет выведен текст: значение вставляется как текстовый узел.


</details>

<details>
<summary>Где ловить все ошибки приложения?</summary>


`app.config.errorHandler` для ошибок внутри Vue, `window` `error` и `unhandledrejection` — для остальных.


</details>

<details>
<summary>Composition API или Options API?</summary>


Для нового кода — Composition API: логика по задачам, composables, типы. Смешивать в одном проекте можно.


</details>

<details>
<summary>Почему переменная окружения не видна в коде?</summary>


Нет префикса `VITE_` или сервер не перезапущен после изменения `.env`.


</details>

## Чек-лист code review

- Страница меняется через данные, а не через `document`.
- Стили компонента — `scoped` или модули.
- В `VITE_…` нет секретов.
- CI запускает `vue-tsc`, а не только сборку.
- Подключён обработчик ошибок.
- Options API и Composition API не смешаны в одном компоненте без причины.

## Связанные материалы

- [React: компоненты и JSX](../../../react/modules/01-components-and-jsx/overview.ru.md)
- [DOM и события](../../../javascript/modules/17-browser-dom-and-events/overview.ru.md)

## Источники

- [script setup](https://vuejs.org/api/sfc-script-setup.html)
- [SFC CSS Features](https://vuejs.org/api/sfc-css-features.html)
- [Compile-Time Flags](https://vuejs.org/api/compile-time-flags.html)
- [Vue releases](https://github.com/vuejs/core/releases)
