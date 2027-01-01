---
title: "04 · Rewriting code: basics"
lang: en
track: roslyn
kind: module
doc: basics
slug: 04-rewriting-code
part: 1
tags: [roslyn, syntax-rewriter, syntax-factory, refactoring, csharp]
versions: ".NET 11, Microsoft.CodeAnalysis.CSharp 5.13"
status: draft
updated: 2027-01-01
---

# 04 · Rewriting code: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [syntax trees](../02-syntax-trees/overview.en.md), [the semantic model](../03-semantic-model/overview.en.md) · **Time:** ~1 h

## What this module is about

The shop has two hundred places with `DateTime.Now`. We can already find them ([module 03](../03-semantic-model/overview.en.md)), what remains is to replace them with `TimeProvider`. A text search and replace touches strings and comments, and manual work takes a day. Here the edits go into the tree.

After the module the reader can:

- replace nodes while keeping comments and indents;
- write a replacement rule for any nested code;
- add a new member to a class.

## Model: a drawing on tracing paper

An engineer does not erase lines on an approved drawing. They put tracing paper on top and redraw one part, and the rest shows through. There are two drawings now: the former and the new one. `ReplaceNode` works the same way: a part is replaced, all untouched parts are shared.

```mermaid
flowchart LR
  A["old root"] --> B["class"]
  B --> M1["method A"]
  B --> M2["method B"]
  A2["new root"] --> B2["class"]
  B2 --> M1
  B2 --> M2N["method B, new"]
```

Only the nodes on the way from the change to the root are new.

## Replacing many places

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

string source = """
    class Order
    {
        // when the order was created
        public DateTime Created { get; } = DateTime.Now;   // local
        public DateTime Paid { get; set; } = DateTime.Now;
    }
    """;
SyntaxNode root = CSharpSyntaxTree.ParseText(source).GetRoot();
var calls = root.DescendantNodes().OfType<MemberAccessExpressionSyntax>().Where(item => item.ToString() == "DateTime.Now").ToArray();

SyntaxNode changed = root.ReplaceNodes(calls, (original, _) =>
    SyntaxFactory.ParseExpression("clock.GetUtcNow().UtcDateTime").WithTriviaFrom(original));

Console.WriteLine(changed.ToFullString());
Console.WriteLine($"the source is intact: {root.ToFullString() == source}");
```

```text
class Order
{
    // when the order was created
    public DateTime Created { get; } = clock.GetUtcNow().UtcDateTime;   // local
    public DateTime Paid { get; set; } = clock.GetUtcNow().UtcDateTime;
}
the source is intact: True
```

- `ReplaceNodes` receives a list of nodes and a function that creates a replacement. All edits are made in one pass.
- `SyntaxFactory.ParseExpression` turns a text into a node. This is the clearest way to get one.
- `WithTriviaFrom(original)` carries spaces and comments over from the old node.
- The comments `// when…` and `// local` stayed: they belong to neighbouring tokens.
- The original tree did not change.

For brevity the place is found by its text. A real tool does it by the symbol, as in the previous module. Note: instead of local time there is UTC now, this is a change of behaviour and not only of notation.

## A rule for the whole file

When a replacement depends on the kind of a node and may be nested, a descendant of `CSharpSyntaxRewriter` is written.

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

string source = """
    void Show(Order? order, Order? other)
    {
        if (order == null) return;
        if (null != other) Print(other);
    }
    """;
SyntaxNode root = CSharpSyntaxTree.ParseText(source).GetRoot();
Console.WriteLine(new NullCheckRewriter().Visit(root).ToFullString());

