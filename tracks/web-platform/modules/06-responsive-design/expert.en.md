---
title: "Responsive design: expert"
lang: en
track: web-platform
kind: module
doc: expert
slug: 06-responsive-design
part: 1
tags: [web-platform, css, responsive-design, media-queries, container-queries, viewport]
versions: "Media Queries 4, CSS Containment 3; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Responsive design: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Two viewports

The layout viewport is what layout and media queries are computed from. The visual viewport is the visible part; it changes with pinch zoom and the keyboard and is available as `window.visualViewport`. `position: fixed` is tied to the first.

## Media query conditions

| Feature | Values |
|---|---|
| `width`, `height`, `aspect-ratio` | numbers, ranges |
| `orientation` | `portrait`, `landscape` |
| `resolution` | `dppx`, `dpi` |
| `hover`, `any-hover` | `none`, `hover` |
| `pointer`, `any-pointer` | `none`, `coarse`, `fine` |
| `display-mode` | `browser`, `standalone` |
| `print`, `screen` | media type |

Conditions are joined with `and`, `or`, `not`. CSS variables do not work in a condition: `@media (width >= var(--bp))` is invalid.

## `em` in queries

`em` and `rem` in a condition are counted from the browser's initial font size, not from `html { font-size }`.

## What accessibility checks

WCAG requires that at a width of 320 CSS pixels content does not need scrolling in two directions (Reflow), and that text grows to 200% without loss.

## From script

```js
const wide = matchMedia('(width >= 900px)');
wide.addEventListener('change', e => console.log('wide: ' + e.matches));
```

`ResizeObserver` reports the size of a particular element.

## Gotchas

- The scrollbar is part of the media query width.
- `100vw` is wider than the content when a scrollbar takes space.
- `@container` without a declared container ancestor does not apply.
- Query order matters: at equal specificity the later one wins.
- `max-width: 599px` and `min-width: 600px` leave a gap at fractional widths; the range form `< 600px` does not.

## Trade-offs and alternatives

A separate mobile site allows a different scenario but doubles maintenance. Detecting devices by `User-Agent` is unreliable: ask about capabilities, not models.

## Code review

Bad:

```html
<meta name="viewport" content="width=1200, user-scalable=no">
<style>.page { width: 1200px } h1 { font-size: 4vw } .menu:hover ul { display: block }</style>
```

Comments: a rigid width and forbidden zoom; the font ignores settings; the menu is unavailable to a finger and the keyboard.

Better:

```html
<meta name="viewport" content="width=device-width, initial-scale=1">
<style>.page { max-width: 75rem; margin-inline: auto } h1 { font-size: clamp(1.5rem, 1rem + 2vw, 2.5rem) }</style>
<button type="button" popovertarget="menu">Menu</button>
<ul id="menu" popover><li><a href="#catalog">Catalog</a></li></ul>
```

## Code review checklist

- Is there a correct `viewport`?
- Are there no fixed widths?
- Does text scale?
- Is everything available without hover?
- Are `reduced-motion` and dark theme considered?

## Interview questions

**1. Why `meta viewport`?**

<details><summary>Answer</summary>

So that the page width equals the device width, not ~980px.

</details>

**2. `@media` versus `@container`?**

<details><summary>Answer</summary>

The window versus the parent container.

</details>

**3. What is mobile first?**

<details><summary>Answer</summary>

Base styles for a narrow screen, extensions through `min-width`.

</details>

**4. How does `clamp()` work?**

<details><summary>Answer</summary>

A preferred value limited from below and above.

</details>

**5. Why is `100vh` bad on a phone?**

<details><summary>Answer</summary>

It does not account for browser bars.

</details>

**6. What is DPR?**

<details><summary>Answer</summary>

Physical pixels per CSS pixel.

</details>

**7. How to know a finger device?**

<details><summary>Answer</summary>

`(pointer: coarse)`.

</details>

**8. Why can a variable not be used in a condition?**

<details><summary>Answer</summary>

The condition is evaluated outside any element context.

</details>

**9. What does Reflow require?**

<details><summary>Answer</summary>

Working at 320px without two scrollbars.

</details>

**10. Why `container-type`?**

<details><summary>Answer</summary>

So that the container size does not depend on content and there are no cycles.

</details>

**11. `px` or `rem` for fonts?**

<details><summary>Answer</summary>

`rem`: it respects the user's setting.

</details>

## Cheat sheet

- `meta viewport` + `max-width: 100%` on images.
- Columns — `auto-fill`; frame — `@media`; component — `@container`.

## Related materials

- [Core Web Vitals](../14-web-vitals/overview.en.md)

## Sources

- [Media Queries Level 4](https://www.w3.org/TR/mediaqueries-4/)
- [WCAG 2.2: Reflow](https://www.w3.org/WAI/WCAG22/Understanding/reflow.html)
