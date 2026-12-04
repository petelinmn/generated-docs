---
title: "Fastify: базовая теория"
lang: ru
track: javascript
kind: library
doc: basics
slug: fastify
part: 2
tags: [fastify,rest-api,web-framework,json-schema,nodejs]
versions: "Fastify 5.12.8, Node.js 24"
status: draft
updated: 2026-12-04
---

# Fastify: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Примеры запускались на Node.js 24.15, Fastify 5.12.8 (ESM).

## Установка

```console
npm install fastify
```

## Маршруты, запросы и ответы

```js
import Fastify from "fastify";

// call the app without a network: inject() simulates an HTTP request
const show = async (app, opts) => {
  const r = await app.inject(opts);
  console.log(r.statusCode, r.headers["content-type"], r.body);
};
const app = Fastify();

app.get("/hello", async () => ({ hello: "world" }));
app.get("/users/:id", async (req) => ({ id: req.params.id, verbose: req.query.verbose ?? "no" }));
app.post("/echo", async (req, reply) => reply.code(201).send({ got: req.body }));

await show(app, { method: "GET", url: "/hello" });
await show(app, { method: "GET", url: "/users/42?verbose=1" });
await show(app, { method: "POST", url: "/echo", payload: { a: 1 } });
await show(app, { method: "GET", url: "/nope" });
```

```text
200 application/json; charset=utf-8 {"hello":"world"}
200 application/json; charset=utf-8 {"id":"42","verbose":"1"}
201 application/json; charset=utf-8 {"got":{"a":1}}
404 application/json; charset=utf-8 {"message":"Route GET:/nope not found","error":"Not Found","statusCode":404}
```

- `async`-обработчик возвращает значение — оно и есть ответ (объект сериализуется в JSON).
- `req.params`, `req.query`, `req.body`, `req.headers` — входные данные.
- `reply.code(201).send(...)` — явный статус и тело.
- Неизвестный путь Fastify обрабатывает сам: `404`.

## Тестирование через inject

В примерах `show` использует `app.inject(...)`: запрос имитируется внутри процесса, порт не открывается, а ответ содержит `statusCode`, `headers` и `body`.

```js
const show = async (app, opts) => {
  const r = await app.inject(opts);
  console.log(r.statusCode, r.headers["content-type"], r.body);
};
```

В обычной программе приложение запускают так: `await app.listen({ port: 3000 })`.

## Параметры запроса

```js
import Fastify from "fastify";

// call the app without a network: inject() simulates an HTTP request
const show = async (app, opts) => {
  const r = await app.inject(opts);
  console.log(r.statusCode, r.headers["content-type"], r.body);
};
const app = Fastify();
app.get("/page", { schema: { querystring: { type: "object", properties: { n: { type: "integer", default: 1 } } } } },
  async (req) => ({ n: req.query.n, type: typeof req.query.n }));

await show(app, { method: "GET", url: "/page?n=5" });
await show(app, { method: "GET", url: "/page" });
await show(app, { method: "GET", url: "/page?n=abc" });
```

```text
200 application/json; charset=utf-8 {"n":5,"type":"number"}
200 application/json; charset=utf-8 {"n":1,"type":"number"}
400 application/json; charset=utf-8 {"statusCode":400,"code":"FST_ERR_VALIDATION","error":"Bad Request","message":"querystring/n must be integer"}
```

Схема `querystring` приводит `"5"` к числу, подставляет `default` и отвечает `400` на значение, которое не приводится.

## Асинхронные и обычные обработчики

```js
import Fastify from "fastify";

// call the app without a network: inject() simulates an HTTP request
const show = async (app, opts) => {
  const r = await app.inject(opts);
  console.log(r.statusCode, r.headers["content-type"], r.body);
};
const app = Fastify();
app.get("/a", async (req, reply) => { reply.send("via send"); return reply; });   // async: return reply when you call send
app.get("/b", (req, reply) => { reply.send({ cb: true }); });                     // callback style: no return
app.get("/c", async () => "string result");

await show(app, { method: "GET", url: "/a" });
await show(app, { method: "GET", url: "/b" });
await show(app, { method: "GET", url: "/c" });
```

```text
200 text/plain; charset=utf-8 via send
200 application/json; charset=utf-8 {"cb":true}
200 text/plain; charset=utf-8 string result
```

В `async`-обработчике либо возвращайте значение, либо вызывайте `reply.send` и возвращайте `reply`. В обычном обработчике (без `async`) достаточно `reply.send`.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [15 · Тестирование](../../modules/15-testing/overview.ru.md)
- [Проект: REST-сервис на Node.js](../../projects/rest-service/overview.ru.md)

## Источники

- [Fastify: Getting Started](https://fastify.dev/docs/latest/Guides/Getting-Started/)
- [Fastify: Routes](https://fastify.dev/docs/latest/Reference/Routes/)
- [Fastify: Testing (inject)](https://fastify.dev/docs/latest/Guides/Testing/)
