---
title: "Quiz: 11 · Native AOT and trimming"
lang: en
track: dotnet-internals
kind: module
doc: quiz
slug: 11-native-aot-and-trimming
part: 3
tags: [dotnet, clr, native-aot, trimming, deployment, source-generators]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# Quiz: 11 · Native AOT and trimming

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does trimming keep?

- A) all public types
- B) code reachable from the entry point
- C) code covered by tests
- D) only the code of the program without libraries

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 2. 🟢 What is absent in a Native AOT program?

- A) the garbage collector
- B) the JIT compiler
- C) exceptions
- D) threads

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 3. 🟢 Who benefits from AOT most?

- A) a service that runs for weeks
- B) a utility started thousands of times a day
- C) a WPF application
- D) a program with plug-ins

<details>
<summary>Answer</summary>


**B.** The main gain is the start. → [Basics](basics.en.md)


</details>

## 4. 🟢 After trimming `Type.GetType("Winter")` returned `null`. Why?

<details>
<summary>Answer</summary>


Not a single line of code mentioned `Winter`, and the class was removed. → [Basics](basics.en.md)


</details>

## 5. 🟢 The tests passed, the warning IL2057 is left. Can it be released?

<details>
<summary>Answer</summary>


No: the tests checked some names, the user will have others. → [Basics](basics.en.md)


</details>

## 6. 🟡 What does `[DynamicallyAccessedMembers(PublicProperties)]` on a `Type` parameter promise?

- A) the type will be loaded
- B) the public properties of the passed type are kept
- C) the properties become faster
- D) the warning is hidden

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 7. 🟡 What to replace `new Regex(pattern)` with a constant pattern with?

<details>
<summary>Answer</summary>


`[GeneratedRegex]`: the search code is created at build time. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 A method cannot be fixed. Which attribute to put?

- A) `[UnconditionalSuppressMessage]`
- B) `[RequiresUnreferencedCode]`
- C) `[Obsolete]`
- D) none

<details>
<summary>Answer</summary>


**B.** The caller learns about the danger. → [Advanced](advanced.en.md)


</details>

## 9. 🟡 Why does a file-based program show AOT warnings without publishing?

<details>
<summary>Answer</summary>


It has `PublishAot=true` by default, and the analyzers are on. → [Advanced](advanced.en.md)


</details>

## 10. 🔴 A library compiles expression trees. What happens under AOT?

- A) an exception
- B) a right result, but slowly
- C) a wrong result
- D) a build error

<details>
<summary>Answer</summary>


**B.** The expression is interpreted. → [Expert](expert.en.md)


</details>

## 11. 🔴 Why check `RuntimeFeature.IsDynamicCodeSupported`?

<details>
<summary>Answer</summary>


To create code with the JIT and to go another way without it; in an AOT build the extra branch is removed. → [Expert](expert.en.md)


</details>

## 12. 🔴 Why is an analyzer not enough for a library?

<details>
<summary>Answer</summary>


It sees only the library's code. The dependencies as a whole are checked by publishing a test program. → [Expert](expert.en.md)


</details>
