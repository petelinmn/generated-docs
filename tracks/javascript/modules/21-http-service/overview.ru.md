---
title: "HTTP-сервис на Node.js"
lang: ru
track: javascript
kind: module
doc: overview
slug: 21-http-service
part: 3
levels: [1, 2, 3, 4, 5]
tags: [http,nodejs,routing,middleware,graceful-shutdown,streams]
versions: "Node.js 24"
status: draft
updated: 2026-12-17
---

# HTTP-сервис на Node.js

🌐 **Русский** · [English](overview.en.md)

> HTTP-сервис на Node.js: как работает встроенный модуль `node:http`, как строятся маршрутизация, middleware и обработка ошибок, и когда пора брать фреймворк.

## Коротко

Любой веб-фреймворк Node.js — надстройка над `http.createServer`. Знание того, что под капотом (поток запроса, заголовки, таймауты, остановка сервера), нужно, чтобы писать корректные сервисы и понимать поведение [Fastify](../../libraries/fastify/overview.ru.md). Модуль разбирает сервис «с нуля»: маршруты, тело, middleware, ошибки, потоки, тесты на свободном порту.

## Ключевые идеи

- Сервер — функция `(req, res)`; `req` и `res` — потоки.
- `req.url` — только путь и запрос: адрес собирают через `new URL`.
- Тело читают как поток, с ограничением размера.
- Middleware — композиция функций `(req, res, next)`.
- Ошибки: подробности в журнал, клиенту — общий ответ.
- Таймауты и корректная остановка — часть сервиса, а не опция.
- Тесты поднимают сервер на порту `0` и ходят по loopback.

## Минимальный пример

```js
import http from "node:http";

async function withServer(handler, run) {
  const server = http.createServer(handler);
  await new Promise((r) => server.listen(0, "127.0.0.1", r));       // port 0: the OS picks a free port
  const base = `http://127.0.0.1:${server.address().port}`;
  try {
    return await run(base, server);
  } finally {
    server.closeAllConnections();
    await new Promise((r) => server.close(r));
  }
}
await withServer(
  (req, res) => {
    res.writeHead(200, { "content-type": "application/json; charset=utf-8" });
    res.end(JSON.stringify({ method: req.method, url: req.url }));
  },
  async (base) => {
    const r = await fetch(`${base}/hello?x=1`);
    console.log(r.status, r.headers.get("content-type"), await r.text());
  },
);
```

```text
200 application/json; charset=utf-8 {"method":"GET","url":"/hello?x=1"}
```

## Когда применять и когда нет

| Ситуация | Решение |
|---|---|
| Учебный пример, прокси, простая служба | `node:http` |
| Схемы, валидация, плагины, производительность | [Fastify](../../libraries/fastify/overview.ru.md) |
| Большой проект с модулями и внедрением зависимостей | NestJS и подобные |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | сервер на `node:http`, запрос и ответ, JSON, чтение тела, маршрутизация |
| [2. Продвинутая теория](advanced.ru.md) | middleware, обработка ошибок, таймауты, потоковые ответы, корректная остановка, тесты |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| [5. Запускаемые примеры](code/examples/) | примеры и [решения упражнений](code/solutions/) |
| 6. Тесты | пока не создан — `/learn javascript 21-http-service level 6` |

## Связанные материалы

- [12 · Промисы и async/await](../12-promises-and-async-await/overview.ru.md)
- [16 · Node.js: файлы, потоки, процессы](../16-nodejs-files-streams-processes/overview.ru.md)
- [20 · Безопасность](../20-security/overview.ru.md)
- [Fastify](../../libraries/fastify/overview.ru.md)
- [Проект: REST-сервис на Node.js](../../projects/rest-service/overview.ru.md)
- Аналоги: [Python: FastAPI](../../../python/modules/19-web-fastapi/overview.ru.md), [C#: ASP.NET Core Minimal API](../../../csharp/modules/14-aspnet-core-minimal-api/overview.ru.md)
- [Рецепт: REST API](../../recipes/rest-api/overview.ru.md)
