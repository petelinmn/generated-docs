---
title: "Quiz: Fastify"
lang: en
track: javascript
kind: library
doc: quiz
slug: fastify
part: 2
tags: [fastify,rest-api,web-framework,json-schema,nodejs]
versions: "Fastify 5.12.8, Node.js 24"
status: draft
updated: 2026-12-04
---

# Quiz: Fastify

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 How do you call a route in a test without opening a port?

- A) Impossible
- B) `app.inject({ method, url })`
- C) `app.listen(0)` and `fetch`
- D) `app.call()`

<details><summary>Answer</summary>

**B.** `inject` simulates a request inside the process.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What counts as the response of an `async` handler?

- A) The last `await`
- B) Only `reply.send`
- C) The returned value
- D) `console.log`

<details><summary>Answer</summary>

**C.** An object is serialized to JSON.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What status does an unknown path get?

- A) 500
- B) 400
- C) 200
- D) 404

<details><summary>Answer</summary>

**D.** Fastify answers itself; this is configurable with `setNotFoundHandler`.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 Where are the path parameters of `/users/:id`?

- A) `req.params.id`
- B) `req.query.id`
- C) `req.body.id`
- D) `req.id`

<details><summary>Answer</summary>

**A.** `req.id` is the request id.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 What does a `response` schema do?

- A) Nothing
- B) Serializes by the schema and drops extra fields
- C) Validates the input
- D) Enables a cache

<details><summary>Answer</summary>

**B.** Input is validated by `body`, `querystring`, `params` schemas.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 Which hook fires first?

- A) `onSend`
- B) `onResponse`
- C) `onRequest`
- D) `preHandler`

<details><summary>Answer</summary>

**C.** The order: `onRequest` → … → `onResponse`.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What does `register(plugin, { prefix })` give?

- A) A global hook
- B) A new process
- C) A copy of the app on another port
- D) A child context with a route prefix

<details><summary>Answer</summary>

**D.** The plugin's hooks stay within its context.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What does the server return if a handler threw `Error("x")` without `setErrorHandler`?

- A) 500 with the error message
- B) 200
- C) The server crashes
- D) 404

<details><summary>Answer</summary>

**A.** So you set your own handler.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 What must an `async` handler return if `reply.send(...)` was called?

- A) `true`
- B) The `reply` itself
- C) Nothing
- D) `null`

<details><summary>Answer</summary>

**B.** Otherwise Fastify takes the returned value as the answer.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 Why does a hook added inside a plugin not affect a sibling route?

- A) Hooks work only on `GET`
- B) `await` is needed
- C) Encapsulation: the plugin has its own child context
- D) It is a bug

<details><summary>Answer</summary>

**C.** For the opposite effect — `fastify-plugin`.
→ [Expert theory](expert.en.md)

</details>
