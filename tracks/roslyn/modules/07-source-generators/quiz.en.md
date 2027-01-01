---
title: "Quiz: 07 · Incremental generators"
lang: en
track: roslyn
kind: module
doc: quiz
slug: 07-source-generators
part: 2
tags: [roslyn, source-generators, incremental-generators, code-generation, csharp]
versions: ".NET 11, Microsoft.CodeAnalysis.CSharp 5.13"
status: draft
updated: 2027-01-01
---

# Quiz: 07 · Incremental generators

🌐 [Русский](quiz.ru.md) · **English**

> Answer yourself first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What can a generator do with your class?

- A) rewrite a method
- B) delete a field
- C) extend a `partial` class with a new file
- D) rename it

<details>
<summary>Answer</summary>

**C.** Existing code is immutable for a generator. → [Basic theory](basics.en.md)

</details>

## 2. 🟢 When does a generator run?

- A) when the program starts
- B) during compilation, in an editor too
- C) when a package is installed
- D) once a day

<details>
<summary>Answer</summary>

**B.** → [Basic theory](basics.en.md)

</details>

## 3. 🟢 Why turn a symbol into a simple model?

<details>
<summary>Answer</summary>

A model is compared by content: if it is the same, the file is not created again. → [Basic theory](basics.en.md)

</details>

## 4. 🟢 How to see the created file on disk?

- A) it is always in `bin`
- B) `EmitCompilerGeneratedFiles`
- C) there is no way
- D) `dotnet format`

<details>
<summary>Answer</summary>

**B.** The file ends up in `obj/…/generated`. → [Basic theory](basics.en.md)

</details>

## 5. 🟢 For which task is a generator superfluous?

- A) comparison by value for a `record`
- B) mapping 40 types
- C) registration of handlers
- D) serialization for Native AOT

<details>
<summary>Answer</summary>

**A.** The language already does it. → [Basic theory](basics.en.md)

</details>

## 6. 🟡 Which source starts the work after every edit?

- A) `ForAttributeWithMetadataName` with a `record` model
- B) `CompilationProvider`
- C) `AdditionalTextsProvider`
- D) `ParseOptionsProvider`

<details>
<summary>Answer</summary>

**B.** The compilation is new after any edit. → [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 A text from a file has a quote, and the created code does not compile. What was forgotten?

<details>
<summary>Answer</summary>

`SymbolDisplay.FormatLiteral(text, quote: true)`. → [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What is `Collect` for?

- A) to free memory
- B) to get all values as one array for a common file
- C) to sort
- D) to remove repetitions

<details>
<summary>Answer</summary>

**B.** → [Advanced theory](advanced.en.md)

</details>

## 9. 🟡 How to tell the user about a mistake in an attribute?

- A) throw an exception
- B) `ReportDiagnostic` or a separate analyzer
- C) write to the console
- D) create an empty file

<details>
<summary>Answer</summary>

**B.** An exception turns the whole generator off. → [Advanced theory](advanced.en.md)

</details>

## 10. 🔴 After an edit of a generator there are dozens of "type not found" errors. What to look for first?

<details>
<summary>Answer</summary>

The warning `CS8785`: the generator failed and created nothing. → [Expert theory](expert.en.md)

</details>

## 11. 🔴 An enum has `New = 1, Created = 1`. What happens to a `switch` by names?

- A) both arms work
- B) a compile error: the second is unreachable
- C) a warning
- D) nothing

<details>
<summary>Answer</summary>

**B.** The names denote one value. → [Expert theory](expert.en.md)

</details>

## 12. 🔴 Your generator creates a class with `[JsonSerializable]`. Will the `System.Text.Json` generator work?

<details>
<summary>Answer</summary>

No: generators receive the source code without each other's results. → [Expert theory](expert.en.md)

</details>
