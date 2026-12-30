---
title: "Core Web Vitals: advanced"
lang: en
track: web-platform
kind: module
doc: advanced
slug: 14-web-vitals
part: 3
tags: [web-platform, performance, web-vitals, lcp, inp, cls]
versions: "Web Vitals (LCP, INP, CLS); Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Core Web Vitals: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What LCP consists of

| Part | What it is |
|---|---|
| TTFB | waiting for the first byte |
| resource load delay | until the browser starts fetching the image |
| resource load time | the download itself |
| render delay | until the element is shown |

The largest part is optimized. If the image is found late, an `img` in markup instead of a CSS background and `fetchpriority="high"` help.

## What INP consists of

Input delay (the thread is busy with another task) + handler time + delay to the frame (styles, layout, paint). A long handler is treated like this:

```js
button.addEventListener('click', async () => {
  showSpinner();
  await new Promise(r => requestAnimationFrame(() => setTimeout(r)));
  doHeavyWork();
});
```

## Collecting data

```js
import { onCLS, onINP, onLCP } from 'web-vitals';
const send = metric => navigator.sendBeacon('/vitals', JSON.stringify({ name: metric.name, value: metric.value, id: metric.id, page: location.pathname }));
onCLS(send); onINP(send); onLCP(send);
```

`sendBeacon` sends data even while the page is closing. Do not send personal data in addresses and labels.

## Budgets

Limits in CI: script size, LCP in Lighthouse CI. A budget catches a regression before release.

## Supporting metrics

| Metric | What |
|---|---|
| TTFB | server response |
| FCP | first content |
| TBT | the total "excess" part of long tasks in the lab |

## Single-page applications

Transitions without loading a document are poorly seen by the standard metrics: LCP is counted for the first load.

## Best practices

- Look at distributions by device and page.
- Measure before and after a change.

## Common mistakes

- ❌ Removing the "large element" to cheat LCP.
- ❌ A loading indicator that itself shifts content.

## Related materials

- [Images](../11-images-fonts-media/overview.en.md)

## Sources

- [web.dev: Optimize LCP](https://web.dev/articles/optimize-lcp)
- [GoogleChrome/web-vitals](https://github.com/GoogleChrome/web-vitals)
