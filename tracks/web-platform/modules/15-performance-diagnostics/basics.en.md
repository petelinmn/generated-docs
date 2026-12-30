---
title: "Performance diagnostics: basics"
lang: en
track: web-platform
kind: module
doc: basics
slug: 15-performance-diagnostics
part: 3
tags: [web-platform, performance, devtools, profiling, memory-leaks, long-tasks]
versions: "Microsoft Edge 159 DevTools"
status: draft
updated: 2026-12-30
---

# Performance diagnostics: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 09](../09-browser-rendering/overview.en.md), [module 14](../14-web-vitals/overview.en.md) · **Time:** ~2 h

## What this module is about

The [INP](../14-web-vitals/overview.en.md) metric of the order page is bad, and after half an hour of use the Tea Shop catalog barely moves. A metric says there is a problem but not where. Tools are needed that show which function took the thread and what takes up memory.

By the end you can pick the right DevTools tab, find a long task and confirm a memory leak.

## The model: a doctor

First the complaint, then the measurement, then a hypothesis, treatment and a second measurement.

```mermaid
flowchart LR
  A["Reproduce"] --> B["Measure"]
  B --> C["Find the biggest cost"]
  C --> D["Change one thing"]
  D --> E["Measure again"]
  E --> B
```

## Key concepts

**A profiler** records what the browser was doing: which functions were called and how long they took, when styles and layout were computed. It replaces the argument "probably the list is slow" with a recording where it is visible.

**The main thread** runs scripts, styles, layout and most of painting one after another. While one runs the rest wait, so a long function also stops the response to clicks ([module 09](../09-browser-rendering/overview.en.md)).

**The heap** is the memory where JavaScript objects live. **The garbage collector** from time to time frees those that cannot be reached through references from global objects, running functions and the document.

**A heap snapshot** is a list of all objects in memory at a moment, with who references whom. One snapshot says little; comparing two, before and after a repeated action, shows what accumulates.

**A detached node** is an element removed from the document that code still references. It is not visible but takes memory together with its descendants.

**Throttling** in DevTools artificially slows the processor and the network. It does not turn a laptop into a phone but shows problems that are invisible on a fast machine.

## Tools

| Complaint | DevTools tab | What to look at |
|---|---|---|
| opens slowly | Network, Lighthouse | waterfall, sizes, order |
| sluggish response and scrolling | Performance | long tasks, flame chart |
| gets worse over time | Memory, Performance monitor | growth of the heap and the number of DOM nodes |
| excess code | Coverage | unused bytes |

Measure in a window without extensions, with processor and network throttling in the Performance panel.

A **flame chart** is read like this: horizontal is time, vertical is the call stack. A wide bar is an expensive function; a red corner marks a long task — more than 50 ms during which the thread does not respond.

## A slow frame from code

Chromium can report which script took up a frame (Long Animation Frames):

```html
<!doctype html><meta charset="utf-8"><button id="b">Add to cart</button>
<script>
function heavy() { const t = performance.now(); while (performance.now() - t < 200) {} document.body.append('done'); }
new PerformanceObserver(list => {
  for (const f of list.getEntries()) {
    const s = f.scripts.find(s => s.invoker.includes('onclick'));
    if (!s) continue;
    console.log(`long animation frame: >=200ms ${f.duration >= 200}, blocking>100 ${f.blockingDuration > 100}, invoker=${s.invoker}, function=${s.sourceFunctionName}`);
  }
}).observe({ type: 'long-animation-frame', buffered: true });
document.querySelector('#b').onclick = heavy;
</script>
```

After pressing the button:

```text
long animation frame: >=200ms true, blocking>100 true, invoker=BUTTON#b.onclick, function=heavy
```

Reading it: the element, the handler and the function are named. Such entries can be collected from real users.

## A memory leak

The garbage collector frees only unreachable objects. If nodes removed from the page stay in an array, a map or a subscription closure, they live on.

```html
<!doctype html><meta charset="utf-8"><div id="list"></div>
<script>
window.cache = [];
function render(keep) {
  const list = document.querySelector('#list');
  list.replaceChildren();
  for (let i = 0; i < 1000; i++) {
    const row = document.createElement('div');
    row.textContent = 'row ' + i;
    list.append(row);
    if (keep) window.cache.push(row);
  }
}
</script>
```

The number of DOM nodes in memory was measured after a forced garbage collection, relative to the empty page: after five calls of `render(true)`, after clearing `cache` and the list, and after five calls of `render(false)`:

```text
leaking version, extra nodes after 5 renders: 10000
after cache.length = 0: 0
fixed version, after 5 renders: 2000
```

Reading it:

- 5 redraws of 1000 rows gave 10000 extra nodes (an element and its text): old rows are removed from the page, but `cache` holds them.
- Clearing the array together with the list freed everything.
- The fixed version holds only the current 2000 nodes.

By hand the same is seen like this: the Memory tab → a heap snapshot → the action several times → a second snapshot → comparison and the `Detached` filter.

## When to use what

`console.time` and marks check a hypothesis about one section. A profiler is for when you do not know where to look. Field entries are for what does not reproduce on a developer's machine.

## Try it yourself

<details>
<summary>Change the loop in <code>heavy</code> to 30 ms.</summary>

There is no slow frame: entries appear for frames longer than 50 ms.

</details>

<details>
<summary>Split the work into 20 ms pieces with <code>setTimeout</code>.</summary>

Slow frames disappear and the page answers between pieces; the total time grows slightly.

</details>

<details>
<summary>In <code>render(true)</code> push only <code>row.textContent</code> into the array.</summary>

Nodes do not leak: a string is stored, not an element.

</details>

## Beginner mistakes

- ❌ Profiling a debug build and treating it as the result.
- ❌ Measuring once.
- ❌ Optimizing something that is not the most expensive.
- ❌ Leaving browser extensions on.

## Summary

- Measure, change one thing, measure again.
- A long task hurts response; a flame chart shows the culprit.
- A leak is an extra reference.

**Next:** the fastest request is the one that never happened — [module 16](../16-caching-and-service-workers/overview.en.md). Marks and snapshots in detail are in [advanced theory](advanced.en.md).

## Related materials

- [JavaScript and the event loop](../../../javascript/overview.en.md)

## Sources

- [Chrome DevTools: Analyze runtime performance](https://developer.chrome.com/docs/devtools/performance)
- [Chrome: Long Animation Frames API](https://developer.chrome.com/docs/web-platform/long-animation-frames)
- [Chrome DevTools: Fix memory problems](https://developer.chrome.com/docs/devtools/memory-problems)
