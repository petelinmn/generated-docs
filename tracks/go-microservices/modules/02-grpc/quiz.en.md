---
title: "Quiz: 02 · gRPC"
lang: en
track: go-microservices
kind: module
doc: quiz
slug: 02-grpc
part: 1
tags: [go, microservices, grpc, protobuf, deadline]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# Quiz: 02 · gRPC

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 What is primary in gRPC?

- A) the code of the server
- B) the `.proto` file
- C) the code of the client
- D) the database

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 2. 🟢 The warehouse has 3 packs, 9 are asked for. Which code?

- A) `Internal`
- B) `NotFound`
- C) `FailedPrecondition`
- D) `OK`

<details>
<summary>Answer</summary>


**C.** The request is right but cannot be fulfilled now. → [Basics](basics.en.md)


</details>

## 3. 🟢 When does `grpc.NewClient` open a connection?

<details>
<summary>Answer</summary>


At the first call and not at creation. → [Basics](basics.en.md)


</details>

## 4. 🟢 The server returned `errors.New("sold out")`. Which code does the client have?

- A) `Unknown`
- B) `Internal`
- C) `NotFound`
- D) `Aborted`

<details>
<summary>Answer</summary>


**A.** → [Basics](basics.en.md)


</details>

## 5. 🟢 A call ended with `DeadlineExceeded`. May `Reserve` simply be repeated?

<details>
<summary>Answer</summary>


Only if the server recognises a repeat by the order number: the first call may have been done. → [Basics](basics.en.md)


</details>

## 6. 🟡 A panic in a gRPC handler without an interceptor. What happens?

- A) the client gets `Internal`
- B) the whole process falls
- C) the call is repeated
- D) nothing

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 7. 🟡 A client closed the `Watch` subscription. What must the server do?

<details>
<summary>Answer</summary>


Notice `stream.Context().Done()` and leave the method. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 Where to check rights for streaming methods?

<details>
<summary>Answer</summary>


In a `StreamServerInterceptor`: an ordinary interceptor does not fire for them. → [Advanced](advanced.en.md)


</details>

## 9. 🟡 Orders calls the warehouse with `context.Background()`. What is lost?

- A) the address
- B) the remaining time of the customer and the cancellation
- C) the type of the error
- D) nothing

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 10. 🔴 A second copy of the warehouse was added, and it is idle. Why?

<details>
<summary>Answer</summary>


The client keeps one connection to the first. `round_robin` with the addresses of all copies is needed, or a proxy that divides calls. → [Expert](expert.en.md)


</details>

## 11. 🔴 The log has `too_many_pings`. The reason?

- A) many requests
- B) the client checks the connection more often than the server allows
- C) an attack
- D) a queue overflow

<details>
<summary>Answer</summary>


**B.** → [Expert](expert.en.md)


</details>

## 12. 🔴 How to call the same service from a browser?

<details>
<summary>Answer</summary>


Through gRPC-Web, an HTTP → gRPC gateway or Connect handlers. → [Expert](expert.en.md)


</details>
