---
title: "Resource loading: expert"
lang: en
track: web-platform
kind: module
doc: expert
slug: 10-resource-loading
part: 2
tags: [web-platform, performance, resource-loading, preload, lazy-loading, render-blocking]
versions: "HTML Living Standard; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Resource loading: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Priorities in Chromium

The document and styles are the highest; fonts and scripts in `head` high; images are low by default and raised when in the viewport; `async`/`defer` low. `fetchpriority` shifts within a type. This is implementation behaviour, not the standard, and it changes between versions.

## Early hints

The `103 Early Hints` status lets a server send `Link: <...>; rel=preload` before the response is ready.

## Cache and repeat visits

A resource from the HTTP cache needs no network; file names with a content hash allow caching them for long.

## `as` reference

| `as` | Resource |
|---|---|
| `style` | CSS |
| `script` | a classic script |
| `font` | a font |
| `image` | an image |
| `fetch` | data for `fetch` |

## Gotchas

- An unused `preload` causes a console warning.
- The lazy-loading threshold depends on the browser and network speed: "off screen" does not mean "will not load".
- A CSS `background` image cannot be made lazy with an attribute.
- An `async` script can block parsing while it runs.
- The preload scanner does not see resources added by script.

## Trade-offs and alternatives

Inlining resources into HTML removes a request at the price of caching. Server rendering shows content earlier but raises response time. A CDN shortens the distance to the user.

## Code review

Bad:

```html
<head>
  <script src="https://example.com/analytics.js"></script>
  <link rel="preload" href="a.jpg"><link rel="preload" href="b.jpg">
</head>
<body><img src="hero.jpg" loading="lazy"></body>
```

Comments: a third-party script blocks the page; `preload` without `as` and not for the main image; the main image is deferred and without dimensions.

Better:

```html
<head><script src="https://example.com/analytics.js" async></script></head>
<body><img src="hero.jpg" width="800" height="400" fetchpriority="high" alt="Green tea"></body>
```

## Code review checklist

- What blocks the first view and is it necessary?
- Is the main image not lazy?
- Is every `preload` justified?
- Do images have dimensions?
- Is no third-party script included synchronously?

## Interview questions

**1. Why does CSS block rendering?**

<details><summary>Answer</summary>

To avoid showing an unstyled page.

</details>

**2. `preload` versus `prefetch`?**

<details><summary>Answer</summary>

For this page now versus for the next later.

</details>

**3. What does `preconnect` do?**

<details><summary>Answer</summary>

DNS, TCP and TLS in advance.

</details>

**4. When is `lazy` harmful?**

<details><summary>Answer</summary>

On first-screen images.

</details>

**5. Why `crossorigin` on a font preload?**

<details><summary>Answer</summary>

The request mode must match, otherwise it loads again.

</details>

**6. What is the preload scanner?**

<details><summary>Answer</summary>

An early pass over HTML to start downloads.

</details>

**7. What is the critical rendering path?**

<details><summary>Answer</summary>

Resources and steps without which there is no first view.

</details>

**8. How to split code?**

<details><summary>Answer</summary>

Dynamic `import()`.

</details>

**9. What does HTTP/2 change?**

<details><summary>Answer</summary>

Multiplexing: many requests in one connection.

</details>

**10. Why is `@import` in CSS bad?**

<details><summary>Answer</summary>

It lengthens the request chain.

</details>

**11. How to know a response came from cache?**

<details><summary>Answer</summary>

`transferSize` is 0, a mark in Network.

</details>

## Cheat sheet

- Styles early, scripts `defer`, images `lazy` — except the first screen.

## Related materials

- [HTTP cache and service worker](../16-caching-and-service-workers/overview.en.md)

## Sources

- [web.dev: Resource hints](https://web.dev/learn/performance/resource-hints)
- [RFC 8297: Early Hints](https://www.rfc-editor.org/rfc/rfc8297)
