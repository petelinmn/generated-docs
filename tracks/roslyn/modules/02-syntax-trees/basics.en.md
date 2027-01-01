---
title: "02 · Syntax trees: basics"
lang: en
track: roslyn
kind: module
doc: basics
slug: 02-syntax-trees
part: 1
tags: [roslyn, syntax-tree, ast, csharp, trivia]
versions: ".NET 11, Microsoft.CodeAnalysis.CSharp 5.13"
status: draft
updated: 2027-01-01
---

# 02 · Syntax trees: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [the compiler as a library](../01-compiler-pipeline/overview.en.md) · **Time:** ~1 h

## What this module is about

Orders were disappearing in the shop: the saving method swallowed the error with an empty `catch`. All such places have to be found. A text search is unreliable: `catch` occurs in a string and in a comment, brackets stand on different lines. [The compiler](../01-compiler-pipeline/overview.en.md) has already parsed the file into a tree, so the search goes there.

After the module the reader can:

- tell a node, a token and trivia apart;
- find constructs and report the line number;
- find out what the needed node is called.

## Model: parsing a sentence

In a language lesson a sentence is divided into parts: a subject, a predicate, an object. Every part consists of words, with spaces between the words. Code is the same:

- **a node** is a part of the sentence: an assignment, a multiplication, a method. Nodes are nested in each other;
- **a token** is a word or a sign: `total`, `=`, `2`. These are leaves, there is nothing deeper;
- **trivia** is what does not affect the meaning: spaces, line breaks, comments. It is attached to tokens.

Here is the line `total = price * 2;`:

```mermaid
flowchart TD
  S["ExpressionStatement"] --> A["SimpleAssignmentExpression"]
  S --> SC[";"]
  A --> N1["IdentifierName"]
  A --> EQ["="]
  A --> M["MultiplyExpression"]
  N1 --> T1["total"]
  M --> N2["IdentifierName"]
  M --> ST["*"]
  M --> L["NumericLiteralExpression"]
  N2 --> T2["price"]
  L --> T3["2"]
```

## The tree with your own eyes

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

var root = CSharpSyntaxTree.ParseText("total = price * 2; // sum").GetRoot();
Print(root, 0);

static void Print(SyntaxNodeOrToken item, int depth)
{
    string text = item.IsToken ? $" \"{item.AsToken().Text}\"" : "";
    Console.WriteLine($"{new string(' ', depth * 2)}{item.Kind()}{text}");
    foreach (var child in item.ChildNodesAndTokens())
        Print(child, depth + 1);
}
```

```text
CompilationUnit
  GlobalStatement
    ExpressionStatement
      SimpleAssignmentExpression
        IdentifierName
          IdentifierToken "total"
        EqualsToken "="
        MultiplyExpression
          IdentifierName
            IdentifierToken "price"
          AsteriskToken "*"
          NumericLiteralExpression
            NumericLiteralToken "2"
      SemicolonToken ";"
  EndOfFileToken ""
```

- The indent shows the nesting. The text of tokens is in quotes.
- The multiplication lies inside the assignment: operator precedence is already taken into account.
- The comment is not shown: it is trivia of the token `;`.
- The name of the kind (`Kind`) is what will be needed for searching.

There is no need to write such printing every time. Visual Studio has the **Syntax Visualizer** window, sharplab.io has the **Syntax Tree** mode: click on the code and learn what the node is called.

## Searching for empty `catch` blocks

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

string source = """
    class OrderService
    {
        public void Save() { try { Write(); } catch { } }
        public void Load() { try { Read(); } catch (IOException e) { Log(e); } }
        void Write() { Thread.Sleep(100); }
    }
    """;
SyntaxTree tree = CSharpSyntaxTree.ParseText(source, path: "OrderService.cs");
SyntaxNode root = tree.GetRoot();

foreach (var clause in root.DescendantNodes().OfType<CatchClauseSyntax>().Where(item => item.Block.Statements.Count == 0))
{
    int line = clause.GetLocation().GetLineSpan().StartLinePosition.Line + 1;
    string method = clause.Ancestors().OfType<MethodDeclarationSyntax>().First().Identifier.Text;
    Console.WriteLine($"line {line}, {method}: empty catch");
}
foreach (var call in root.DescendantNodes().OfType<InvocationExpressionSyntax>())
    Console.WriteLine(call);
```

```text
line 3, Save: empty catch
Write()
Read()
Log(e)
Thread.Sleep(100)
```

- `DescendantNodes()` lists all nodes below the given one, `OfType<CatchClauseSyntax>()` keeps the needed ones. The class of a node ends in `Syntax`, its properties are the parts of the construct: a `catch` has `Declaration`, `Filter`, `Block`.
- `Block.Statements.Count == 0` is the "empty" condition. The placement of brackets and spaces does not matter.
- `GetLocation().GetLineSpan()` gives the line and the column, counting from zero.
- `Ancestors()` goes up: this is how the method with the error was found.
- `InvocationExpressionSyntax` is any call. Both `Write()` and `Thread.Sleep(100)` were found.

