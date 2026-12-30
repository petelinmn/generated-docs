---
title: "Flexbox and Grid: expert"
lang: en
track: web-platform
kind: module
doc: expert
slug: 05-flexbox-and-grid
part: 1
tags: [web-platform, css, flexbox, css-grid, layout]
versions: "CSS Flexible Box Layout 1, CSS Grid Layout 2; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Flexbox and Grid: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## How Flexbox shares space

1. For each item a hypothetical size is taken: `flex-basis` limited by `min` and `max`.
2. Items are split into lines.
3. Free space is counted; it is distributed by `flex-grow`, a shortage by `flex-shrink` **multiplied by the basis**: a large item gives up more.
4. Items that hit `min`/`max` are frozen and the rest is shared again.

A sum of `flex-grow` below 1 hands out only that part of the space.

## flex shorthands

| Form | grow shrink basis |
|---|---|
| not set | `0 1 auto` |
| `flex: 1` | `1 1 0%` |
| `flex: auto` | `1 1 auto` |
| `flex: none` | `0 0 auto` |

## How Grid sizes tracks

First fixed and content-based ones, then `fr` divides the rest. `1fr` is `minmax(auto, 1fr)`: the minimum depends on content.

## Reference

| Grid container | What it sets |
|---|---|
| `grid-template-columns/rows/areas` | the explicit grid |
| `grid-auto-flow` | `row`, `column`, `dense` |
| `grid-auto-rows/columns` | implicit track sizes |
| `justify-content`, `align-content` | the position of the whole grid |
| `justify-items`, `align-items` | the position within cells |

| Function | Meaning |
|---|---|
| `repeat()` | repeats tracks |
| `minmax()` | a range |
| `fit-content()` | by content with a limit |
| `auto-fill` / `auto-fit` | column count by space |

## Gotchas

- Margins do not collapse in Flex and Grid.
- Bare text inside a flex container becomes a separate anonymous item, and spaces at its edges vanish.
- `float`, `clear` and `vertical-align` do not apply to flex items.
- `dense` reorders items visually — reading order differs from the visible one.
- `z-index` works on flex and grid items without `position`.

## Trade-offs and alternatives

Flexbox with percentages suits simple rows, but alignment across rows comes only from Grid. Grid libraries add classes on top of the same two modes.

## Code review

Bad:

```css
.row { display: flex; }
.col { width: 33.33%; margin-right: 20px; float: left; }
```

Comments: `float` does nothing inside flex; percentages plus margins overflow the row; long text stretches a column.

Better:

```css
.row { display: grid; gap: 20px; grid-template-columns: repeat(3, minmax(0, 1fr)); }
```

## Code review checklist

- Is the mode chosen by the number of dimensions?
- Is `gap` used?
- Will the layout survive a long word and an empty list?
- Does the visual order match the DOM order?
- Are there no fixed widths that break a narrow screen?

## Interview questions

**1. How does Grid differ from Flexbox?**

<details><summary>Answer</summary>

Two dimensions and a grid set by the container.

</details>

**2. What does `flex: 1` mean?**

<details><summary>Answer</summary>

`1 1 0%`.

</details>

**3. Why does an item not shrink?**

<details><summary>Answer</summary>

`min-width: auto`; `min-width: 0` is needed.

</details>

**4. `justify-content` versus `align-items`?**

<details><summary>Answer</summary>

Main axis versus cross axis.

</details>

**5. What is `fr`?**

<details><summary>Answer</summary>

A share of free space.

</details>

**6. `auto-fill` versus `auto-fit`?**

<details><summary>Answer</summary>

The second collapses empty columns.

</details>

**7. How to pin a card footer to the bottom?**

<details><summary>Answer</summary>

A flex column and `margin-top: auto`.

</details>

**8. How is `flex-shrink` weighted?**

<details><summary>Answer</summary>

Multiplied by the basis size.

</details>

**9. What does `subgrid` do?**

<details><summary>Answer</summary>

Passes the parent's tracks to a nested grid.

</details>

**10. Why is `order` dangerous?**

<details><summary>Answer</summary>

The look and the navigation order diverge.

</details>

**11. How to centre on both axes?**

<details><summary>Answer</summary>

`display: grid; place-items: center`.

</details>

## Cheat sheet

- A row — `flex` + `gap`.
- A catalog — `repeat(auto-fill, minmax(min(200px, 100%), 1fr))`.
- Long text — `min-width: 0`.

## Related materials

- [Browser rendering](../09-browser-rendering/overview.en.md)

## Sources

- [CSS Flexible Box Layout](https://www.w3.org/TR/css-flexbox-1/#resolve-flexible-lengths)
- [CSS Grid Layout](https://www.w3.org/TR/css-grid-2/)
