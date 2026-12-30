---
title: "Core Web Vitals: expert"
lang: en
track: web-platform
kind: module
doc: expert
slug: 14-web-vitals
part: 3
tags: [web-platform, performance, web-vitals, lcp, inp, cls]
versions: "Web Vitals (LCP, INP, CLS); Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Core Web Vitals: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Subtleties of the definitions

- LCP stops updating after the first user action.
- LCP candidates: `img`, an image in `svg`, a video poster, a block with a background image, text blocks.
- CLS is not a sum over all time but the largest "window" of shifts: gaps under 1 s, a window no longer than 5 s.
- A shift within 500 ms after an action is not counted.
- A shift score = the fraction of affected area × the fraction of distance.
- INP is nearly the longest interaction of a visit; with many of them outliers are dropped. Clicks, taps and keys count, scrolling and hovering do not.

## API

| `type` | Entries |
|---|---|
| `largest-contentful-paint` | candidates |
| `layout-shift` | shifts |
| `event` | interactions |
| `long-animation-frame` | slow frames |
| `navigation`, `resource`, `paint` | loading |

Some of these types exist only in Chromium.

## Gotchas

- `buffered: true` returns entries that appeared before subscribing.
- A background tab distorts LCP.
- `transform` does not count as a shift.
- Cross-origin frames are accounted for differently in field data than from script.
- A return from bfcache is a separate visit.

## Trade-offs and alternatives

Metrics approximate experience. Custom marks (`performance.mark`) measure what matters to the product, for example "the price is visible".

## Code review

Bad:

```js
window.addEventListener('load', () => fetch('/vitals', { method: 'POST', body: String(performance.now()) }));
```

Comments: `load` does not reflect experience; one measurement instead of metrics; the request is lost on closing.

Better:

```js
onLCP(metric => navigator.sendBeacon('/vitals', JSON.stringify(metric)));
```

## Code review checklist

- Does the change not add shifts?
- Is there a response to an action within a frame or two?
- Has the main element not become heavier?
- Are field data collected?

## Interview questions

**1. Name the Core Web Vitals.**

<details><summary>Answer</summary>

LCP, INP, CLS.

</details>

**2. The "good" thresholds?**

<details><summary>Answer</summary>

2.5 s; 200 ms; 0.1.

</details>

**3. Which percentile?**

<details><summary>Answer</summary>

75th.

</details>

**4. What replaced FID?**

<details><summary>Answer</summary>

INP: it considers all interactions and the whole way to the frame.

</details>

**5. Field versus lab?**

<details><summary>Answer</summary>

Real users versus a controlled run.

</details>

**6. Why does CLS have no unit?**

<details><summary>Answer</summary>

A product of fractions of area and distance.

</details>

**7. What is TBT?**

<details><summary>Answer</summary>

A lab substitute for responsiveness: blocking time of long tasks.

</details>

**8. What does INP consist of?**

<details><summary>Answer</summary>

Input delay, processing, presentation.

</details>

**9. Why `sendBeacon`?**

<details><summary>Answer</summary>

Sending while leaving the page.

</details>

**10. Why is a shift after a click not counted?**

<details><summary>Answer</summary>

The user expects it (within 500 ms).

</details>

**11. What is most often the LCP?**

<details><summary>Answer</summary>

A large image or a block of text.

</details>

## Cheat sheet

- LCP ≤ 2.5 s · INP ≤ 200 ms · CLS ≤ 0.1 · p75.

## Related materials

- [Diagnostics](../15-performance-diagnostics/overview.en.md)

## Sources

- [web.dev: Defining the Core Web Vitals thresholds](https://web.dev/articles/defining-core-web-vitals-thresholds)
- [MDN: PerformanceObserver](https://developer.mozilla.org/en-US/docs/Web/API/PerformanceObserver)
