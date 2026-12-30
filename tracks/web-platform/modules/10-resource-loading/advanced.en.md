---
title: "Resource loading: advanced"
lang: en
track: web-platform
kind: module
doc: advanced
slug: 10-resource-loading
part: 2
tags: [web-platform, performance, resource-loading, preload, lazy-loading, render-blocking]
versions: "HTML Living Standard; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Resource loading: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Styles without blocking

```html
<link rel="stylesheet" href="print.css" media="print">
<link rel="stylesheet" href="wide.css" media="(width >= 900px)">
```

A stylesheet with a non-matching `media` loads with low priority and does not delay rendering. Critical first-screen styles are sometimes inlined in `<style>`: fewer requests, but not cached separately.

`@import` inside CSS is found only after the file loads — an extra step in the chain.

## Code splitting

```js
button.addEventListener('click', async () => {
  const { openMap } = await import('./map.js');
  openMap();
});
```

The module is requested on the first click. `<link rel="modulepreload">` loads a module and its dependencies in advance when use is likely soon.

## Fonts

```html
<link rel="preload" href="tea.woff2" as="font" type="font/woff2" crossorigin>
```

Without `crossorigin` the font loads twice: font requests are made in CORS mode.

## Resource Timing

```js
for (const e of performance.getEntriesByType('resource'))
  console.log(e.name, Math.round(e.duration), e.transferSize, e.nextHopProtocol);
```

`transferSize` is 0 for a cached response; for another origin details are available only with the `Timing-Allow-Origin` header.

## Connections

HTTP/2 and HTTP/3 carry many files over one connection, so HTTP/1.1-era tricks (bundling everything into one file, mirror domains) now often hurt.

## The next page

`prefetch` loads a document or file ahead with low priority. Speculation Rules (`<script type="speculationrules">`) in Chromium allow prefetching or prerendering the next page.

## Best practices

- Keep the chain of critical requests short.
- One or two `preload` checked by measurement.
- Include third-party scripts with `async` or on user action.

## Common mistakes

- ❌ `preload` with a wrong `as` — a double download.
- ❌ `preconnect` to a dozen domains.

## Related materials

- [Core Web Vitals](../14-web-vitals/overview.en.md)

## Sources

- [MDN: Speculation Rules API](https://developer.mozilla.org/en-US/docs/Web/API/Speculation_Rules_API)
- [MDN: PerformanceResourceTiming](https://developer.mozilla.org/en-US/docs/Web/API/PerformanceResourceTiming)
