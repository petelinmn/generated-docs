---
title: "Quiz: 08 · Testing"
lang: en
track: roslyn
kind: module
doc: quiz
slug: 08-testing
part: 2
tags: [roslyn, testing, analyzers, source-generators, snapshot-testing, xunit]
versions: ".NET 11, Microsoft.CodeAnalysis.Testing 1.1.4, xUnit v3 4.0"
status: draft
updated: 2027-01-01
---

# Quiz: 08 · Testing

🌐 [Русский](quiz.ru.md) · **English**

> Answer yourself first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does `[|DateTime.Now|]` in a sample mean?

- A) the cursor
- B) a diagnostic is expected here
- C) skip this code
- D) an array

<details>
<summary>Answer</summary>

**B.** The brackets are removed before compilation. → [Basic theory](basics.en.md)

</details>

## 2. 🟢 In a sample without markup the rule found a violation. What is the result?

- A) the test passed
- B) the test failed: the diagnostic is extra
- C) a warning
- D) the test is skipped

<details>
<summary>Answer</summary>

**B.** → [Basic theory](basics.en.md)

</details>

## 3. 🟢 Which sample for `SHOP002` is the most important to add to the ordinary one?

- A) one more `DateTime.Now`
- B) another type's property `Now`
- C) an empty file
- D) a big class

<details>
<summary>Answer</summary>

**B.** It tells a check of a symbol from a text search. → [Basic theory](basics.en.md)

</details>

## 4. 🟢 What does a test of a fix check?

<details>
<summary>Answer</summary>

The diagnostic in the original text, the text after the edit, the edit of all places at once and that the rule is silent afterwards. → [Basic theory](basics.en.md)

</details>

## 5. 🟢 Why give the version of `Microsoft.CodeAnalysis.CSharp.Workspaces`?

- A) for speed
- B) otherwise an old compiler without new syntax comes
- C) there is no xUnit without it
- D) NuGet demands it

<details>
<summary>Answer</summary>

**B.** → [Basic theory](basics.en.md)

</details>

## 6. 🟡 How to check a name inside a message?

- A) `[|…|]`
- B) `{|#0:…|}` and `WithLocation(0).WithArguments("order")`
- C) with a regular expression
- D) there is no way

<details>
<summary>Answer</summary>

**B.** → [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 The snapshot is green, but a project with the generator does not build. What is missing?

<details>
<summary>Answer</summary>

A test that compiles the result: a snapshot checks only that the text has not changed. → [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 Which snapshot file is not kept in the repository?

- A) `*.verified.*`
- B) `*.received.*`
- C) both
- D) both are kept

<details>
<summary>Answer</summary>

**B.** It is a received text that has not been accepted yet. → [Advanced theory](advanced.en.md)

</details>

## 9. 🟡 Where to set `.editorconfig` in a test?

- A) on disk next to the test
- B) `TestState.AnalyzerConfigFiles`
- C) `ExpectedDiagnostics`
- D) `FixedCode`

<details>
<summary>Answer</summary>

**B.** → [Advanced theory](advanced.en.md)

</details>

## 10. 🔴 After an unrelated edit the model step is `Modified`. What does it say?

<details>
<summary>Answer</summary>

The model does not equal the former one: there is a node, a symbol or an array in it. The cache does not work. → [Expert theory](expert.en.md)

</details>

## 11. 🔴 Which reasons of a step are acceptable after an unrelated edit?

- A) `New`, `Modified`
- B) `Cached`, `Unchanged`
- C) only `New`
- D) `Removed`

<details>
<summary>Answer</summary>

**B.** → [Expert theory](expert.en.md)

</details>

## 12. 🔴 Tests pass for everyone except a closed CI without the internet. Why?

<details>
<summary>Answer</summary>

`ReferenceAssemblies` are downloaded as NuGet packages; they have to be put into the cache. → [Expert theory](expert.en.md)

</details>
