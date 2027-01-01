---
title: "02 · Syntax trees: expert"
lang: en
track: roslyn
kind: module
doc: expert
slug: 02-syntax-trees
part: 1
tags: [roslyn, syntax-tree, ast, csharp, trivia]
versions: ".NET 11, Microsoft.CodeAnalysis.CSharp 5.13"
status: draft
updated: 2027-01-01
---

# 02 · Syntax trees: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced theory](advanced.en.md) · **Time:** ~45 min

## Red and green nodes

A node has a parent and a place in the file. But if the tree is immutable, a space added at the beginning shifts all positions: does everything have to be created anew? Roslyn keeps two trees.

- **The green one** is internal: a kind, the width of the text and children. There is no position and no parent, so a subtree can be reused in another file and in another place.
- **The red one** is what a program works with: wrappers with `Parent` and `Span`. They are created as the tree is traversed and compute the position from the widths.

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

SyntaxTree tree = CSharpSyntaxTree.ParseText("class Cart { int count; }");
SyntaxNode root = tree.GetRoot();
Console.WriteLine(ReferenceEquals(root, tree.GetRoot()));

var field = root.DescendantNodes().OfType<FieldDeclarationSyntax>().Single();
SyntaxNode changed = root.RemoveNode(field, SyntaxRemoveOptions.KeepNoTrivia)!;
Console.WriteLine($"{root} -> {changed}");
Console.WriteLine($"{field.Span} {field.Parent!.Kind()}");

var oldName = ((CompilationUnitSyntax)root).Members[0].GetFirstToken();
var newName = ((CompilationUnitSyntax)changed).Members[0].GetFirstToken();
Console.WriteLine($"{oldName == newName} {oldName.IsEquivalentTo(newName)}");
```

```text
True
class Cart { int count; } -> class Cart { }
[13..23) ClassDeclaration
False True
```

- A repeated `GetRoot()` returns the same object.
- After `RemoveNode` the old tree is intact, `field` still belongs to it. An old node cannot be used for searching in the new tree: these are different objects.
- The token `class` before and after: `==` is false (different trees), `IsEquivalentTo` is true (equal content).

## Incremental parsing

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Text;

string method(int i) => $"    int M{i}() => {i};\n";
string source = "class Cart\n{\n" + string.Concat(Enumerable.Range(0, 2000).Select(method)) + "}\n";
SyntaxTree before = CSharpSyntaxTree.ParseText(source);
before.GetRoot();

int position = source.IndexOf("=> 7;") + 3;
SourceText text = before.GetText().WithChanges(new TextChange(new TextSpan(position, 1), "70"));
SyntaxTree after = before.WithChangedText(text);

Console.WriteLine(string.Join("; ", after.GetChanges(before)));
Console.WriteLine($"changed spans: {after.GetChangedSpans(before).Count}");
Console.WriteLine($"equivalent without the bodies: {SyntaxFactory.AreEquivalent(before, after, topLevel: true)}");
Console.WriteLine($"equivalent: {SyntaxFactory.AreEquivalent(before, after, topLevel: false)}");
```

```text
TextChange: { [163..163), "0" }
changed spans: 1
equivalent without the bodies: True
equivalent: False
```

`WithChangedText` compares the texts and parses anew only the affected section, taking the other green nodes from the old tree. In a file with two thousand methods one character was changed.

`AreEquivalent(…, topLevel: true)` answers the question "did the declarations change?". Only the body of a method was corrected here, so the other files do not have to be rechecked. This is how an IDE saves work on every key press.

## Reference: kinds of trivia

| `SyntaxKind` | What |
|---|---|
| `WhitespaceTrivia`, `EndOfLineTrivia` | spaces, the end of a line |
| `SingleLineCommentTrivia`, `MultiLineCommentTrivia` | `//`, `/* */` |
| `SingleLineDocumentationCommentTrivia` | `///`; its own XML tree inside |
| `IfDirectiveTrivia`, `RegionDirectiveTrivia`, `PragmaWarningDirectiveTrivia` | directives |
| `DisabledTextTrivia` | code excluded by `#if` |
| `SkippedTokensTrivia` | what the parser did not understand |

Directives and documentation have `HasStructure` true, the tree inside is `GetStructure()`. For a traversal to go inside, `descendIntoTrivia: true` is needed.

## Reference: nodes and kinds

| Common class | Concrete ones |
|---|---|
| `ExpressionSyntax` | a call, an access, a literal, a lambda |
| `StatementSyntax` | `if`, `return`, a variable declaration, a block |
| `MemberDeclarationSyntax` | a method, a property, a field, a type |
| `BaseTypeDeclarationSyntax` | a class, a structure, a record, an interface, an `enum` |
| `BaseMethodDeclarationSyntax` | a method, a constructor, an operator |
| `LambdaExpressionSyntax` | with one parameter and with parentheses |
| `BaseNamespaceDeclarationSyntax` | `namespace X { }` and `namespace X;` |

