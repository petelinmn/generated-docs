---
title: "Quiz: streaming"
lang: en
track: grpc-and-protobuf
kind: module
doc: quiz
slug: 04-streaming
part: 1
tags: [grpc, streaming, async-streams, backpressure, cancellation]
status: draft
updated: 2026-12-16
---

# Quiz: streaming

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 How to declare a server stream?

- A) `async returns`
- B) `returns (stream T)`
- C) `stream rpc`
- D) `returns (repeated T)`

<details><summary>Answer</summary>

**B.** The keyword goes before the reply type.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What did the sum of 1+2+3+4 print?

- A) Four replies
- B) Nothing
- C) `sum = 10`
- D) `1 2 3 4`

<details><summary>Answer</summary>

**C.** A client stream gives one reply.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What tells the server that requests are over?

- A) Closing the channel
- B) An empty message
- C) A deadline
- D) `CompleteAsync`

<details><summary>Answer</summary>

**D.** A half close.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 How is a server stream implemented in Python?

- A) By a generator
- B) By a list in the reply
- C) By a callback
- D) By an OS thread per message

<details><summary>Answer</summary>

**A.** `yield`.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 How many writes at once on one .NET stream?

- A) By the number of cores
- B) One
- C) Any number
- D) Two

<details><summary>Answer</summary>

**B.** Otherwise an exception.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What does a deadline limit in a stream?

- A) Only the first message
- B) Only the connection
- C) The whole call
- D) One message

<details><summary>Answer</summary>

**C.** There is one per call.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 How to report an error of one item without breaking the stream?

- A) The call status
- B) Closing the channel
- C) A new `.proto`
- D) A field in the reply message

<details><summary>Answer</summary>

**D.** A status ends everything.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Is the order of messages kept?

- A) Yes, within a direction
- B) No
- C) Only in unary
- D) Only with TLS

<details><summary>Answer</summary>

**A.** A property of an HTTP/2 stream.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 What happens if the receiver does not read?

- A) The server restarts
- B) Flow control pauses the sender
- C) Messages are silently lost
- D) The window grows forever

<details><summary>Answer</summary>

**B.** Backpressure.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 What about balancing of a long stream?

- A) It is balanced by a field
- B) A proxy splits it in half
- C) It stays on one server
- D) Each message goes to a new one

<details><summary>Answer</summary>

**C.** The choice is made at the start.
→ [Expert](expert.en.md)

</details>
