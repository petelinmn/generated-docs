---
title: "Quiz: I/O and asynchrony"
lang: en
track: operating-systems
kind: module
doc: quiz
slug: 09-io-and-async
part: 3
tags: [computer-science, operating-systems, non-blocking-io, epoll, io-uring, iocp, event-loop]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Quiz: I/O and asynchrony

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does a non-blocking `recv` do with no data?

- A) waits
- B) reports it would block
- C) always returns empty bytes

<details><summary>Answer</summary>

**B.** In Python it is `BlockingIOError`. Empty bytes mean the connection closed.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 A completion model is…

- A) a "you can read" notice
- B) an "operation finished" notice
- C) polling in a loop

<details><summary>Answer</summary>

**B.** A is readiness, C is busy waiting.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does the code print?

```python
import socket

a, b = socket.socketpair()
a.sendall(b"ab")
a.close()
print(b.recv(10), b.recv(10))
b.close()
```

<details><summary>Answer</summary>

```text
b'ab' b''
```

First the data, then end of stream.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What blocks an event loop?

<details><summary>Answer</summary>

Any long synchronous call or computation.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 How do you estimate required concurrency?

<details><summary>Answer</summary>

Request rate × waiting time (Little's law).
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 Find the bug: assuming `recv(1024)` returns the whole message

<details><summary>Answer</summary>

TCP is a stream: you may get part of a message or several at once.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Why does `epoll` scale better?

<details><summary>Answer</summary>

Cost depends on ready descriptors, not all of them.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Why does file I/O in asyncio go to threads?

<details><summary>Answer</summary>

Readiness notification is useless for regular files.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 In edge mode, what if you do not read everything?

<details><summary>Answer</summary>

No new notification arrives until new data does.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Open question

How would you design a push service for 100,000 connections?

<details><summary>Key points of a good answer</summary>

- An event loop per core.
- Minimal memory per connection, bounded buffers.
- Timeouts and heartbeats.
- OS descriptor limits.
- Horizontal scaling and a message broker.

→ [Expert](expert.en.md)

</details>
