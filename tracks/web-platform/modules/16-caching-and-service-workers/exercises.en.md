---
title: "Exercises: Caching and service workers"
lang: en
track: web-platform
kind: module
doc: exercises
slug: 16-caching-and-service-workers
part: 3
tags: [web-platform, http-caching, service-worker, cache-api, offline, pwa]
versions: "RFC 9111, Service Workers; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Exercises: Caching and service workers

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 Headers

**Task:** choose `Cache-Control` for `index.html`, `main.8c1.css`, `/api/me`.

**Expected result:** three different values.

<details><summary>Hint</summary>

Mutability and whether data is personal.

</details>

<details><summary>Solution</summary>

`no-cache`; `max-age=31536000, immutable`; `private, no-store`.

</details>

## 2. 🟡 Network first

**Task:** for pages take the network, without it the cache.

**Expected result:** a fresh page online, the last one offline.

<details><summary>Hint</summary>

`request.mode === 'navigate'`.

</details>

<details><summary>Solution</summary>

```js
self.addEventListener('fetch', e => {
  if (e.request.mode !== 'navigate') return;
  e.respondWith((async () => {
    const cache = await caches.open('pages-v1');
    try {
      const res = await fetch(e.request);
      if (res.ok) await cache.put(e.request, res.clone());
      return res;
    } catch {
      return await cache.match(e.request) ?? new Response('Offline', { status: 503 });
    }
  })());
});
```

</details>

## 3. 🔴 An emergency off switch

**Task:** an `sw.js` that unregisters itself and clears caches.

**Expected result:** after the update the site works without a worker.

<details><summary>Hint</summary>

`skipWaiting`, `registration.unregister`.

</details>

<details><summary>Solution</summary>

```js
self.addEventListener('install', () => self.skipWaiting());
self.addEventListener('activate', e => e.waitUntil((async () => {
  for (const key of await caches.keys()) await caches.delete(key);
  await self.registration.unregister();
})()));
```

</details>
