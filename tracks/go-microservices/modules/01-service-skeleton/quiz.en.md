---
title: "Quiz: 01 · Service skeleton"
lang: en
track: go-microservices
kind: module
doc: quiz
slug: 01-service-skeleton
part: 1
tags: [go, microservices, configuration, graceful-shutdown]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# Quiz: 01 · Service skeleton

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 `STOCK_URL` is not set. When should the service report it?

- A) at the first order
- B) at the start, and exit
- C) once a minute in the log
- D) never, take `localhost`

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 2. 🟢 The database does not answer. What does `/livez` return?

- A) 200: the process is alive
- B) 503
- C) 500
- D) nothing

<details>
<summary>Answer</summary>


**A.** Restarting the service does not repair the database. → [Basics](basics.en.md)


</details>

## 3. 🟢 What does `Shutdown` do with a request in progress?

- A) breaks it off
- B) waits until the deadline of the context
- C) repeats it
- D) passes it to a neighbour

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 4. 🟢 Find the mistake: `<-ctx.Done(); server.Shutdown(ctx)`.

<details>
<summary>Answer</summary>


`ctx` is already cancelled: `Shutdown` returns immediately. A new context with a deadline is needed. → [Basics](basics.en.md)


</details>

## 5. 🟢 Why does `LoadConfig` take `getenv` as a parameter?

<details>
<summary>Answer</summary>


To test the parsing without changing the environment of the process. → [Basics](basics.en.md)


</details>

## 6. 🟡 The message consumer fell, HTTP works. What to do?

- A) nothing
- B) stop the whole service
- C) hide the error
- D) return 500 to all requests

<details>
<summary>Answer</summary>


**B.** A restart brings both parts back. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 What does the folder `internal/` forbid?

<details>
<summary>Answer</summary>


Importing its packages from other modules: the compiler does not build it. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 What is dangerous about a common library with order rules?

<details>
<summary>Answer</summary>


The services have to be updated together, the independence is lost. → [Advanced](advanced.en.md)


</details>

## 9. 🟡 Where does a running program take its version number from?

- A) from the file name
- B) from a variable set with `-ldflags -X`, or `ReadBuildInfo`
- C) from the start time
- D) from `go.mod`

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 10. 🔴 What is closed earlier: the database or the HTTP server?

<details>
<summary>Answer</summary>


The HTTP server: while requests are going, the database is needed. → [Expert](expert.en.md)


</details>

## 11. 🔴 A container with `CMD ./orders` does not react to a stop. Why?

- A) Go does not support SIGTERM
- B) the shell `sh` gets the signal
- C) the port is busy
- D) SIGINT is needed

<details>
<summary>Answer</summary>


**B.** Start the program directly: `["/orders"]`. → [Expert](expert.en.md)


</details>

## 12. 🔴 A report lasts five minutes, 20 seconds are given for stopping. How to tell the handler?

<details>
<summary>Answer</summary>


Cancel the `BaseContext` of the server; `Shutdown` itself does not cancel the context of requests. → [Expert](expert.en.md)


</details>
