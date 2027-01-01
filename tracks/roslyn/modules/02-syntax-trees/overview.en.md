---
title: "02 · Syntax trees"
lang: en
track: roslyn
kind: module
doc: overview
slug: 02-syntax-trees
part: 1
levels: [1, 2, 3, 4]
tags: [roslyn, syntax-tree, ast, csharp, trivia]
versions: ".NET 11, Microsoft.CodeAnalysis.CSharp 5.13"
status: draft
updated: 2027-01-01
---

# 02 · Syntax trees

🌐 [Русский](overview.ru.md) · **English**

> A tree keeps the whole file down to the last space: it is searched, it gives the place of an error, and new code is assembled from it.

## In brief

The module is about what a C# syntax tree consists of and how to find the needed places in it: calls, methods, empty `catch` blocks, comments.

## Key ideas

- A node is a construct of the language, a token is a word or a sign, trivia is spaces and comments.
- The tree is complete: the source text is restored from it without losses.
- `DescendantNodes().OfType<…>()` is the main way of searching.
- Code with errors is parsed too: what is missing is marked `IsMissing`.
- The tree knows how it is written but not what it means: types are in the semantic model.

## Minimal example

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

var root = CSharpSyntaxTree.ParseText("class Cart { int count; int Total() => 5; }").GetCompilationUnitRoot();
foreach (var method in root.DescendantNodes().OfType<MethodDeclarationSyntax>())
    Console.WriteLine(method.Identifier);
```

```text
Total
```

## When to use it and when not

| Question | Is the tree enough |
|---|---|
| is there an empty `catch` | yes |
| how many parameters a method has | yes |
| what type a `var` variable has | no |
| is it that very `DateTime` | no |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | nodes, tokens, trivia, finding the right place |
| [2. Advanced](advanced.en.md) | a walker, code with errors, patterns |
| [3. Expert](expert.en.md) | red and green nodes, incremental parsing, reference, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn roslyn 02-syntax-trees level 5` |
| 6. Tests | not created yet — `/learn roslyn 02-syntax-trees level 6` |

## Related materials

- [01 · The compiler as a library](../01-compiler-pipeline/overview.en.md)
- [Compilers](../../../compilers/overview.en.md)