class NullCheckRewriter : CSharpSyntaxRewriter
{
    public override SyntaxNode? VisitBinaryExpression(BinaryExpressionSyntax node)
    {
        node = (BinaryExpressionSyntax)base.VisitBinaryExpression(node)!;
        ExpressionSyntax? value =
            node.Right.IsKind(SyntaxKind.NullLiteralExpression) ? node.Left :
            node.Left.IsKind(SyntaxKind.NullLiteralExpression) ? node.Right : null;
        if (value is null) return node;
        string? check = node.Kind() switch
        {
            SyntaxKind.EqualsExpression => "is null",
            SyntaxKind.NotEqualsExpression => "is not null",
            _ => null,
        };
        return check is null ? node : SyntaxFactory.ParseExpression($"{value.WithoutTrivia()} {check}").WithTriviaFrom(node);
    }
}
```

```text
void Show(Order? order, Order? other)
{
    if (order is null) return;
    if (other is not null) Print(other);
}
```

- Every kind of node has a `Visit…` method. It returns a node: the same one means "do not change", another one replaces it.
- `base.VisitBinaryExpression(node)` is called first: it handles nested expressions. Forgetting it means missing `(a == null) == (b == null)`.
- The case `null != other` is covered: `null` may stand on the left.
- `WithoutTrivia` and `WithTriviaFrom` keep spaces from doubling.

This is the walker from [module 02](../02-syntax-trees/overview.en.md) that can return a new node.

## A new member of a class

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

string source = """
    public class Product
    {
        public string Name { get; }

        public decimal Price { get; }
    }
    """;
var root = CSharpSyntaxTree.ParseText(source).GetCompilationUnitRoot();
var type = root.DescendantNodes().OfType<ClassDeclarationSyntax>().Single();

var properties = type.Members.OfType<PropertyDeclarationSyntax>().ToArray();
string parameters = string.Join(", ", properties.Select(item => $"{item.Type.WithoutTrivia()} {Camel(item.Identifier.Text)}"));
string body = string.Concat(properties.Select(item => $"        {item.Identifier.Text} = {Camel(item.Identifier.Text)};\n"));
var constructor = SyntaxFactory.ParseMemberDeclaration(
    $"\n    public {type.Identifier.Text}({parameters})\n    {{\n{body}    }}\n")!;

Console.WriteLine(root.ReplaceNode(type, type.AddMembers(constructor)).ToFullString());

static string Camel(string name) => char.ToLowerInvariant(name[0]) + name[1..];
```

```text
public class Product
{
    public string Name { get; }

    public decimal Price { get; }

    public Product(string name, decimal price)
    {
        Name = name;
        Price = price;
    }
}
```

- The properties are read from the tree, and the text of the constructor is assembled from them.
- `ParseMemberDeclaration` parsed it into a node. The indents and the empty line are written right in the text.
- `AddMembers` returned a new class, `ReplaceNode` a new file.

## When to use

**Fits:** moving to a new API in many files, a fix offered by an analyzer, adding members of the same kind.

**Does not fit, better take something else:**

- create a whole file → an ordinary string; a tree is not needed;
- the code has to be updated together with the source → [a generator](../../overview.en.md);
- a one-off renaming → the IDE.

| | Edit of a tree | Text replacement | Generator |
|---|---|---|---|
| Changes existing code | yes | yes | no, it only adds |
| Understands the structure | yes | no | yes |
| Keeps the layout | yes, with care | yes | — |
| When it runs | on command | on command | at every build |

## Try it yourself

<details>
<summary>Remove `.WithTriviaFrom(original)` in the first example. What changes?</summary>

Nothing here: the expression has no spaces and comments of its own. Write `/* local */ DateTime.Now`, and the comment disappears.

</details>

<details>
<summary>Add the condition `order == null && other == null` to an `if`. Will the rule cope?</summary>

Yes: `base.Visit…` goes inside `&&`, and both comparisons are replaced.

</details>

<details>
<summary>Do not keep the result: `root.ReplaceNode(…);` on a separate line. What will be in the file?</summary>

The former text: the method returned a new tree, and it was thrown away.

</details>

## Common mistakes

- ❌ Throwing the result of `ReplaceNode` away → ✅ `root = root.ReplaceNode(…)`.
- ❌ Replacing in a loop the nodes found before the first edit → ✅ `ReplaceNodes` in one call.
- ❌ Forgetting about comments → ✅ `WithTriviaFrom`.

## Summary

- An edit creates a new tree and reuses what did not change.
- One place is `ReplaceNode`, many is `ReplaceNodes`, a rule is `CSharpSyntaxRewriter`.
- A new node comes from a text through `Parse…`.

**Next:** the program is run by hand, while a rule has to work as the code is being written. For that it is turned into an analyzer: [module 05](../05-analyzers/overview.en.md).

## Related materials

- [02 · Syntax trees](../02-syntax-trees/overview.en.md)
- [03 · The semantic model](../03-semantic-model/overview.en.md)

## Sources

- [Get started with syntax transformation](https://learn.microsoft.com/dotnet/csharp/roslyn-sdk/get-started/syntax-transformation)
- [CSharpSyntaxRewriter](https://learn.microsoft.com/dotnet/api/microsoft.codeanalysis.csharp.csharpsyntaxrewriter)
- [SyntaxNodeExtensions.ReplaceNodes](https://learn.microsoft.com/dotnet/api/microsoft.codeanalysis.syntaxnodeextensions.replacenodes)
