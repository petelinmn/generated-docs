---
title: "Кэш и service worker: продвинутая теория"
lang: ru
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

# Кэш и service worker: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Стратегии

| Стратегия | Поведение | Для чего |
|---|---|---|
| cache first | кэш, иначе сеть | неизменные файлы |
| network first | сеть, иначе кэш | страницы, данные |
| stale-while-revalidate | кэш сразу, обновление в фоне | аватары, каталог |
| network only | без кэша | оплата |

```js
async function staleWhileRevalidate(event) {
  const cache = await caches.open('tea-v1');
  const hit = await cache.match(event.request);
  const fresh = fetch(event.request).then(res => { if (res.ok) cache.put(event.request, res.clone()); return res; });
  event.waitUntil(fresh.catch(() => {}));
  return hit ?? fresh;
}
```

## Обновление worker

Новый файл `sw.js` устанавливается, но ждёт, пока закроются все вкладки со старым. `skipWaiting()` ускоряет переход, но тогда старая страница может получить новые ресурсы. Старые кэши удаляют в `activate`:

```js
self.addEventListener('activate', e => e.waitUntil(
  caches.keys().then(keys => Promise.all(keys.filter(k => k !== 'tea-v2').map(k => caches.delete(k))))));
```

## Хранилище

Квота зависит от браузера и диска; данные могут быть вытеснены. `navigator.storage.estimate()` показывает занятое, `persist()` просит не удалять.

## Устанавливаемое приложение

Манифест (`<link rel="manifest">`: название, иконки, `display: standalone`) позволяет установить сайт. Это и называют PWA вместе с офлайн-работой.

## Лучшие практики

- Версия в имени кэша.
- Заранее подготовленная страница «нет сети».
- Иметь «выключатель»: worker, который очищает кэши и снимает регистрацию.

## Частые ошибки

- ❌ Долгий кэш самого `sw.js`.
- ❌ `cache.put` ответа с ошибкой.

## Связанные материалы

- [Загрузка ресурсов](../10-resource-loading/overview.ru.md)

## Источники

- [web.dev: The offline cookbook](https://web.dev/articles/offline-cookbook)
- [MDN: Storage quotas](https://developer.mozilla.org/en-US/docs/Web/API/Storage_API/Storage_quotas_and_eviction_criteria)
