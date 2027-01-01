---
title: "Quiz: 01 · The runtime and IL"
lang: en
track: dotnet-internals
kind: module
doc: quiz
slug: 01-runtime-and-il
part: 1
tags: [dotnet, clr, il, metadata, assemblies]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# Quiz: 01 · The runtime and IL

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does `dotnet build` create from C#?

- A) machine code for the current processor
- B) IL and metadata
- C) source code in C
- D) a container image

<details>
<summary>Answer</summary>


**B.** Machine code appears at run time. → [Basics](basics.en.md)


</details>

## 2. 🟢 When does a method become machine code?

- A) at build time
- B) at the start of the program, all at once
- C) on the first call
- D) never

<details>
<summary>Answer</summary>


**C.** That is why the first call is slower. → [Basics](basics.en.md)


</details>

## 3. 🟢 What stays on the stack after `ldarg.0`, `ldarg.1`, `mul`?

- A) two arguments
- B) one number, the product
- C) nothing
- D) three numbers

<details>
<summary>Answer</summary>


**B.** `mul` takes two values and puts one. → [Basics](basics.en.md)


</details>

## 4. 🟢 What is a property from the point of view of metadata?

<details>
<summary>Answer</summary>


The methods `get_` and `set_`, usually with a hidden field. → [Basics](basics.en.md)


</details>

## 5. 🟢 Why does `app.exe` lie next to `app.dll`?

<details>
<summary>Answer</summary>


It is a native launcher: it finds .NET and passes `app.dll` to it. → [Basics](basics.en.md)


</details>

## 6. 🟡 What does `box` in IL tell?

- A) an array is created
- B) a value is copied into a new object
- C) a lock is taken
- D) a string is converted

<details>
<summary>Answer</summary>


**B.** In a loop it is an allocation at every pass. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 Why is IL looked at in Release?

<details>
<summary>Answer</summary>


Debug adds variables and `nop` for the debugger, and conclusions about the code are wrong. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 A serializer creates a method through `DynamicMethod`. What is obligatory?

- A) calling garbage collection
- B) caching the delegate
- C) turning the JIT off
- D) running it in a separate thread

<details>
<summary>Answer</summary>


**B.** Creation costs much more than a call. → [Advanced](advanced.en.md)


</details>

## 9. 🟡 What did `?.` become in IL?

- A) `try/catch`
- B) a branch on the reference
- C) a call of a runtime method
- D) `box`

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 10. 🔴 A library with a new value of a `const` was replaced without rebuilding the program. What happens?

- A) the new value
- B) the old value
- C) an exception at the start
- D) zero

<details>
<summary>Answer</summary>


**B.** The constant was copied into the IL of the program. → [Expert](expert.en.md)


</details>

## 11. 🔴 Can a method of a class be called on `null` without an exception?

<details>
<summary>Answer</summary>


From C# no, it writes `callvirt`. The instruction `call` runs the method with an empty `this`. → [Expert](expert.en.md)


</details>

## 12. 🔴 A trace has `0x06000012` and an offset instead of a line of code. What is it?

<details>
<summary>Answer</summary>


A method token from the MethodDef table and a place in its IL; the `.pdb` file gives the line. → [Expert](expert.en.md)


</details>
