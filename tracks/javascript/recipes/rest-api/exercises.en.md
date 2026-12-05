---
title: "Exercises: A REST API on Node.js"
lang: en
track: javascript
kind: recipe
doc: exercises
slug: rest-api
part: 2
tags: [rest,http,fastify,validation,pagination,json-schema]
versions: "Node.js 24, Fastify 5.12.8"
status: draft
updated: 2026-12-04
---

# Exercises: A REST API on Node.js

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were run on Node.js 24.

## 1. 🟢 List and create

**Task:** build a Fastify app with `GET /notes` and `POST /notes`; check through `inject`: after creating, the list holds one note.

**Expected result:** `201` and a list with one note.

<details><summary>Hint</summary>

an in-memory array; `reply.code(201)`.

</details>

<details><summary>Solution</summary>

```js
import Fastify from "fastify";

const app = Fastify();
const notes = [];
app.get("/notes", async () => notes);
app.post("/notes", async (req, reply) => {
  const note = { id: notes.length + 1, text: req.body.text };
  notes.push(note);
  return reply.code(201).send(note);
});

const created = await app.inject({ method: "POST", url: "/notes", payload: { text: "hi" } });
console.log(created.statusCode, (await app.inject("/notes")).json());
await app.close();
```

```text
201 [ { id: 1, text: 'hi' } ]
```

</details>

## 2. 🟡 Validation

**Task:** add a schema: `text` is a string of length 1–50. Show that `{}` and `{ text: "" }` give 400.

**Expected result:** `400 400 201`.

<details><summary>Hint</summary>

`schema: { body: ... }` in the route options.

</details>

<details><summary>Solution</summary>

```js
import Fastify from "fastify";

const app = Fastify();
const body = { type: "object", required: ["text"], additionalProperties: false, properties: { text: { type: "string", minLength: 1, maxLength: 50 } } };
app.post("/notes", { schema: { body } }, async (req, reply) => reply.code(201).send(req.body));

const post = async (payload) => (await app.inject({ method: "POST", url: "/notes", payload })).statusCode;
console.log(await post({}), await post({ text: "" }), await post({ text: "ok" }));
await app.close();
```

```text
400 400 201
```

</details>

## 3. 🔴 Cursor pagination

**Task:** implement `GET /items?after=<id>&limit=2` over an array with ids 1–5: the response is `{ items, next }`, where `next` is the id of the last item or `null` on the last page. Walk all the pages.

**Expected result:** pages `[1,2] [3,4] [5]`.

<details><summary>Hint</summary>

`items.filter(i => i.id > after).slice(0, limit)`.

</details>

<details><summary>Solution</summary>

```js
import Fastify from "fastify";

const all = [1, 2, 3, 4, 5].map((id) => ({ id }));
const app = Fastify();
app.get("/items", {
  schema: { querystring: { type: "object", properties: { after: { type: "integer", default: 0 }, limit: { type: "integer", default: 2 } } } },
}, async (req) => {
  const { after, limit } = req.query;
  const rest = all.filter((i) => i.id > after);
  const items = rest.slice(0, limit);
  return { items, next: rest.length > limit ? items.at(-1).id : null };
});

let after = 0;
const pages = [];
do {
  const page = (await app.inject(`/items?after=${after}`)).json();
  pages.push(page.items.map((i) => i.id));
  after = page.next;
} while (after !== null);
console.log(JSON.stringify(pages));
await app.close();
```

```text
[[1,2],[3,4],[5]]
```

</details>
