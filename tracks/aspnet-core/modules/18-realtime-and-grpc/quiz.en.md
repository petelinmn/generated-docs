---
title: "Quiz: SignalR and gRPC"
lang: en
track: aspnet-core
kind: module
doc: quiz
slug: 18-realtime-and-grpc
part: 3
tags: [aspnet-core, signalr, grpc, server-sent-events, websockets]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Quiz: SignalR and gRPC

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows the level of the question: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What do you choose for a feed of notifications from the server only?

<details><summary>Answer</summary>

SSE. → [Basics](basics.en.md)

</details>

## 2. 🟢 Which transport does SignalR try first?

<details><summary>Answer</summary>

WebSocket. → [Basics](basics.en.md)

</details>

## 3. 🟢 Find the bug

```csharp
class Counter : Hub { private int count; public int Increment() => ++count; }
```

<details><summary>Answer</summary>

A hub is created for every call, the result is always 1. → [Basics](basics.en.md)

</details>

## 4. 🟡 Who receives a message sent to `Clients.Group("a")`?

<details><summary>Answer</summary>

The connections in group `a`. → [Advanced](advanced.en.md)

</details>

## 5. 🟡 How does gRPC report an invalid argument?

- A) `400`
- B) the `InvalidArgument` status
- C) a serialization exception

<details><summary>Answer</summary>

**B.** → [Advanced](advanced.en.md)

</details>

## 6. 🟡 May the number of a removed field be reused?

<details><summary>Answer</summary>

No: old clients will read it as the former one. → [Advanced](advanced.en.md)

</details>

## 7. 🟡 What in a `.proto` sets a server stream?

<details><summary>Answer</summary>

`returns (stream T)`. → [Advanced](advanced.en.md)

</details>

## 8. 🟡 What do two instances of an application with SignalR need?

<details><summary>Answer</summary>

A backplane. → [Advanced](advanced.en.md)

</details>

## 9. 🔴 Where does gRPC pass the call status?

<details><summary>Answer</summary>

In HTTP/2 trailers. → [Expert](expert.en.md)

</details>

## 10. 🔴 What does a client see on an `InvalidOperationException` in a hub?

<details><summary>Answer</summary>

A general message without details. → [Expert](expert.en.md)

</details>

## 11. 🔴 Can gRPC be called from a browser directly?

<details><summary>Answer</summary>

No, gRPC-Web is needed. → [Expert](expert.en.md)

</details>
