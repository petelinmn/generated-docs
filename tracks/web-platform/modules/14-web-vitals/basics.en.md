---
title: "Core Web Vitals: basics"
lang: en
track: web-platform
kind: module
doc: basics
slug: 14-web-vitals
part: 3
tags: [web-platform, performance, web-vitals, lcp, inp, cls]
versions: "Web Vitals (LCP, INP, CLS); Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Core Web Vitals: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 09](../09-browser-rendering/overview.en.md), [module 10](../10-resource-loading/overview.en.md), [module 11](../11-images-fonts-media/overview.en.md) · **Time:** ~2 h

## What this module is about

The owner of the Tea Shop says "everything opens instantly for me", while buyers leave without waiting. The owner has a fast laptop and a warm cache, the buyer a phone in the metro. Numbers that reflect the buyers' experience are needed.

By the end you can explain the three metrics, measure them in the browser and tie a bad value to a cause.

## The model: three questions of a user

```mermaid
flowchart LR
  A["Is it there yet? LCP"] --> B["Does it react? INP"]
  B --> C["Does it stay put? CLS"]
```

| Metric | What it measures | Good | Poor |
|---|---|---|---|
| LCP (Largest Contentful Paint) | when the largest element in the window is painted | ≤ 2.5 s | > 4 s |
| INP (Interaction to Next Paint) | delay from an action to the next frame | ≤ 200 ms | > 500 ms |
| CLS (Cumulative Layout Shift) | how much content moves unexpectedly | ≤ 0.1 | > 0.25 |

Between "good" and "poor" is "needs improvement". A page passes if 75% of visits are "good", separately for phones and desktops.

## Key concepts

**A metric** is a number that replaces the feeling "slow". With a number you can compare two versions of a page and notice a regression before buyers write about it.

**A percentile** is a value below which a given share of measurements lies. A 75th percentile LCP of 3 s means that three quarters of visits saw the main element within 3 s and a quarter later. An average does not work here: one hung tab distorts it, while a hundred slow phones dissolve among fast computers.

**An interaction** is a user action the page must answer: a click, a tap, a key press. The response consists of waiting for the thread to be free, the work of handlers and painting the next frame. The user sees only the sum.

**A layout shift** is an already shown element changing position without a user action. The typical nuisance: a person aims at "Cancel", a banner appears above it and the click lands on "Buy".

**`PerformanceObserver`** is a browser object that reports measurement entries as they appear. It is given the type of entries and a function; `buffered: true` also delivers what happened before subscribing, so an observer need not be attached at the very start.

## Measuring on a page

```html
<!doctype html><meta charset="utf-8"><style>body{margin:8px;font:16px sans-serif} #late{height:0}</style>
<div id="late"></div><h1 id="title">Green tea</h1><p id="big">A long description of the tea that is the largest block of text on this page, repeated to be large enough. A long description of the tea that is the largest block of text on this page.</p>
<button id="slow">Add to cart</button><button id="fast">Details</button>
<script>
const vitals = { lcp: null, cls: 0, inp: [] };
new PerformanceObserver(l => { for (const e of l.getEntries()) vitals.lcp = e.element?.id; }).observe({ type: 'largest-contentful-paint', buffered: true });
new PerformanceObserver(l => { for (const e of l.getEntries()) if (!e.hadRecentInput) vitals.cls += e.value; }).observe({ type: 'layout-shift', buffered: true });
new PerformanceObserver(l => { for (const e of l.getEntries()) if (e.interactionId && e.name === 'click') vitals.inp.push({ id: e.target?.id, duration: e.duration }); }).observe({ type: 'event', durationThreshold: 16, buffered: true });
document.querySelector('#slow').addEventListener('click', () => { const t = performance.now(); while (performance.now() - t < 300) {} document.querySelector('#title').textContent = 'Added'; });
document.querySelector('#fast').addEventListener('click', () => document.querySelector('#title').textContent = 'Details');
setTimeout(() => document.querySelector('#late').style.height = '150px', 800);
</script>
```

The page is opened in an 800×600 window; after the "banner" appears both buttons are pressed. The values from the `vitals` object:

```text
LCP element: #big, CLS after late banner: 0.098
#slow >=300ms, #fast <100ms
```

Reading it:

- The largest turned out to be the paragraph, not the heading: the area of the visible part counts.
- A 150px block inserted after 800 ms pushed everything down and gave a CLS of 0.098 — almost the limit with one change.
- A click with a 300-millisecond handler is an interaction longer than 300 ms: the user saw no response all that time.

This is a teaching meter. In a project take the `web-vitals` library: it handles the subtleties of the calculation.

## Field and lab

| | Field data (RUM) | Lab data |
|---|---|---|
| Source | real visitors | your run under set conditions |
| Tools | `web-vitals`, Chrome UX Report, Search Console | Lighthouse, DevTools, WebPageTest |
| Good for | judging experience and trends | reproducing and debugging |
| INP | measured | Lighthouse does not measure it, TBT instead |

## Causes and remedies

| Bad metric | Common causes | What to do |
|---|---|---|
| LCP | a slow server, blocking styles, a late or heavy image | speed up the response, [priorities](../10-resource-loading/overview.en.md), image size |
| INP | long tasks, heavy handlers, a huge DOM | [split work](../09-browser-rendering/overview.en.md), show a response at once |
| CLS | images without dimensions, insertions above, font swap | reserve space |

## When to use what

Start from field data: which metric is bad and on which pages. Then reproduce in the lab with a throttled processor and network.

## Try it yourself

<details>
<summary>Give <code>#late</code> a height of 150px from the start and only fill it with text on the timer.</summary>

CLS becomes zero: the space was reserved.

</details>

<details>
<summary>In the slow handler change the text first and run the long loop through <code>setTimeout</code>.</summary>

The interaction becomes short: the frame with the response is painted before the long work.

</details>

<details>
<summary>Insert the banner on a button click instead of a timer.</summary>

A shift right after an action is marked `hadRecentInput` and is not part of CLS.

</details>

## Beginner mistakes

- ❌ Judging by your own computer.
- ❌ Looking at the average instead of a percentile.
- ❌ Treating a Lighthouse score as user experience.
- ❌ Fixing everything at once without identifying the metric and cause.

## Summary

- LCP, INP, CLS are loading, response, stability.
- The threshold applies to the 75th percentile of real visits.
- The field says "what", the lab helps understand "why".

**Next:** the cause is looked for with a profiler — [module 15](../15-performance-diagnostics/overview.en.md). The parts of LCP and INP are in [advanced theory](advanced.en.md).

## Related materials

- [Observability](../../../observability/overview.en.md)

## Sources

- [web.dev: Web Vitals](https://web.dev/articles/vitals)
- [web.dev: INP](https://web.dev/articles/inp)
- [web.dev: CLS](https://web.dev/articles/cls)
