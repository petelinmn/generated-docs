---
title: "HTTP-сервис на Node.js: экспертный уровень"
lang: ru
track: javascript
kind: module
doc: expert
slug: 21-http-service
part: 3
tags: [http,nodejs,routing,middleware,graceful-shutdown,streams]
versions: "Node.js 24"
status: draft
updated: 2026-12-04
---

# HTTP-сервис на Node.js: экспертный уровень

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [основы](basics.ru.md) и [продвинутую теорию](advanced.ru.md). Примеры запускались на Node.js 24.15.

## Справочник

| Область | Возможности |
|---|---|
| Сервер | `http.createServer(options, handler)`, `listen`, `close`, `closeIdleConnections`, `closeAllConnections`, `address()` |
| Параметры сервера | `headersTimeout`, `requestTimeout`, `keepAliveTimeout`, `timeout`, `maxHeadersCount`, `maxRequestsPerSocket` |
| Запрос (`IncomingMessage`) | `method`, `url`, `headers`, `httpVersion`, `socket`, поток тела, `req.on("close")` |
| Ответ (`ServerResponse`) | `writeHead`, `setHeader`, `getHeader`, `statusCode`, `write`, `end`, `headersSent`, `flushHeaders` |
| Клиент | `fetch` (undici), `http.request`, `http.get`, `http.Agent` |
| Утилиты | `http.STATUS_CODES`, `http.METHODS`, `URL`, `URLPattern`, `stream/promises.pipeline` |
| Безопасность | ограничение размера тела, таймауты, заголовки безопасности — см. [20 · Безопасность](../20-security/overview.ru.md) |
| Протоколы | `node:https`, `node:http2` (требуют сертификатов; в этом материале не запускались) |

> ⚠️ Проверить: `https` и `http2` в этом материале не запускались — сверьте параметры с документацией.

## Внутреннее устройство

Сервер использует парсер HTTP (`llhttp`) поверх сокетов `net`. Для каждого запроса создаются `IncomingMessage` (читаемый поток) и `ServerResponse` (записываемый поток); тело ответа без `Content-Length` отправляется chunked-кодированием. Постоянные соединения (keep-alive) повторно используются для следующих запросов, пока не истечёт `keepAliveTimeout`. Обработчики работают в одном потоке: долгие синхронные вычисления блокируют **все** запросы (см. [13 · Event loop](../13-event-loop-and-concurrency/overview.ru.md)).

## Подвохи

- **Повторная отправка ответа.** После `res.end` любые `writeHead`/`write` — ошибка:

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
    res.end("first");
    try {
      res.writeHead(500);                       // too late: the headers were already sent
    } catch (e) {
      console.log(e.code);
    }
  },
  async (base) => console.log(await (await fetch(base)).text()),
);
```

```text
ERR_HTTP_HEADERS_SENT
first
```

- **Необработанный rejected-промис в обработчике** остаётся без ответа: клиент ждёт до таймаута; оборачивайте асинхронные обработчики.
- **Тело без ограничения** позволяет клиенту исчерпать память — всегда считайте размер.
- **Закрытие клиентом.** Если клиент ушёл, `req` получает `close`; продолжать тяжёлую работу бессмысленно.
- **`server.close()` без `closeIdleConnections()`** может ждать простаивающие keep-alive соединения до `keepAliveTimeout`.
- **Хардкод порта** ломает параллельные тесты: используйте порт `0`.
- **HEAD-запросы:** тело не отправляется, даже если обработчик его записывает:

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
    res.setHeader("x-trace", "abc");
    res.statusCode = 202;
    res.write("part 1, ");
    res.end("part 2");
  },
  async (base) => {
    const r = await fetch(base);
    console.log(r.status, r.headers.get("x-trace"), await r.text());
    const h = await fetch(base, { method: "HEAD" });
    console.log(h.status, JSON.stringify(await h.text()));
  },
);
```

```text
202 abc part 1, part 2
202 ""
```

## Компромиссы и альтернативы

- **Встроенный `node:http`** — минимум зависимостей, но маршрутизацию, валидацию и ошибки приходится писать самим.
- **Fastify, Express, Koa, Hono** — готовая маршрутизация и экосистема; Fastify добавляет схемы и скорость.
- **Бессерверные платформы** — функции вместо долгоживущего процесса; `node:http` там не нужен.

## Вопросы с собеседований

<details><summary>1. Почему `req.url` в `node:http` — только путь и запрос?</summary>

Сервер видит строку запроса `GET /path?x=1 HTTP/1.1`; полный адрес собирают самим: `new URL(req.url, "http://localhost")`.

→ [basics](basics.ru.md#разбор-адреса-запроса)

</details>

<details><summary>2. Как прочитать тело запроса?</summary>

`req` — читаемый поток: собирают чанки (`for await (const chunk of req)`), ограничивают размер и разбирают JSON, превращая ошибки в 400/413.

→ [basics](basics.ru.md#чтение-тела)

</details>

<details><summary>3. Чем отличаются 404 и 405 в маршрутизаторе?</summary>

404 — пути нет вообще; 405 — путь есть, но метод не поддерживается (и надо вернуть `Allow`).

→ [basics](basics.ru.md#маршрутизация)

</details>

<details><summary>4. Что такое middleware?</summary>

Функция `(req, res, next)`, которая обрабатывает запрос или передаёт управление следующей; цепочку собирают композицией.

→ [advanced](advanced.ru.md#middleware)

</details>

<details><summary>5. Почему нельзя отдавать клиенту `e.message` для любой ошибки?</summary>

Внутренние сообщения (пароли в строках подключения, пути) раскрывают устройство; клиенту — общий ответ, детали — в журнал.

→ [advanced](advanced.ru.md#обработка-ошибок)

</details>

<details><summary>6. Какие таймауты есть у `http.Server` по умолчанию?</summary>

`headersTimeout` 60 с, `requestTimeout` 300 с, `keepAliveTimeout` 5 с, `timeout` 0 (выключен).

→ [advanced](advanced.ru.md#таймауты)

</details>

<details><summary>7. Как корректно остановить сервер?</summary>

`server.close()` перестаёт принимать новые соединения; `closeIdleConnections()` закрывает простаивающие; затем дожидаются активных запросов и закрывают ресурсы.

→ [advanced](advanced.ru.md#корректная-остановка)

</details>

<details><summary>8. Зачем порт `0` в тестах?</summary>

ОС выдаёт свободный порт: тесты не конфликтуют между собой и с другими программами; порт читают из `server.address().port`.

→ [advanced](advanced.ru.md#тесты)

</details>

<details><summary>9. Что значит chunked-ответ?</summary>

Тело без `Content-Length` отправляется частями (`Transfer-Encoding: chunked`) — так передают потоки неизвестного размера.

→ [expert](expert.ru.md#внутреннее-устройство)

</details>

<details><summary>10. Почему повторный `res.writeHead` после `res.end` падает?</summary>

Заголовки уже отправлены: код `ERR_HTTP_HEADERS_SENT`; нужно один раз ответить в каждой ветке.

→ [expert](expert.ru.md#подвохи)

</details>


## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [Fastify](../../libraries/fastify/overview.ru.md)
- [20 · Безопасность](../20-security/overview.ru.md)

## Источники

- [Node.js: HTTP](https://nodejs.org/api/http.html)
- [Node.js: Stream](https://nodejs.org/api/stream.html)
- [llhttp](https://github.com/nodejs/llhttp)
