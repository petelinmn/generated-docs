---
title: "Box model and flow: advanced"
lang: en
track: web-platform
kind: module
doc: advanced
slug: 04-box-model-and-flow
part: 1
tags: [web-platform, css, box-model, normal-flow, margin-collapsing, positioning, stacking-context]
versions: "CSS 2.2, CSS Box Sizing 3; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Box model and flow: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Stacking context

What ends up on top is decided not by `z-index` alone.

```html
<!doctype html>
<meta charset="utf-8">
<style>
  div { position: absolute; width: 100px; height: 100px; }
  #header { z-index: 1; top: 0; left: 0; background: #ccc; }
  #menu { z-index: 9999; top: 0; left: 0; background: #900; width: 50px; height: 50px; }
  #modal { z-index: 2; top: 0; left: 0; background: #090; }
</style>
<div id="header"><div id="menu">menu</div></div>
<div id="modal">modal</div>
<script>
const top1 = () => document.elementFromPoint(20, 20).id;
console.log('on top: ' + top1());
document.querySelector('#header').style.zIndex = 'auto';
console.log('header z-index auto, on top: ' + top1());
document.querySelector('#header').style.opacity = '0.99';
console.log('header opacity .99, on top: ' + top1());
</script>
```

```text
on top: modal
header z-index auto, on top: menu
header opacity .99, on top: modal
```

`#header` with `z-index: 1` creates a stacking context: its children are compared among themselves, and outside only the one counts. The menu's 9999 does not help. Without `z-index` there is no context, and the menu competes with the window directly. `opacity` below one creates a context again.

A context is created, among others, by: a positioned element with `z-index` other than `auto`, `fixed` and `sticky`, `opacity < 1`, `transform`, `filter`, `will-change`, `isolation: isolate`. The last is a way to create a context on purpose.

Modal dialogs and popovers go to the top layer and do not depend on `z-index` — see [module 02](../02-html-semantics/overview.en.md).

## Formatting context and float

An element with `float` leaves the flow, and the parent does not count its height.

```html
<!doctype html>
<meta charset="utf-8">
<style>
  body { margin: 0; }
  div { line-height: 20px; }
  .float { float: left; width: 50px; height: 60px; }
  #wrap2 { display: flow-root; }
</style>
<div id="wrap1"><div class="float"></div>text</div>
<div style="clear: both"></div>
<div id="wrap2"><div class="float"></div>text</div>
<script>
const r = s => document.querySelector(s).getBoundingClientRect();
console.log(`float parent heights: ${r('#wrap1').height} and ${r('#wrap2').height}`);
</script>
```

```text
float parent heights: 20 and 60
```

`flow-root` creates a block formatting context: it contains its floats, does not collapse margins with children and does not wrap around others' floats.

## Overflow

| `overflow` | What happens to the excess |
|---|---|
| `visible` | goes outside the box |
| `hidden` | cut off, scrollable only from script |
| `clip` | cut off with no scrolling |
| `auto` | a scrollbar when needed |
| `scroll` | a scrollbar always |

`hidden`, `auto` and `scroll` make the element a scroll container; `sticky` inside one sticks to it, not to the window.

## Logical properties

`margin-inline`, `padding-block`, `inset-inline-start`, `inline-size` are counted from the writing direction. In Arabic layout a line starts on the right, and styles need no rewriting.

## Content-based sizes

`min-content` is the longest unbreakable word, `max-content` everything on one line, `fit-content` by content but no wider than available. `min-width`, `max-width` and `aspect-ratio` limit the result.

## Best practices

- `border-box` for all elements.
- Do not set heights on text blocks.
- Few `z-index` levels, set by variables; `isolation: isolate` on components.

## Common mistakes

- ❌ Raising `z-index` to 999999 without finding the parent context.
- ❌ `overflow: hidden` on an ancestor of a `sticky` element.

## Related materials

- [Browser rendering](../09-browser-rendering/overview.en.md)

## Sources

- [MDN: Stacking context](https://developer.mozilla.org/en-US/docs/Web/CSS/Guides/Positioned_layout/Stacking_context)
- [MDN: Block formatting context](https://developer.mozilla.org/en-US/docs/Web/CSS/Guides/Display/Block_formatting_context)
