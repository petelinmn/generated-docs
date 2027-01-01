---
title: "13 · Рендеринг и производительность"
lang: ru
track: vue
kind: module
doc: overview
slug: 13-rendering-and-performance
part: 3
levels: [1, 2, 3, 4]
tags: [vue, performance, virtual-dom, compiler, lazy-loading, virtualization]
versions: "Vue 3.5"
status: draft
updated: 2027-01-01
---

# 13 · Рендеринг и производительность

🌐 **Русский** · [English](overview.en.md)

> Сначала измерьте, потом ускоряйте. Чаще всего дело не в Vue, а в размере файлов и длине списков.

## Коротко

Модуль о том, как шаблон становится страницей, что при изменении выполняется заново и где ускорение окупается.

## Ключевые идеи

- Шаблон компилируется в функцию, функция возвращает описание, Vue сравнивает его с прежним.
- Обновляется компонент, который прочитал изменённые данные, а не всё дерево.
- Компилятор заранее помечает изменяемые места.
- Длинный список — показывать только видимую часть.
- Код редких экранов загружать по требованию.

## Минимальный пример

`mini.ts`:

```ts
import { compileTemplate } from 'vue/compiler-sfc'

const source = '<p>Price: <b>{{ price }}</b></p>'
const { code } = compileTemplate({ source, filename: 'App.vue', id: 'app' })
console.log(code.slice(code.indexOf('return (')).replace(/\n}\s*$/, ''))
```

```text
return (_openBlock(), _createElementBlock("p", null, [
    _cache[0] || (_cache[0] = _createTextVNode("Price: ", -1 /* CACHED */)),
    _createElementVNode("b", null, _toDisplayString(_ctx.price), 1 /* TEXT */)
  ]))
```

## Когда использовать и когда нет

| Симптом | Средство |
|---|---|
| долго открывается | ленивая загрузка, меньше библиотек |
| тормозит прокрутка списка | виртуальный список |
| ввод отзывается с задержкой | вынести компонент, `computed`, задержка |
| всё быстро | ничего не делать |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | путь от шаблона до страницы, что обновляется и почему |
| [2. Продвинутая теория](advanced.ru.md) | стабильные props, `v-memo`, длинные списки, ленивая загрузка |
| [3. Экспертная теория](expert.ru.md) | флаги и блоки компилятора, сравнение списков, Vapor Mode, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn vue 13-rendering-and-performance level 5` |
| 6. Тесты | пока не создан — `/learn vue 13-rendering-and-performance level 6` |

## Связанные материалы

- [12 · Устройство реактивности](../12-reactivity-internals/overview.ru.md)
- [React: производительность](../../../react/modules/11-performance/overview.ru.md)
- [Веб-платформа: Web Vitals](../../../web-platform/modules/14-web-vitals/overview.ru.md)
