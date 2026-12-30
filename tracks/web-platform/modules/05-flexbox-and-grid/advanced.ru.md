---
title: "Flexbox и Grid: продвинутая теория"
lang: ru
track: web-platform
kind: module
doc: advanced
slug: 05-flexbox-and-grid
part: 1
tags: [web-platform, css, flexbox, css-grid, layout]
versions: "CSS Flexible Box Layout 1, CSS Grid Layout 2; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Flexbox и Grid: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Длинное содержимое

```html
<!doctype html>
<meta charset="utf-8">
<style>
  body { margin: 0; }
  .row { display: flex; width: 600px; gap: 20px; }
  #long > div { flex: 1; } #fixed > div { flex: 1; min-width: 0; overflow: hidden; }
</style>
<div class="row" id="long"><div style="white-space:nowrap">Supercalifragilisticexpialidocious_green_tea_from_the_far_mountains_of_the_east_2026_harvest</div><div>b</div></div>
<div class="row" id="fixed"><div style="white-space:nowrap">Supercalifragilisticexpialidocious_green_tea_from_the_far_mountains_of_the_east_2026_harvest</div><div>b</div></div>
<script>
for (const row of document.querySelectorAll('.row'))
  console.log(row.id + ': ' + [...row.children].map(c => Math.round(c.getBoundingClientRect().width * 10) / 10).join(', '));
</script>
```

```text
long: 628.3, 8
fixed: 290, 290
```

У flex-элемента `min-width` по умолчанию `auto`: он не сжимается меньше своего самого длинного неразрывного куска. Первый ряд вылез за 600px. `min-width: 0` разрешает сжатие; текст обрезается `overflow: hidden` и, при желании, `text-overflow: ellipsis`. В Grid то же самое: вместо `1fr` пишут `minmax(0, 1fr)`.

## auto-fill и auto-fit

Две карточки, `repeat(…, minmax(200px, 1fr))`, окно 900:

```text
auto-fill: 210px 210px 210px 210px | cards 210, 210
auto-fit:  440px 440px 0px 0px | cards 440, 440
```

`auto-fill` сохраняет пустые колонки, `auto-fit` схлопывает их в ноль.

Узкий контейнер: `minmax(200px, 1fr)` не даст колонке стать меньше 200px. Безопасная запись — `minmax(min(200px, 100%), 1fr)`.

## Расстановка по линиям

```css
.featured { grid-column: 1 / -1; }      /* the whole row */
.promo    { grid-column: span 2; }      /* two tracks */
```

`-1` — последняя линия явной сетки. Строки, созданные сверх описанных, называются неявными; их высоту задаёт `grid-auto-rows`.

## Subgrid

Заголовки и цены в соседних карточках выравниваются, если карточка берёт строки родителя:

```css
.catalog { display: grid; grid-template-columns: repeat(3, 1fr); }
.card { display: grid; grid-row: span 3; grid-template-rows: subgrid; }
```

## Порядок

`order` и `grid-area` меняют только вид. Порядок чтения и обхода клавишей Tab остаётся порядком DOM, поэтому перестановки ради смысла делают в HTML.

## Лучшие практики

- `gap` вместо `margin` у детей.
- `min-width: 0` там, где содержимое может быть длинным.
- Каркас — Grid, внутренности компонентов — Flexbox.

## Частые ошибки

- ❌ `height: 100%` у элементов ряда: растяжение уже есть.
- ❌ `margin: auto` и `justify-content` одновременно, не понимая, что `auto` забирает место первым.

## Связанные материалы

- [Архитектура CSS](../13-css-architecture/overview.ru.md)

## Источники

- [MDN: Auto-placement in grid layout](https://developer.mozilla.org/en-US/docs/Web/CSS/Guides/Grid_layout/Auto-placement)
- [MDN: Subgrid](https://developer.mozilla.org/en-US/docs/Web/CSS/Guides/Grid_layout/Subgrid)