One class may serve several kinds: `BinaryExpressionSyntax` is both `AddExpression` and `LogicalAndExpression`. That is why both the class and `Kind()` are checked.

## Gotchas

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

ExpressionSyntax One(string text) => SyntaxFactory.ParseExpression(text);
Console.WriteLine(One("a+b").ToString() == One("a + b").ToString());
Console.WriteLine(SyntaxFactory.AreEquivalent(One("a+b"), One("a + b")));
Console.WriteLine(One("a < b").Kind());
Console.WriteLine(One("nameof(x)").Kind());
Console.WriteLine(((LiteralExpressionSyntax)One("1_000")).Token.Value);
Console.WriteLine(One("@class").GetFirstToken().ValueText);
Console.WriteLine(One("-5").Kind());
```

```text
False
True
LessThanExpression
InvocationExpression
1000
class
UnaryMinusExpression
```

1. `ToString()` keeps the inner spaces: the texts of equal expressions are not equal. Compare with `SyntaxFactory.AreEquivalent` or `IsEquivalentTo`.
2. `nameof(x)` is an ordinary call for the tree: `nameof` is not a keyword. Only semantics tells it apart.
3. The value of a literal is in `Token.Value`, already as a number.
4. `-5` is not a literal but a minus and the literal `5`. A search for negative numbers by `LiteralExpressionSyntax` finds nothing.

Also:

- **`var` is not a keyword:** it is an `IdentifierNameSyntax` with the name `var`; the sign is `type.IsVar`.
- **Excluded code** under `#if` does not get into the tree: a rule will not check it.
- **Keeping a node** means keeping the whole tree and the text in memory. Caches keep strings and positions ([module 09](../09-performance/overview.en.md)).
- **Deep recursion:** an expression of tens of thousands of `+` may overflow the stack of a walker.

## Interview questions

<details>
<summary>How does a Roslyn syntax tree differ from an ordinary AST?</summary>

It is complete: it contains brackets, spaces and comments and restores the source text exactly.

</details>

<details>
<summary>How does a node differ from a token?</summary>

A node is a construct and has children; a token is a leaf: a word, a sign, a literal.

</details>

<details>
<summary>What is a comment at the end of a line attached to?</summary>

To the previous token as trailing trivia. A comment on a separate line is attached to the next token.

</details>

<details>
<summary>What are red and green nodes for?</summary>

The green ones do not know their position and parent, so they are reused between versions; the red ones add the position and the parent on demand.

</details>

<details>
<summary>What happens to the tree if a closing bracket is missing in the code?</summary>

The tree is built, the bracket appears as a token with `IsMissing`, and the error gets into the diagnostics.

</details>

<details>
<summary>When is a `Walker` better than `DescendantNodes`?</summary>

Several kinds of nodes in one pass, a state is needed, or branches have to be skipped.

</details>

<details>
<summary>Why is `method.Body` sometimes `null`?</summary>

The method has an arrow, is abstract, `partial` or belongs to an interface.

</details>

<details>
<summary>Can the tree tell that `Now` is a property of `System.DateTime`?</summary>

No, only guess it from the text. The semantic model is needed.

</details>

<details>
<summary>How to compare two fragments without regard to spaces?</summary>

`SyntaxFactory.AreEquivalent(a, b)`.

</details>

<details>
<summary>Why is it dangerous to keep a `SyntaxNode` in a cache?</summary>

It holds the whole tree, and after an edit of the file it belongs to the old version.

</details>

## Code review checklist

- The condition is built on nodes and not on `ToString()`.
- Both kinds of body, records and both kinds of `namespace` are handled.
- The code does not fail on unfinished text.
- A short section is highlighted.
- `ValueText` is taken for names.
- `Kind()` is checked too if the class is a common one.
- Nodes are not kept longer than the processing.

## Related materials

- [01 · The compiler as a library](../01-compiler-pipeline/overview.en.md)
- [Compilers](../../../compilers/overview.en.md)

## Sources

- [Work with syntax](https://learn.microsoft.com/dotnet/csharp/roslyn-sdk/work-with-syntax)
- [Persistence, façades and Roslyn's red-green trees](https://learn.microsoft.com/archive/blogs/ericlippert/persistence-facades-and-roslyns-red-green-trees)
- [SyntaxKind](https://learn.microsoft.com/dotnet/api/microsoft.codeanalysis.csharp.syntaxkind)
- [SyntaxTree.WithChangedText](https://learn.microsoft.com/dotnet/api/microsoft.codeanalysis.syntaxtree.withchangedtext)
