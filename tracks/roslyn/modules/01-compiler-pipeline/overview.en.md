---
title: "01 · The compiler as a library"
lang: en
track: roslyn
kind: module
doc: overview
slug: 01-compiler-pipeline
part: 1
levels: [1, 2, 3, 4]
tags: [roslyn, compiler, compilation, diagnostics, csharp]
versions: ".NET 11, Microsoft.CodeAnalysis.CSharp 5.13"
status: draft
updated: 2027-01-01
---

# 01 · The compiler as a library

🌐 [Русский](overview.ru.md) · **English**

> The C# compiler is an ordinary NuGet package. Give it the text of a program and ask what is written there and what is wrong.

## In brief

The module is about how C# compilation is arranged and how to run it from your own program: get the errors, build an assembly in memory, set the compiler up.

## Key ideas

- Compilation goes in stages: parsing the text, declarations, binding names, emitting an assembly. Every stage is available separately.
- A `SyntaxTree` is a parsed file, a `Compilation` is all files together with references and options.
- An error is a `Diagnostic` object: an id, a severity, a place, a text.
- All objects are immutable: a "change" creates a new one.
- IDEs, analyzers and generators work on the same objects.

## Minimal example

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

SyntaxTree tree = CSharpSyntaxTree.ParseText("int total = 5");
foreach (Diagnostic diagnostic in tree.GetDiagnostics())
    Console.WriteLine(diagnostic);
```

```text
(1,14): error CS1002: ; expected
```

To run: save it as `app.cs` and execute `dotnet run app.cs`.

## When to use it and when not

| Task | What solves it |
|---|---|
| a rule for the code of a team | a Roslyn analyzer |
| repetitive code by an attribute | a source generator |
| change code in all files | syntax trees and `MSBuildWorkspace` |
| find a string in files | ordinary search |
| learn about types at run time | reflection |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | compilation stages, `Compilation`, diagnostics, `Emit` |
| [2. Advanced](advanced.en.md) | immutability, options, references, severity of diagnostics |
| [3. Expert](expert.en.md) | lowering, deterministic output, reference, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn roslyn 01-compiler-pipeline level 5` |
| 6. Tests | not created yet — `/learn roslyn 01-compiler-pipeline level 6` |

## Related materials

- [C#: reflection and source generators](../../../csharp/modules/20-reflection-and-source-generators/overview.en.md)
- [C#: the .NET platform](../../../csharp/modules/01-dotnet-platform/overview.en.md)
- [Compilers](../../../compilers/overview.en.md)
