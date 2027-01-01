---
title: "04 · Rewriting code"
lang: en
track: roslyn
kind: module
doc: overview
slug: 04-rewriting-code
part: 1
levels: [1, 2, 3, 4]
tags: [roslyn, syntax-rewriter, syntax-factory, refactoring, csharp]
versions: ".NET 11, Microsoft.CodeAnalysis.CSharp 5.13"
status: draft
updated: 2027-01-01
---

# 04 · Rewriting code

🌐 [Русский](overview.ru.md) · **English**

> A tree cannot be corrected, but a new one with a replaced part can be obtained. The rest of the text stays untouched down to a space.

## In brief

The module is about changing code with a program: replacing, adding and removing nodes without spoiling comments and indents.

## Key ideas

- Every edit returns a new root; the old one is intact.
- `ReplaceNode` is for one place, `ReplaceNodes` for many at once, `CSharpSyntaxRewriter` for rules by kinds of nodes.
- It is easier to get a new node by parsing a text than to assemble it through `SyntaxFactory`.
- Spaces and comments are carried over by you: `WithTriviaFrom`.
- After an edit the nodes and the semantic model of the old tree do not fit the new one.

## Minimal example

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

var root = CSharpSyntaxTree.ParseText("double price = 5;").GetRoot();
var type = root.DescendantNodes().OfType<PredefinedTypeSyntax>().Single();
var changed = root.ReplaceNode(type, SyntaxFactory.ParseTypeName("decimal").WithTriviaFrom(type));
Console.WriteLine(changed.ToFullString());
```

```text
decimal price = 5;
```

## When to use it and when not

| Task | With what |
|---|---|
| replace a call with types taken into account | an edit of the tree |
| rename one method now | a command of the IDE |
| create a new file | a string or a generator |
| align the code | `dotnet format` |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | replacing nodes, `CSharpSyntaxRewriter`, keeping the layout |
| [2. Advanced](advanced.en.md) | creating nodes, several edits in a row, deletion |
| [3. Expert](expert.en.md) | annotations, a stale model, reference, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn roslyn 04-rewriting-code level 5` |
| 6. Tests | not created yet — `/learn roslyn 04-rewriting-code level 6` |

## Related materials

- [02 · Syntax trees](../02-syntax-trees/overview.en.md)
- [03 · The semantic model](../03-semantic-model/overview.en.md)
