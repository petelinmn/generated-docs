---
title: "Каскад и селекторы: продвинутая теория"
lang: ru
track: web-platform
kind: module
doc: advanced
slug: 03-css-cascade-and-selectors
part: 1
tags: [web-platform, css, cascade, specificity, selectors, inheritance, custom-properties]
versions: "CSS Cascading and Inheritance Level 5; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Каскад и селекторы: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Слои, переменные и новые селекторы

```html
<!doctype html>
<html lang="en">
<head>
  <meta charset="utf-8">
  <title>Layers</title>
  <style>
    @layer reset, components, utilities;

    @layer components {
      #cart .total { color: rgb(0, 0, 139); }
      .badge { color: rgb(128, 0, 128) !important; }
    }
    @layer utilities {
      .text-red { color: rgb(178, 34, 34); }
      .badge { color: rgb(255, 140, 0) !important; }
    }
    .note { color: rgb(105, 105, 105); }
    @layer utilities { .note { color: rgb(0, 128, 128); } }

    :root { --accent: rgb(0, 100, 0); --gap: 8px; }
    .promo { --accent: rgb(178, 34, 34); }
    .link { color: var(--accent); margin-left: var(--missing, 4px); }
    .broken { color: rgb(0, 0, 139); }
    .broken { color: var(--gap); }

    .card:has(img) { border: 2px solid; }
    .card { & h3 { font-size: 20px; } }

    :is(#none, .item) a { color: rgb(0, 0, 139); }
    .item a.more { color: rgb(178, 34, 34); }
    :where(#list) a { text-decoration: none; }
    a { text-decoration: underline; }
  </style>
</head>
<body>
  <div id="cart"><span class="total text-red">total</span></div>
  <span class="badge">badge</span>
  <span class="note">note</span>
  <a class="link">link</a>
  <div class="promo"><a class="link">promo link</a></div>
  <div><p class="broken">broken</p></div>
  <article class="card"><h3>with image</h3><img alt=""></article>
  <article class="card"><h3>without image</h3></article>
  <ul id="list"><li class="item"><a class="more" href="#">more</a></li></ul>
</body>
</html>
```

```js
const show = (selector, ...props) => document.querySelectorAll(selector).forEach(el => {
  const style = getComputedStyle(el);
  console.log(`${selector} "${el.textContent.trim()}": ` + props.map(p => `${p}=${style.getPropertyValue(p)}`).join(', '));
});
show('.total', 'color');
show('.badge', 'color');
show('.note', 'color');
show('.link', 'color', 'margin-left');
show('.broken', 'color');
show('.card', 'border-top-width');
show('h3', 'font-size');
show('.more', 'color', 'text-decoration-line');
```

```text
.total "total": color=rgb(178, 34, 34)
.badge "badge": color=rgb(128, 0, 128)
.note "note": color=rgb(105, 105, 105)
.link "link": color=rgb(0, 100, 0), margin-left=4px
.link "promo link": color=rgb(178, 34, 34), margin-left=4px
.broken "broken": color=rgb(0, 0, 0)
.card "with image": border-top-width=2px
.card "without image": border-top-width=0px
h3 "with image": font-size=20px
h3 "without image": font-size=20px
.more "more": color=rgb(0, 0, 139), text-decoration-line=underline
```

## Каскадные слои

`@layer reset, components, utilities;` объявляет порядок: поздний слой сильнее раннего независимо от специфичности.

- `total`: класс из `utilities` победил `#cart .total` из `components`.
- `badge`: среди `!important` порядок слоёв обратный — победил ранний слой.
- `note`: обычное объявление вне слоёв сильнее любого обычного в слоях.

Слои удобны, чтобы стили сторонней библиотеки лежали ниже своих и не требовали гонки специфичности.

## Пользовательские свойства

`--accent` наследуется и читается функцией `var()`. Блок `.promo` переопределил значение для своего поддерева. Второй аргумент `var(--missing, 4px)` — запасной.

Строка `broken` чёрная: `color: var(--gap)` прошло отбор и вытеснило синий, а после подстановки `8px` оказалось недействительным. Значение становится таким, как будто свойство не задано, — для `color` это унаследованное.

## Селекторы

- `:has(img)` выбирает родителя по содержимому.
- `& h3` внутри блока — вложенность (nesting).
- `:is()` и `:not()` берут специфичность самого сильного аргумента: `:is(#none, .item) a` весит 1-0-1 и бьёт `.item a.more` (0-2-1), хотя совпал только `.item`.
- `:where()` имеет нулевую специфичность: `:where(#list) a` (0-0-1) проиграл более позднему `a`.

## Лучшие практики

- Объявить слои в начале главного файла.
- Держать специфичность низкой: один класс, `:where()` в базовых стилях.
- Значения темы — в переменных.

## Частые ошибки

- ❌ Ждать, что запасное значение `var()` сработает, когда переменная задана, но не того типа.
- ❌ Оставить стили библиотеки вне слоя и переносить свои в слой: свои проиграют.

## Связанные материалы

- [Архитектура CSS](../13-css-architecture/overview.ru.md)

## Источники

- [MDN: @layer](https://developer.mozilla.org/en-US/docs/Web/CSS/Reference/At-rules/@layer)
- [MDN: Using CSS custom properties](https://developer.mozilla.org/en-US/docs/Web/CSS/Guides/Cascading_variables/Using_custom_properties)
- [MDN: :has()](https://developer.mozilla.org/en-US/docs/Web/CSS/Reference/Selectors/:has)
