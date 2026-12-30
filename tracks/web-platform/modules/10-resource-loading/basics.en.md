---
title: "Resource loading: basics"
lang: en
track: web-platform
kind: module
doc: basics
slug: 10-resource-loading
part: 2
tags: [web-platform, performance, resource-loading, preload, lazy-loading, render-blocking]
versions: "HTML Living Standard; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Resource loading: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 01](../01-how-a-page-works/overview.en.md), [module 09](../09-browser-rendering/overview.en.md) · **Time:** ~2 h

## What this module is about

A buyer opens the Tea Shop on a phone and looks at a white screen for two seconds, then still waits for the product photo. Scripts here are fast — files arrive slowly, and in the wrong order. The browser sets priorities itself but does not know that this image is the main one and those twenty will never be seen.

By the end you can explain which files delay the first view, read the request order and hint priorities to the browser.

## The model: a kitchen queue

The cook (browser) gets orders as they read the menu (HTML). Without some dishes the table cannot be set (styles), others can come later (images below). Hints are "urgent" and "later" notes.

```mermaid
sequenceDiagram
  participant B as browser
  participant S as server
  B->>S: GET /page
  S->>B: HTML
  B->>S: CSS, scripts, images in view
  Note over B: first render waits for CSS
  B->>S: lazy images, when the user scrolls near
```

## What blocks rendering

| Resource | Blocks rendering | Blocks parsing |
|---|---|---|
| CSS in `head` | yes | no |
| a `script` without attributes in `head` | yes | yes |
| `defer`, module, `async` | no (usually) | no |
| images | no | no |
| fonts | delay text, not the page | no |

Why CSS blocks: otherwise the page would flash unstyled and rearrange.

## Request order in practice

```html
<!doctype html><meta charset="utf-8">
<link rel="preload" href="/late.png" as="image">
<link rel="stylesheet" href="/s.css">
<script src="/a.js" defer></script>
<body>
<img src="/hero.png" fetchpriority="high">
<img src="/normal.png">
<div style="height:5000px"></div>
<img src="/lazy.png" loading="lazy" width="100" height="100">
```

A local server records requests; an 800×600 window. First during loading, then after scrolling down:

```text
requests: /load /late.png /s.css /hero.png /a.js /normal.png
after scroll: /lazy.png
```

And the browser itself reports what blocked rendering:

```js
console.log(performance.getEntriesByType('resource')
  .map(e => `${new URL(e.name).pathname} ${e.initiatorType} ${e.renderBlockingStatus}`).join('\n'));
```

```text
/late.png link non-blocking
/s.css link blocking
/a.js script non-blocking
/hero.png img non-blocking
/normal.png img non-blocking
/favicon.ico other non-blocking
/lazy.png img non-blocking
```

Reading it:

- `preload` put `late.png` first in the queue although the markup has no such image.
- `hero.png` with high priority was requested before the deferred script.
- `lazy.png` was not requested until the user came near.
- Of all resources only the stylesheet delays rendering.

The order of sending is not the order of arrival: a fast file may overtake.

## Hints

| Markup | Meaning |
|---|---|
| `<link rel="preload" as="…">` | this page needs it, request now |
| `<link rel="preconnect">` | requests to this server are coming: DNS, TCP, TLS in advance |
| `<link rel="dns-prefetch">` | only resolve the name |
| `<link rel="prefetch">` | useful on the next page |
| `fetchpriority="high/low"` | a priority correction |
| `loading="lazy"` | postpone an image or `iframe` |

`preload` helps with what the browser finds late: a font from CSS, a background image.

## Lazy loading and jumps

Images get `width` and `height` so that space is taken before the file arrives. The main image of the first screen is **not** made lazy: it would arrive later.

## Weight and cache

Hints change the order, not the volume. First remove the excess, then compress (gzip, Brotli on the server), then cache — see [module 16](../16-caching-and-service-workers/overview.en.md).

## How to look

The Network tab: Priority and Initiator columns, the waterfall, network throttling. The Disable cache checkbox imitates a first visit.

## When to use what

| Situation | Solution |
|---|---|
| a font appears late | `preload` with `crossorigin` |
| images from a separate domain | `preconnect` |
| a long feed | `loading="lazy"` |
| the main image | normal, `fetchpriority="high"` |
| a large script of a rare feature | `import()` on demand |

## Try it yourself

<details>
<summary>Remove <code>preload</code>.</summary>

`late.png` is not requested at all: nothing on this page uses it. A needless `preload` is extra traffic and a console warning.

</details>

<details>
<summary>Add <code>loading="lazy"</code> to the main image.</summary>

The request starts later: the browser first waits for layout to learn whether the image is visible.

</details>

<details>
<summary>Remove <code>defer</code> from the script.</summary>

The script starts blocking parsing and rendering.

</details>

## Beginner mistakes

- ❌ `preload` for everything: if all is urgent, nothing is.
- ❌ A lazy main image.
- ❌ Images without dimensions.
- ❌ Measuring only on a fast network with a warm cache.

## Summary

- The first view waits for styles and blocking scripts.
- `preload`, `preconnect`, `fetchpriority` change the queue.
- `lazy` saves traffic on the invisible.
- Network shows the truth about order.

**Next:** the heaviest files are images and fonts: [module 11](../11-images-fonts-media/overview.en.md). Code splitting and measuring from script are in [advanced theory](advanced.en.md).

## Related materials

- [HTML semantics](../02-html-semantics/overview.en.md)

## Sources

- [web.dev: Understand the critical path](https://web.dev/learn/performance/understanding-the-critical-path)
- [web.dev: Fetch Priority](https://web.dev/articles/fetch-priority)
- [MDN: rel=preload](https://developer.mozilla.org/en-US/docs/Web/HTML/Reference/Attributes/rel/preload)
