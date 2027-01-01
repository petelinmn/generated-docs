---
title: "Quiz: 12 · Tools over a solution"
lang: en
track: roslyn
kind: module
doc: quiz
slug: 12-tooling
part: 3
tags: [roslyn, msbuild, workspaces, refactoring, tooling]
versions: ".NET 11, Microsoft.CodeAnalysis.Workspaces.MSBuild 5.13"
status: draft
updated: 2027-01-01
---

# Quiz: 12 · Tools over a solution

🌐 [Русский](quiz.ru.md) · **English**

> Answer yourself first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does `MSBuildWorkspace` open?

- A) only separate `.cs` files
- B) real solutions and projects
- C) NuGet packages
- D) built `.dll` files

<details>
<summary>Answer</summary>

**B.** → [Basic theory](basics.en.md)

</details>

## 2. 🟢 When do changes get to disk?

- A) right after `RenameSymbolAsync`
- B) when the program closes
- C) after `TryApplyChanges`
- D) after `GetChanges`

<details>
<summary>Answer</summary>

**C.** → [Basic theory](basics.en.md)

</details>

## 3. 🟢 What to do before running the tool?

- A) delete `obj`
- B) `dotnet restore`
- C) close the editor
- D) `dotnet publish`

<details>
<summary>Answer</summary>

**B.** Without it packages are not found. → [Basic theory](basics.en.md)

</details>

## 4. 🟢 A method has zero references. May it be removed?

<details>
<summary>Answer</summary>

Not at once: reflection, markup, tests or another solution may call it. → [Basic theory](basics.en.md)

</details>

## 5. 🟢 One renaming in a small project. What is simpler?

- A) a tool of your own
- B) an editor
- C) an analyzer
- D) a generator

<details>
<summary>Answer</summary>

**B.** → [Basic theory](basics.en.md)

</details>

## 6. 🟡 After an edit of ten files only the last one was kept. Why?

<details>
<summary>Answer</summary>

Every document was taken from the original `Solution`. The current snapshot is needed. → [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 A project opened without exceptions. Is that enough?

- A) yes
- B) no: check `Workspace.Diagnostics` and compile errors
- C) yes, if there are files
- D) no: a restart is needed

<details>
<summary>Answer</summary>

**B.** → [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 Which commit should a mechanical edit go into?

- A) together with a new feature
- B) a separate one naming the tool
- C) one per file
- D) without a commit

<details>
<summary>Answer</summary>

**B.** → [Advanced theory](advanced.en.md)

</details>

## 9. 🟡 Which method finds implementations of an interface?

- A) `FindReferencesAsync`
- B) `FindImplementationsAsync`
- C) `FindCallersAsync`
- D) `GetMembers`

<details>
<summary>Answer</summary>

**B.** → [Advanced theory](advanced.en.md)

</details>

## 10. 🔴 Why is it dangerous to open someone else's solution with a tool?

<details>
<summary>Answer</summary>

A design-time build runs MSBuild targets from the project, that is, someone else's code. → [Expert theory](expert.en.md)

</details>

## 11. 🔴 A project is built for two frameworks. How many documents does a file have?

- A) one
- B) two
- C) none
- D) it depends on the size

<details>
<summary>Answer</summary>

**B.** And the edit is needed in both. → [Expert theory](expert.en.md)

</details>

## 12. 🔴 An edit did not touch code under `#if NETSTANDARD2_0`. Why?

<details>
<summary>Answer</summary>

In the loaded project this branch is inactive and is kept as trivia, there are no nodes in it. The project for the second framework is needed. → [Expert theory](expert.en.md)

</details>
