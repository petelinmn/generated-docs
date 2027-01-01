---
title: "Quiz: 09 · Exceptions and the stack"
lang: en
track: dotnet-internals
kind: module
doc: quiz
slug: 09-exceptions-and-stacks
part: 3
tags: [dotnet, clr, exceptions, stack-trace, crash]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# Quiz: 09 · Exceptions and the stack

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 In which order do the `finally` of an inner method, the `when` filter and the `catch` of the outer one run?

- A) `finally`, `when`, `catch`
- B) `when`, `finally`, `catch`
- C) `catch`, `when`, `finally`
- D) `when`, `catch`, `finally`

<details>
<summary>Answer</summary>


**B.** First the search, then unwinding. → [Basics](basics.en.md)


</details>

## 2. 🟢 What does `throw error;` lose?

- A) the type
- B) the message
- C) the original place in the trace
- D) nothing

<details>
<summary>Answer</summary>


**C.** → [Basics](basics.en.md)


</details>

## 3. 🟢 An endless recursion inside `try/catch`. What happens?

<details>
<summary>Answer</summary>


The process ends: a stack overflow is not caught. → [Basics](basics.en.md)


</details>

## 4. 🟢 A customer entered letters instead of a number. What to check it with?

- A) `int.Parse` and `catch`
- B) `int.TryParse`
- C) `Convert.ToInt32`
- D) `(int)text`

<details>
<summary>Answer</summary>


**B.** A wrong input is an ordinary outcome. → [Basics](basics.en.md)


</details>

## 5. 🟢 Why does a trace have no line numbers?

<details>
<summary>Answer</summary>


There is no `.pdb` file nearby. → [Basics](basics.en.md)


</details>

## 6. 🟡 What makes up the price of an exception?

- A) the size of the message
- B) the depth of the stack and the search for a handler
- C) the number of `try` in the program
- D) the size of the heap

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 7. 🟡 `await Task.WhenAll(a, b)`: both failed. What is in `catch`?

<details>
<summary>Answer</summary>


The first exception; both are in the `Exception` property of the `WhenAll` task. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 The exception counter shows 3000 a second, the log has no errors. What is it?

<details>
<summary>Answer</summary>


They are caught and hidden. `FirstChanceException` or a trace helps to find the place. → [Advanced](advanced.en.md)


</details>

## 9. 🟡 How to throw an exception from another thread with its trace?

- A) `throw error;`
- B) `ExceptionDispatchInfo.Capture(error).Throw()`
- C) `new Exception(error.Message)`
- D) `Thread.Abort`

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 10. 🔴 A task failed, nobody awaited it. What about the process?

- A) it ends at once
- B) it goes on working
- C) it ends at garbage collection
- D) it hangs

<details>
<summary>Answer</summary>


**B.** The event `UnobservedTaskException` is possible. → [Expert](expert.en.md)


</details>

## 11. 🔴 A container ended with code 139. Where to look?

<details>
<summary>Answer</summary>


A memory access error: a native library, `unsafe`, a wrong P/Invoke. An ordinary exception would give 134. → [Expert](expert.en.md)


</details>

## 12. 🔴 Why does a `try` in a loop cost almost nothing?

<details>
<summary>Answer</summary>


The `try` regions are described in a table next to the code; on the ordinary path it is not read. → [Expert](expert.en.md)


</details>
