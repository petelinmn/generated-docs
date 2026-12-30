---
title: "Flexbox and Grid: basics"
lang: en
track: web-platform
kind: module
doc: basics
slug: 05-flexbox-and-grid
part: 1
tags: [web-platform, css, flexbox, css-grid, layout]
versions: "CSS Flexible Box Layout 1, CSS Grid Layout 2; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Flexbox and Grid: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 04](../04-box-model-and-flow/overview.en.md) · **Time:** ~2.5 h

## What this module is about

In the Tea Shop catalog cards must stand in a row, wrap on a narrow screen and have equal height. The [normal flow](../04-box-model-and-flow/basics.en.md) only puts blocks one under another. Flexbox and Grid are two layout modes for the children of a container.

By the end you can build a menu, a row of cards and a page frame and explain where each column width came from.

## The model

Flexbox is a shelf: things stand in a row and free space is shared among them. Grid is a cabinet with cells: first shelves and dividers are marked out, then things are put in their places.

```mermaid
flowchart TB
  C["container: display flex or grid"] --> I1["item"]
  C --> I2["item"]
  C --> I3["item"]
  C -.->|flex| A["one main axis, sizes come from items"]
  C -.->|grid| B["rows and columns, sizes come from the container"]
```

Properties fall into two sets: some are written on the container, others on its direct children.

## Flexbox

`display: flex` puts children in a row along the main axis; the cross axis is perpendicular. `flex-direction: column` turns the axes.

| Container property | What it does |
|---|---|
| `gap` | spacing between items |
| `justify-content` | distribution along the main axis |
| `align-items` | alignment across (default `stretch` — equal height) |
| `flex-wrap: wrap` | wrapping to next lines |

An item has three numbers in `flex`: `flex-basis` is the starting size, `flex-grow` the share of extra space, `flex-shrink` the share of the shortage.

```html
<!doctype html>
<meta charset="utf-8">
<style>
  body { margin: 0; }
  .row { display: flex; width: 600px; gap: 20px; margin-bottom: 8px; }
  .row > div { height: 30px; }
  #grow > div { flex: 1; }
  #ratio > div:nth-child(1) { flex: 1; } #ratio > div:nth-child(2) { flex: 2; }
  #auto > div { flex: 1 1 auto; } #auto > div:nth-child(1) { width: 300px; }
  #shrink > div { width: 400px; } #shrink > div:nth-child(2) { flex-shrink: 3; }
  #wrap { flex-wrap: wrap; } #wrap > div { flex: 1 1 180px; }
</style>
<div class="row" id="grow"><div>a</div><div>b</div><div>c</div></div>
<div class="row" id="ratio"><div>a</div><div>b</div></div>
<div class="row" id="auto"><div>a</div><div>b</div></div>
<div class="row" id="shrink"><div>a</div><div>b</div></div>
<div class="row" id="wrap"><div>a</div><div>b</div><div>c</div><div>d</div></div>
<script>
for (const row of document.querySelectorAll('.row'))
  console.log(row.id + ': ' + [...row.children].map(c => { const r = c.getBoundingClientRect(); return Math.round(r.width * 10) / 10 + (row.id === 'wrap' ? `@y${r.y - row.getBoundingClientRect().y}` : ''); }).join(', '));
</script>
```

```text
grow: 186.7, 186.7, 186.7
ratio: 193.3, 386.7
auto: 436, 144
shrink: 345, 235
wrap: 186.7@y0, 186.7@y0, 186.7@y0, 600@y50
```

Reading it:

- `grow`: `flex: 1` means a basis of 0; two gaps are taken from 600, 560 is split in three.
- `ratio`: 580 is split 1 : 2.
- `auto`: the basis is the own size. The first starts from 300, the second from the width of a letter, the rest is split equally, and the first stays larger by its basis.
- `shrink`: they want 800 + 20, there is 600, 220 short. The second gives three times more: 55 and 165.
- `wrap`: the fourth did not fit (4 × 180 + 60 > 600) and took the whole second line alone.

## Grid

`display: grid` and a list of columns:

