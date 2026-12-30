---
title: "Caching and service workers: expert"
lang: en
track: web-platform
kind: module
doc: expert
slug: 16-caching-and-service-workers
part: 3
tags: [web-platform, http-caching, service-worker, cache-api, offline, pwa]
versions: "RFC 9111, Service Workers; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Caching and service workers: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Lifecycle

`parsed → installing → installed (waiting) → activating → activated → redundant`. A worker is stopped when idle and started by an event: global variables are not preserved.

## Directives

| Directive | Meaning |
|---|---|
| `max-age`, `s-maxage` | lifetime for all / for shared caches |
| `public`, `private` | whether a shared cache may store |
| `no-cache` | check before use |
| `no-store` | do not store |
| `immutable` | do not check even on reload |
| `stale-while-revalidate` | serve stale while updating |
| `must-revalidate` | after expiry only with a check |

`Vary` lists the request headers the response depends on.

## Heuristic freshness

A response without `Cache-Control` but with `Last-Modified` may be treated by the browser as fresh for a while. Set headers explicitly.

## bfcache

Going "back" may restore the whole page from memory. `unload` handlers prevent this; use `pagehide` and check `pageshow.persisted`.

## Gotchas

- A hard reload bypasses the worker.
- The HTTP cache also applies to requests from the worker, including its installation.
- `cache.match` by default considers the query string and `Vary`.
- A response body is read once — `clone()` is needed.
- The cache is partitioned by top-level site: a shared CDN gives no reuse between sites.

## Trade-offs and alternatives

A CDN and headers solve most tasks without code. A worker is justified by offline work, push and fine strategies; tools such as Workbox reduce the number of mistakes.

## Code review

Bad:

```js
self.addEventListener('fetch', e => e.respondWith(
  caches.match(e.request).then(hit => hit ?? fetch(e.request).then(res => {
    caches.open('cache').then(c => c.put(e.request, res));
    return res;
  }))));
```

Comments: everything is cached, personal responses and errors included; cache first forever; no `clone()`; no version.

Better: intercept only your own immutable files, check `res.ok` and `GET`, put `res.clone()` into a versioned cache.

## Code review checklist

- Do long-cached files have a hash?
- Does personal data not get into the cache?
- How is the worker updated and old caches deleted?
- Is there a way to disable the worker?
- What does a user see without a network?

## Interview questions

**1. `no-cache` versus `no-store`?**

<details><summary>Answer</summary>

Store and check versus do not store.

</details>

**2. What is revalidation?**

<details><summary>Answer</summary>

A conditional request; 304 if unchanged.

</details>

**3. Why a hash in the name?**

<details><summary>Answer</summary>

New content means a new address.

</details>

**4. What is a service worker?**

<details><summary>Answer</summary>

A script acting as a proxy between the page and the network.

</details>

**5. Why HTTPS only?**

<details><summary>Answer</summary>

A substituted worker would get lasting control of the site.

</details>

**6. Why does a new worker wait?**

<details><summary>Answer</summary>

So that pages do not get a mix of versions.

</details>

**7. What is stale-while-revalidate?**

<details><summary>Answer</summary>

Serve the stored copy and update in the background.

</details>

**8. Why `clone()`?**

<details><summary>Answer</summary>

A body stream is read once.

</details>

**9. What does `Vary` do?**

<details><summary>Answer</summary>

Separates response variants by request headers.

</details>

**10. Cache API versus the HTTP cache?**

<details><summary>Answer</summary>

The first is controlled by code, the second by headers.

</details>

**11. What is bfcache?**

<details><summary>Answer</summary>

A cache of whole pages for "back" and "forward".

</details>

## Cheat sheet

- Hash → a year; HTML → `no-cache`; secrets → `no-store`.

## Related materials

- [Security](../17-browser-security/overview.en.md)

## Sources

- [MDN: Cache-Control](https://developer.mozilla.org/en-US/docs/Web/HTTP/Reference/Headers/Cache-Control)
- [W3C: Service Workers](https://www.w3.org/TR/service-workers/)
