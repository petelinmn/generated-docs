---
title: "Quiz: RPC and gRPC"
lang: en
track: grpc-and-protobuf
kind: module
doc: quiz
slug: 01-rpc-and-grpc-intro
part: 1
tags: [rpc, grpc, protobuf, http2, rest]
status: draft
updated: 2026-12-16
---

# Quiz: RPC and gRPC

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Which protocol does gRPC work on?

- A) HTTP/2
- B) HTTP/1.0
- C) AMQP
- D) SMTP

<details><summary>Answer</summary>

**A.** Multiplexing and streams come from HTTP/2.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 Where is the contract described?

- A) In a response header
- B) In a `.proto` file
- C) In code comments
- D) In the URL

<details><summary>Answer</summary>

**B.** Code is generated from it.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 Which HTTP method does a call use?

- A) Depends on the method name
- B) `CONNECT`
- C) `POST`
- D) `GET`

<details><summary>Answer</summary>

**C.** It is visible in the server output.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What does the call path look like?

- A) `/api/method`
- B) `/?method=Method`
- C) `/Method.proto`
- D) `/package.Service/Method`

<details><summary>Answer</summary>

**D.** The package and service come from `.proto`.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 Why is protobuf smaller than JSON?

- A) Field numbers are sent instead of names
- B) gzip is always on
- C) Values are dropped
- D) Strings are not sent

<details><summary>Answer</summary>

**A.** The names exist only in the schema.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What does a browser need?

- A) Nothing
- B) gRPC-Web or a transcoding proxy
- C) Only HTTPS
- D) An ordinary `fetch` to a gRPC server

<details><summary>Answer</summary>

**B.** The browser gives no needed control over HTTP/2.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What does code generation give?

- A) A database
- B) Tests
- C) A typed client and a server base
- D) Ready business logic

<details><summary>Answer</summary>

**C.** You write the logic.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What does RPC not remove compared to a local call?

- A) The need for types
- B) Method names
- C) Parameters
- D) Network failures and delays

<details><summary>Answer</summary>

**D.** Hence deadlines.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 Why does the status go in trailers?

- A) The outcome of a streaming reply is known at the end
- B) Headers are forbidden
- C) It means less TLS
- D) Because of JSON

<details><summary>Answer</summary>

**A.** The status is sent after the data.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Why is monitoring by HTTP codes alone wrong?

- A) A proxy does not see requests
- B) gRPC errors come with HTTP 200
- C) Codes are not sent at all
- D) gRPC always returns 500

<details><summary>Answer</summary>

**B.** `grpc-status` is needed.
→ [Expert](expert.en.md)

</details>
