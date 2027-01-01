---
title: "Quiz: 11 · Interceptors and scripting"
lang: en
track: roslyn
kind: module
doc: quiz
slug: 11-interceptors-and-scripting
part: 3
tags: [roslyn, interceptors, scripting, runtime-compilation, source-generators]
versions: ".NET 11, Microsoft.CodeAnalysis.CSharp.Scripting 5.13"
status: draft
updated: 2027-01-01
---

# Quiz: 11 · Interceptors and scripting

🌐 [Русский](quiz.ru.md) · **English**

> Answer yourself first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 How to pass an order to a formula?

- A) insert numbers into the string
- B) with a `globals` object of a public type
- C) through a file
- D) there is no way

<details>
<summary>Answer</summary>

**B.** Its members are available by name. A leads to mistakes and code injection. → [Basic theory](basics.en.md)

</details>

## 2. 🟢 How to learn about a typo in a formula before running it?

- A) with a regular expression
- B) `script.Compile()`
- C) it is impossible
- D) `try/catch`

<details>
<summary>Answer</summary>

**B.** It returns diagnostics. → [Basic theory](basics.en.md)

</details>

## 3. 🟢 A formula is applied to a million orders. What to keep?

<details>
<summary>Answer</summary>

The delegate from `CreateDelegate()`: one compilation, cheap calls. → [Basic theory](basics.en.md)

</details>

## 4. 🟢 What does an interceptor do?

- A) catches exceptions
- B) replaces a given call with another method at build time
- C) changes the source file
- D) works at run time

<details>
<summary>Answer</summary>

**B.** → [Basic theory](basics.en.md)

</details>

## 5. 🟢 Who may be given a field for C# formulas?

- A) any visitor
- B) only trusted employees
- C) registered customers
- D) everyone, if `System.IO` is removed

<details>
<summary>Answer</summary>

**B.** A script has the rights of the program. → [Basic theory](basics.en.md)

</details>

## 6. 🟡 `EvaluateAsync` with one text is called for every request. What happens to the memory?

<details>
<summary>Answer</summary>

It grows: every compilation loads a new assembly, and it is not unloaded. → [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 After `Unload()` the context is alive. What to check?

- A) the .NET version
- B) whether references to its types, objects, delegates remain
- C) the size of the assembly
- D) access rights

<details>
<summary>Answer</summary>

**B.** → [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 Plugins with classes and unloading are needed. What to choose?

- A) `CSharpScript`
- B) `Emit` and a collectible `AssemblyLoadContext`
- C) an interceptor
- D) `Assembly.LoadFrom`

<details>
<summary>Answer</summary>

**B.** → [Advanced theory](advanced.en.md)

</details>

## 9. 🟡 What does `ScriptState` keep?

- A) the source text
- B) the variables and the result of past steps
- C) only errors
- D) options

<details>
<summary>Answer</summary>

**B.** → [Advanced theory](advanced.en.md)

</details>

## 10. 🔴 Why does a deny-list of words not protect?

<details>
<summary>Answer</summary>

The same action is written differently: aliases, reflection, `dynamic`, escaping. Only an allow-list is safe. → [Expert theory](expert.en.md)

</details>

## 11. 🔴 What cannot be intercepted?

- A) a static method
- B) an instance method
- C) a constructor
- D) a generic method

<details>
<summary>Answer</summary>

**C.** → [Expert theory](expert.en.md)

</details>

## 12. 🔴 You wrote `InterceptsLocation` by hand, and after an edit of a comment the build broke. Why?

<details>
<summary>Answer</summary>

The place contains a checksum of the file and a position. A generator creates it at every build. → [Expert theory](expert.en.md)

</details>
