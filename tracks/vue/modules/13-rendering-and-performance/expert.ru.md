---
title: "13 · Рендеринг и производительность: экспертная теория"
lang: ru
track: vue
kind: module
doc: expert
slug: 13-rendering-and-performance
part: 3
tags: [vue, performance, virtual-dom, compiler, lazy-loading, virtualization]
versions: "Vue 3.5"
status: draft
updated: 2027-01-01
---

# 13 · Рендеринг и производительность: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~50 мин

## Подсказки компилятора

`flags.ts`:

```ts
import { compileTemplate } from 'vue/compiler-sfc'

const source = `<section>
  <h1 class="big">Cart</h1><p>Free delivery</p>
  <p :class="kind">{{ total }}</p>
  <input :value="text">
  <i v-for="n in list" :key="n">{{ n }}</i>
</section>`
const { code } = compileTemplate({ source, filename: 'App.vue', id: 'app' })
console.log(code.slice(code.indexOf('return (')).replace(/\n}\s*$/, ''))
```

```text
return (_openBlock(), _createElementBlock("section", null, [
    _cache[0] || (_cache[0] = _createElementVNode("h1", { class: "big" }, "Cart", -1 /* CACHED */)),
    _cache[1] || (_cache[1] = _createElementVNode("p", null, "Free delivery", -1 /* CACHED */)),
    _createElementVNode("p", {
      class: _normalizeClass(_ctx.kind)
    }, _toDisplayString(_ctx.total), 3 /* TEXT, CLASS */),
    _createElementVNode("input", { value: _ctx.text }, null, 8 /* PROPS */, _hoisted_1),
    (_openBlock(true), _createElementBlock(_Fragment, null, _renderList(_ctx.list, (n) => {
      return (_openBlock(), _createElementBlock("i", { key: n }, _toDisplayString(n), 1 /* TEXT */))
    }), 128 /* KEYED_FRAGMENT */))
  ]))
```

| Приём | Что даёт |
|---|---|
| флаг (`1 /* TEXT */`, `2 /* CLASS */`, `8 /* PROPS */`) | проверять только названное |
| блок (`openBlock`, `createElementBlock`) | плоский список изменяемых узлов: неизменные не обходятся |
| вынос неизменного (`_cache[0]`) | описание создаётся один раз |
| `KEYED_FRAGMENT` | список сравнивается по ключам |
| запоминание обработчиков | `@click` не создаёт новых props |

Поэтому стоимость обновления зависит от числа изменяемых мест, а не от размера шаблона. Написанная вручную функция `h(…)` таких подсказок не имеет и сравнивается целиком.

`v-if` и `v-for` образуют собственные блоки: внутри них состав узлов может меняться.

## Как сравниваются списки

`src/App.vue`:

```vue
<script setup lang="ts">
import { ref } from 'vue'

const names = ref(['a', 'b', 'c', 'd'])
</script>

<template><div id="list"><span v-for="name in names" :key="name">{{ name }}</span></div><button @click="names = ['d', 'a', 'b', 'c']">Move</button></template>
```

```text
> click Move
dabc moved: d
```

Переместили только `d`, хотя сменились позиции всех. Порядок действий:

1. пропустить совпадающее начало и конец;
2. удалить ключи, которых больше нет, создать новые;
3. среди оставшихся найти самую длинную возрастающую последовательность прежних позиций — эти элементы не трогать;
4. остальные переместить.

Без ключей Vue переписывает содержимое по порядку: быстро для простого текста и неверно для полей с вводом.

## Vapor Mode

Режим компиляции без виртуального DOM: шаблон превращается в прямые операции с элементами, а каждое выражение — в отдельный эффект. Включается для компонента (`<script setup vapor>`), работает вместе с обычными. Выигрыш — память и скорость на страницах со множеством компонентов. Режим входит в Vue 3.6.

