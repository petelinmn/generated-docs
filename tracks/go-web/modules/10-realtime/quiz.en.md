---
title: "Quiz: 10 · WebSocket and streaming responses"
lang: en
track: go-web
kind: module
doc: quiz
slug: 10-realtime
part: 3
tags: [go, sse, websocket, streaming, realtime]
versions: "Go 1.27, coder/websocket 1.8"
status: draft
updated: 2026-12-31
---

# Quiz: 10 · WebSocket and streaming responses

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 The progress of an order has to be shown. What suits most simply?

- A) WebSocket
- B) SSE
- C) gRPC
- D) refreshing the page

<details>
<summary>Answer</summary>


**B.** Only the server speaks, and the browser reconnects itself. → [Basics](basics.en.md)


</details>

## 2. 🟢 Events reach a client in a bunch with a delay. What is forgotten?

<details>
<summary>Answer</summary>


`Flush`. → [Basics](basics.en.md)


</details>

## 3. 🟢 What is the line `: ping` for?

<details>
<summary>Answer</summary>


So that intermediaries do not close a silent connection. → [Basics](basics.en.md)


</details>

## 4. 🟢 What does `default` do in `Publish`?

<details>
<summary>Answer</summary>


It does not wait for a slow listener. → [Basics](basics.en.md)


</details>

## 5. 🟢 Why did the server answer 403 to a page of another site?

<details>
<summary>Answer</summary>


`Accept` checked the `Origin`. → [Basics](basics.en.md)


</details>

## 6. 🟡 Streams broke after logging was added. Why?

<details>
<summary>Answer</summary>


The wrapper hid `Flush`; `Unwrap` is needed. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 A stream breaks exactly after 15 seconds. The reason?

<details>
<summary>Answer</summary>


`WriteTimeout`; extend the deadline with `SetWriteDeadline`. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 What do you send to a client that lagged beyond the kept log?

<details>
<summary>Answer</summary>


A request to load the state again. → [Advanced](advanced.en.md)


</details>

## 9. 🔴 Does `Shutdown` close open WebSockets?

<details>
<summary>Answer</summary>


No: you must close them yourself. → [Expert](expert.en.md)


</details>

## 10. 🔴 Why is a token in a WebSocket address a bad idea?

<details>
<summary>Answer</summary>


The address gets into logs; a one-time ticket is better. → [Expert](expert.en.md)


</details>
