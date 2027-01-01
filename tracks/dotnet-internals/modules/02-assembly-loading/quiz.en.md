---
title: "Quiz: 02 · Assembly loading"
lang: en
track: dotnet-internals
kind: module
doc: quiz
slug: 02-assembly-loading
part: 1
tags: [dotnet, clr, assemblies, assembly-load-context, plugins]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# Quiz: 02 · Assembly loading

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 Where is it written which version of .NET a program needs?

- A) `app.deps.json`
- B) `app.runtimeconfig.json`
- C) `app.pdb`
- D) in the registry

<details>
<summary>Answer</summary>


**B.** `deps.json` has the libraries. → [Basics](basics.en.md)


</details>

## 2. 🟢 When is a missing library that is loaded by name found?

- A) at build time
- B) on entering a method that uses it
- C) in a minute
- D) never

<details>
<summary>Answer</summary>


**B.** Loading is lazy. → [Basics](basics.en.md)


</details>

## 3. 🟢 `try/catch` inside a method did not catch `FileNotFoundException`. Why?

<details>
<summary>Answer</summary>


The method was not compiled, and it did not get to `try`. It is caught in the calling method. → [Basics](basics.en.md)


</details>

## 4. 🟢 .NET 11.0.0 is needed, 11.0.7 is installed. Does the program start?

<details>
<summary>Answer</summary>


Yes: patches fit automatically. → [Basics](basics.en.md)


</details>

## 5. 🟢 `BadImageFormatException` most likely means…

- A) there is no file
- B) the file is not a .NET assembly or has another bitness
- C) not enough memory
- D) an outdated package

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 6. 🟡 Why did a plugin show neither a discount nor an error?

- A) the context was unloaded
- B) the contract lies in its folder, and the interfaces are different types
- C) the plugin was built in Release
- D) not enough permissions

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 7. 🟡 What to return from `Load` for a shared assembly?

- A) an exception
- B) `null`
- C) the assembly from the plugin's folder
- D) an empty assembly

<details>
<summary>Answer</summary>


**B.** The default context finds it, and the type is common. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 `Unload` was called, and the memory was not freed. Name two reasons.

<details>
<summary>Answer</summary>


A subscription to an event, a working thread or timer, a static cache, a variable in an active method. → [Advanced](advanced.en.md)


</details>

## 9. 🟡 A plugin came from an unfamiliar company. Is a context enough?

<details>
<summary>Answer</summary>


No: the code has all the permissions of the process. A separate process or a container is needed. → [Advanced](advanced.en.md)


</details>

## 10. 🔴 A library is loaded in two contexts. How many static counters does it have?

<details>
<summary>Answer</summary>


Two, one per context. → [Expert](expert.en.md)


</details>

## 11. 🔴 Which call creates a new context for every path?

- A) `Assembly.Load`
- B) `Assembly.LoadFrom`
- C) `Assembly.LoadFile`
- D) `Type.GetType`

<details>
<summary>Answer</summary>


**C.** → [Expert](expert.en.md)


</details>

## 12. 🔴 What safely replaces `Assembly.Location` for finding files next to a program?

<details>
<summary>Answer</summary>


`AppContext.BaseDirectory`: `Location` is empty in a single-file publication. → [Expert](expert.en.md)


</details>