> ⚠️ Проверить: Vapor Mode описан по заметкам к предварительным выпускам 3.6; в примерах Vue 3.5, где его нет, он не запускался.

## Справочник

| Средство | Когда |
|---|---|
| `v-once`, `v-memo` | неизменное; длинные списки |
| `KeepAlive` с `max` | сохранить состояние вкладок |
| `shallowRef` | большие данные |
| `defineAsyncComponent`, `import()` | редкий код |
| `hydrateOnVisible` и другие (3.5) | отложить оживление серверного HTML |
| функциональный компонент | множество простых строк |
| `app.config.performance` | метки в Performance |
| `__VUE_OPTIONS_API__: false` | убрать из сборки Options API |

## Подвохи

- **Ключ из номера** при вставке в начало заставляет обновить весь список.
- **`v-memo` внутри `v-for`** должен стоять на том же элементе.
- **Слот без `:key`** — содержимое слота рисует дочерний компонент, но данные читает родительская область.
- **Чтение размеров в цикле** (`offsetHeight` между записями) вынуждает браузер считать раскладку каждый раз.
- **`KeepAlive` без `max`** копит страницы в памяти.
- **Абстракции не бесплатны:** компонент-обёртка на каждую строку из тысячи — ещё тысяча экземпляров.

## Вопросы с собеседований

<details>
<summary>Что такое виртуальный DOM?</summary>


Дерево описаний в памяти; новое сравнивается с прежним, в DOM попадают только отличия.


</details>

<details>
<summary>Чем рендеринг Vue отличается от React?</summary>


Обновляется лишь компонент, прочитавший данные; шаблон компилируется с подсказками, что может измениться.


</details>

<details>
<summary>Зачем `key`?</summary>


Опознать элемент между обновлениями: переместить, а не переписать, и сохранить его состояние.


</details>

<details>
<summary>Когда применять `v-memo`?</summary>


На больших списках после замера, перечислив все зависимости строки.


</details>

<details>
<summary>Чем `v-if` отличается от `v-show` по скорости?</summary>


`v-if` не создаёт лишнего, но переключается дорого; `v-show` создаёт сразу и переключается дёшево.


</details>

<details>
<summary>Как показать 100 000 строк?</summary>


Виртуальный список или разбивка на страницы, данные — в `shallowRef`.


</details>

<details>
<summary>Как уменьшить первую загрузку?</summary>


Ленивые маршруты и тяжёлые компоненты, проверка состава сборки, замена крупных библиотек.


</details>

<details>
<summary>Что такое Vapor Mode?</summary>


Компиляция без виртуального DOM: выражения шаблона обновляют свои узлы напрямую.


</details>

<details>
<summary>Почему неизменные части шаблона ничего не стоят при обновлении?</summary>


Компилятор выносит их и не включает в список изменяемых узлов блока.


</details>

<details>
<summary>Как найти причину медленного нажатия?</summary>


Запись в Performance на рабочей сборке: расчёт, отрисовка или раскладка; затем точечное лечение.


</details>

## Чек-лист code review

- Ускорение подтверждено замером до и после.
- В шаблоне нет тяжёлых вычислений.
- В строку списка передаётся готовый признак.
- Ключи постоянные и уникальные.
- Длинные списки ограничены.
- Редкие экраны загружаются лениво.
- Новая библиотека оправдывает свой размер.

## Связанные материалы

- [12 · Устройство реактивности](../12-reactivity-internals/overview.ru.md)
- [React: производительность](../../../react/modules/11-performance/overview.ru.md)
- [Веб-платформа: Web Vitals](../../../web-platform/modules/14-web-vitals/overview.ru.md)

## Источники

- [Compiler-Informed Virtual DOM](https://vuejs.org/guide/extras/rendering-mechanism.html#compiler-informed-virtual-dom)
- [Vue Core releases](https://github.com/vuejs/core/releases)
- [patchFlags.ts](https://github.com/vuejs/core/blob/main/packages/shared/src/patchFlags.ts)
