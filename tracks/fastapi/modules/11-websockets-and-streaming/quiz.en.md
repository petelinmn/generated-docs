---
title: "Quiz: 11 · WebSocket and streams"
lang: en
track: fastapi
kind: module
doc: quiz
slug: 11-websockets-and-streaming
part: 3
tags: [fastapi, websocket, server-sent-events, streaming, backpressure]
versions: "FastAPI 0.170, websockets 17; Python 3.12+"
status: draft
updated: 2026-12-31
---

# Quiz: 11 · WebSocket and streams

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 What to choose for showing the status of an order?

- A) WebSocket
- B) SSE
- C) GraphQL
- D) downloading a file

<details>
<summary>Answer</summary>


**B.** Only the server speaks, and reconnecting is built into the browser. → [Basics](basics.en.md)


</details>

## 2. 🟢 What does `yield` do in an SSE handler?

<details>
<summary>Answer</summary>


Sends an event to the client at once. → [Basics](basics.en.md)


</details>

## 3. 🟢 How does the server learn that the other party left?

<details>
<summary>Answer</summary>


`receive_*` raises `WebSocketDisconnect`. → [Basics](basics.en.md)


</details>

## 4. 🟢 Why `finally` in the chat?

<details>
<summary>Answer</summary>


To remove the connection from the list however it ends. → [Basics](basics.en.md)


</details>

## 5. 🟢 What does `accept()` do?

<details>
<summary>Answer</summary>


Finishes the WebSocket handshake. → [Basics](basics.en.md)


</details>

## 6. 🟡 What is needed to resume SSE?

<details>
<summary>Answer</summary>


An `id` of events and a stored journal. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 Why is `Origin` checked by hand?

<details>
<summary>Answer</summary>


CORS does not act on WebSocket. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 What happens to broadcasting if one client does not read and there are no queues?

<details>
<summary>Answer</summary>


`await send` delays all the others. → [Advanced](advanced.en.md)


</details>

## 9. 🔴 The chat worked, but after `--workers 4` some messages are lost. Why?

<details>
<summary>Answer</summary>


Every process has its own list of connections. → [Expert](expert.en.md)


</details>

## 10. 🔴 An error happened at the ten-thousandth row of an export. What is the status of the response?

<details>
<summary>Answer</summary>


`200`: the headers are already sent, the body breaks off. → [Expert](expert.en.md)


</details>
