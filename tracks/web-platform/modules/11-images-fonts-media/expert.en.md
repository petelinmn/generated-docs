---
title: "Images, fonts and media: expert"
lang: en
track: web-platform
kind: module
doc: expert
slug: 11-images-fonts-media
part: 2
tags: [web-platform, responsive-images, srcset, web-fonts, video, layout-shift]
versions: "HTML Living Standard, CSS Fonts 4; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Images, fonts and media: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## How a source is chosen

1. In `picture` the first `source` whose `media` and `type` match is taken.
2. From its `srcset`, using `sizes`, the density of each candidate is computed (`w / slot width`).
3. The browser chooses by screen density; the standard lets it consider network and cache.

So an already loaded large file may be kept after the window narrows.

## `x` descriptors

`srcset="logo.png 1x, logo@2x.png 2x"` — for images of fixed size, without `sizes`.

## Fonts: block and swap periods

The standard divides loading into a block period (invisible text), a swap period and failure; `font-display` sets their lengths.

## Reference

| `img` attribute | Purpose |
|---|---|
| `src`, `srcset`, `sizes` | sources |
| `width`, `height` | ratio and space |
| `alt` | text alternative |
| `loading`, `fetchpriority`, `decoding` | loading |
| `crossorigin`, `referrerpolicy` | the request |

## Gotchas

- `sizes` describes the width in layout, not the file.
- `picture` is not a box to style: style the `img`.
- Photo metadata (EXIF) may contain coordinates — strip it before publishing.
- A CSS image has no `alt`.
- An animated GIF is far heavier than video.

## Trade-offs and alternatives

AVIF is smaller but slower to encode; an image service removes the cutting but adds a dependency. Icon fonts lose to SVG in accessibility and control.

## Code review

Bad:

```html
<img src="IMG_4032.jpg" style="width:300px">
<style>@font-face { font-family: T; src: url(t.ttf) }</style>
```

Comments: a full-size original; no `alt` or dimensions; TTF instead of WOFF2; no `font-display` or fallback.

Better:

```html
<img src="tea-300.webp" srcset="tea-300.webp 300w, tea-600.webp 600w" sizes="300px" width="300" height="225" alt="Tin of green tea">
<style>@font-face { font-family: T; src: url(t.woff2) format("woff2"); font-display: swap }</style>
```

## Code review checklist

- Does the file size fit the slot?
- Are there `width`, `height`, `alt`?
- Is `sizes` right?
- How many font files and what is visible before they load?
- Does video have captions?

## Interview questions

**1. `srcset` versus `picture`?**

<details><summary>Answer</summary>

Size choice by the browser versus art direction by the author.

</details>

**2. What does `400w` mean?**

<details><summary>Answer</summary>

The real file width in pixels.

</details>

**3. Why `sizes`?**

<details><summary>Answer</summary>

So the slot width is known before layout.

</details>

**4. Why does text jump?**

<details><summary>Answer</summary>

Dimensions are unknown before loading.

</details>

**5. FOIT and FOUT?**

<details><summary>Answer</summary>

Invisible text versus a fallback font with a swap.

</details>

**6. When SVG?**

<details><summary>Answer</summary>

Vector graphics.

</details>

**7. What is a variable font?**

<details><summary>Answer</summary>

One file with design axes.

</details>

**8. Why `unicode-range`?**

<details><summary>Answer</summary>

To load only the needed alphabets.

</details>

**9. How to replace a GIF?**

<details><summary>Answer</summary>

A muted looping video.

</details>

**10. What does `object-fit: cover` do?**

<details><summary>Answer</summary>

Fills the box with cropping.

</details>

**11. Why is a user SVG dangerous?**

<details><summary>Answer</summary>

It may contain a script.

</details>

## Cheat sheet

- Photo: AVIF/WebP + `srcset` + dimensions.
- Font: WOFF2 + `font-display: swap` + fallback.

## Related materials

- [Core Web Vitals](../14-web-vitals/overview.en.md)

## Sources

- [HTML: selecting an image source](https://html.spec.whatwg.org/multipage/images.html#select-an-image-source)
- [CSS Fonts 4](https://www.w3.org/TR/css-fonts-4/)
