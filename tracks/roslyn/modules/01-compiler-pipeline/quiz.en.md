---
title: "Quiz: 01 · The compiler as a library"
lang: en
track: roslyn
kind: module
doc: quiz
slug: 01-compiler-pipeline
part: 1
tags: [roslyn, compiler, compilation, diagnostics, csharp]
versions: ".NET 11, Microsoft.CodeAnalysis.CSharp 5.13"
status: draft
updated: 2027-01-01
---

# Quiz: 01 · The compiler as a library

🌐 [Русский](quiz.ru.md) · **English**

> Answer yourself first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Which stage finds a missing semicolon?

- A) parsing
- B) binding
- C) emit
- D) running the program

<details>
<summary>Answer</summary>

**A.** This is grammar, knowing the types is not needed. It does not come to the other stages. → [Basic theory](basics.en.md)

</details>

## 2. 🟢 `int count = "two";` What does `tree.GetDiagnostics()` return?

- A) `CS0029`
- B) nothing
- C) an exception
- D) a warning

<details>
<summary>Answer</summary>

**B.** The grammar is observed, and the tree does not check types. The compilation gives `CS0029`. → [Basic theory](basics.en.md)

</details>

## 3. 🟢 Why does a `Compilation` need references to assemblies?

- A) for speed
- B) types are described there, even `int`
- C) to run the program
- D) for formatting

<details>
<summary>Answer</summary>

**B.** Without them `CS0518` appears. → [Basic theory](basics.en.md)

</details>

## 4. 🟢 What to check before loading an assembly from a stream?

- A) the file size
- B) `result.Success`
- C) the .NET version
- D) the class name

<details>
<summary>Answer</summary>

**B.** With a build error the stream is empty. → [Basic theory](basics.en.md)

</details>

## 5. 🟢 Which task does not need Roslyn?

- A) forbid `double` for prices
- B) find files with the word `TODO`
- C) replace one of the overloaded methods
- D) create a DTO by an attribute

<details>
<summary>Answer</summary>

**B.** A text search is enough. The rest need types. → [Basic theory](basics.en.md)

</details>

## 6. 🟡 `compilation.AddSyntaxTrees(tree);` — and the file is not seen. Why?

<details>
<summary>Answer</summary>

The method returned a new compilation, and the previous one did not change. It has to be `compilation = compilation.AddSyntaxTrees(tree)`. → [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Where are the symbols for `#if` set?

- A) `CSharpCompilationOptions`
- B) `CSharpParseOptions`
- C) `EmitOptions`
- D) in the references

<details>
<summary>Answer</summary>

**B.** The parsing of the text itself depends on them. → [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 A tool shows `CS8632` where `dotnet build` is silent. What is the reason?

- A) an old SDK
- B) the `null` check is not on in the compilation options
- C) there are no references
- D) a bug in Roslyn

<details>
<summary>Answer</summary>

**B.** The options of the project were not carried over: `nullableContextOptions` is off by default. → [Advanced theory](advanced.en.md)

</details>

## 9. 🟡 Why does a test compare the `Id` of a diagnostic and not the text?

<details>
<summary>Answer</summary>

The text depends on the system language and the package version, the `Id` is constant. → [Advanced theory](advanced.en.md)

</details>

## 10. 🔴 Two compilations of one text gave different bytes. What to turn on?

- A) `metadataOnly`
- B) `deterministic`
- C) `Release`
- D) `checked`

<details>
<summary>Answer</summary>

**B.** Otherwise a random identifier and the time get into the file. → [Expert theory](expert.en.md)

</details>

## 11. 🔴 Where does the class `<Prices>d__0` in the assembly come from?

<details>
<summary>Answer</summary>

It is the state machine into which the lowering stage turned the method with `yield return`. → [Expert theory](expert.en.md)

</details>

## 12. 🔴 A service compiles rules for hours and its memory grows. What to check?

<details>
<summary>Answer</summary>

Where the assemblies are loaded: the default context does not unload them, an `AssemblyLoadContext` with `isCollectible: true` and `Unload()` is needed. Also whether references are created anew for every compilation. → [Expert theory](expert.en.md)

</details>
