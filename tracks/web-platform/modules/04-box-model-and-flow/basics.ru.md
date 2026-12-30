---
title: "Блочная модель и поток: базовая теория"
lang: ru
track: web-platform
kind: module
doc: basics
slug: 04-box-model-and-flow
part: 1
tags: [web-platform, css, box-model, normal-flow, margin-collapsing, positioning, stacking-context]
versions: "CSS 2.2, CSS Box Sizing 3; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Блочная модель и поток: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 03](../03-css-cascade-and-selectors/overview.ru.md) · **Время:** ~2,5 ч

## О чём этот модуль

Карточке чая задали `width: 200px`, а на экране она 240. Между двумя абзацами с отступами 30px и 20px оказалось 30, а не 50. Значок «new» не слушается `width`. Всё это — правила расчёта коробок, а не ошибки браузера.

К концу модуля читатель может посчитать размер и положение блока по стилям и выбрать подходящий способ позиционирования.

## Модель: коробка из четырёх слоёв

Как посылка: товар, мягкая прокладка вокруг, картон и свободное место до соседней посылки.

```mermaid
flowchart LR
  subgraph margin
    subgraph border
      subgraph padding
        content
      end
    end
  end
```

| Слой | Свойство | Фон виден |
|---|---|---|
| содержимое (content) | `width`, `height` | да |
| внутренний отступ (padding) | `padding` | да |
| рамка (border) | `border` | рисуется рамка |
| внешний отступ (margin) | `margin` | нет, всегда прозрачен |

В DevTools эта схема показана на вкладке Elements → Computed с числами для выбранного элемента.

## Что входит в width

```html
<!doctype html>
<html lang="en">
<head>
<meta charset="utf-8"><title>Tea Shop: boxes</title>
<style>
  body { margin: 0; }
  .catalog { width: 600px; }
  .card { width: 200px; padding: 16px; border: 4px solid; margin: 24px 0; }
  .card.border { box-sizing: border-box; }
  .wide { padding: 0 10px; }
  span.tag { width: 100px; height: 50px; margin: 40px 0 0; }
</style>
</head>
<body>
<div class="catalog">
  <div class="card content">Green tea</div>
  <div class="card border">Black tea</div>
  <div class="wide">auto width</div>
  <span class="tag">new</span>
</div>
<script>
const box = s => { const r = document.querySelector(s).getBoundingClientRect(); return `${s}: ${r.width} x ${r.height} at y=${r.y}`; };
['.content', '.border', '.wide'].forEach(s => console.log(box(s)));
const t = document.querySelector('.tag').getBoundingClientRect();
console.log(`.tag: width=${Math.round(t.width)} height=${Math.round(t.height)}`);
</script>
</body>
</html>
```

```text
.content: 240 x 58 at y=24
.border: 200 x 58 at y=106
.wide: 600 x 18 at y=188
.tag: width=27 height=17
```

Разбор:

- `.content`: 200 содержимого + 16·2 отступов + 4·2 рамки = 240. Это значение по умолчанию `box-sizing: content-box`.
- `.border`: `border-box` — отступы и рамка входят в 200.
- `.wide`: блок без ширины занимает всю ширину родителя, и отступы внутри неё: 600, а не 620.
- `.tag`: строчный элемент берёт размер по тексту, `width`, `height` и верхний `margin` не действуют.
- Вторая карточка на y=106: 24 + 58 + 24. Отступы 24px соседних карточек слились в один.

Поэтому в начале стилей почти всегда пишут:

```css
*, *::before, *::after { box-sizing: border-box; }
```

## Блочные и строчные

| `display` | Где встаёт | Ширина и высота |
|---|---|---|
| `block` (`div`, `p`, `h1`) | с новой строки, на всю ширину | действуют |
| `inline` (`span`, `a`, `strong`) | внутри строки | не действуют |
| `inline-block` | внутри строки | действуют |
| `none` | коробки нет | — |

`visibility: hidden` скрывает, но оставляет место; `display: none` убирает коробку вместе с местом.

Горизонтальное центрирование блока с заданной шириной: `margin-inline: auto`.

## Схлопывание отступов

Вертикальные `margin` соседних блоков не складываются: остаётся больший (margin collapsing). То же происходит между родителем и первым ребёнком, если их не разделяют рамка или отступ.

```html
<!doctype html>
<meta charset="utf-8">
<style>
  body { margin: 0; }
  p, div { margin: 0; line-height: 20px; }
  #a { margin-bottom: 30px; } #b { margin-top: 20px; }
  #outer { background: #eee; } #inner { margin-top: 25px; }
  #root2 { display: flow-root; background: #eee; } #inner2 { margin-top: 25px; }
</style>
<p id="a">a</p><p id="b">b</p>
<div id="outer"><div id="inner">inner</div></div>
<div id="root2"><div id="inner2">inner</div></div>
<script>
const r = s => document.querySelector(s).getBoundingClientRect();
console.log(`gap between a and b: ${r('#b').top - r('#a').bottom}`);
console.log(`#outer: top offset ${r('#inner').top - r('#outer').top}, height ${r('#outer').height}`);
console.log(`#root2: top offset ${r('#inner2').top - r('#root2').top}, height ${r('#root2').height}`);
</script>
```

```text
gap between a and b: 30
#outer: top offset 0, height 20
#root2: top offset 25, height 45
```

У `#outer` отступ ребёнка «вытек» наружу: серый фон начинается там же, где текст. `display: flow-root` делает блок самостоятельной областью, и отступ остаётся внутри. Горизонтальные отступы и отступы во Flexbox и Grid не схлопываются.

