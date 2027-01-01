---
title: "12 · Tools over a solution: expert"
lang: en
track: roslyn
kind: module
doc: expert
slug: 12-tooling
part: 3
tags: [roslyn, msbuild, workspaces, refactoring, tooling]
versions: ".NET 11, Microsoft.CodeAnalysis.Workspaces.MSBuild 5.13"
status: draft
updated: 2027-01-01
---

# 12 · Tools over a solution: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced theory](advanced.en.md) · **Time:** ~40 min

## How MSBuildWorkspace works

1. A separate process (`BuildHost`) finds the SDK, taking `global.json` into account, and loads its MSBuild. Before Roslyn 4.9 MSBuild was loaded into the tool itself, and `Microsoft.Build.Locator` was required.
2. For every project a **design-time build** is performed: MSBuild targets run up to the call of the compiler but without it. The result is the command-line arguments of the compiler.
3. `ProjectInfo`s are built from the arguments: documents, references, options, analyzers.
4. References between projects turn into `ProjectReference`s; the compilations themselves are created at the first request.

Consequences: loading a big solution takes minutes; custom targets in a `.csproj` are executed, that is, **opening someone else's solution runs someone else's code**.

## Multi-targeting

A project with `<TargetFrameworks>net11.0;netstandard2.0</TargetFrameworks>` is loaded as **two** `Project`s with the same path and the names `Shop(net11.0)`, `Shop(netstandard2.0)`. One file is two documents.

- Both have to be analysed: they have different code under `#if`.
- The same edit is made in all linked documents: `document.GetLinkedDocumentIds()`.
- An inactive `#if` branch is trivia: there are no nodes in it, and an edit misses it.

## Size and speed

- Go through projects one by one: `solution.GetProjectDependencyGraph().GetTopologicallySortedProjects()`.
- Do not keep the `Compilation` and `SemanticModel` of all projects: accumulate data, as in [module 09](../09-performance/overview.en.md).
- Files of one project can be analysed in parallel: snapshots are immutable.
- `solution.WithDocumentSyntaxRoot` in a loop over thousands of files is cheap, and `GetCompilationAsync` after each is not: check at the end.

## Reference: the solution API

| Member | Purpose |
|---|---|
| `OpenSolutionAsync`, `OpenProjectAsync` | load |
| `solution.GetDocument(id)` | a document of the current snapshot |
| `WithDocumentText`, `WithDocumentSyntaxRoot` | a new snapshot |
| `AddDocument`, `RemoveDocument` | add, remove a file |
| `GetChanges(old)` | what has changed |
| `TryApplyChanges` | write |
| `GetProjectDependencyGraph` | the order of projects |
| `project.AnalyzerReferences` | the rules of a project |
| `document.GetTextChangesAsync(old)` | the difference in text |
| `GetSourceGeneratedDocumentsAsync` | files of generators, read-only |

## Running rules over a solution

The analyzers of a project are already loaded into `AnalyzerReferences`. Rules are run through `compilation.WithAnalyzers(...)`, and fixes through a `FixAllContext`. That is what `dotnet format` does. A run of your own is needed when there are special conditions: for example to edit only files from a list.

## Gotchas

- **Roslyn versions:** all `Microsoft.CodeAnalysis.*` packages in a tool have one version. New syntax of a project requires a new version.
- **`TryApplyChanges` and `.csproj`:** documents and simple references are supported; edit complex things as XML.
- **Global `using`s** lie in `obj/…/GlobalUsings.g.cs`: without a `restore` and a build the types from them are unknown.
- **Razor, XAML:** references from markup are visible only through the created code, renaming does not change them.
- **The case of a path and symbolic links** may give one file twice.

## Interview questions

<details>
<summary>How does `MSBuildWorkspace` differ from `AdhocWorkspace`?</summary>

The first loads real projects through MSBuild and writes to disk, the second lives in memory.

</details>

<details>
<summary>Why have the files not changed after `RenameSymbolAsync`?</summary>

A new snapshot was returned. Writing is `workspace.TryApplyChanges(solution)`.

</details>

<details>
<summary>A project opened, but few references are found. Why?</summary>

The load is incomplete: look at `Workspace.Diagnostics` and compile errors.

</details>

<details>
<summary>What is a design-time build?</summary>

Running MSBuild targets without compiling to learn the files, references and options.

</details>

<details>
<summary>Is it dangerous to open someone else's solution?</summary>

Yes: MSBuild targets, analyzers and generators run code.

</details>

<details>
<summary>Why is one violation visible twice?</summary>

A project with two target frameworks is loaded as two projects.

</details>

<details>
<summary>Can a method without references be removed?</summary>

Only if it is not public and is not called by reflection, markup, tests or another solution.

</details>

<details>
<summary>How to keep `git blame` after a bulk edit?</summary>

A separate commit and `.git-blame-ignore-revs`.

</details>

<details>
<summary>When a tool and when an analyzer?</summary>

A tool is for one time and a whole solution; an analyzer is for a violation not to come back.

</details>

<details>
<summary>Why is a `restore` needed before loading?</summary>

The list of packages and global `using`s are created by restoring and building.

</details>

## Code review checklist

- Load failures stop the tool.
- There is a preview mode, writing happens on an explicit key.
- The current `Solution` is used.
- Linked documents and `#if` are taken into account.
- The number of compile errors before and after is compared.
- A mechanical edit is separated from a meaningful one.

## Related materials

- [04 · Rewriting code](../04-rewriting-code/overview.en.md)
- [06 · Code fixes](../06-code-fixes/overview.en.md)
- [CI/CD](../../../cicd/overview.en.md)

## Sources

- [Work with a workspace](https://learn.microsoft.com/dotnet/csharp/roslyn-sdk/work-with-workspace)
- [Solution](https://learn.microsoft.com/dotnet/api/microsoft.codeanalysis.solution)
- [Design-time builds](https://github.com/dotnet/project-system/blob/main/docs/design-time-builds.md)
