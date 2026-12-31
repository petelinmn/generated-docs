---
title: "Quiz: 12 · Observability"
lang: en
track: go-web
kind: module
doc: quiz
slug: 12-observability
part: 3
tags: [go, observability, logging, metrics, tracing, opentelemetry, profiling]
versions: "Go 1.27, client_golang 1.25, OpenTelemetry Go 1.48"
status: draft
updated: 2026-12-31
---

# Quiz: 12 · Observability

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 What do you choose as a label of a request metric?

- A) the user number
- B) the full address
- C) the route template
- D) the request number

<details>
<summary>Answer</summary>


**C.** The others have an unbounded number of values. → [Basics](basics.en.md)


</details>

## 2. 🟢 Why have a request number in every record?

<details>
<summary>Answer</summary>


To collect all records about one request. → [Basics](basics.en.md)


</details>

## 3. 🟢 Why did `slog.Warn` lose the number and `slog.WarnContext` not?

<details>
<summary>Answer</summary>


The number is kept in the context. → [Basics](basics.en.md)


</details>

## 4. 🟢 What does `le="0.1"} 2` mean?

<details>
<summary>Answer</summary>


Two answers fitted 0.1 seconds. → [Basics](basics.en.md)


</details>

## 5. 🟢 A customer asked for a tea that does not exist. The `Error` level?

<details>
<summary>Answer</summary>


No: it is an ordinary situation, nobody has to step in. → [Basics](basics.en.md)


</details>

## 6. 🟡 The span of a database query turned out to be in a separate trace. Why?

<details>
<summary>Answer</summary>


The wrong context was passed to `Start`. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 What is dangerous about `import _ "net/http/pprof"`?

<details>
<summary>Answer</summary>


The addresses appear in `DefaultServeMux`, which may be open to everyone. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 There are more and more goroutines. Where do you look?

<details>
<summary>Answer</summary>


The `goroutine` profile: many equal stacks. → [Advanced](advanced.en.md)


</details>

## 9. 🔴 The goal is 300 ms, the histogram bounds are 0.1 and 1. What is bad about it?

<details>
<summary>Answer</summary>


A percentile between them is a rough estimate; a bound 0.3 is needed. → [Expert](expert.en.md)


</details>

## 10. 🔴 The processor profile is empty, but requests are slow. Why?

<details>
<summary>Answer</summary>


They wait: for a database, a lock, the network. Look at traces and `block`. → [Expert](expert.en.md)


</details>
