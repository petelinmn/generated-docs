---
title: "Quiz: Interactive Server"
lang: en
track: blazor
kind: module
doc: quiz
slug: 17-interactive-server-in-depth
part: 3
tags: [blazor, interactive-server, circuit, signalr, scaling, persistent-state]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Quiz: Interactive Server

🌐 [Русский](quiz.ru.md) · **English**

> 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md)

## 1. 🟢 A user opened the application in three tabs. How many circuits?

<details><summary>Answer</summary>

Three. → [Basics](basics.en.md)

</details>

## 2. 🟢 What survives a pause: a field or a `[PersistentState]` property?

<details><summary>Answer</summary>

The `[PersistentState]` property. → [Basics](basics.en.md)

</details>

## 3. 🟢 What happens after F5?

<details><summary>Answer</summary>

A new circuit; the in-memory state of the old one is lost. → [Basics](basics.en.md)

</details>

## 4. 🟢 Where do the components live? A. In the browser B. On the server C. In SignalR Service

<details><summary>Answer</summary>

B; SignalR Service only carries messages. → [Basics](basics.en.md)

</details>

## 5. 🟡 Find the mistake: a component subscribes to a singleton event and does not unsubscribe.

<details><summary>Answer</summary>

A leak: the singleton holds the component; unsubscribe in `Dispose`. → [Advanced](advanced.en.md)

</details>

## 6. 🟡 Why does a handler of a singleton event call `InvokeAsync`?

<details><summary>Answer</summary>

The event did not arrive in the context of this circuit. → [Advanced](advanced.en.md)

</details>

## 7. 🟡 What is true for several servers? (several) A. Sticky sessions are needed. B. A circuit moves by itself. C. Azure SignalR Service is optional.

<details><summary>Answer</summary>

A and C. → [Advanced](advanced.en.md)

</details>

## 8. 🔴 The default `DisconnectedCircuitRetentionPeriod`?

<details><summary>Answer</summary>

3 minutes. → [Expert](expert.en.md)

</details>

## 9. 🔴 How do you pass 5 MB from JavaScript?

<details><summary>Answer</summary>

As a stream (`IJSStreamReference`), not as one message. → [Expert](expert.en.md)

</details>

## 10. 🔴 Where do you measure how long each incoming message takes?

<details><summary>Answer</summary>

`CircuitHandler.CreateInboundActivityHandler`. → [Expert](expert.en.md)

</details>
