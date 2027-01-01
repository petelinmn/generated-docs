---
title: "02 · Syntax trees: advanced"
lang: en
track: roslyn
kind: module
doc: advanced
slug: 02-syntax-trees
part: 1
tags: [roslyn, syntax-tree, ast, csharp, trivia]
versions: ".NET 11, Microsoft.CodeAnalysis.CSharp 5.13"
status: draft
updated: 2027-01-01
---

# 02 · Syntax trees: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basic theory](basics.en.md) · **Time:** ~45 min

## A walker

When there are nodes of several kinds and it is necessary to remember where you are, a walker class is more convenient. The example counts the complexity of a method: one plus every branching.

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

var root = CSharpSyntaxTree.ParseText("""
    class Cart
    {
        int Total(bool gold) { if (gold) { foreach (var x in y) { if (x > 0) return x; } } return 0; }
        int Count() => 1;
    }
    """).GetRoot();
var walker = new ComplexityWalker();
walker.Visit(root);
foreach (var (method, points) in walker.Result)
    Console.WriteLine($"{method}: {points}");

class ComplexityWalker : CSharpSyntaxWalker
{
    public Dictionary<string, int> Result { get; } = [];
    private string current = "";

    public override void VisitMethodDeclaration(MethodDeclarationSyntax node)
    {
        current = node.Identifier.Text;
        Result[current] = 1;
        base.VisitMethodDeclaration(node);
    }
    public override void VisitIfStatement(IfStatementSyntax node) { Result[current]++; base.VisitIfStatement(node); }
    public override void VisitForEachStatement(ForEachStatementSyntax node) { Result[current]++; base.VisitForEachStatement(node); }
}
```

```text
Total: 4
Count: 1
```

- Every kind of node has a `Visit…` method. Only the needed ones are overridden.
- `base.Visit…(node)` continues the way deeper. Without it the nested `if` inside `foreach` would not be counted.
- The state is kept in fields, so one walker cannot be used from several threads.

| | `DescendantNodes()` | `CSharpSyntaxWalker` |
|---|---|---|
| One kind of nodes | convenient | wordy |
| Several kinds in one pass | several passes or a `switch` | convenient |
| Skip a branch | the `descendIntoChildren` parameter | do not call `base` |
| Tokens and trivia | separate methods | `SyntaxWalkerDepth.Token`, `Trivia` |

## Code with errors

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

var root = CSharpSyntaxTree.ParseText("class Cart { int Total( { return 5 } }").GetRoot();
var method = root.DescendantNodes().OfType<MethodDeclarationSyntax>().Single();
Console.WriteLine($"{method.Identifier}, body: {method.Body is not null}");
foreach (var token in root.DescendantTokens().Where(token => token.IsMissing))
    Console.WriteLine($"missing: {token.Kind()}");
```

```text
Total, body: True
missing: CloseParenToken
missing: SemicolonToken
```

The user is still typing, brackets are missing, but the tree is built: the method is found, its body is in place. The missing tokens are created with an empty text and the `IsMissing` mark. What is superfluous goes into trivia of the kind `SkippedTokensTrivia`.

An analyzer works in such code too, constantly in an editor. So it must not fail when something is absent: check `IsMissing` and `null`.

## Patterns

The condition "a `Count` call on the left, zero on the right" takes ten lines as a chain of `if`. Pattern matching writes it in the same shape as the tree has.

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

string source = """
    var now = DateTime.Now;
    var utc = DateTime.UtcNow;
    var full = System.DateTime.Now;
    if (items.Count() == 0) { }
    """;
var root = CSharpSyntaxTree.ParseText(source).GetRoot();
foreach (var node in root.DescendantNodes())
{
    if (node is MemberAccessExpressionSyntax { Name.Identifier.Text: "Now", Expression: var owner } && owner.ToString().EndsWith("DateTime"))
        Console.WriteLine($"local time: {node}");
    if (node is BinaryExpressionSyntax
        {
            RawKind: (int)SyntaxKind.EqualsExpression,
            Left: InvocationExpressionSyntax { Expression: MemberAccessExpressionSyntax { Name.Identifier.Text: "Count" } list },
            Right: LiteralExpressionSyntax { Token.ValueText: "0" },
        })
        Console.WriteLine($"use !{list.Expression}.Any()");
}
```

```text
local time: DateTime.Now
local time: System.DateTime.Now
use !items.Any()
```

- `RawKind` is compared with the number of the kind because a pattern needs a constant; outside a pattern you write `node.IsKind(SyntaxKind.EqualsExpression)`.
- `Token.ValueText` is the value without quotes and escaping.
- The notation `0 == items.Count()` would not be found: for the tree it is another shape. One meaning has many notations; the full list of shapes is collected with tests.
- `System.DateTime.Now` was found by checking the text, which is unreliable: a foreign class `MyDateTime` fits too. Types are needed here.

## Finding a node by a place

| Call | Result |
|---|---|
| `root.FindToken(position)` | the token under the cursor |
| `root.FindNode(span)` | the smallest node that covers the span |
| `token.Parent` | the node the token belongs to |
| `node.FirstAncestorOrSelf<MethodDeclarationSyntax>()` | the nearest method |
| `node.ChildNodes()` | immediate children |
| `text.Lines[5]` | a line of the file and its bounds |

Any code fix starts like this: from the place of a diagnostic to a node.

## `Span` and `FullSpan`

`Span` is the place of a node without the trivia at the edges, `FullSpan` is with it. A diagnostic is shown by `Span`, otherwise the comment above would be underlined too. For a method not the whole node is underlined but `method.Identifier.GetLocation()`: fifty lines of a wavy line get in the way of reading.

## Typical mistakes

| Mistake | What it threatens | The right way |
|---|---|---|
| no `base.Visit…` call | nested things are not found | call it if depth is needed |
| `RecordDeclarationSyntax` is forgotten | records are not checked | `TypeDeclarationSyntax` for all types |
| `as` without a check on code with errors | a failure in the editor | patterns with `is` |
| highlighting a whole class | noise | `Identifier.GetLocation()` |
| `Token.Text` for the name `@class` | a name with `@` | `ValueText` |

## Related materials

- [01 · The compiler as a library](../01-compiler-pipeline/overview.en.md)
- [Compilers](../../../compilers/overview.en.md)

## Sources

- [CSharpSyntaxWalker](https://learn.microsoft.com/dotnet/api/microsoft.codeanalysis.csharp.csharpsyntaxwalker)
- [SyntaxNode](https://learn.microsoft.com/dotnet/api/microsoft.codeanalysis.syntaxnode)
- [Patterns in C#](https://learn.microsoft.com/dotnet/csharp/language-reference/operators/patterns)
