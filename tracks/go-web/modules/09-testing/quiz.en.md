---
title: "Quiz: 09 · Testing"
lang: en
track: go-web
kind: module
doc: quiz
slug: 09-testing
part: 2
tags: [go, testing, httptest, fuzzing, test-doubles]
versions: "Go 1.27"
status: draft
updated: 2026-12-31
---

# Quiz: 09 · Testing

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 What is `httptest.NewServer` needed for rather than `NewRecorder`?

- A) checking the 404 branch
- B) checking a client with cookies and redirects
- C) checking the body of an answer
- D) speeding up a test

<details>
<summary>Answer</summary>


**B.** The rest is done by a recorder, and faster. → [Basics](basics.en.md)


</details>

## 2. 🟢 What does `t.Run` give?

<details>
<summary>Answer</summary>


A separate named test for every case. → [Basics](basics.en.md)


</details>

## 3. 🟢 Why is a handler called through the `mux`?

<details>
<summary>Answer</summary>


Otherwise the route is not checked and `PathValue` is empty. → [Basics](basics.en.md)


</details>

## 4. 🟢 How does `t.Errorf` differ from `t.Fatalf`?

<details>
<summary>Answer</summary>


The first continues the test, the second interrupts it. → [Basics](basics.en.md)


</details>

## 5. 🟢 The coverage is 90%. Does it mean that 90% is checked?

<details>
<summary>Answer</summary>


No, only run. → [Basics](basics.en.md)


</details>

## 6. 🟡 What do you do with a file that fuzzing created in `testdata`?

<details>
<summary>Answer</summary>


Add it to Git: it becomes an ordinary test. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 Why did a 30-minute test pass in a fraction of a second?

<details>
<summary>Answer</summary>


In `synctest` the time jumps when all goroutines wait. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 A golden file did not match. What comes first?

<details>
<summary>Answer</summary>


Understand the reason from the difference; `-update` only if the change is expected. → [Advanced](advanced.en.md)


</details>

## 9. 🔴 Why can `t.Setenv` not be used with `t.Parallel`?

<details>
<summary>Answer</summary>


Environment variables are common to the process. → [Expert](expert.en.md)


</details>

## 10. 🔴 A measurement showed a 3% speedup. Do you believe it?

<details>
<summary>Answer</summary>


After `-count=10` and `benchstat`: it may be noise. → [Expert](expert.en.md)


</details>
