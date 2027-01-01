---
title: "Exercises: 02 · Syntax trees"
lang: en
track: roslyn
kind: module
doc: exercises
slug: 02-syntax-trees
part: 1
tags: [roslyn, syntax-tree, ast, csharp, trivia]
versions: ".NET 11, Microsoft.CodeAnalysis.CSharp 5.13"
status: draft
updated: 2027-01-01
---

# Exercises: 02 · Syntax trees

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; hints and solutions are under spoilers.

## 1. A TODO list

**Task:** print the comments with `TODO` and their line numbers without confusing them with text in strings.

<details>
<summary>Hint</summary>

`DescendantTrivia()` and two kinds of comments.

</details>

<details>
<summary>Solution</summary>

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

var root = CSharpSyntaxTree.ParseText("""
    class Cart
    {
        // TODO: coupons
        int count; // enough
        /* TODO: remove */
        int old;
    }
    """).GetRoot();
foreach (var trivia in root.DescendantTrivia())
    if ((trivia.IsKind(SyntaxKind.SingleLineCommentTrivia) || trivia.IsKind(SyntaxKind.MultiLineCommentTrivia)) && trivia.ToString().Contains("TODO"))
        Console.WriteLine($"{trivia.GetLocation().GetLineSpan().StartLinePosition.Line + 1}: {trivia}");
```

```text
3: // TODO: coupons
5: /* TODO: remove */
```

</details>

## 2. Too many parameters

**Task:** find the methods and records that have more than four parameters.

<details>
<summary>Hint</summary>

All of them have one node, `ParameterListSyntax`; `Parent` tells whom it belongs to.

</details>

<details>
<summary>Solution</summary>

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

var root = CSharpSyntaxTree.ParseText("""
    class Cart { void Add(int id, int count, string coupon, bool gift, string note) { } void Clear() { } }
    record Order(int A, int B, int C, int D, int E);
    """).GetRoot();
foreach (var list in root.DescendantNodes().OfType<ParameterListSyntax>().Where(item => item.Parameters.Count > 4))
    Console.WriteLine(list.Parent switch
    {
        MethodDeclarationSyntax method => $"method {method.Identifier}: {list.Parameters.Count}",
        TypeDeclarationSyntax type => $"{type.Keyword} {type.Identifier}: {list.Parameters.Count}",
        _ => list.ToString(),
    });
```

```text
method Add: 5
record Order: 5
```

Constructors, delegates and local functions get into the last branch of the `switch`: add separate ones for them.

</details>

## 3. Nesting depth

**Task:** for every method print the greatest depth of nested blocks.

<details>
<summary>Hint</summary>

For every block count the blocks above it up to the method.

</details>

<details>
<summary>Solution</summary>

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

var root = CSharpSyntaxTree.ParseText("""
    class A { void M() { { { { } } } } void N() { } }
    """).GetRoot();
foreach (var method in root.DescendantNodes().OfType<MethodDeclarationSyntax>())
{
    int depth = method.DescendantNodes().OfType<BlockSyntax>()
        .Select(block => block.AncestorsAndSelf().TakeWhile(node => node != method).OfType<BlockSyntax>().Count()).DefaultIfEmpty().Max();
    Console.WriteLine($"{method.Identifier}: {depth}");
}
```

```text
M: 4
N: 1
```

One is the body of the method itself. For large files a walker with a counter is faster: one pass instead of climbing from every block.

</details>

## 4. Public types of a library

**Task:** print the full names of the public types of a file, including nested ones.

<details>
<summary>Hint</summary>

`AncestorsAndSelf()`, the namespace and the outer types.

</details>

<details>
<summary>Solution</summary>

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

var root = CSharpSyntaxTree.ParseText("""
    namespace Shop;
    public class Cart { public class Line { } }
    internal interface IStore { }
    public enum Kind { New }
    """).GetRoot();
foreach (var type in root.DescendantNodes().OfType<BaseTypeDeclarationSyntax>().Where(type => type.Modifiers.Any(SyntaxKind.PublicKeyword)))
    Console.WriteLine(string.Join(".", type.AncestorsAndSelf().Reverse().Select(node => node switch
    {
        BaseNamespaceDeclarationSyntax space => space.Name.ToString(),
        BaseTypeDeclarationSyntax outer => outer.Identifier.Text,
        _ => null,
    }).OfType<string>()));
```

```text
Shop.Cart
Shop.Cart.Line
Shop.Kind
```

A public type inside a private one gets here too, although it is not available from outside. The exact answer is given by a symbol and its `DeclaredAccessibility`, and that is already the semantic model.

</details>
