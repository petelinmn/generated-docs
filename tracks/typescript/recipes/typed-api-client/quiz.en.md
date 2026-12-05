---
title: "Quiz: Typed API client"
lang: en
track: typescript
kind: recipe
doc: quiz
slug: typed-api-client
part: 2
tags: [api-client,fetch,zod,validation,abort-signal,retry,typescript]
versions: "zod 4.6.7, TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Quiz: Typed API client

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What type does `res.json()` return?

- A) `string`
- B) `any`
- C) `unknown`
- D) `object`

<details><summary>Answer</summary>

**B.** That is why a schema is needed.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What does `schema.parse(value)` give?

- A) `null` on error
- B) A promise
- C) A value with an exact type or a `ZodError`
- D) Always `any`

<details><summary>Answer</summary>

**C.** A check at the boundary.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Does `fetch` throw on a 404 response?

- A) Yes, always
- B) Only on 500
- C) Only for POST
- D) No, `res.ok` must be checked

<details><summary>Answer</summary>

**D.** An exception happens only on network errors.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 How do you set a timeout for `fetch`?

- A) `signal: AbortSignal.timeout(ms)`
- B) `timeout: ms`
- C) `setTimeout` around `await`
- D) You cannot

<details><summary>Answer</summary>

**A.** The error is `TimeoutError`.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 Why different error classes?

- A) No reason
- B) To tell status, shape and timeout apart
- C) For speed
- D) `fetch` requires it

<details><summary>Answer</summary>

**B.** Retry decisions depend on the cause.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 How is the result type inferred from a schema in a parameter `S extends z.ZodType`?

- A) `ReturnType<S>`
- B) `keyof S`
- C) `z.output<S>`
- D) `S`

<details><summary>Answer</summary>

**C.** The type of data after parsing.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What happens without a `res.ok` check for a 404 with an error body?

- A) An `HttpError` is thrown
- B) `undefined` is returned
- C) Nothing
- D) The body is parsed with the success schema and gives a wrong shape

<details><summary>Answer</summary>

**D.** The message is misleading.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 Which requests are safe to retry?

- A) Idempotent ones, for example `GET`
- B) Any
- C) Only `POST`
- D) None

<details><summary>Answer</summary>

**A.** And with a bounded number of attempts.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 What does an endpoint registry give in types?

- A) Nothing
- B) Typed path arguments and a result by name
- C) Automatic retries
- D) A cache

<details><summary>Answer</summary>

**B.** `Parameters<Endpoints[K]["path"]>`.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 What must be added to a simple retry in a real system?

- A) Retry for `POST`
- B) Nothing
- C) A growing delay, jitter, `Retry-After`, an overall deadline
- D) More attempts

<details><summary>Answer</summary>

**C.** Otherwise retries make an overload worse.
→ [Expert theory](expert.en.md)

</details>
