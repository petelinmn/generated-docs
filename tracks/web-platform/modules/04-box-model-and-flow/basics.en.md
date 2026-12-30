---
title: "Box model and flow: basics"
lang: en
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

# Box model and flow: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 03](../03-css-cascade-and-selectors/overview.en.md) · **Time:** ~2.5 h

## What this module is about

A tea card was given `width: 200px`, yet on screen it is 240. Between two paragraphs with margins of 30px and 20px there are 30, not 50. A "new" tag ignores `width`. All of these are box calculation rules, not browser bugs.

By the end you can calculate the size and position of a block from styles and choose a suitable way of positioning.

## The model: a box of four layers

Like a parcel: the goods, soft padding around, cardboard and free space to the next parcel.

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

| Layer | Property | Background visible |
|---|---|---|
| content | `width`, `height` | yes |
| padding | `padding` | yes |
| border | `border` | the border is drawn |
| margin | `margin` | no, always transparent |

DevTools shows this scheme on Elements → Computed with numbers for the selected element.

## What width includes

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

Reading it:

- `.content`: 200 of content + 16·2 padding + 4·2 border = 240. That is the default `box-sizing: content-box`.
- `.border`: with `border-box` padding and border are inside the 200.
- `.wide`: a block without a width takes the whole parent width, padding inside it: 600, not 620.
- `.tag`: an inline element is sized by its text; `width`, `height` and the top `margin` have no effect.
- The second card is at y=106: 24 + 58 + 24. The 24px margins of neighbouring cards merged into one.

That is why styles almost always begin with:

```css
*, *::before, *::after { box-sizing: border-box; }
```

## Block and inline

| `display` | Where it goes | Width and height |
|---|---|---|
| `block` (`div`, `p`, `h1`) | on a new line, full width | apply |
| `inline` (`span`, `a`, `strong`) | inside a line | do not apply |
| `inline-block` | inside a line | apply |
| `none` | no box | — |

`visibility: hidden` hides but keeps the space; `display: none` removes the box together with its space.

Horizontal centring of a block with a set width: `margin-inline: auto`.

## Margin collapsing

Vertical margins of neighbouring blocks do not add up: the larger one remains. The same happens between a parent and its first child if no border or padding separates them.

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

In `#outer` the child's margin "leaked" outside: the grey background begins where the text does. `display: flow-root` makes a block an independent area, and the margin stays inside. Horizontal margins and margins in Flexbox and Grid do not collapse.

## Positioning

| `position` | `top/left` are counted from | Place in flow |
|---|---|---|
| `static` | do not apply | takes |
| `relative` | own place | keeps the former |
| `absolute` | the nearest positioned ancestor | takes none |
| `fixed` | the window | takes none |
| `sticky` | sticks while scrolling | takes |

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

An 800×600 window:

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

- `#rel` moved by 20 and 10, while `#next` stands as if there were no shift.
- `#badge` is in the top right corner of `#holder`: the parent has `position: relative`.
- `#trapped` is declared `fixed` but stuck to `#trap`, not the window: an ancestor has `transform`.
- After scrolling `sticky` and `fixed` stayed in place.

## When to use what

| Task | Fits | Better not |
|---|---|---|
| columns and rows | [Flexbox or Grid](../05-flexbox-and-grid/overview.en.md) | `absolute`, `float` |
| a tag on a card corner | `relative` + `absolute` | a negative `margin` |
| a cart bar | `fixed` or `sticky` | a scroll script |
| spacing between list items | `gap` in Flexbox/Grid | `margin` on each |
| text around an image | `float` | `absolute` |

## Try it yourself

<details>
<summary>Add <code>* { box-sizing: border-box; }</code> to the styles of the first page.</summary>

Both cards become 200px wide.

</details>

<details>
<summary>Give <code>#outer</code> the rule <code>padding-top: 1px</code>.</summary>

Collapsing with the child stops: the offset becomes 26px (1 + 25).

</details>

<details>
<summary>Remove <code>position: relative</code> from <code>#holder</code>.</summary>

The tag moves to the top right corner of the initial page area: there is no positioned ancestor.

</details>

## Beginner mistakes

- ❌ `width: 100%` plus `padding` without `border-box` — a horizontal scrollbar.
- ❌ A container height in pixels with text of variable length.
- ❌ A width on a `span` without changing `display`.
- ❌ Laying out a whole page with `absolute`.

## Summary

- A box size is content, padding and border; `border-box` makes `width` the full width.
- Vertical margins collapse.
- `absolute` looks for a positioned ancestor, `fixed` for the window unless an ancestor created its own area.
- DevTools shows the box with numbers.

**Next:** how to arrange cards in rows and columns — [module 05](../05-flexbox-and-grid/overview.en.md). What covers what is in [advanced theory](advanced.en.md).

## Related materials

- [HTML semantics](../02-html-semantics/overview.en.md)

## Sources

- [MDN: The box model](https://developer.mozilla.org/en-US/docs/Learn_web_development/Core/Styling_basics/Box_model)
- [MDN: position](https://developer.mozilla.org/en-US/docs/Web/CSS/Reference/Properties/position)
- [CSS 2.2: collapsing margins](https://www.w3.org/TR/CSS22/box.html#collapsing-margins)
