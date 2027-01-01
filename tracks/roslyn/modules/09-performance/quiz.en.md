---
title: "Quiz: 09 · Performance"
lang: en
track: roslyn
kind: module
doc: quiz
slug: 09-performance
part: 3
tags: [roslyn, performance, incremental-generators, caching, analyzers]
versions: ".NET 11, Microsoft.CodeAnalysis.CSharp 5.13"
status: draft
updated: 2027-01-01
---

# Quiz: 09 · Performance

🌐 [Русский](quiz.ru.md) · **English**

> Answer yourself first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 When does a generator run in an editor?

- A) once a day
- B) on edits of code
- C) only on a build
- D) when the program starts

<details>
<summary>Answer</summary>

**B.** That is why the price of a repeated run matters. → [Basic theory](basics.en.md)

</details>

## 2. 🟢 Which model allows work to be skipped?

- A) `ClassDeclarationSyntax`
- B) `INamedTypeSymbol`
- C) a `record` of strings
- D) `Compilation`

<details>
<summary>Answer</summary>

**C.** It equals the former one by content. → [Basic theory](basics.en.md)

</details>

## 3. 🟢 `record Model(ImmutableArray<string> Names)` is created twice from the same names. Are the values equal?

<details>
<summary>Answer</summary>

No: the array is compared by reference. → [Basic theory](basics.en.md)

</details>

## 4. 🟢 Where to start if the build became slower after rules were connected?

- A) rewrite the rules
- B) look at `ReportAnalyzer`
- C) turn everything off
- D) buy a processor

<details>
<summary>Answer</summary>

**B.** → [Basic theory](basics.en.md)

</details>

## 5. 🟢 A generator is subscribed to `CompilationProvider`. What is the trouble?

<details>
<summary>Answer</summary>

The compilation is new after every edit, and all files are written again. → [Basic theory](basics.en.md)

</details>

## 6. 🟡 For which nodes is `transform` repeated after an edit of one file?

- A) only from this file
- B) for all selected ones
- C) for none
- D) for all nodes of the program

<details>
<summary>Answer</summary>

**B.** The meaning might have changed because of another file. → [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Which check has to be first?

- A) `GetSymbolInfo`
- B) `ToDisplayString()`
- C) the method name in the node
- D) `GetTypeByMetadataName`

<details>
<summary>Answer</summary>

**C.** It is the cheapest and drops almost everything. → [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 The assembly name is needed. How to take it without breaking the cache?

<details>
<summary>Answer</summary>

`CompilationProvider.Select((compilation, _) => compilation.AssemblyName)`: the string equals the former one, and the work stops there. → [Advanced theory](advanced.en.md)

</details>

## 9. 🟡 Why is a `Location` not put into a model of code?

- A) it is big
- B) it changes when lines shift and holds the tree
- C) it is not serializable
- D) the compiler forbids it

<details>
<summary>Answer</summary>

**B.** → [Advanced theory](advanced.en.md)

</details>

## 10. 🔴 Symbols are kept in a static dictionary. What happens in an editor?

<details>
<summary>Answer</summary>

Memory grows: every entry holds its own compilation until the editor is closed. → [Expert theory](expert.en.md)

</details>

## 11. 🔴 What to measure in a benchmark of an incremental generator?

- A) the first run
- B) a repeated run after an edit
- C) `Initialize`
- D) the size of the assembly

<details>
<summary>Answer</summary>

**B.** That is the one that happens while typing. → [Expert theory](expert.en.md)

</details>

## 12. 🔴 `driver.RunGenerators(compilation);` is called in a loop without an assignment. What is wrong?

<details>
<summary>Answer</summary>

A driver is immutable: the new one, with the cache, is lost. Every pass starts from the former state. → [Expert theory](expert.en.md)

</details>
