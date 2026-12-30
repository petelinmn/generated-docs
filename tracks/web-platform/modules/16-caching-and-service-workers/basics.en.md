---
title: "Caching and service workers: basics"
lang: en
track: web-platform
kind: module
doc: basics
slug: 16-caching-and-service-workers
part: 3
tags: [web-platform, http-caching, service-worker, cache-api, offline, pwa]
versions: "RFC 9111, Service Workers; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Caching and service workers: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 10](../10-resource-loading/overview.en.md) · **Time:** ~3 h

## What this module is about

A buyer returns to the Tea Shop and downloads the same logo and styles again. And in the metro the catalog does not open at all. Caching headers solve the first, a service worker the second. A mistake is equally unpleasant in both: the user sees an old price.

By the end you can choose headers for different resources, explain revalidation and write a simple service worker with an offline response.

## The model: a pantry

`max-age` is "best before": until then take without asking. `no-cache` is "check before use": the response is stored, but the server confirms it has not changed. `no-store` is "do not keep".

```mermaid
flowchart LR
  P["page: fetch"] --> SW["service worker (if any)"]
  SW --> HC["HTTP cache"]
  HC --> S["server"]
```

## Key concepts

**A cache** is a stored copy of a response. The gain is double: the page does not wait for the network and the server does not do the same work again. The price is that the copy may lag behind the original, and all of caching comes down to the question of how long it can still be trusted.

**A fresh response** is used by the browser without contacting the server. When the lifetime expires the response becomes **stale**: it is still there, but is checked before use.

**`ETag`** is a version tag the server attaches to a response. On a check the browser returns it in the `If-None-Match` header; if the tag is unchanged the server answers `304 Not Modified` without a body. The request still travels the network, but there is nothing to download.

**The Cache API** is a store of request–response pairs controlled by code: you put them, you delete them. It does not depend on freshness headers, so the author is responsible for staleness.

**The scope** of a service worker is set by the path of its file: `/sw.js` sees the whole site, `/shop/sw.js` only pages under `/shop/`.

**`waitUntil` and `respondWith`** extend an event: the first asks not to stop the worker until a promise settles, the second gives the browser a response instead of the usual trip to the network.

## The HTTP cache in action

The server serves `v1` and between two requests changes the content to `v2`:

```js
// server.mjs
import http from 'node:http';
let version = 1;
let log = [];
const server = http.createServer((req, res) => {
  log.push(req.url + (req.headers['if-none-match'] ? ' (If-None-Match)' : ''));
  if (req.url === '/') return res.end('<!doctype html><title>cache</title>');
  const headers = req.url === '/fresh' ? { 'Cache-Control': 'max-age=60' }
    : req.url === '/nostore' ? { 'Cache-Control': 'no-store' }
    : { 'Cache-Control': 'no-cache', ETag: `"v${version}"` };
  if (headers.ETag && req.headers['if-none-match'] === headers.ETag) return res.writeHead(304, headers).end();
  res.writeHead(200, headers).end('v' + version);
});
server.listen(3000);
```

In the console of the open page two `fetch` calls of the same address are made; between them `version` becomes 2:

```text
/fresh (Cache-Control max-age=60): 200 v1 | then 200 v1 | server saw: /fresh
/nostore: 200 v1 | then 200 v2 | server saw: /nostore, /nostore
/etag (no-cache + ETag): 200 v1 | then 200 v2 | server saw: /etag, /etag (If-None-Match)
/etag unchanged: 200 v1 | server saw: /etag (If-None-Match)
```

Reading it:

- `max-age`: the second request did not reach the server, the page got the old `v1`.
- `no-store`: two full requests.
- `ETag`: the browser asks "has what I hold under the tag `"v1"` changed?". It had — a `200` with a new body came.
- It had not — the server answered `304` with no body, while `fetch` shows `200`: status 304 is hidden from the page.

## What to cache how

| Resource | Header |
|---|---|
| `app.3f9a1c.js`, hashed images | `max-age=31536000, immutable` |
| HTML | `no-cache` |
| user data | `private, no-cache` or `no-store` |
| prices, stock | a short `max-age` or `no-cache` |

A hashed name changes with the content, so an "eternal" lifetime is safe.

## A service worker

This is a script the browser runs apart from the page. It sees requests and decides what to answer. It works only over HTTPS and on `localhost`.

```js
// sw.js
self.addEventListener('install', e => e.waitUntil(caches.open('tea-v1').then(c => c.add('/price'))));
self.addEventListener('activate', e => e.waitUntil(clients.claim()));
self.addEventListener('fetch', e => {
  if (new URL(e.request.url).pathname === '/price')
    e.respondWith(caches.match(e.request).then(hit => hit ?? fetch(e.request)));
});
```

```js
// in the page
await navigator.serviceWorker.register('/sw.js');
```

The server answers `/price` with `price 1`. Requests after registration, then without a network:

```text
controlled: true, /price = 200 price 1 | server saw: nothing
offline /price = 200 price 1
offline /nostore = ... TypeError: Failed to fetch
```

Reading it:

- `install` put `/price` into the `tea-v1` cache in advance.
- `clients.claim()` took control of the already open page.
- The server saw no request — the worker answered.
- Without a network only what was put in the cache works.

## When to use what

| Need | Solution |
|---|---|
| not downloading unchanged files | HTTP headers |
| offline work | a service worker |
| storing application data | IndexedDB |
| small settings | `localStorage` |

Set up headers first: they are simpler and safer.

## Try it yourself

<details>
<summary>Change the price on the server and reload the page with the worker.</summary>

The old price is shown: the cache-first strategy does not go to the network.

</details>

<details>
<summary>Swap the order in <code>fetch</code>: network first, cache on error.</summary>

The price is fresh when online and the last known one offline.

</details>

<details>
<summary>Remove <code>clients.claim()</code>.</summary>

The page comes under control only after a reload.

</details>

## Beginner mistakes

- ❌ A long `max-age` for a file without a hash in its name.
- ❌ Confusing `no-cache` and `no-store`.
- ❌ Cache first for frequently changing data.
- ❌ Caching personal responses in a shared cache.

## Summary

- `Cache-Control` sets freshness, `ETag` checking.
- A hash in the name allows long caching.
- A service worker gives offline work and the duty of updating.

**Next:** so far it was about speed. What can harm the user — [module 17](../17-browser-security/overview.en.md). Strategies and worker updates are in [advanced theory](advanced.en.md).

## Related materials

- [Redis as a cache](../../../redis/overview.en.md)

## Sources

- [MDN: HTTP caching](https://developer.mozilla.org/en-US/docs/Web/HTTP/Guides/Caching)
- [MDN: Using Service Workers](https://developer.mozilla.org/en-US/docs/Web/API/Service_Worker_API/Using_Service_Workers)
- [RFC 9111](https://www.rfc-editor.org/rfc/rfc9111)
