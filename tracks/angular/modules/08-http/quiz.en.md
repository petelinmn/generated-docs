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
updated: 2026-12-08
---

# Quiz: 08 · HTTP

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 `http.post(url, body);` without `subscribe`:

- A) An error
- B) No request is sent
- C) It is sent
- D) It is sent later

<details><summary>Answer</summary>

**B.** A cold `Observable`.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Two subscribers to one `http.get`:

- A) An error
- B) The second gets a cache
- C) Two requests
- D) One request

<details><summary>Answer</summary>

**C.** No sharing.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 The server answers 404. The subscriber gets:

- A) `next` with the body
- B) `complete` with no value
- C) `next` with `null`
- D) `error` with `HttpErrorResponse`

<details><summary>Answer</summary>

**D.** Non-2xx is an error.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 How to get the status and headers?

- A) `observe: 'response'`
- B) `responseType: 'text'`
- C) `observe: 'body'`
- D) `withXhr()`

<details><summary>Answer</summary>

**A.** The full response.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 Interceptors `[A, B]`: the response passes:

- A) In parallel
- B) B then A
- C) A then B
- D) A only

<details><summary>Answer</summary>

**B.** The chain unwinds.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 A token is added to every URL. The problem:

- A) A type error
- B) None
- C) It leaks to third-party servers
- D) The request is not sent

<details><summary>Answer</summary>

**C.** Check the address.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Which request is safe to retry?

- A) A `POST` creating an order
- B) Charging money
- C) Any
- D) `GET`

<details><summary>Answer</summary>

**D.** The idempotent one.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 A resource parameter changed mid-request:

- A) The old one is cancelled
- B) Both complete
- C) The new one queues
- D) The new one is ignored

<details><summary>Answer</summary>

**A.** Like `switchMap`.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 What is `httpResource` wrong for?

- A) Search
- B) Creating an order
- C) A filtered list
- D) A card by `id`

<details><summary>Answer</summary>

**B.** It is for reading.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 What does `backend.verify()` check?

- A) Headers
- B) Order
- C) That no requests are outstanding
- D) Response types

<details><summary>Answer</summary>

**C.** It catches extra requests.
→ [Expert theory](expert.en.md)

</details>
