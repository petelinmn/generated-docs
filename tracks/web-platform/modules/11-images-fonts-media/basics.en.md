---
title: "Images, fonts and media: basics"
lang: en
track: web-platform
kind: module
doc: basics
slug: 11-images-fonts-media
part: 2
tags: [web-platform, responsive-images, srcset, web-fonts, video, layout-shift]
versions: "HTML Living Standard, CSS Fonts 4; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Images, fonts and media: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 06](../06-responsive-design/overview.en.md), [module 10](../10-resource-loading/overview.en.md) · **Time:** ~2 h

## What this module is about

The photo of a tea pack was taken 4000 pixels wide and weighs several megabytes, while a phone shows it at 360. While it loads, the text below sits higher and then slides down. The brand font arrives even later, and lines jump again.

By the end you can choose a format, serve an image of a fitting size, remove jumps and include a font.

## Formats

| Format | For | Features |
|---|---|---|
| JPEG | photos | lossy, no transparency |
| PNG | sharp-edged graphics, transparency | lossless, heavy for photos |
| WebP | a replacement for both | lossy and lossless, transparency |
| AVIF | photos and graphics | usually smaller than WebP, slower to encode |
| SVG | icons, logos, diagrams | a vector text format, scales without loss |

## Layout jumps

```html
<!doctype html><meta charset="utf-8"><img id="i" src="/slow.png"><p id="t">text</p>
<!doctype html><meta charset="utf-8"><img id="i" src="/slow.png" width="200" height="100"><p id="t">text</p>
```

The server sends a 200×100 image after 700 ms. The paragraph position before and after loading, and the accumulated layout shift:

```text
/shift: text y 42 -> 128, layout shift 0.0063
/noshift: text y 128 -> 128, layout shift 0.0000
```

With dimensions the space is taken at once. The attributes set the ratio: together with `max-width: 100%; height: auto` the image stays fluid. The shift score is part of [Web Vitals](../14-web-vitals/overview.en.md).

## Different files for different screens

```html
<!doctype html><meta charset="utf-8"><meta name="viewport" content="width=device-width, initial-scale=1">
<img id="x" src="/w400.png" srcset="/w400.png 400w, /w800.png 800w, /w1600.png 1600w" sizes="(width < 600px) 100vw, 400px">
<picture>
  <source media="(width < 600px)" srcset="/square.png">
  <source type="image/avif" srcset="/wide.avif">
  <img id="y" src="/wide.png">
</picture>
```

- `srcset` lists files and their real width (`400w`).
- `sizes` says how wide the image will be on screen: the whole window on a narrow one, 400px on a wide one.
- The browser multiplies the width by pixel density and picks a file itself.

What Edge chose (`currentSrc`):

```text
360px dpr 1: img=/w400.png natural=360 shown=360, picture=/square.png
360px dpr 3: img=/w1600.png natural=360 shown=360, picture=/square.png
1200px dpr 1: img=/w400.png natural=400 shown=400, picture=/wide.avif
1200px dpr 2: img=/w800.png natural=400 shown=400, picture=/wide.avif
```

Reading it:

- At 360px with density 3, 1080 physical pixels are needed, and the 1600 file is taken.
- At 1200px the image takes 400px; at density 2 it needs 800.
- `picture` chooses top to bottom: a square crop on a narrow screen, AVIF on a wide one, and `img` is the fallback.
- `natural` of an image with `srcset` is a density-corrected width, not the number of pixels in the file.

The difference: `srcset` means "the same shot in different sizes, choose", `picture` with `media` means "on this screen show exactly this".

## Web fonts

```css
@font-face {
  font-family: "Tea Sans";
  src: url("tea-sans.woff2") format("woff2");
  font-weight: 400 700;
  font-display: swap;
}
body { font-family: "Tea Sans", system-ui, sans-serif; }
```

WOFF2 is the compressed format for the web. `font-display` decides what to show before loading:

| Value | Behaviour |
|---|---|
| `swap` | the fallback at once, replaced later |
| `block` | the text is invisible for a short time |
| `fallback` | the fallback almost at once; replaced only if the font came quickly |
| `optional` | if it did not make it, the fallback stays |

System fonts (`system-ui`) cost no bytes — often the best choice.

## Video

```html
<video controls width="640" height="360" preload="metadata" poster="tea.jpg">
  <source src="brew.webm" type="video/webm">
  <source src="brew.mp4" type="video/mp4">
  <track kind="captions" src="brew.vtt" srclang="en" label="English" default>
</video>
```

The browser takes the first supported source. Autoplay is usually allowed only without sound (`muted`). Captions are needed for [accessibility](../08-accessibility/overview.en.md). Long video with variable quality is served by streaming protocols.

## When to use what

| Task | Solution |
|---|---|
| a product photo | AVIF/WebP with a JPEG fallback, `srcset` |
| an icon | inline SVG |
| a different crop on a phone | `picture` with `media` |
| a "GIF" | a short `muted autoplay loop playsinline` video |
| background decoration | CSS `background-image` |
| a meaningful image | `img` with `alt` |

## Try it yourself

<details>
<summary>Remove <code>sizes</code>.</summary>

The browser takes the image to be as wide as the window and on a wide screen downloads a larger file than needed.

</details>

<details>
<summary>Swap the two <code>source</code> elements.</summary>

AVIF wins on the phone too: the first matching one is taken, and the square crop does not show.

</details>

<details>
<summary>Remove <code>width</code> and <code>height</code>.</summary>

The text jump returns.

</details>

## Beginner mistakes

- ❌ A camera original shrunk by styles.
- ❌ PNG for photos.
- ❌ Images without dimensions.
- ❌ Four font families in five weights each.

## Summary

- Format and size define weight.
- `srcset` + `sizes` leave the choice to the browser, `picture` to the author.
- Dimensions remove jumps.
- A font is a resource too: few weights and `font-display`.

**Next:** the static page is ready, time to add movement — [module 12](../12-animations/overview.en.md). Font subsets are in [advanced theory](advanced.en.md).

## Related materials

- [Box model](../04-box-model-and-flow/overview.en.md)

## Sources

- [MDN: Responsive images](https://developer.mozilla.org/en-US/docs/Web/HTML/Guides/Responsive_images)
- [MDN: font-display](https://developer.mozilla.org/en-US/docs/Web/CSS/Reference/At-rules/@font-face/font-display)
- [web.dev: Optimize Cumulative Layout Shift](https://web.dev/articles/optimize-cls)
