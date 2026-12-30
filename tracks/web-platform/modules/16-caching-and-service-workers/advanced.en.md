---
title: "Caching and service workers: advanced"
lang: en
track: web-platform
kind: module
doc: advanced
slug: 16-caching-and-service-workers
part: 3
tags: [web-platform, http-caching, service-worker, cache-api, offline, pwa]
versions: "RFC 9111, Service Workers; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Caching and service workers: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Strategies

| Strategy | Behaviour | For |
|---|---|---|
| cache first | cache, else network | immutable files |
| network first | network, else cache | pages, data |
| stale-while-revalidate | cache at once, update in the background | avatars, a catalog |
| network only | no cache | payment |

```js
async function staleWhileRevalidate(event) {
  const cache = await caches.open('tea-v1');
  const hit = await cache.match(event.request);
  const fresh = fetch(event.request).then(res => { if (res.ok) cache.put(event.request, res.clone()); return res; });
  event.waitUntil(fresh.catch(() => {}));
  return hit ?? fresh;
}
```

## Updating a worker

A new `sw.js` installs but waits until all tabs with the old one are closed. `skipWaiting()` speeds up the switch, but then an old page may get new resources. Old caches are deleted in `activate`:

```js
self.addEventListener('activate', e => e.waitUntil(
  caches.keys().then(keys => Promise.all(keys.filter(k => k !== 'tea-v2').map(k => caches.delete(k))))));
```

## Storage

The quota depends on the browser and disk; data can be evicted. `navigator.storage.estimate()` shows usage, `persist()` asks not to delete.

## An installable application

A manifest (`<link rel="manifest">`: name, icons, `display: standalone`) lets a site be installed. Together with offline work this is called a PWA.

## Best practices

- A version in the cache name.
- A prepared "no network" page.
- Have a kill switch: a worker that clears caches and unregisters.

## Common mistakes

- ❌ Long caching of `sw.js` itself.
- ❌ `cache.put` of an error response.

## Related materials

- [Resource loading](../10-resource-loading/overview.en.md)

## Sources

- [web.dev: The offline cookbook](https://web.dev/articles/offline-cookbook)
- [MDN: Storage quotas](https://developer.mozilla.org/en-US/docs/Web/API/Storage_API/Storage_quotas_and_eviction_criteria)
