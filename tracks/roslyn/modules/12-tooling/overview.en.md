---
title: "12 · Tools over a solution"
lang: en
track: roslyn
kind: module
doc: overview
slug: 12-tooling
part: 3
levels: [1, 2, 3, 4]
tags: [roslyn, msbuild, workspaces, refactoring, tooling]
versions: ".NET 11, Microsoft.CodeAnalysis.Workspaces.MSBuild 5.13"
status: draft
updated: 2027-01-01
---

# 12 · Tools over a solution

🌐 [Русский](overview.ru.md) · **English**

> A whole solution is data too: a program can open it, ask "who calls this?" and change a hundred files in one pass.

## In brief

The module is about `MSBuildWorkspace`: loading real projects, finding references, renaming and a bulk edit with a check of the result.

## Key ideas

- `MSBuildWorkspace` reads `.slnx`, `.sln` and `.csproj` with real packages and references.
- A `Solution` is immutable; changes get to disk only through `TryApplyChanges`.
- `SymbolFinder` searches by meaning in all projects.
- Load failures do not throw exceptions: they have to be read.
- A safe edit: show the difference, check the compilation, then write.

## Minimal example

A solution in memory; it differs from a real one only by the opening line.

```csharp
#:package Microsoft.CodeAnalysis.CSharp.Workspaces@5.13.0
#:property PublishAot=false
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.FindSymbols;

using var workspace = new AdhocWorkspace();
Project shop = workspace.AddProject("Shop", LanguageNames.CSharp)
    .AddMetadataReference(MetadataReference.CreateFromFile(typeof(object).Assembly.Location))
    .AddDocument("Order.cs", "class Order { public void Pay() { } }").Project
    .AddDocument("Page.cs", "class Page { void Buy(Order order) => order.Pay(); }").Project;

ISymbol pay = (await shop.GetCompilationAsync())!.GetTypeByMetadataName("Order")!.GetMembers("Pay").Single();
foreach (var reference in await SymbolFinder.FindReferencesAsync(pay, shop.Solution))
    foreach (var place in reference.Locations)
        Console.WriteLine($"{place.Document.Name} {place.Location.GetLineSpan().StartLinePosition}");
```

```text
Page.cs 0,44
```

## When to use it and when not

| Situation | Solution |
|---|---|
| a one-off edit of hundreds of files | a tool of your own |
| a report: dependencies, unused code | a tool of your own |
| a rule needed constantly | an analyzer with a fix |
| an edit in three places | an editor |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | open a solution, find references, rename with a preview |
| [2. Advanced](advanced.en.md) | a bulk edit with a compilation check, load failures |
| [3. Expert](expert.en.md) | how Workspace works, multi-targeting, reference, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn roslyn 12-tooling level 5` |
| 6. Tests | not created yet — `/learn roslyn 12-tooling level 6` |

## Related materials

- [04 · Rewriting code](../04-rewriting-code/overview.en.md)
- [06 · Code fixes](../06-code-fixes/overview.en.md)
- [CI/CD](../../../cicd/overview.en.md)