```html
<!doctype html>
<meta charset="utf-8">
<style>
  body { margin: 0; }
  .catalog { display: grid; gap: 20px; grid-template-columns: repeat(auto-fill, minmax(200px, 1fr)); }
  .card { height: 50px; }
  .page { display: grid; grid-template-columns: 200px 1fr; grid-template-areas: "head head" "side main"; gap: 10px; }
  .page header { grid-area: head; } .page aside { grid-area: side; } .page main { grid-area: main; }
  .fr { display: grid; grid-template-columns: 100px 1fr 2fr; }
</style>
<div class="catalog" id="six"><div class="card">1</div><div class="card">2</div><div class="card">3</div><div class="card">4</div><div class="card">5</div></div>
<div class="page"><header>h</header><aside>s</aside><main>m</main></div>
<div class="fr"><div>a</div><div>b</div><div>c</div></div>
<script>
const w = s => [...document.querySelector(s).children].map(c => Math.round(c.getBoundingClientRect().width)).join(', ');
console.log('viewport ' + innerWidth);
console.log(`#six: ${getComputedStyle(document.querySelector('#six')).gridTemplateColumns} | cards ${w('#six')}`);
for (const s of ['header', 'aside', 'main']) { const r = document.querySelector(s).getBoundingClientRect(); console.log(`${s}: x=${r.x} width=${r.width}`); }
console.log('.fr: ' + getComputedStyle(document.querySelector('.fr')).gridTemplateColumns);
</script>
```

A window 900 wide:

```text
viewport 900
#six: 210px 210px 210px 210px | cards 210, 210, 210, 210, 210
header: x=0 width=900
aside: x=0 width=200
main: x=210 width=690
.fr: 100px 266.656px 533.344px
```

The same at 500:

```text
viewport 500
#six: 240px 240px | cards 240, 240, 240, 240, 240
header: x=0 width=500
aside: x=0 width=200
main: x=210 width=290
.fr: 100px 133.328px 266.672px
```

- `minmax(200px, 1fr)` with `auto-fill`: the browser creates as many 200px columns as fit and stretches them equally. The fifth card goes to the second row and keeps the column width — unlike `wrap` in Flexbox.
- `grid-template-areas` draws the frame with words; the side column is fixed, the main one takes the rest.
- `fr` divides what is left after fixed columns: 800 → 1 : 2.

## Alignment

`justify-*` goes along the row, `align-*` across. `*-items` sets all, `*-self` one. Centring on both axes:

```css
.empty-cart { display: grid; place-items: center; min-height: 200px; }
```

## When to use what

| Task | Fits | Why |
|---|---|---|
| menu, a row of buttons | Flexbox | content dictates sizes |
| "push the button to the bottom of a card" | Flexbox `column` + `margin-top: auto` | one axis |
| equal catalog columns | Grid | the container dictates sizes |
| page frame | Grid with areas | two axes at once |
| tabular data | `table` | roles and headers are needed |
| text wrapping | `float` | Flex and Grid do not do it |

## Try it yourself

<details>
<summary>In the <code>grow</code> row replace <code>flex: 1</code> with <code>flex: 1 1 auto</code> and put long text into one block.</summary>

That block becomes wider: the basis now equals the content width.

</details>

<details>
<summary>Replace <code>auto-fill</code> with <code>auto-fit</code> and leave two cards.</summary>

Empty columns collapse and the two cards stretch to the full width.

</details>

<details>
<summary>Add <code>justify-content: space-between</code> to the <code>.row</code> container with no <code>flex</code> on children.</summary>

Children take their content width, free space goes into the gaps.

</details>

## Beginner mistakes

- ❌ Writing `justify-content` on an item instead of the container.
- ❌ Expecting `flex: 1` to give equal columns with a very long word.
- ❌ Percentage widths together with `gap` — the sum exceeds 100%.
- ❌ Nesting flex containers everywhere where one grid would do.

## Summary

- Flexbox distributes space along one axis, Grid builds a grid.
- `flex-basis` is the start, `grow` and `shrink` divide the difference.
- `fr` and `minmax` make a grid flexible.
- `gap` replaces margins on children.

**Next:** the grid adapts by itself, but menus and fonts do not. [Module 06](../06-responsive-design/overview.en.md) is about screens of different sizes. The long-word trap is covered in [advanced theory](advanced.en.md).

## Related materials

- [HTML semantics](../02-html-semantics/overview.en.md)

## Sources

- [MDN: Basic concepts of flexbox](https://developer.mozilla.org/en-US/docs/Web/CSS/Guides/Flexible_box_layout/Basic_concepts)
- [MDN: Grid layout](https://developer.mozilla.org/en-US/docs/Web/CSS/Guides/Grid_layout)
