---
title: "Responsive design: basics"
lang: en
track: web-platform
kind: module
doc: basics
slug: 06-responsive-design
part: 1
tags: [web-platform, css, responsive-design, media-queries, container-queries, viewport]
versions: "Media Queries 4, CSS Containment 3; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Responsive design: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 05](../05-flexbox-and-grid/overview.en.md) · **Time:** ~2 h

## What this module is about

The Tea Shop catalog looks fine on a monitor. On a phone the font is tiny, three columns do not fit and an image sticks out. A [grid](../05-flexbox-and-grid/basics.en.md) with `auto-fill` solves part of the task; the rest is this module.

By the end you can set the viewport, use fluid sizes, switch layout by window width and check the result without a phone.

## The model: water in a vessel

A good layout takes the shape of its vessel. First everything is made to flow by itself (percentages, `fr`, wrapping), and only where the shape breaks is a condition added.

```mermaid
flowchart LR
  A["fluid sizes: %, fr, max-width"] --> B{"still breaks?"}
  B -->|yes, window width| C["media query"]
  B -->|yes, parent width| D["container query"]
  B -->|no| E["done"]
```

## Viewport

The viewport is the area in which a page is drawn. For historical reasons phone browsers take it as about 980px wide and shrink the result. A `meta` tag cancels this:

```html
<meta name="viewport" content="width=device-width, initial-scale=1">
```

A check in an emulated 390px phone, with the tag and without:

```text
with viewport meta: innerWidth=390, dpr=3, narrow=true, hover=false
without viewport meta: innerWidth=980, dpr=3, narrow=false, hover=false
```

Without the tag the condition "narrower than 600px" is false and mobile styles do not apply. `dpr` (device pixel ratio) is how many physical pixels there are per CSS pixel. Do not forbid zooming (`user-scalable=no`): people with weak sight need it.

## A page and breakpoints

```html
<!doctype html>
<meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<style>
  :root { --cols: 1; }
  body { margin: 0; font-size: 16px; }
  h1 { font-size: clamp(1.5rem, 1rem + 2vw, 2.5rem); }
  .catalog { display: grid; grid-template-columns: repeat(var(--cols), 1fr); }
  @media (width >= 600px) { :root { --cols: 2; } }
  @media (min-width: 900px) { :root { --cols: 3; } }
  .slot { container-type: inline-size; }
  .card p { display: block; }
  @container (width >= 400px) { .card { display: flex; } }
  .main .slot { width: 640px; max-width: 100%; }
  aside .slot { width: 240px; }
  img { max-width: 100%; height: auto; }
  .vw { width: 50vw; height: 1px; }
</style>
<h1>Green tea</h1>
<div class="catalog"><div>a</div><div>b</div><div>c</div></div>
<div class="main"><div class="slot"><div class="card">wide slot</div></div></div>
<aside><div class="slot"><div class="card">narrow slot</div></div></aside>
<div class="vw"></div>
<script>
const cs = s => getComputedStyle(document.querySelector(s));
console.log(`width ${innerWidth}: h1 ${cs('h1').fontSize}, columns ${cs('.catalog').gridTemplateColumns.split(' ').length}, main card ${cs('.main .card').display}, aside card ${cs('aside .card').display}, 50vw=${cs('.vw').width}`);
console.log('matchMedia(>=600): ' + matchMedia('(width >= 600px)').matches);
</script>
```

Windows 360, 600, 900 and 1600 wide:

```text
width 360: h1 24px, columns 1, main card block, aside card block, 50vw=180px
matchMedia(>=600): false
width 600: h1 28px, columns 2, main card flex, aside card block, 50vw=300px
matchMedia(>=600): true
width 900: h1 34px, columns 3, main card flex, aside card block, 50vw=450px
matchMedia(>=600): true
width 1600: h1 40px, columns 3, main card flex, aside card block, 50vw=800px
matchMedia(>=600): true
```

Reading it:

- A `@media` query switches rules on by window width. `(width >= 600px)` and `(min-width: 600px)` are two forms of one condition.
- Columns change through a variable: the layout is described once.
- `h1` grows with the window but is at least 24px and at most 40px: that is `clamp(minimum, preferred, maximum)`.
- The card in the wide slot became horizontal at 600, while in the side column it stayed vertical at any window width: `@container` looks at the parent.

## Mobile styles first

Base rules describe the narrow screen, and `min-width` queries add columns. So a phone gets the simplest set and rules need no cancelling.

Breakpoints are chosen not by phone models but where the content breaks: narrow the window and look.

## Fluid units

| Unit | Relative to |
|---|---|
| `%` | the parent |
| `rem` | the root font |
| `vw`, `vh` | 1% of window width and height |
| `dvh` | 1% of visible height including browser bars |
| `ch` | the width of the "0" character |
| `cqw` | 1% of container width |

Text reads well at about 45–80 characters per line: `max-width: 65ch`.

## Images

```css
img { max-width: 100%; height: auto; }
```

An image is no wider than its parent and keeps proportions. Different files for different screens are in [module 11](../11-images-fonts-media/overview.en.md).

## How to check

In DevTools the Toggle device toolbar button (Ctrl+Shift+M) sets sizes and emulates touch. Emulation does not replace a real phone: the keyboard, browser bars and speed differ.

## When to use what

| Task | Fits |
|---|---|
| a varying number of cards in a row | `auto-fill` without queries |
| changing the page frame | `@media` |
| a component in different places | `@container` |
| a smooth heading size | `clamp()` |
| a different image by meaning | `picture` |

## Try it yourself

<details>
<summary>Remove <code>meta viewport</code> and open the page in phone emulation.</summary>

The width becomes 980, three small columns appear.

</details>

<details>
<summary>Give the side slot a width of 450px.</summary>

The card in it becomes horizontal even in a narrow window.

</details>

<details>
<summary>Increase the browser's default font size.</summary>

Sizes in `rem` grow, sizes in `px` do not.

</details>

## Beginner mistakes

- ❌ Forgetting `meta viewport`.
- ❌ Fixed widths in pixels.
- ❌ Font size only in `vw`: the user cannot scale it.
- ❌ Hiding half of the content on a phone.

## Summary

- The viewport tag is required.
- Fluidity first, then breakpoints.
- `@media` is about the window and device, `@container` about a component's place.
- Check by narrowing the window and on a real device.

**Next:** the catalog fits the screen, now an order has to be taken — [module 07](../07-forms/overview.en.md). Dark theme and motion settings are in [advanced theory](advanced.en.md).

## Related materials

- [Box model](../04-box-model-and-flow/overview.en.md)

## Sources

- [MDN: Responsive web design](https://developer.mozilla.org/en-US/docs/Learn_web_development/Core/CSS_layout/Responsive_Design)
- [MDN: Viewport meta tag](https://developer.mozilla.org/en-US/docs/Web/HTML/Reference/Elements/meta/name/viewport)
- [MDN: Container queries](https://developer.mozilla.org/en-US/docs/Web/CSS/Guides/Containment/Container_queries)
