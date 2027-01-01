---
title: "03 · The semantic model"
lang: en
track: roslyn
kind: module
doc: overview
slug: 03-semantic-model
part: 1
levels: [1, 2, 3, 4]
tags: [roslyn, semantic-model, symbols, csharp, data-flow]
versions: ".NET 11, Microsoft.CodeAnalysis.CSharp 5.13"
status: draft
updated: 2027-01-01
---

# 03 · The semantic model

🌐 [Русский](overview.ru.md) · **English**

> The tree knows how it is written. The semantic model knows what it means: whose method it is and what type an expression has.

## In brief

The module is about questions to the compiler: what a name denotes, what type an expression has, who the ancestor of a class is, where data flows.

## Key ideas

- A `SemanticModel` answers questions about the nodes of one tree within a `Compilation`.
- A symbol (`ISymbol`) is the type, method or variable itself and not a place in the text.
- A use is `GetSymbolInfo`, a declaration is `GetDeclaredSymbol`, the type of an expression is `GetTypeInfo`.
- Symbols are compared through `SymbolEqualityComparer` and not by name.
- `IOperation` shows the meaning in the same way for different notations.

## Minimal example

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

var tree = CSharpSyntaxTree.ParseText("class Cart { void M() { var total = 5 * 2m; } }");
var references = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
    .Split(Path.PathSeparator).Select(path => MetadataReference.CreateFromFile(path));
SemanticModel model = CSharpCompilation.Create("Shop", [tree], references).GetSemanticModel(tree);
var expression = tree.GetRoot().DescendantNodes().OfType<BinaryExpressionSyntax>().Single();
Console.WriteLine(model.GetTypeInfo(expression).Type);
```

```text
decimal
```

## When to use it and when not

| Question | What answers it |
|---|---|
| is `Now` the `System.DateTime.Now`? | `GetSymbolInfo` |
| what type is behind `var`? | `GetTypeInfo` |
| is the `catch` empty? | the tree is enough |
| what value will a variable have? | nothing: it is known only at run time |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | symbols, types, name binding, the rule about `DateTime.Now` |
| [2. Advanced](advanced.en.md) | conversions, data flow, `IOperation`, the `null` check |
| [3. Expert](expert.en.md) | failed binding, generics, a reference of symbols, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn roslyn 03-semantic-model level 5` |
| 6. Tests | not created yet — `/learn roslyn 03-semantic-model level 6` |

## Related materials

- [01 · The compiler as a library](../01-compiler-pipeline/overview.en.md)
- [02 · Syntax trees](../02-syntax-trees/overview.en.md)
- [C#: reflection and source generators](../../../csharp/modules/20-reflection-and-source-generators/overview.en.md)
