---
title: "Box model and flow: expert"
lang: en
track: web-platform
kind: module
doc: expert
slug: 04-box-model-and-flow
part: 1
tags: [web-platform, css, box-model, normal-flow, margin-collapsing, positioning, stacking-context]
versions: "CSS 2.2, CSS Box Sizing 3; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Box model and flow: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## How sizes are calculated

The width of a block in flow goes top down: from the containing block to the children. Height goes bottom up: from the content. So `height: 50%` does not apply if the parent height is not definite, and percentage vertical `padding` and `margin` are counted from the **width** of the containing block.

| `position` | Containing block |
|---|---|
| `static`, `relative`, `sticky` | the content area of the nearest block ancestor |
| `absolute` | the padding area of the nearest positioned ancestor |
| `fixed` | the window, unless an ancestor has `transform`, `filter`, `perspective`, `contain` |

## The horizontal equation

For a block in flow `margin-left + border + padding + width + padding + border + margin-right` equals the containing block width. `auto` values share the rest; if everything is set and does not add up, the browser changes the right margin.

## Inline formatting

Line height is set by `line-height`, not the glyph size. An image sits on the baseline, hence the gap under it in a block; `display: block` or `vertical-align` removes it. A space between `inline-block` elements in markup shows on screen.

## Reference

| Property | Values |
|---|---|
| `display` | `block`, `inline`, `inline-block`, `flow-root`, `flex`, `grid`, `contents`, `none` |
| `box-sizing` | `content-box`, `border-box` |
| `position` | `static`, `relative`, `absolute`, `fixed`, `sticky` |
| `inset` | shorthand for `top right bottom left` |
| `z-index` | an integer or `auto` |
| `float` / `clear` | `left`, `right`, `inline-start`, `inline-end` |
| `contain` | `size`, `layout`, `paint`, `style`, `content`, `strict` |
| `aspect-ratio` | side ratio |

## Gotchas

- `display: contents` removes the box but keeps the children; roles for screen readers may suffer.
- `sticky` without `top`/`bottom` does not stick.
- `transform` does not change the flow: neighbours stay where they were.
- `100vw` includes the scrollbar width and may cause horizontal scrolling.
- `outline` takes no space, `border` does.

## Trade-offs and alternatives

`float` remains for wrapping text; columns are done by Grid and Flexbox. CSS anchor positioning near an anchor point replaces calculations in scripts, but support in the target browsers must be checked.

## Code review

Bad:

```css
.modal { position: absolute; z-index: 999999; width: 500px; height: 300px; left: 200px; }
.card { width: 100%; padding: 20px; }
```

Comments: the window is not centred and does not survive a narrow screen; a fixed height cuts long text; a guessed `z-index`; without `border-box` the card sticks out.

Better:

```css
.modal { width: min(500px, 100% - 32px); max-height: 80vh; overflow: auto; margin: auto; }
.card { box-sizing: border-box; width: 100%; padding: 20px; }
```

Modality itself comes from the `dialog` element.

## Code review checklist

- Is `box-sizing: border-box` set?
- Is there no fixed height under text?
- Is the origin of every `z-index` clear?
- Does `absolute` have a positioned ancestor?
- Will the layout survive a narrow screen?

## Interview questions

**1. What does the box model consist of?**

<details><summary>Answer</summary>

content, padding, border, margin.

</details>

**2. `content-box` versus `border-box`?**

<details><summary>Answer</summary>

In the second `width` includes padding and border.

</details>

**3. When do margins collapse?**

<details><summary>Answer</summary>

Vertical ones of blocks in flow: siblings, parent and edge child, an empty block.

</details>

**4. How to stop collapsing with a parent?**

<details><summary>Answer</summary>

A border, padding or `display: flow-root`.

</details>

**5. What is `padding-top: 10%` counted from?**

<details><summary>Answer</summary>

The width of the containing block.

</details>

**6. `relative` versus `absolute`?**

<details><summary>Answer</summary>

The first keeps its place in the flow.

</details>

**7. Why does `z-index: 9999` not help?**

<details><summary>Answer</summary>

The element is locked in an ancestor's stacking context.

</details>

**8. Why does `fixed` behave like `absolute`?**

<details><summary>Answer</summary>

An ancestor has `transform` or a similar property.

</details>

**9. What is a BFC?**

<details><summary>Answer</summary>

An independent layout area: contains floats, does not collapse margins outside.

</details>

**10. `display: none` versus `visibility: hidden`?**

<details><summary>Answer</summary>

The first removes the space.

</details>

**11. Why does `height: 100%` not work?**

<details><summary>Answer</summary>

The parent height is not definite.

</details>

## Cheat sheet

- `border-box` always.
- Centre a block: `margin-inline: auto`.
- A corner tag: `relative` on the parent, `absolute` on the tag.

## Related materials

- [Animations](../12-animations/overview.en.md)

## Sources

- [MDN: Containing block](https://developer.mozilla.org/en-US/docs/Web/CSS/Guides/Display/Containing_block)
- [CSS Box Sizing Module](https://www.w3.org/TR/css-sizing-3/)
