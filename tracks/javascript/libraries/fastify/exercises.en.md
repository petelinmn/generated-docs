---
title: "Exercises: Fastify"
lang: en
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

# Exercises: Fastify

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were run on Node.js 24.

## 1. 🟢 A greeting

**Task:** create an app with the route `GET /hello/:name` returning `{ message: "Hello, <name>!" }`; call it through `inject` with the name `Ann`.

**Expected result:** `200 {"message":"Hello, Ann!"}`.

<details><summary>Hint</summary>

`req.params.name`, `app.inject`.

</details>

<details><summary>Solution</summary>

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

## 2. 🟡 Validation

**Task:** add `POST /items` with a body schema `{ title: string (≥1), qty: integer (≥1) }`; answer `201` for a valid body and show status `400` for an invalid one.

**Expected result:** `201` and `400`.

<details><summary>Hint</summary>

`schema.body`, `required`, `minLength`, `minimum`.

</details>

<details><summary>Solution</summary>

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

## 3. 🔴 Plugin isolation

**Task:** in a plugin with the prefix `/admin` add an `onRequest` hook requiring the header `x-role: admin` (otherwise `403`); outside the plugin — an open route `/public`. Show: `/public` → 200; `/admin/panel` without the header → 403; with the header → 200.

**Expected result:** `200 403 200`.

<details><summary>Hint</summary>

a hook inside `register` does not affect sibling routes.

</details>

<details><summary>Solution</summary>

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
