---
title: "Flexbox and Grid: advanced"
lang: en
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

# Flexbox and Grid: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Long content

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

A flex item has `min-width: auto` by default: it does not shrink below its longest unbreakable piece. The first row overflowed the 600px. `min-width: 0` allows shrinking; the text is cut with `overflow: hidden` and, if wanted, `text-overflow: ellipsis`. The same in Grid: `minmax(0, 1fr)` is written instead of `1fr`.

## auto-fill and auto-fit

Two cards, `repeat(…, minmax(200px, 1fr))`, a 900 window:

```text
auto-fill: 210px 210px 210px 210px | cards 210, 210
auto-fit:  440px 440px 0px 0px | cards 440, 440
```

`auto-fill` keeps empty columns, `auto-fit` collapses them to zero.

A narrow container: `minmax(200px, 1fr)` will not let a column go below 200px. The safe form is `minmax(min(200px, 100%), 1fr)`.

## Placing by lines

```css
.featured { grid-column: 1 / -1; }      /* the whole row */
.promo    { grid-column: span 2; }      /* two tracks */
```

`-1` is the last line of the explicit grid. Rows created beyond the described ones are implicit; `grid-auto-rows` sets their height.

## Subgrid

Headings and prices in neighbouring cards align if a card takes the parent's rows:

```css
.catalog { display: grid; grid-template-columns: repeat(3, 1fr); }
.card { display: grid; grid-row: span 3; grid-template-rows: subgrid; }
```

## Order

`order` and `grid-area` change only the look. The reading and Tab order stays the DOM order, so meaningful rearrangements are done in HTML.

## Best practices

- `gap` instead of margins on children.
- `min-width: 0` where content may be long.
- Frame with Grid, component insides with Flexbox.

## Common mistakes

- ❌ `height: 100%` on row items: stretching is already there.
- ❌ `margin: auto` and `justify-content` at once without knowing that `auto` takes the space first.

## Related materials

- [CSS architecture](../13-css-architecture/overview.en.md)

## Sources

- [MDN: Auto-placement in grid layout](https://developer.mozilla.org/en-US/docs/Web/CSS/Guides/Grid_layout/Auto-placement)
- [MDN: Subgrid](https://developer.mozilla.org/en-US/docs/Web/CSS/Guides/Grid_layout/Subgrid)
