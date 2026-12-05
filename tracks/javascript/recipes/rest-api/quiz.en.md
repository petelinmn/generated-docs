---
title: "Quiz: A REST API on Node.js"
lang: en
track: javascript
kind: recipe
doc: quiz
slug: rest-api
part: 2
tags: [rest,http,fastify,validation,pagination,json-schema]
versions: "Node.js 24, Fastify 5.12.8"
status: draft
updated: 2026-12-04
---

# Quiz: A REST API on Node.js

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Which status on successfully creating a resource?

- A) 302
- B) 201
- C) 200
- D) 204

<details><summary>Answer</summary>

**B.** Together with `Location`.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Which status on deleting with no response body?

- A) 201
- B) 404
- C) 204
- D) 200 with a body

<details><summary>Answer</summary>

**C.** 204 — No Content.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What to return for a non-existent task?

- A) 200 with `null`
- B) 500
- C) 204
- D) 404

<details><summary>Answer</summary>

**D.** There is no resource.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 How to call Fastify in tests without a network?

- A) `app.inject()`
- B) `app.listen(80)`
- C) `curl`
- D) `app.test()`

<details><summary>Answer</summary>

**A.** The request is simulated inside the process.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 What happens to an extra body field with `additionalProperties: false` in Fastify by default?

- A) The server crashes
- B) It is silently removed
- C) The request gets 400
- D) It is kept

<details><summary>Answer</summary>

**B.** That is how `removeAdditional` in Fastify Ajv works; strict rejection is configurable.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 How do PUT and POST differ in idempotency?

- A) POST is idempotent, PUT is not
- B) Neither
- C) PUT is idempotent, POST is not
- D) Both are idempotent

<details><summary>Answer</summary>

**C.** A repeated POST creates a new resource.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Why an upper bound on `limit`?

- A) Faster network
- B) Sorting
- C) Cache
- D) Protection from requesting all records

<details><summary>Answer</summary>

**D.** Otherwise a client takes the server's memory.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What does the client get on an unhandled error in a 500 handler?

- A) A generic `internal error`
- B) The stack
- C) The DB password
- D) Nothing

<details><summary>Answer</summary>

**A.** The details go to the log.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 Why did `"true"` in the body become `true`?

- A) Because of `done`
- B) Ajv coerces types by default
- C) A parser bug
- D) JSON defines it so

<details><summary>Answer</summary>

**B.** Strictness is configurable.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 How is cursor pagination better than offset on big sets?

- A) Needs no index
- B) Faster network
- C) Stable under changes and does not skip rows
- D) Simpler

<details><summary>Answer</summary>

**C.** `offset` makes the DB discard rows.
→ [Expert theory](expert.en.md)

</details>
