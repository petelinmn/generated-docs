---
title: "Quiz: 05 · Analyzers"
lang: en
track: roslyn
kind: module
doc: quiz
slug: 05-analyzers
part: 2
tags: [roslyn, analyzers, diagnostics, editorconfig, static-analysis]
versions: ".NET 11, Microsoft.CodeAnalysis.CSharp 5.13"
status: draft
updated: 2027-01-01
---

# Quiz: 05 · Analyzers

🌐 [Русский](quiz.ru.md) · **English**

> Answer yourself first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Who runs an analyzer?

- A) the shop at startup
- B) the compiler at build time and in the editor
- C) a separate service
- D) NuGet

<details>
<summary>Answer</summary>

**B.** It does not get into the ready program. → [Basic theory](basics.en.md)

</details>

## 2. 🟢 What `TargetFramework` does a project with a rule have?

- A) `net11.0`
- B) `net48`
- C) `netstandard2.0`
- D) any

<details>
<summary>Answer</summary>

**C.** Compilers on different platforms load it. → [Basic theory](basics.en.md)

</details>

## 3. 🟢 What does a `DiagnosticDescriptor` set?

- A) the place of a mistake
- B) the id, the text and the severity of a rule
- C) the way of fixing
- D) a list of files

<details>
<summary>Answer</summary>

**B.** The place is passed when a `Diagnostic` is created. → [Basic theory](basics.en.md)

</details>

## 4. 🟢 How to make a rule a build error without changing its code?

<details>
<summary>Answer</summary>

In `.editorconfig`: `dotnet_diagnostic.SHOP002.severity = error`. → [Basic theory](basics.en.md)

</details>

## 5. 🟢 The rule is built but silent. The shop's `.csproj` has an ordinary `ProjectReference`. What is missing?

- A) `Version`
- B) `OutputItemType="Analyzer"`
- C) `LangVersion`
- D) `PackageId`

<details>
<summary>Answer</summary>

**B.** Otherwise it is just a reference to a library. → [Basic theory](basics.en.md)

</details>

## 6. 🟡 Which subscription to choose for a rule about `Count()` calls?

- A) `RegisterSyntaxTreeAction`
- B) `RegisterOperationAction`
- C) `RegisterSymbolAction`
- D) `RegisterCompilationEndAction`

<details>
<summary>Answer</summary>

**B.** A call is an operation, different notations are reduced to one. C is called for declarations. → [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Where to create a dictionary into which a rule collects types?

- A) in a static field
- B) in an instance field
- C) inside `RegisterCompilationStartAction`
- D) in a file

<details>
<summary>Answer</summary>

**C.** Then every compilation has its own dictionary. → [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 How to raise the limit of parameters to eight for tests?

<details>
<summary>Answer</summary>

A section for tests in `.editorconfig`, for example `[tests/**.cs]` with `shop.max_parameters = 8`; the rule reads the options for a file through `GetOptions(tree)`. → [Advanced theory](advanced.en.md)

</details>

## 9. 🟡 What is `GeneratedCodeAnalysisFlags.None` for?

- A) to speed generators up
- B) not to check generated code
- C) to forbid generation
- D) to hide compiler errors

<details>
<summary>Answer</summary>

**B.** It cannot be fixed by hand. → [Advanced theory](advanced.en.md)

</details>

## 10. 🔴 There is a `NullReferenceException` in a rule. What about the build?

- A) it fails
- B) it passes with `AD0001`, the rule is turned off
- C) it passes silently
- D) it repeats the call

<details>
<summary>Answer</summary>

**B.** That is why `AD0001` is made an error in CI. → [Expert theory](expert.en.md)

</details>

## 11. 🔴 What is dangerous about the field `private SemanticModel? model;`?

<details>
<summary>Answer</summary>

A race between threads, data of another file and holding the whole compilation in memory. → [Expert theory](expert.en.md)

</details>

## 12. 🔴 A rule on `SymbolKind.Method` does not see `async void` in a local function. Why?

<details>
<summary>Answer</summary>

A symbol action is called for members of types. Local functions need the `LocalFunction` operation. → [Expert theory](expert.en.md)

</details>
