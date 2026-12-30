---
title: "Images, fonts and media: advanced"
lang: en
track: web-platform
kind: module
doc: advanced
slug: 11-images-fonts-media
part: 2
tags: [web-platform, responsive-images, srcset, web-fonts, video, layout-shift]
versions: "HTML Living Standard, CSS Fonts 4; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Images, fonts and media: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Font subsets

```css
@font-face { font-family: "Tea Sans"; src: url("tea-cyrillic.woff2") format("woff2"); unicode-range: U+0400-04FF; }
```

The file loads only if the page has characters from the range. A variable font holds a range of weights in one file.

## Less jumping on swap

```css
@font-face {
  font-family: "Tea Fallback";
  src: local("Arial");
  size-adjust: 105%;
  ascent-override: 92%;
}
body { font-family: "Tea Sans", "Tea Fallback", sans-serif; }
```

The fallback font's metrics are fitted to the main one, and lines do not reflow. The numbers are chosen for a specific pair.

## Waiting for a font from script

```js
await document.fonts.ready;
```

Needed when a script measures text or draws on canvas.

## Ratios in CSS

```css
.card img { width: 100%; aspect-ratio: 4 / 3; object-fit: cover; }
```

`object-fit` decides how content fits the box: `cover` crops, `contain` fits whole.

## SVG

Inline SVG is styled with CSS (`fill: currentColor`) and reachable from scripts; an external file is cached. A foreign SVG may contain scripts: show user uploads through `img`, where they do not run, or sanitize them.

## Automation

Cutting sizes and formats is done at build time or by an image service, not by hand.

## Best practices

- `lazy` for everything below the first screen.
- A page weight budget and its check.
- `decoding="async"` for large images if wanted.

## Common mistakes

- ❌ `sizes` that does not match the layout.
- ❌ `preload` of an image chosen by `srcset` without `imagesrcset`.

## Related materials

- [Responsive design](../06-responsive-design/overview.en.md)

## Sources

- [MDN: size-adjust](https://developer.mozilla.org/en-US/docs/Web/CSS/Reference/At-rules/@font-face/size-adjust)
- [MDN: object-fit](https://developer.mozilla.org/en-US/docs/Web/CSS/Reference/Properties/object-fit)