## Spaces and comments

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

string source = """
    // the price without tax
    decimal  price = 5m;   // euro
    """;
var root = CSharpSyntaxTree.ParseText(source).GetRoot();
SyntaxToken first = root.GetFirstToken();
foreach (SyntaxTrivia trivia in first.LeadingTrivia.Concat(root.DescendantTokens().Single(token => token.IsKind(SyntaxKind.SemicolonToken)).TrailingTrivia))
    Console.WriteLine($"{trivia.Kind()}: {trivia.ToString().Trim()}");

var statement = root.DescendantNodes().OfType<LocalDeclarationStatementSyntax>().Single();
Console.WriteLine($"[{statement}]");
Console.WriteLine(root.ToFullString() == source);
```

```text
SingleLineCommentTrivia: // the price without tax
EndOfLineTrivia:
WhitespaceTrivia:
SingleLineCommentTrivia: // euro
[decimal  price = 5m;]
True
```

- The comment before `decimal` is the leading trivia of that token, the comment after `;` is trailing. The rule: up to the end of the line it is the tail of the previous token, from there on it is the beginning of the next.
- `ToString()` of a node does not include the trivia at the edges but keeps it inside: the two spaces stayed.
- `ToFullString()` returns the text to the last character. That is why a tool can correct one place and leave the layout of the rest alone.

## Nodes needed often

| Node | Code | Useful properties |
|---|---|---|
| `ClassDeclarationSyntax` | `class Cart { }` | `Identifier`, `Members`, `BaseList` |
| `MethodDeclarationSyntax` | `int Total() { }` | `ReturnType`, `ParameterList`, `Body`, `ExpressionBody` |
| `PropertyDeclarationSyntax` | `int Count { get; }` | `Type`, `AccessorList` |
| `LocalDeclarationStatementSyntax` | `var a = 1;` | `Declaration.Variables` |
| `InvocationExpressionSyntax` | `Save(order)` | `Expression`, `ArgumentList` |
| `MemberAccessExpressionSyntax` | `cart.Total` | `Expression`, `Name` |
| `ObjectCreationExpressionSyntax` | `new Cart()` | `Type`, `ArgumentList` |
| `AttributeSyntax` | `[Obsolete]` | `Name`, `ArgumentList` |

## When to use

**Fits:** a question about the shape of code: the length of a method, nesting, an empty block, style, comments.

**Does not fit, better take something else:**

- a question about meaning: "is this a call of `List.Add` or of my `Add`?" → [the semantic model](../../overview.en.md);
- only the text is needed → search.

| | Tree | Semantic model | Regular expression |
|---|---|---|---|
| References are needed | no | yes | no |
| Speed | high | lower | high |
| Confuses a string and code | no | no | yes |
| Distinguishes types of the same name | no | yes | no |

## Try it yourself

<details>
<summary>Add the line `var text = "catch { }";` to `OrderService`. Will it be found?</summary>

No: for the tree it is one string token.

</details>

<details>
<summary>Make it `catch { /* ignore */ }`. Will the program report it?</summary>

Yes: the comment is trivia, there are no statements in the block. If you agree that a comment explains the reason, check the trivia of the closing bracket.

</details>

<details>
<summary>Add `int Twice(int x) => x * 2;` and access `method.Body!.Statements`. What happens?</summary>

A `NullReferenceException`: a method with an arrow has its body in `ExpressionBody`, and `Body` is `null`. This is a frequent mistake in analyzers.

</details>

## Common mistakes

- ❌ `node.ToString().Contains("DateTime.Now")` → ✅ the node `MemberAccessExpressionSyntax` and its properties.
- ❌ Forgetting `ExpressionBody` → ✅ handle both kinds of body.
- ❌ Showing the line from `GetLineSpan()` as it is → ✅ add 1.

## Summary

- Nodes are constructs, tokens are words, trivia is layout.
- Searching: down with `DescendantNodes`, up with `Ancestors`.
- Syntax Visualizer tells the name of a node.
- The tree keeps the text completely.

**Next:** the tree sees the notation `Save(order)` but does not know whose `Save` it is. [Module 03](../03-semantic-model/overview.en.md) answers questions about meaning.

## Related materials

- [01 · The compiler as a library](../01-compiler-pipeline/overview.en.md)
- [Compilers](../../../compilers/overview.en.md)

## Sources

- [Work with syntax](https://learn.microsoft.com/dotnet/csharp/roslyn-sdk/work-with-syntax)
- [Get started with syntax analysis](https://learn.microsoft.com/dotnet/csharp/roslyn-sdk/get-started/syntax-analysis)
- [Explore code with the Roslyn syntax visualizer](https://learn.microsoft.com/dotnet/csharp/roslyn-sdk/syntax-visualizer)
