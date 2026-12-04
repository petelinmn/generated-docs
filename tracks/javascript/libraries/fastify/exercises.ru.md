---
title: "Упражнения: Fastify"
lang: ru
track: javascript
kind: library
doc: exercises
slug: fastify
part: 2
tags: [fastify,rest-api,web-framework,json-schema,nodejs]
versions: "Fastify 5.12.8, Node.js 24"
status: draft
updated: 2026-12-04
---

# Упражнения: Fastify

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском на Node.js 24.

## 1. 🟢 Приветствие

**Задача:** создайте приложение с маршрутом `GET /hello/:name`, возвращающим `{ message: "Hello, <name>!" }`; вызовите его через `inject` с именем `Ann`.

**Ожидаемый результат:** `200 {"message":"Hello, Ann!"}`.

<details><summary>Подсказка</summary>

`req.params.name`, `app.inject`.

</details>

<details><summary>Решение</summary>

```js
import Fastify from "fastify";

const app = Fastify();
app.get("/hello/:name", async (req) => ({ message: `Hello, ${req.params.name}!` }));

const r = await app.inject({ method: "GET", url: "/hello/Ann" });
console.log(r.statusCode, r.body);
```

```text
200 {"message":"Hello, Ann!"}
```

</details>

## 2. 🟡 Валидация

**Задача:** добавьте `POST /items` со схемой тела `{ title: string (≥1), qty: integer (≥1) }`; для корректного тела ответьте `201`, для некорректного покажите статус `400`.

**Ожидаемый результат:** `201` и `400`.

<details><summary>Подсказка</summary>

`schema.body`, `required`, `minLength`, `minimum`.

</details>

<details><summary>Решение</summary>

```js
import Fastify from "fastify";

const app = Fastify();
app.post(
  "/items",
  {
    schema: {
      body: {
        type: "object",
        required: ["title", "qty"],
        properties: { title: { type: "string", minLength: 1 }, qty: { type: "integer", minimum: 1 } },
      },
    },
  },
  async (req, reply) => reply.code(201).send(req.body),
);

const ok = await app.inject({ method: "POST", url: "/items", payload: { title: "pen", qty: 2 } });
const bad = await app.inject({ method: "POST", url: "/items", payload: { title: "", qty: 0 } });
console.log(ok.statusCode, bad.statusCode);
```

```text
201 400
```

</details>

## 3. 🔴 Изоляция плагина

**Задача:** в плагине с префиксом `/admin` добавьте хук `onRequest`, требующий заголовок `x-role: admin` (иначе `403`); вне плагина — открытый маршрут `/public`. Покажите: `/public` → 200; `/admin/panel` без заголовка → 403; с заголовком → 200.

**Ожидаемый результат:** `200 403 200`.

<details><summary>Подсказка</summary>

хук внутри `register` не влияет на соседние маршруты.

</details>

<details><summary>Решение</summary>

```js
import Fastify from "fastify";

const app = Fastify();
app.get("/public", async () => "open");

await app.register(
  async (admin) => {
    admin.addHook("onRequest", async (req, reply) => {
      if (req.headers["x-role"] !== "admin") return reply.code(403).send({ error: "forbidden" });
    });
    admin.get("/panel", async () => "secret");
  },
  { prefix: "/admin" },
);

const a = await app.inject({ method: "GET", url: "/public" });
const b = await app.inject({ method: "GET", url: "/admin/panel" });
const c = await app.inject({ method: "GET", url: "/admin/panel", headers: { "x-role": "admin" } });
console.log(a.statusCode, b.statusCode, c.statusCode);
```

```text
200 403 200
```

</details>
