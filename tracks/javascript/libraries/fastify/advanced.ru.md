---
title: "Fastify: продвинутая теория"
lang: ru
track: javascript
kind: library
doc: advanced
slug: fastify
part: 2
tags: [fastify,rest-api,web-framework,json-schema,nodejs]
versions: "Fastify 5.12.8, Node.js 24"
status: draft
updated: 2026-12-04
---

# Fastify: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [основы](basics.ru.md). Примеры запускались на Node.js 24.15, Fastify 5.12.8.

## Схемы

```js
import Fastify from "fastify";

// call the app without a network: inject() simulates an HTTP request
const show = async (app, opts) => {
  const r = await app.inject(opts);
  console.log(r.statusCode, r.headers["content-type"], r.body);
};
const app = Fastify();

app.post(
  "/users",
  {
    schema: {
      body: {
        type: "object",
        required: ["name", "age"],
        additionalProperties: false,
        properties: { name: { type: "string", minLength: 2 }, age: { type: "integer", minimum: 0 } },
      },
      response: {
        201: { type: "object", properties: { id: { type: "integer" }, name: { type: "string" } } },
      },
    },
  },
  async (req, reply) => reply.code(201).send({ id: 1, name: req.body.name, secret: "not serialized" }),
);

await show(app, { method: "POST", url: "/users", payload: { name: "Ann", age: 30 } });
await show(app, { method: "POST", url: "/users", payload: { name: "A", age: -1 } });
```

```text
201 application/json; charset=utf-8 {"id":1,"name":"Ann"}
400 application/json; charset=utf-8 {"statusCode":400,"code":"FST_ERR_VALIDATION","error":"Bad Request","message":"body/name must NOT have fewer than 2 characters"}
```

- Схема `body` проверяет вход: невалидное тело — `400`, обработчик не вызывается.
- Схема `response` по коду статуса сериализует ответ и **отбрасывает** лишние поля (`secret` не вышел).
- Схемы — стандартный JSON Schema; проверку выполняет Ajv.

## Хуки

```js
import Fastify from "fastify";

// call the app without a network: inject() simulates an HTTP request
const show = async (app, opts) => {
  const r = await app.inject(opts);
  console.log(r.statusCode, r.headers["content-type"], r.body);
};
const app = Fastify();
const trace = [];
app.addHook("onRequest", async () => trace.push("onRequest"));
app.addHook("preHandler", async () => trace.push("preHandler"));
app.addHook("onSend", async (_req, _reply, payload) => (trace.push("onSend"), payload));
app.addHook("onResponse", async () => trace.push("onResponse"));
app.get("/", async () => (trace.push("handler"), { ok: true }));

await show(app, { method: "GET", url: "/" });
await new Promise((r) => setTimeout(r, 5));      // onResponse runs after the response is sent
console.log(trace.join(" > "));
```

```text
200 application/json; charset=utf-8 {"ok":true}
onRequest > preHandler > handler > onSend > onResponse
```

Порядок: `onRequest` → (`preParsing`, `preValidation`) → `preHandler` → обработчик → `onSend` → `onResponse`. Хук может ответить сам:

```js
import Fastify from "fastify";

// call the app without a network: inject() simulates an HTTP request
const show = async (app, opts) => {
  const r = await app.inject(opts);
  console.log(r.statusCode, r.headers["content-type"], r.body);
};
const app = Fastify();
app.addHook("onRequest", async (req, reply) => {
  if (req.headers.authorization !== "Bearer secret") return reply.code(401).send({ error: "unauthorized" });
});
app.get("/private", async () => ({ data: 1 }));

await show(app, { method: "GET", url: "/private" });
await show(app, { method: "GET", url: "/private", headers: { authorization: "Bearer secret" } });
```

```text
401 application/json; charset=utf-8 {"error":"unauthorized"}
200 application/json; charset=utf-8 {"data":1}
```

## Плагины и инкапсуляция

