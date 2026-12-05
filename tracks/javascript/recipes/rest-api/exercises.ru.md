---
title: "Упражнения: REST API на Node.js"
lang: ru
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

# Упражнения: REST API на Node.js

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском на Node.js 24.

## 1. 🟢 Список и создание

**Задача:** поднимите Fastify-приложение с `GET /notes` и `POST /notes`; проверьте через `inject`: после создания список содержит одну заметку.

**Ожидаемый результат:** `201` и список из одной заметки.

<details><summary>Подсказка</summary>

массив в памяти; `reply.code(201)`.

</details>

<details><summary>Решение</summary>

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

## 2. 🟡 Валидация

**Задача:** добавьте схему: `text` — строка длиной 1–50. Покажите, что `{}` и `{ text: "" }` дают 400.

**Ожидаемый результат:** `400 400 201`.

<details><summary>Подсказка</summary>

`schema: { body: ... }` в параметрах маршрута.

</details>

<details><summary>Решение</summary>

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

## 3. 🔴 Курсорная пагинация

**Задача:** реализуйте `GET /items?after=<id>&limit=2` над массивом с id 1–5: ответ — `{ items, next }`, где `next` — id последнего элемента или `null` на последней странице. Обойдите все страницы.

**Ожидаемый результат:** страницы `[1,2] [3,4] [5]`.

<details><summary>Подсказка</summary>

`items.filter(i => i.id > after).slice(0, limit)`.

</details>

<details><summary>Решение</summary>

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
