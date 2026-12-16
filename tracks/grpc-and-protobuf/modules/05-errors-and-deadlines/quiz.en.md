---
title: "Quiz: errors and deadlines"
lang: en
track: grpc-and-protobuf
kind: module
doc: quiz
slug: 05-errors-and-deadlines
part: 1
tags: [grpc, status-codes, deadline, cancellation, error-handling]
status: draft
updated: 2026-12-16
---

# Quiz: errors and deadlines

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What did the client get on `crash`?

- A) `Unknown`
- B) `Internal` with the exception text
- C) `OK`
- D) `NotFound`

<details><summary>Answer</summary>

**A.** The exception text is hidden.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What did an empty `name` return?

- A) `Unimplemented`
- B) `InvalidArgument`
- C) `Unavailable`
- D) `Cancelled`

<details><summary>Answer</summary>

**B.** Thrown explicitly.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 Which code on an expired time?

- A) `ResourceExhausted`
- B) `Unknown`
- C) `DeadlineExceeded`
- D) `Aborted`

<details><summary>Answer</summary>

**C.** A separate code.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What did the server learn on expiry?

- A) Nothing
- B) It restarted
- C) It got `OK`
- D) It got a cancellation

<details><summary>Answer</summary>

**D.** The cancellation token fired.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 What to use for a missing object?

- A) `NotFound`
- B) `InvalidArgument`
- C) `Unknown`
- D) `Unimplemented`

<details><summary>Answer</summary>

**A.** The meaning of the code.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What to pass to a downstream call?

- A) Only the method name
- B) The deadline and the cancellation token
- C) A new bigger deadline
- D) Nothing

<details><summary>Answer</summary>

**B.** Otherwise work goes on in vain.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 How to send a list of field errors?

- A) Several statuses
- B) Only a string
- C) `google.rpc.Status` with `BadRequest`
- D) HTTP 400

<details><summary>Answer</summary>

**C.** The richer model.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 May one retry after `DeadlineExceeded`?

- A) Always
- B) Never
- C) Only reads of big volumes
- D) Only idempotent operations

<details><summary>Answer</summary>

**D.** The result is unknown.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 What travels as the time limit?

- A) The `grpc-timeout` duration
- B) The absolute local time
- C) A version number
- D) Nothing

<details><summary>Answer</summary>

**A.** Clocks of the sides are not compared.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Why is `EnableDetailedErrors` dangerous?

- A) It breaks protobuf
- B) It discloses internals to the client
- C) It switches deadlines off
- D) It turns codes into `OK`

<details><summary>Answer</summary>

**B.** For development only.
→ [Expert](expert.en.md)

</details>
