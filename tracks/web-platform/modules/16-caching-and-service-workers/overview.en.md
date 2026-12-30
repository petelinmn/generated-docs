---
title: "Caching and service workers"
lang: en
track: web-platform
kind: module
doc: overview
slug: 16-caching-and-service-workers
part: 3
levels: [1, 2, 3, 4]
tags: [web-platform, http-caching, service-worker, cache-api, offline, pwa]
versions: "RFC 9111, Service Workers; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Caching and service workers

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A cache avoids downloading again what you already have. The HTTP cache is controlled by server headers, while a service worker — a script between the page and the network — gives full control and offline work.

## Key ideas

- `Cache-Control` decides how long a response is fresh.
- `no-cache` means store but check; `no-store` means do not store.
- Files with a hash in the name are cached for long.
- A service worker intercepts the requests of its scope.
- A bug in a service worker outlives a bug in a page.

## Minimal example

```http
Cache-Control: max-age=31536000, immutable
```

## When you need it

- ✅ Repeat visits, an unreliable network.
- ❌ A service worker "just in case".

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | the HTTP cache, revalidation, a service worker, offline |
| [2. Advanced](advanced.en.md) | strategies, version updates, storage, the manifest |
| [3. Expert](expert.en.md) | lifecycle, directives, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn web-platform 16-caching-and-service-workers level 5` |
| 6. Tests | not generated yet — `/learn web-platform 16-caching-and-service-workers level 6` |

## Related materials

- Before: [10 · Resource loading](../10-resource-loading/overview.en.md)
- Next: [17 · Browser security](../17-browser-security/overview.en.md)
