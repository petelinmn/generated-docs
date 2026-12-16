---
title: "Quiz: testing and tooling"
lang: en
track: grpc-and-protobuf
kind: module
doc: quiz
slug: 13-testing-and-tooling
part: 3
tags: [grpc, testing, grpcurl, reflection, buf, lint]
status: draft
updated: 2026-12-16
---

# Quiz: testing and tooling

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does `grpcurl` need to manage without `.proto`?

- A) Reflection on the server
- B) TLS
- C) HTTP/1.1
- D) A health check

<details><summary>Answer</summary>

**A.** Descriptions are taken from the server.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What did `list` return?

- A) Ports
- B) Service names
- C) All messages
- D) Logs

<details><summary>Answer</summary>

**B.** Including reflection itself.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does `buf breaking` check?

- A) Speed
- B) Passwords
- C) Compatibility with the previous schema
- D) Test coverage

<details><summary>Answer</summary>

**C.** A comparison of two versions.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 How many tests passed?

- A) 1
- B) 0
- C) 4
- D) 2

<details><summary>Answer</summary>

**D.** Success and an argument error.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 What did `buf` find after the edit?

- A) A field type changed
- B) No package
- C) A long name
- D) Nothing

<details><summary>Answer</summary>

**A.** `string` → `int64`.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 Why port 0 in the fixture?

- A) pytest requires it
- B) The OS gives a free one
- C) To switch the network off
- D) To speed TLS

<details><summary>Answer</summary>

**B.** No conflicts.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Why is open reflection bad?

- A) It switches deadlines off
- B) It doubles the time of each call
- C) It discloses the API
- D) It breaks clients

<details><summary>Answer</summary>

**C.** Extra information outside.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What does a channel test check beyond a unit test?

- A) The disk
- B) Code style
- C) Licenses
- D) Statuses and serialization

<details><summary>Answer</summary>

**D.** The real call path.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 How to stop CI on a break?

- A) By the non-zero exit code
- B) Reading the log by hand
- C) By restarting
- D) No way

<details><summary>Answer</summary>

**A.** `buf` returned 100.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 How can a .NET test do without the network?

- A) Run in a browser
- B) A test server handler in the channel
- C) Remove `.proto`
- D) Mock HTTP/2 by hand

<details><summary>Answer</summary>

**B.** `CreateHandler()`.
→ [Expert](expert.en.md)

</details>
