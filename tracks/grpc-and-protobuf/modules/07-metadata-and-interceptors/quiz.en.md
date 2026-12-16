---
title: "Quiz: metadata and interceptors"
lang: en
track: grpc-and-protobuf
kind: module
doc: quiz
slug: 07-metadata-and-interceptors
part: 2
tags: [grpc, metadata, interceptors, logging, tracing]
status: draft
updated: 2026-12-16
---

# Quiz: metadata and interceptors

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 When do trailers arrive?

- A) Instead of the reply
- B) Only on error
- C) After the messages, with the status
- D) Before the request

<details><summary>Answer</summary>

**C.** The end of a call.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What did the server print on the second call?

- A) `req-2 ... OK`
- B) Nothing
- C) `req-1`
- D) `req-2 ... InvalidArgument`

<details><summary>Answer</summary>

**D.** The interceptor sees the error.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 Where is `x-request-id` added?

- A) In the client interceptor
- B) In the service method
- C) In `.proto`
- D) In Kestrel

<details><summary>Answer</summary>

**A.** The calling code does not change.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 How to read metadata on a C# server?

- A) `context.Body`
- B) `context.RequestHeaders`
- C) `request.Headers`
- D) `HttpRequest.Form`

<details><summary>Answer</summary>

**B.** A property of `ServerCallContext`.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 What about streams when only unary is overridden?

- A) A compile error
- B) Switched off
- C) Not intercepted
- D) Intercepted the same

<details><summary>Answer</summary>

**C.** Separate methods.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 The suffix of a binary key?

- A) `-raw`
- B) `-b64`
- C) `-bytes`
- D) `-bin`

<details><summary>Answer</summary>

**D.** A protocol rule.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Which prefix must not be used?

- A) `grpc-`
- B) `x-`
- C) `app-`
- D) `my-`

<details><summary>Answer</summary>

**A.** Reserved.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What does `with_call` return in Python?

- A) A new stub
- B) The reply and the call object
- C) Only the status
- D) A channel

<details><summary>Answer</summary>

**B.** To read metadata.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 The first registered interceptor is…

- A) Runs last on the way in
- B) Replaces the others
- C) The outermost
- D) The innermost

<details><summary>Answer</summary>

**C.** Registration order.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Why can no header be added after a message is sent?

- A) TLS forbids it
- B) No room in an enum
- C) JSON requires it
- D) Headers have already gone

<details><summary>Answer</summary>

**D.** They go first.
→ [Expert](expert.en.md)

</details>
