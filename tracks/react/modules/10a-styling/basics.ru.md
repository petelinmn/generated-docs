---
title: "Стилизация компонентов: базовая теория"
lang: ru
track: react
kind: module
doc: basics
slug: 10a-styling
part: 2
tags: [react, css, css-modules, styling, design-tokens]
versions: "React 19.3, Vite 8"
status: draft
updated: 2026-12-29
---

# Стилизация компонентов: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [props](../02-props-and-composition/basics.ru.md), основы CSS · **Время:** ~1 ч

## О чём этот модуль

Компоненты из прошлых модулей выглядят как текст без оформления. К концу модуля читатель умеет подключать стили к компоненту, менять классы по props, изолировать имена через CSS Modules и решать, когда нужен атрибут `style`. Сквозной пример — карточка товара в магазине.

## Подготовка

Проект на Vite: `npm create vite@latest teashop -- --template react-ts`, затем `npm install` и `npm run dev`. CSS-файлы и CSS Modules Vite понимает без настройки.

## Модель: этикетки и наклейка на месте

`className` — этикетка на коробке: правила, как выглядят коробки с такой этикеткой, записаны отдельно, в CSS. `style` — наклейка, написанная от руки на одной коробке: быстро, но правило живёт только здесь.

```mermaid
flowchart LR
  P["props and state"] --> C["component"]
  C -->|className| S["CSS file: rules"]
  C -->|style| E["this element only"]
  S --> D["DOM element"]
  E --> D
```

## Классы

Атрибут называется `className`, потому что `class` — ключевое слово JavaScript. Значение — строка, и её можно вычислить:

```tsx
const cx = (...names: (string | false | undefined)[]) => names.filter(Boolean).join(' ');

for (const [sale, soldOut] of [[false, false], [true, false], [true, true]]) {
  console.log(JSON.stringify(cx('card', sale && 'card--sale', soldOut && 'card--sold-out')));
}
```

```text
"card"
"card card--sale"
"card card--sale card--sold-out"
```

Функция `cx` отбрасывает `false` и `undefined`. Без неё шаблонная строка подставит их как текст:

```tsx
renderToStaticMarkup(<div className={`card ${false && 'sale'} ${undefined}`} />);
// <div class="card false undefined"></div>
```

В проектах вместо своей `cx` часто берут пакет `clsx` — он делает то же самое.

## CSS Modules

Обычный импорт `import './card.css'` добавляет правила на всю страницу: класс `.title` из одного файла подействует и на чужой заголовок. CSS Module — файл с именем `*.module.css`; импорт возвращает объект «имя в файле → настоящее имя в странице».

```css
/* Card.module.css */
.card { padding: 8px }
.title-big { color: green }
```

```js
import s from './Card.module.css';
console.log(JSON.stringify(s));
```

После сборки Vite 8 объект выглядит так:

```text
{"card":"_card_11kco_1","title-big":"_title-big_11kco_2"}
```

В CSS те же классы переименованы, поэтому два файла с классом `.card` не сталкиваются. Суффикс зависит от проекта, и писать такие имена руками нельзя. Имя с дефисом читается как `s['title-big']`.

## Атрибут style

```tsx
renderToStaticMarkup(
  <div style={{ width: 200, lineHeight: 1.5, zIndex: 2, fontSize: 16, '--gap': 8, '--pad': '8px' } as React.CSSProperties}>x</div>,
);
```

```text
<div style="width:200px;line-height:1.5;z-index:2;font-size:16px;--gap:8;--pad:8px">x</div>
```

Разбор:

- имена свойств пишутся в camelCase: `lineHeight` → `line-height`;
- к числу React добавляет `px`, но не для безразмерных свойств (`lineHeight`, `zIndex`);
- для пользовательских свойств (`--gap`) `px` не добавляется: единицу пишите сами.

## Когда использовать

| Способ | Подходит | Не подходит |
|---|---|---|
| Глобальный CSS | сброс стилей, типографика, токены | стили отдельных компонентов |
| CSS Modules | компоненты приложения | стили, зависящие от десятков значений |
| `style` | значения из данных: ширина, координаты | `:hover`, медиазапросы, темы |
| Utility-классы (Tailwind) | быстрая вёрстка с общей шкалой | команда, не готовая к длинным `className` |

## Попробуйте сами

<details>
<summary>Напишите <code>style={{ lineHeight: '24' }}</code> строкой. Что изменится?</summary>

Строка передаётся как есть: получится `line-height:24`, то есть в 24 раза больше размера шрифта, а не 24 пикселя.

</details>

<details>
<summary>Два CSS Module объявляют класс <code>.card</code>. Кто победит?</summary>

Никто: после сборки это два разных класса.

</details>

## Ошибки новичка

- ❌ `class="card"` в JSX → ✅ `className`.
- ❌ `style="color: red"` → ✅ объект `style={{ color: 'red' }}`.
- ❌ `className={\`card ${sale && 'sale'}\`}` → ✅ отфильтровать ложные значения.

## Итоги

- Оформление живёт в CSS, компонент выбирает классы.
- CSS Modules дают локальные имена без дополнительных библиотек.
- `style` — для значений, известных только во время работы.

**Дальше:** как оформить варианты и темы без разрастания условий — в [продвинутой теории](advanced.ru.md).

## Связанные материалы

- [Props и композиция](../02-props-and-composition/basics.ru.md)

## Источники

- [React: Adding Styles](https://react.dev/learn#adding-styles)
- [react.dev: common props, style](https://react.dev/reference/react-dom/components/common#applying-css-styles)
- [Vite: CSS Modules](https://vite.dev/guide/features#css-modules)
