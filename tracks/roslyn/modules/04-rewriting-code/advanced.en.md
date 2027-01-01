---
title: "04 · Rewriting code: advanced"
lang: en
track: roslyn
kind: module
doc: advanced
slug: 04-rewriting-code
part: 1
tags: [roslyn, syntax-rewriter, syntax-factory, refactoring, csharp]
versions: ".NET 11, Microsoft.CodeAnalysis.CSharp 5.13"
status: draft
updated: 2027-01-01
---

# 04 · Rewriting code: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basic theory](basics.en.md) · **Time:** ~45 min

## Assemble or parse

The same node in two ways:

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using static Microsoft.CodeAnalysis.CSharp.SyntaxFactory;

var byHand = PropertyDeclaration(PredefinedType(Token(SyntaxKind.DecimalKeyword)), Identifier("Price"))
    .AddModifiers(Token(SyntaxKind.PublicKeyword))
    .AddAccessorListAccessors(
        AccessorDeclaration(SyntaxKind.GetAccessorDeclaration).WithSemicolonToken(Token(SyntaxKind.SemicolonToken)));
var parsed = ParseMemberDeclaration("public decimal Price { get; }")!;

Console.WriteLine(byHand.ToFullString());
Console.WriteLine(byHand.NormalizeWhitespace().ToFullString());
Console.WriteLine(AreEquivalent(byHand, parsed));
```

```text
publicdecimalPrice{get;}
public decimal Price { get; }
True
```

- `SyntaxFactory` assembles a node from parts. There are no spaces between tokens: `publicdecimalPrice{get;}` will not parse in a file.
- `NormalizeWhitespace()` puts standard spaces.
- `ParseMemberDeclaration` is shorter, the spaces are as in the text. By structure the nodes are equal.

| | `SyntaxFactory` | `Parse…` |
|---|---|---|
| Readability | hard | like code |
| Parts are ready nodes | inserted directly | through a text |
| A typo | does not compile | a node with an error: check `ContainsDiagnostics` |
| Speed | higher | lower |

The assembling code is not written from memory: the RoslynQuoter site shows the `SyntaxFactory` calls for any fragment.

`NormalizeWhitespace()` is applied to new nodes only. Called for the whole file, it rewrites someone else's layout.

## Several edits in a row

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

SyntaxNode root = CSharpSyntaxTree.ParseText("class A { } class B { } class C { }").GetRoot();
var types = root.DescendantNodes().OfType<ClassDeclarationSyntax>().ToArray();

SyntaxNode wrong = root;
foreach (var type in types)
    wrong = wrong.ReplaceNode(type, type.WithIdentifier(SyntaxFactory.Identifier($"Shop{type.Identifier.Text} ")));
Console.WriteLine($"old nodes:  {wrong}");

SyntaxNode tracked = root.TrackNodes(types);
foreach (var type in types)
{
    var current = tracked.GetCurrentNode(type)!;
    tracked = tracked.ReplaceNode(current, current.WithIdentifier(SyntaxFactory.Identifier($"Shop{type.Identifier.Text} ")));
}
Console.WriteLine($"TrackNodes: {tracked}");
```

```text
old nodes:  class ShopA { } class B { } class C { }
TrackNodes: class ShopA { } class ShopB { } class ShopC { }
```

In the first variant only class `A` is changed: after the first edit `B` and `C` of the old tree are not found in the new one. `ReplaceNode` does not report it, it simply does nothing.

Solutions in the order of simplicity:

1. `ReplaceNodes` if all edits are of one kind.
2. Edits from the end of the file to its beginning, only for work with text and positions.
3. `TrackNodes` and `GetCurrentNode` if the edits depend on each other.
4. `SyntaxEditor` from the Workspaces package records edits and applies them at once.

## Deletion

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

string source = """
    class Cart
    {
        int count;

        // old discount
        int discount;
    }
    """;
SyntaxNode root = CSharpSyntaxTree.ParseText(source).GetRoot();
var field = root.DescendantNodes().OfType<FieldDeclarationSyntax>().Last();
foreach (var options in new[] { SyntaxRemoveOptions.KeepNoTrivia, SyntaxRemoveOptions.KeepExteriorTrivia })
    Console.WriteLine($"--- {options}\n{root.RemoveNode(field, options)}");
```

```text
--- KeepNoTrivia
class Cart
{
    int count;
}
--- KeepExteriorTrivia
class Cart
{
    int count;

    // old discount

}
```

- `KeepNoTrivia` deletes a member together with the comment above it, which is usually what is needed.
- `KeepExteriorTrivia` leaves comments and empty lines.
- `KeepUnbalancedDirectives` does not let a pair of `#if` and `#endif` be torn apart.

In a `CSharpSyntaxRewriter` deletion is `return null`. Where a node is required (the condition of an `if`) this must not be done: the tree becomes invalid.

## An edit depends on types

A rewriter receives the model through its constructor and asks about the **old** nodes, before the call of `base.Visit…`:

```csharp
public override SyntaxNode? VisitInvocationExpression(InvocationExpressionSyntax node)
{
    ISymbol? target = model.GetSymbolInfo(node).Symbol;              // the original node
    var visited = (InvocationExpressionSyntax)base.VisitInvocationExpression(node)!;
    return SymbolEqualityComparer.Default.Equals(target, oldMethod) ? Replace(visited) : visited;
}
```

Swap the first two lines, and the model refuses to answer: the changed node is not in its tree.

## Typical mistakes

| Mistake | What it threatens | The right way |
|---|---|---|
| edits by old nodes in a loop | only the first one is made | `ReplaceNodes`, `TrackNodes` |
| `NormalizeWhitespace` on the whole file | a huge diff | new nodes only |
| a question to the model after `base.Visit…` | an exception | ask earlier |
| `Parse…` without a check | erroneous code in the file | `ContainsDiagnostics` |
| a short type name | there is no `using` | the full name and `Simplifier` |

## Related materials

- [02 · Syntax trees](../02-syntax-trees/overview.en.md)
- [03 · The semantic model](../03-semantic-model/overview.en.md)

## Sources

- [SyntaxFactory](https://learn.microsoft.com/dotnet/api/microsoft.codeanalysis.csharp.syntaxfactory)
- [SyntaxRemoveOptions](https://learn.microsoft.com/dotnet/api/microsoft.codeanalysis.syntaxremoveoptions)
- [SyntaxNodeExtensions.TrackNodes](https://learn.microsoft.com/dotnet/api/microsoft.codeanalysis.syntaxnodeextensions.tracknodes)
- [RoslynQuoter](https://github.com/KirillOsenkov/RoslynQuoter)
