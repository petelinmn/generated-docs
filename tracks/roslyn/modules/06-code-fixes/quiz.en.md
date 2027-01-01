---
title: "Quiz: 06 · Code fixes"
lang: en
track: roslyn
kind: module
doc: quiz
slug: 06-code-fixes
part: 2
tags: [roslyn, code-fix, refactoring, workspaces, csharp]
versions: ".NET 11, Microsoft.CodeAnalysis.CSharp.Workspaces 5.13"
status: draft
updated: 2027-01-01
---

# Quiz: 06 · Code fixes

🌐 [Русский](quiz.ru.md) · **English**

> Answer yourself first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What connects a fix with a rule?

- A) the class name
- B) the id of the diagnostic in `FixableDiagnosticIds`
- C) the same assembly
- D) `.editorconfig`

<details>
<summary>Answer</summary>

**B.** That is why a compiler diagnostic can be fixed too. → [Basic theory](basics.en.md)

</details>

## 2. 🟢 What does a fix return?

- A) the text of a difference
- B) a new `Document`
- C) nothing, it writes a file
- D) a `Diagnostic`

<details>
<summary>Answer</summary>

**B.** The editor changes the file. → [Basic theory](basics.en.md)

</details>

## 3. 🟢 When does the function inside `CodeAction.Create` run?

- A) when a file is opened
- B) when the light bulb appears
- C) when the user chose the action or looks at the difference
- D) at build time

<details>
<summary>Answer</summary>

**C.** → [Basic theory](basics.en.md)

</details>

## 4. 🟢 What are a full type name and `Simplifier.Annotation` for?

<details>
<summary>Answer</summary>

The code compiles with any `using`s, and what is superfluous is shortened if possible. → [Basic theory](basics.en.md)

</details>

## 5. 🟢 Which rule does not need a fix?

- A) "replace `Count() == 0` with `Any()`"
- B) "the class does too much"
- C) "add `sealed`"
- D) "remove the unused variable"

<details>
<summary>Answer</summary>

**B.** A human decides how to split a class. → [Basic theory](basics.en.md)

</details>

## 6. 🟡 After a fix the indents of the new statement are off. What to add?

- A) `NormalizeWhitespace` on the file
- B) `Formatter.Annotation` on the new node
- C) spaces in the string
- D) `Simplifier`

<details>
<summary>Answer</summary>

**B.** A rewrites the whole file, D shortens names. → [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 "Fix all" lost a part of the edits in one line. Why?

<details>
<summary>Answer</summary>

`BatchFixer` merges independent edits, and overlapping ones cannot be merged. Your own `FixAllProvider` that edits a document in one pass is needed. → [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What is `DocumentEditor` convenient for?

- A) it compiles faster
- B) it collects edits by the original nodes and applies them at once
- C) it writes to disk
- D) it looks for errors

<details>
<summary>Answer</summary>

**B.** → [Advanced theory](advanced.en.md)

</details>

## 9. 🟡 Two options of a fix have the same `equivalenceKey`. What does it threaten?

- A) nothing
- B) "fix all" does not tell them apart
- C) it does not compile
- D) the light bulb disappears

<details>
<summary>Answer</summary>

**B.** → [Advanced theory](advanced.en.md)

</details>

## 10. 🔴 Which call updates the name of a method in all files, including `nameof`?

- A) `ReplaceNodes`
- B) `editor.SetName`
- C) `Renamer.RenameSymbolAsync`
- D) a text replacement

<details>
<summary>Answer</summary>

**C.** It looks for mentions of the symbol over the whole solution. → [Expert theory](expert.en.md)

</details>

## 11. 🔴 A fix removes `int id = Next();` because `id` is not read. What is the mistake?

<details>
<summary>Answer</summary>

The call `Next()` with a possible side effect is lost. `Next();` is left, or only literals are fixed. → [Advanced theory](advanced.en.md)

</details>

## 12. 🔴 A rule is in the same assembly as a fix, and `dotnet build` prints `CS8032`. What is the reason?

<details>
<summary>Answer</summary>

The assembly refers to Workspaces, which the command-line compiler does not have. Fixes are moved out separately. → [Expert theory](expert.en.md)

</details>
