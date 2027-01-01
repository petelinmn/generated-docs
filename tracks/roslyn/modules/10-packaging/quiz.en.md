---
title: "Quiz: 10 · Packaging and distribution"
lang: en
track: roslyn
kind: module
doc: quiz
slug: 10-packaging
part: 3
tags: [roslyn, nuget, packaging, editorconfig, analyzers]
versions: ".NET 11 (SDK 11.0.101), Microsoft.CodeAnalysis.CSharp 5.0"
status: draft
updated: 2027-01-01
---

# Quiz: 10 · Packaging and distribution

🌐 [Русский](quiz.ru.md) · **English**

> Answer yourself first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Into which folder of a package is a C# analyzer put?

- A) `lib/netstandard2.0`
- B) `analyzers/dotnet/cs`
- C) `build`
- D) `tools`

<details>
<summary>Answer</summary>

**B.** → [Basic theory](basics.en.md)

</details>

## 2. 🟢 Why are a rule and a fix different assemblies?

<details>
<summary>Answer</summary>

A fix needs Workspaces, and the command-line compiler does not have it. → [Basic theory](basics.en.md)

</details>

## 3. 🟢 A rule in a package is an error. How to make it a suggestion in one project?

- A) rebuild the package
- B) `.editorconfig` with `severity = suggestion`
- C) remove the package
- D) there is no way

<details>
<summary>Answer</summary>

**B.** A project setting is stronger than a package setting. → [Basic theory](basics.en.md)

</details>

## 4. 🟢 The package was rebuilt with the same version, and the behaviour is old. Why?

- A) a NuGet bug
- B) the version is already in the cache
- C) the computer has to be restarted
- D) the rule is off

<details>
<summary>Answer</summary>

**B.** Change the version or the cache folder. → [Basic theory](basics.en.md)

</details>

## 5. 🟢 How does MSBuild find a `.props` in a package?

- A) by the extension
- B) the file in `build` is named after the package
- C) by a link in the project
- D) it reads all files

<details>
<summary>Answer</summary>

**B.** → [Basic theory](basics.en.md)

</details>

## 6. 🟡 What does `CS9057` mean?

- A) there is no attribute
- B) the analyzer is built for a newer compiler
- C) a syntax error
- D) a clash of names

<details>
<summary>Answer</summary>

**B.** It did not run. → [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Which Roslyn version to give in a rule and which in tests?

<details>
<summary>Answer</summary>

In a rule the minimum supported one, in tests a new one. → [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What is `global_level = -1` for?

- A) to turn the file off
- B) to give way to project settings and avoid a conflict
- C) to speed the build up
- D) to hide warnings

<details>
<summary>Answer</summary>

**B.** → [Advanced theory](advanced.en.md)

</details>

## 9. 🟡 You added a strict rule. How to release it softly?

<details>
<summary>Answer</summary>

First a `suggestion` with an entry in the log, a higher severity in the next major version. → [Advanced theory](advanced.en.md)

</details>

## 10. 🔴 What is the folder `analyzers/dotnet/roslyn4.8/cs` for?

- A) for Visual Basic
- B) an assembly for compilers from 4.8 on
- C) a cache
- D) source code

<details>
<summary>Answer</summary>

**B.** The SDK chooses the newest suitable one. → [Expert theory](expert.en.md)

</details>

## 11. 🔴 A generator is shipped with a library of attributes in `lib`. Is `DevelopmentDependency` needed?

<details>
<summary>Answer</summary>

No: the application needs the library, and the property would exclude it. → [Expert theory](expert.en.md)

</details>

## 12. 🔴 Why is someone else's analyzer a question of security?

<details>
<summary>Answer</summary>

Its code runs during a build with the rights of the developer and CI. → [Expert theory](expert.en.md)

</details>
