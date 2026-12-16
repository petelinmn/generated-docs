---
title: "Quiz: performance"
lang: en
track: grpc-and-protobuf
kind: module
doc: quiz
slug: 12-performance
part: 3
tags: [grpc, performance, compression, message-size, connection-pooling]
status: draft
updated: 2026-12-16
---

# Quiz: performance

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What did a 5 MB request return?

- A) `UNAVAILABLE`
- B) `RESOURCE_EXHAUSTED`
- C) `OK`
- D) `UNKNOWN`

<details><summary>Answer</summary>

**B.** The receive limit.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 How was it fixed in the example?

- A) TLS was switched on
- B) The `.proto` changed
- C) The client limit was raised
- D) The deadline was raised

<details><summary>Answer</summary>

**C.** A channel option.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What compressed best?

- A) Random bytes
- B) Two bytes
- C) All the same
- D) Repetitive text

<details><summary>Answer</summary>

**D.** 10003 → 73.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What to do with a channel?

- A) Reuse it
- B) Open per call
- C) Close by a timer every second
- D) Copy it

<details><summary>Answer</summary>

**A.** A connection is expensive.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 What happened to a 4-byte message after gzip?

- A) It became 2
- B) It grew to 24
- C) It became 1
- D) It did not change

<details><summary>Answer</summary>

**B.** Format overhead bytes.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 How to send a big file?

- A) In metadata
- B) In the method path
- C) In parts as a stream
- D) In one message with a huge limit

<details><summary>Answer</summary>

**C.** Memory and cancellation stay under control.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What to do on hitting the stream limit?

- A) A shorter deadline
- B) Remove TLS
- C) Change the language
- D) Several HTTP/2 connections

<details><summary>Answer</summary>

**D.** `EnableMultipleHttp2Connections`.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What to look at under load?

- A) Latency percentiles
- B) Only the mean
- C) Lines of code
- D) The repository size

<details><summary>Answer</summary>

**A.** Tails matter.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 What slows all streams on a lost packet?

- A) The deadline
- B) TCP
- C) protobuf
- D) HPACK

<details><summary>Answer</summary>

**B.** A common connection.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 What is the default send limit in .NET?

- A) 4 MB
- B) 64 KB
- C) Not set
- D) 4 KB

<details><summary>Answer</summary>

**C.** Receiving is limited.
→ [Expert](expert.en.md)

</details>
