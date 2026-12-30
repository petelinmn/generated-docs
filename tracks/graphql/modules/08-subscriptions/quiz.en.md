---
title: "Quiz: Subscriptions"
lang: en
track: graphql
kind: module
doc: quiz
slug: 08-subscriptions
part: 2
tags: [graphql, subscriptions, websocket, sse, real-time]
versions: "graphql-js 17, Node.js 24"
status: draft
updated: 2026-12-30
---

# Quiz: Subscriptions

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does `subscribe` return?

<details><summary>Answer</summary>

An asynchronous stream of responses.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 How many messages did the client get?

<details><summary>Answer</summary>

Two.

</details>

## 3. 🟢 Why not three?

<details><summary>Answer</summary>

Order 2 is filtered.

</details>

## 4. 🟢 When did the stream end?

<details><summary>Answer</summary>

After `DELIVERED`.

</details>

## 5. 🟡 What does `listeners left: 0` show?

<details><summary>Answer</summary>

The bus subscription is removed.

</details>

## 6. 🟡 What is needed with several servers?

<details><summary>Answer</summary>

A shared bus.

</details>

## 7. 🟡 Are past events kept?

<details><summary>Answer</summary>

No.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Find the mistake: rights checked only on connect

<details><summary>Answer</summary>

They may have changed.

</details>

## 9. 🔴 When to choose SSE?

<details><summary>Answer</summary>

A server-only stream.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 How not to lose changes on reconnect?

<details><summary>Answer</summary>

Subscribe and re-read state.

</details>
