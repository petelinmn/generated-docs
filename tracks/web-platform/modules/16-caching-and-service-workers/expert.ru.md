---
title: "Кэш и service worker: экспертная теория"
lang: ru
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

# Кэш и service worker: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Жизненный цикл

`parsed → installing → installed (waiting) → activating → activated → redundant`. Worker останавливается в простое и запускается по событию: глобальные переменные не сохраняются.

## Директивы

| Директива | Смысл |
|---|---|
| `max-age`, `s-maxage` | срок для всех / для общих кэшей |
| `public`, `private` | можно ли хранить в общем кэше |
| `no-cache` | проверять перед использованием |
| `no-store` | не хранить |
| `immutable` | не проверять и при перезагрузке |
| `stale-while-revalidate` | отдавать устаревший, обновляя |
| `must-revalidate` | после срока только с проверкой |

`Vary` перечисляет заголовки запроса, от которых зависит ответ.

## Эвристическая свежесть

Ответ без `Cache-Control`, но с `Last-Modified` браузер может считать свежим некоторое время. Задавайте заголовки явно.

## bfcache

Переход «назад» может восстановить всю страницу из памяти. Обработчики `unload` мешают этому; используйте `pagehide` и проверяйте `pageshow.persisted`.

## Подвохи

- Жёсткая перезагрузка обходит worker.
- HTTP-кэш действует и на запросы из worker, включая его установку.
- `cache.match` по умолчанию учитывает строку запроса и `Vary`.
- Тело ответа читается один раз — нужен `clone()`.
- Кэш разделён по сайтам верхнего уровня: общий CDN не даёт переиспользования между сайтами.

## Компромиссы и альтернативы

CDN и заголовки решают большинство задач без кода. Worker оправдан офлайном, push и тонкими стратегиями; инструменты вроде Workbox снижают число ошибок.

## Code review

Плохо:

```js
self.addEventListener('fetch', e => e.respondWith(
  caches.match(e.request).then(hit => hit ?? fetch(e.request).then(res => {
    caches.open('cache').then(c => c.put(e.request, res));
    return res;
  }))));
```

Замечания: кэшируется всё, включая личные ответы и ошибки; «сначала кэш» навсегда; нет `clone()`; нет версии.

Лучше: перехватывать только свои неизменные файлы, проверять `res.ok` и `GET`, класть `res.clone()` в кэш с версией.

## Чек-лист code review

- Есть ли хеш у долго кэшируемых файлов?
- Не попадают ли личные данные в кэш?
- Как обновляется worker и удаляются старые кэши?
- Есть ли способ отключить worker?
- Что увидит пользователь без сети?

## Вопросы с собеседований

**1. `no-cache` против `no-store`?**

<details><summary>Ответ</summary>

Хранить и проверять против не хранить.

</details>

**2. Что такое ревалидация?**

<details><summary>Ответ</summary>

Условный запрос; при неизменности — 304.

</details>

**3. Зачем хеш в имени?**

<details><summary>Ответ</summary>

Новое содержимое — новый адрес.

</details>

**4. Что такое service worker?**

<details><summary>Ответ</summary>

Сценарий-посредник между страницей и сетью.

</details>

**5. Почему только HTTPS?**

<details><summary>Ответ</summary>

Подменённый worker получил бы постоянный контроль над сайтом.

</details>

**6. Почему новый worker ждёт?**

<details><summary>Ответ</summary>

Чтобы страницы не получили смесь версий.

</details>

**7. Что такое stale-while-revalidate?**

<details><summary>Ответ</summary>

Отдать сохранённое и обновить в фоне.

</details>

**8. Зачем `clone()`?**

<details><summary>Ответ</summary>

Поток тела читается один раз.

</details>

**9. Что делает `Vary`?**

<details><summary>Ответ</summary>

Разделяет варианты ответа по заголовкам запроса.

</details>

**10. Cache API против HTTP-кэша?**

<details><summary>Ответ</summary>

Первым управляет код, вторым — заголовки.

</details>

**11. Что такое bfcache?**

<details><summary>Ответ</summary>

Кэш целых страниц для «назад» и «вперёд».

</details>

## Шпаргалка

- Хеш → год; HTML → `no-cache`; секреты → `no-store`.

## Связанные материалы

- [Безопасность](../17-browser-security/overview.ru.md)

## Источники

- [MDN: Cache-Control](https://developer.mozilla.org/en-US/docs/Web/HTTP/Reference/Headers/Cache-Control)
- [W3C: Service Workers](https://www.w3.org/TR/service-workers/)