```js
import Fastify from "fastify";

// call the app without a network: inject() simulates an HTTP request
const show = async (app, opts) => {
  const r = await app.inject(opts);
  console.log(r.statusCode, r.headers["content-type"], r.body);
};
const app = Fastify();
app.decorate("appName", "demo");

await app.register(async function usersPlugin(instance) {
  instance.decorateRequest("tag", null);                                   // declared only inside this plugin
  instance.addHook("onRequest", async (req) => { req.tag = "users"; });
  instance.get("/list", async (req) => ({ tag: req.tag, app: instance.appName }));
}, { prefix: "/users" });

app.get("/plain", async (req) => ({ tag: req.tag ?? null }));

await show(app, { method: "GET", url: "/users/list" });
await show(app, { method: "GET", url: "/plain" });
```

```text
200 application/json; charset=utf-8 {"tag":"users","app":"demo"}
200 application/json; charset=utf-8 {"tag":null}
```

`register(plugin, { prefix })` создаёт **дочерний контекст**: хуки и маршруты плагина действуют только в нём, а `decorate` на родителе виден потомкам. Поэтому тег `users` не попал в соседний маршрут `/plain`.

## Ошибки

```js
import Fastify from "fastify";

// call the app without a network: inject() simulates an HTTP request
const show = async (app, opts) => {
  const r = await app.inject(opts);
  console.log(r.statusCode, r.headers["content-type"], r.body);
};
const app = Fastify();
class NotFound extends Error { statusCode = 404; }

app.get("/boom", async () => { throw new NotFound("missing"); });
app.get("/crash", async () => { throw new Error("db password leaked"); });
app.setErrorHandler((err, _req, reply) => {
  const status = err.statusCode ?? 500;
  reply.code(status).send({ error: status === 500 ? "internal error" : err.message });
});

await show(app, { method: "GET", url: "/boom" });
await show(app, { method: "GET", url: "/crash" });
```

```text
404 application/json; charset=utf-8 {"error":"missing"}
500 application/json; charset=utf-8 {"error":"internal error"}
```

`setErrorHandler` перехватывает ошибки. Поле `statusCode` у ошибки задаёт статус. Без своего обработчика Fastify отвечает `500` с сообщением ошибки:

```js
import Fastify from "fastify";

// call the app without a network: inject() simulates an HTTP request
const show = async (app, opts) => {
  const r = await app.inject(opts);
  console.log(r.statusCode, r.headers["content-type"], r.body);
};
const app = Fastify();
app.get("/boom", async () => { throw new Error("db password leaked"); });
await show(app, { method: "GET", url: "/boom" });
```

```text
500 application/json; charset=utf-8 {"statusCode":500,"error":"Internal Server Error","message":"db password leaked"}
```

Поэтому в продакшене ставьте обработчик, скрывающий внутренности.

## Жизненный цикл приложения

```js
import Fastify from "fastify";

// call the app without a network: inject() simulates an HTTP request
const show = async (app, opts) => {
  const r = await app.inject(opts);
  console.log(r.statusCode, r.headers["content-type"], r.body);
};
const app = Fastify();
app.addHook("onReady", async () => console.log("ready"));
app.addHook("onClose", async () => console.log("closed"));
app.get("/", async () => "ok");

await app.ready();
await show(app, { method: "GET", url: "/" });
await app.close();
```

```text
ready
200 text/plain; charset=utf-8 ok
closed
```

`ready` ждёт загрузки плагинов и хуков `onReady`, `close` вызывает `onClose`. Эти хуки подходят для подключения и закрытия баз и очередей.

## Связанные материалы

- [Основы](basics.ru.md) · [Экспертная теория](expert.ru.md)
- [Проект: REST-сервис на Node.js](../../projects/rest-service/overview.ru.md)

## Источники

- [Fastify: Validation and Serialization](https://fastify.dev/docs/latest/Reference/Validation-and-Serialization/)
- [Fastify: Hooks](https://fastify.dev/docs/latest/Reference/Hooks/)
- [Fastify: Plugins](https://fastify.dev/docs/latest/Reference/Plugins/)
- [Fastify: Errors](https://fastify.dev/docs/latest/Reference/Errors/)