## Позиционирование

| `position` | Отсчёт `top/left` | Место в потоке |
|---|---|---|
| `static` | не действуют | занимает |
| `relative` | от собственного места | занимает прежнее |
| `absolute` | от ближайшего позиционированного предка | не занимает |
| `fixed` | от окна | не занимает |
| `sticky` | прилипает при прокрутке | занимает |

```html
<!doctype html>
<meta charset="utf-8">
<style>
  body { margin: 0; height: 2000px; }
  .card { width: 200px; height: 100px; margin: 50px; }
  #rel { position: relative; top: 10px; left: 20px; }
  #holder { position: relative; }
  #badge { position: absolute; top: 0; right: 0; width: 40px; height: 20px; }
  #fixed { position: fixed; bottom: 0; right: 0; width: 100px; height: 30px; }
  #sticky { position: sticky; top: 0; height: 20px; }
  #trap { transform: translateX(0); width: 300px; height: 200px; margin: 50px; }
  #trapped { position: fixed; top: 0; left: 0; width: 10px; height: 10px; }
</style>
<div id="sticky">sticky</div>
<div class="card" id="rel">relative</div>
<div class="card" id="next">next</div>
<div class="card" id="holder">holder<span id="badge">new</span></div>
<div id="trap"><div id="trapped"></div></div>
<div id="fixed">cart</div>
<script>
const r = s => document.querySelector(s).getBoundingClientRect();
const at = s => `${s} x=${r(s).x} y=${r(s).y}`;
['#rel', '#next', '#holder', '#badge', '#trap', '#trapped', '#fixed'].forEach(s => console.log(at(s)));
scrollTo(0, 500);
console.log('after scroll: ' + ['#sticky', '#fixed', '#holder'].map(at).join(' | '));
</script>
```

Окно 800×600:

```text
#rel x=70 y=80
#next x=50 y=220
#holder x=50 y=370
#badge x=210 y=370
#trap x=50 y=520
#trapped x=50 y=520
#fixed x=700 y=570
after scroll: #sticky x=0 y=0 | #fixed x=700 y=570 | #holder x=50 y=-130
```

- `#rel` сдвинулся на 20 и 10, а `#next` стоит так, будто сдвига не было.
- `#badge` — в правом верхнем углу `#holder`: у родителя `position: relative`.
- `#trapped` объявлен `fixed`, но прилип к `#trap`, а не к окну: у предка есть `transform`.
- После прокрутки `sticky` и `fixed` остались на месте.

## Когда что использовать

| Задача | Подходит | Лучше не |
|---|---|---|
| колонки и ряды | [Flexbox или Grid](../05-flexbox-and-grid/overview.ru.md) | `absolute`, `float` |
| значок на углу карточки | `relative` + `absolute` | отрицательный `margin` |
| панель корзины | `fixed` или `sticky` | скрипт на прокрутку |
| расстояние между элементами списка | `gap` во Flexbox/Grid | `margin` у каждого |
| текст вокруг картинки | `float` | `absolute` |

## Попробуйте сами

<details>
<summary>Добавьте в стили первой страницы <code>* { box-sizing: border-box; }</code>.</summary>

Обе карточки станут 200px шириной.

</details>

<details>
<summary>Дайте <code>#outer</code> правило <code>padding-top: 1px</code>.</summary>

Схлопывание с ребёнком прекратится: смещение станет 26px (1 + 25).

</details>

<details>
<summary>Уберите <code>position: relative</code> у <code>#holder</code>.</summary>

Значок уедет в правый верхний угол начальной области страницы: позиционированного предка нет.

</details>

## Ошибки новичка

- ❌ `width: 100%` плюс `padding` без `border-box` — горизонтальная прокрутка.
- ❌ Высота контейнера в пикселях при тексте переменной длины.
- ❌ Ширина у `span` без смены `display`.
- ❌ Раскладка всей страницы на `absolute`.

## Итоги

- Размер коробки — содержимое, отступы и рамка; `border-box` делает `width` полной шириной.
- Вертикальные отступы схлопываются.
- `absolute` ищет позиционированного предка, `fixed` — окно, если предок не создал свою область.
- DevTools показывает коробку с числами.

**Дальше:** как расставить карточки в ряды и колонки — [модуль 05](../05-flexbox-and-grid/overview.ru.md). Кто кого перекрывает — в [продвинутой теории](advanced.ru.md).

## Связанные материалы

- [Семантика HTML](../02-html-semantics/overview.ru.md)

## Источники

- [MDN: The box model](https://developer.mozilla.org/en-US/docs/Learn_web_development/Core/Styling_basics/Box_model)
- [MDN: position](https://developer.mozilla.org/en-US/docs/Web/CSS/Reference/Properties/position)
- [CSS 2.2: collapsing margins](https://www.w3.org/TR/CSS22/box.html#collapsing-margins)
