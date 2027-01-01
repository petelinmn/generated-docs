---
title: "Quiz: 01 · The goroutine lifecycle"
lang: en
track: go-concurrency
kind: module
doc: quiz
slug: 01-goroutine-lifecycle
part: 1
tags: [go, goroutines, concurrency, panic, goroutine-leak]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# Quiz: 01 · The goroutine lifecycle

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 `main` started a goroutine and returned. What about the goroutine?

- A) it works to the end
- B) it ends together with the program
- C) it moves to another program
- D) it panics

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 2. 🟢 What does `wg.Go(f)` do?

- A) calls `f` and waits
- B) increases the counter, runs `f` in a goroutine, decreases at the end
- C) only increases the counter
- D) waits for everyone

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 3. 🟢 How to stop a background goroutine correctly?

- A) `kill(goroutine)`
- B) give a signal and wait for the exit
- C) set the variable to zero
- D) call the garbage collector

<details>
<summary>Answer</summary>


**B.** It cannot be stopped from outside. → [Basics](basics.en.md)


</details>

## 4. 🟢 Why are results written to `results[i]` and not through `append`?

- A) it is shorter
- B) every goroutine has its own cell, and the order is kept
- C) `append` is forbidden in goroutines
- D) the slice becomes smaller

<details>
<summary>Answer</summary>


**B.** A simultaneous `append` is a data race. → [Basics](basics.en.md)


</details>

## 5. 🟢 Which three questions are asked about every goroutine?

<details>
<summary>Answer</summary>


When it ends, how to stop it, who waits for the result and the error. → [Basics](basics.en.md)


</details>

## 6. 🟡 There is a panic in a goroutine, and `main` has `defer recover()`. What happens?

- A) the panic is caught
- B) the process ends
- C) only the goroutine ends
- D) `main` restarts

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 7. 🟡 A function waits for an answer for at most a second and reads from an unbuffered channel. What happens to a late goroutine?

- A) it finishes by itself
- B) it is stuck on the send forever
- C) the garbage collector removes it
- D) it panics

<details>
<summary>Answer</summary>


**B.** A buffer of one place is needed. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 What will the `goroutineleak` profile not find?

- A) a send to a local channel
- B) a wait on a global channel
- C) a read from a forgotten channel
- D) an eternal `select` on local channels

<details>
<summary>Answer</summary>


**B.** A global variable is reachable, and the runtime cannot prove a leak. → [Advanced](advanced.en.md)


</details>

## 9. 🟡 Where is `recover` appropriate?

<details>
<summary>Answer</summary>


At the boundary of independent tasks: a message handler, a request, a pool task. With the stack logged. → [Advanced](advanced.en.md)


</details>

## 10. 🔴 How does `runtime.Goexit` differ from `return` in a deeply nested function?

- A) in nothing
- B) it ends the whole goroutine running `defer`
- C) it ends the process
- D) it does not run `defer`

<details>
<summary>Answer</summary>


**B.** → [Expert](expert.en.md)


</details>

## 11. 🔴 A test calls `t.Fatal` inside a goroutine. What is wrong?

<details>
<summary>Answer</summary>


`t.Fatal` ends the current goroutine through `Goexit`, and the test goes on. `t.Error` and `return` are needed, or passing the error to the test. → [Expert](expert.en.md)


</details>

## 12. 🔴 A dump has hundreds of goroutines `[chan send, 40 minutes]` with one line. The conclusion?

<details>
<summary>Answer</summary>


A leak: the reader of the channel has gone. The line shows where a send lacks a buffer or cancellation. → [Expert](expert.en.md)


</details>
