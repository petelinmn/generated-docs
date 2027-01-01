---
title: "Quiz: 08 · How async works"
lang: en
track: dotnet-internals
kind: module
doc: quiz
slug: 08-async-internals
part: 2
tags: [dotnet, clr, async-await, task, value-task, execution-context]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# Quiz: 08 · How async works

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 In which thread do the lines of an `async` method before the first `await` run?

- A) in a new one
- B) in the caller's thread
- C) in a pool thread
- D) in the main one

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 2. 🟢 What does `await` do if the task is already ready?

- A) stops the method
- B) goes on without stopping
- C) creates a thread
- D) throws an exception

<details>
<summary>Answer</summary>


**B.** `IsCompleted` is checked for that. → [Basics](basics.en.md)


</details>

## 3. 🟢 Where are the variables of a method while it waits?

<details>
<summary>Answer</summary>


In the fields of the machine, moved to the heap at the stop. → [Basics](basics.en.md)


</details>

## 4. 🟢 `Task t = SaveAsync();` and nothing else. Saving failed. What does the program see?

<details>
<summary>Answer</summary>


Nothing: the exception stayed in the task. → [Basics](basics.en.md)


</details>

## 5. 🟢 Why is `return LoadAsync();` inside `using` a mistake?

<details>
<summary>Answer</summary>


The method returns at once, and the resource is closed before the loading ends. `return await` is needed. → [Basics](basics.en.md)


</details>

## 6. 🟡 When does the machine get to the heap?

- A) at the call
- B) at the first real stop
- C) at completion
- D) never

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 7. 🟡 What must not be done with a `ValueTask`?

- A) waiting through `await`
- B) waiting twice
- C) returning it from a method
- D) turning it into a `Task`

<details>
<summary>Answer</summary>


**B.** The source may already serve another operation. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 A child method changed an `AsyncLocal`. What does the parent see after `await`?

- A) the new value
- B) the previous one
- C) `null`
- D) an exception

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 9. 🟡 A window button calls `LoadAsync().Result`, and the program hung. Why?

<details>
<summary>Answer</summary>


The continuation needs the window thread, and it waits for the result. → [Advanced](advanced.en.md)


</details>

## 10. 🔴 What changes in your C# code with runtime async?

- A) another type instead of `Task`
- B) nothing
- C) `await` disappears
- D) `try/catch` is not allowed

<details>
<summary>Answer</summary>


**B.** What the compiler creates changes. → [Expert](expert.en.md)


</details>

## 11. 🔴 `SetResult` is called under `lock`, and the program sometimes hangs. Why?

<details>
<summary>Answer</summary>


The continuation runs inside `SetResult`, under the same lock. `RunContinuationsAsynchronously` is needed. → [Expert](expert.en.md)


</details>

## 12. 🔴 Which members does a type need to be awaited?

- A) inheritance from `Task`
- B) `GetAwaiter()` with `IsCompleted`, `GetResult()` and `OnCompleted`
- C) the interface `IAwaitable`
- D) an attribute

<details>
<summary>Answer</summary>


**B.** `GetAwaiter` may be an extension method. → [Expert](expert.en.md)


</details>
