---
title: "Упражнения: Кэш и service worker"
lang: ru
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

# Упражнения: Кэш и service worker

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Заголовки

**Задача:** выбрать `Cache-Control` для `index.html`, `main.8c1.css`, `/api/me`.

**Ожидаемый результат:** три разных значения.

<details><summary>Подсказка</summary>

Изменяемость и личность данных.

</details>

<details><summary>Решение</summary>

`no-cache`; `max-age=31536000, immutable`; `private, no-store`.

</details>

## 2. 🟡 Network first

**Задача:** для страниц брать сеть, без сети — кэш.

**Ожидаемый результат:** свежая страница онлайн, последняя офлайн.

<details><summary>Подсказка</summary>

`request.mode === 'navigate'`.

</details>

<details><summary>Решение</summary>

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

## 3. 🔴 Аварийное отключение

**Задача:** `sw.js`, который снимает себя и чистит кэши.

**Ожидаемый результат:** после обновления сайт работает без worker.

<details><summary>Подсказка</summary>

`skipWaiting`, `registration.unregister`.

</details>

<details><summary>Решение</summary>

```js
self.addEventListener('install', () => self.skipWaiting());
self.addEventListener('activate', e => e.waitUntil((async () => {
  for (const key of await caches.keys()) await caches.delete(key);
  await self.registration.unregister();
})()));
```

</details>
