---
title: "Quiz: 08 · HTTP"
lang: en
track: angular
kind: module
doc: quiz
slug: 08-http
part: 2
tags: [angular, http, interceptors]
versions: "Angular 22.3; TypeScript 6.0; RxJS 7.8"
status: draft
updated: 2026-12-07
---

# Quiz: 08 · HTTP

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Two subscribers to one `http.get`:

- A) The second gets a cache
- B) Two requests
- C) One request
- D) An error

<details><summary>Answer</summary>

**B.** No sharing.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 The server answers 404. The subscriber gets:

- A) `complete` with no value
- B) `next` with `null`
- C) `error` with `HttpErrorResponse`
- D) `next` with the body

<details><summary>Answer</summary>

**C.** Non-2xx is an error.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 How to get the status and headers?

- A) `responseType: 'text'`
- B) `observe: 'body'`
- C) `withXhr()`
- D) `observe: 'response'`

<details><summary>Answer</summary>

**D.** The full response.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 Interceptors `[A, B]`: the response passes:

- A) B then A
- B) A then B
- C) A only
- D) In parallel

<details><summary>Answer</summary>

**A.** The chain unwinds.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 A token is added to every URL. The problem:

- A) None
- B) It leaks to third-party servers
- C) The request is not sent
- D) A type error

<details><summary>Answer</summary>

**B.** Check the address.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 Which request is safe to retry?

- A) Charging money
- B) Any
- C) `GET`
- D) A `POST` creating an order

<details><summary>Answer</summary>

**C.** The idempotent one.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🔴 A resource parameter changed mid-request:

- A) Both complete
- B) The new one queues
- C) The new one is ignored
- D) The old one is cancelled

<details><summary>Answer</summary>

**D.** Like `switchMap`.
→ [Expert theory](expert.en.md)

</details>

## 8. 🔴 What is `httpResource` wrong for?

- A) Creating an order
- B) A filtered list
- C) A card by `id`
- D) Search

<details><summary>Answer</summary>

**A.** It is for reading.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 What does `backend.verify()` check?

- A) Order
- B) That no requests are outstanding
- C) Response types
- D) Headers

<details><summary>Answer</summary>

**B.** It catches extra requests.
→ [Expert theory](expert.en.md)

</details>
