---
title: "04 · Rewriting code: expert"
lang: en
track: roslyn
kind: module
doc: expert
slug: 04-rewriting-code
part: 1
tags: [roslyn, syntax-rewriter, syntax-factory, refactoring, csharp]
versions: ".NET 11, Microsoft.CodeAnalysis.CSharp 5.13"
status: draft
updated: 2027-01-01
---

# 04 · Rewriting code: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced theory](advanced.en.md) · **Time:** ~45 min

## A stale model

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

var tree = CSharpSyntaxTree.ParseText("class Cart { double price; }");
var references = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
    .Split(Path.PathSeparator).Select(path => MetadataReference.CreateFromFile(path));
var compilation = CSharpCompilation.Create("Shop", [tree], references, new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
SemanticModel model = compilation.GetSemanticModel(tree);

var type = tree.GetRoot().DescendantNodes().OfType<PredefinedTypeSyntax>().Single();
var root = tree.GetRoot().ReplaceNode(type, SyntaxFactory.ParseTypeName("decimal").WithTriviaFrom(type));
var field = root.DescendantNodes().OfType<VariableDeclaratorSyntax>().Single();
try { model.GetDeclaredSymbol(field); }
catch (ArgumentException error) { Console.WriteLine(error.Message); }

SyntaxTree changed = tree.WithRootAndOptions(root, tree.Options);
SemanticModel fresh = compilation.ReplaceSyntaxTree(tree, changed).GetSemanticModel(changed);
field = changed.GetRoot().DescendantNodes().OfType<VariableDeclaratorSyntax>().Single();
Console.WriteLine(((IFieldSymbol)fresh.GetDeclaredSymbol(field)!).Type);
```

```text
Syntax node is not within syntax tree
decimal
```

After `ReplaceNode` the root hangs on its own: it belongs to no compilation. To ask about types again, three steps are needed: a tree from the new root, `ReplaceSyntaxTree`, a new model. Every such round binds the code anew, so edits are accumulated and checked at once.

`WithRootAndOptions` keeps the file path and the options. `SyntaxFactory.SyntaxTree(root)` loses them: diagnostics are left without a file name.

## Annotations

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

var mark = new SyntaxAnnotation("generated", "constructor");
var root = CSharpSyntaxTree.ParseText("class Cart { }").GetRoot();
var type = root.DescendantNodes().OfType<ClassDeclarationSyntax>().Single();
root = root.ReplaceNode(type, type.AddMembers(SyntaxFactory.ParseMemberDeclaration("public Cart() { }")!.WithAdditionalAnnotations(mark)));
root = root.NormalizeWhitespace();
Console.WriteLine(root.GetAnnotatedNodes(mark).Single());
Console.WriteLine(CSharpSyntaxTree.ParseText(root.ToFullString()).GetRoot().GetAnnotatedNodes("generated").Count());
```

```text
public Cart()
    {
    }
0
```

A `SyntaxAnnotation` is an invisible mark of a node. It survives replacements and formatting but does not get into the text: after parsing again it is gone. It marks places for the next step:

| Annotation | Who reads it |
|---|---|
| `Formatter.Annotation` | aligns this node only |
| `Simplifier.Annotation` | shortens `System.DateTime` to `DateTime` |
| `RenameAnnotation.Create()` | the IDE offers to enter a name |
| your own | your next pass |

Formatting and simplification are in the Workspaces package; their work is shown in [module 06](../06-code-fixes/overview.en.md).

## Reference of methods

| Method | Purpose |
|---|---|
| `ReplaceNode`, `ReplaceNodes` | replace a node or many nodes |
| `ReplaceToken`, `ReplaceTokens`, `ReplaceTrivia` | the same for tokens and trivia |
| `InsertNodesBefore`, `InsertNodesAfter` | insert into a list nearby |
| `RemoveNode`, `RemoveNodes` | remove |
| `With…` (`WithBody`, `WithModifiers`) | a copy with another part |
| `AddMembers`, `AddModifiers`, `AddUsings` | add to a list |
| `WithTriviaFrom`, `WithLeadingTrivia`, `WithoutTrivia` | layout |
| `NormalizeWhitespace` | standard spaces |
| `Parse…`: `Expression`, `Statement`, `MemberDeclaration`, `TypeName`, `CompilationUnit` | a node from a text |

`CSharpSyntaxRewriter` accepts `visitIntoStructuredTrivia`: without it directives and `///` documentation are not changed.

## Editing the text instead of the tree

If a line has to be inserted at a known position, `SourceText.WithChanges(new TextChange(span, text))` is enough. It is faster and does not touch the rest, but brackets and spaces are your own care. Migration tools often find the place by the tree and change the text: the diff comes out the smallest. The edits are applied in one call: the positions of all `TextChange`s are counted by the original text.

## Gotchas

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using static Microsoft.CodeAnalysis.CSharp.SyntaxFactory;

var sum = ParseExpression("a + b");
var product = BinaryExpression(SyntaxKind.MultiplyExpression, sum, ParseExpression("c"));
Console.WriteLine($"{product}: {product.Kind()}; after parsing again: {ParseExpression(product.ToString()).Kind()}");
Console.WriteLine(ReturnStatement(ParseExpression("total")));
Console.WriteLine(LiteralExpression(SyntaxKind.StringLiteralExpression, Literal("say \"hi\"")));
Console.WriteLine(ParseExpression("total +").ContainsDiagnostics);
Console.WriteLine(ParseExpression("total; Delete()", consumeFullText: false));
```

```text
a + b*c: MultiplyExpression; after parsing again: AddExpression
returntotal;
"say \"hi\""
True
total
```

1. The node "multiply `a + b` by `c`" is printed as `a + b*c`, and the meaning changes: nobody added the parentheses. Wrap nested expressions: `ParenthesizedExpression`.
2. `ReturnStatement(…)` without spaces gives `returntotal;`.
3. Create strings through `Literal`: it does the escaping.
4. `ParseExpression` does not throw for `total +`: the error is inside the node.
5. With `consumeFullText: false` the tail is silently dropped. By default it gets into the node as an error.

Also:

- **`SeparatedSyntaxList`** keeps commas: remove with `RemoveAt` and do not rebuild the list.
- **Line ends:** an inserted `\n` in a file with `\r\n` gives mixed ones. Take `SyntaxFactory.ElasticCarriageReturnLineFeed` or the setting of the file.
- **The BOM and the encoding** are lost on writing: use `SourceText.Encoding`.
- **Generated files** (`*.g.cs`, `// <auto-generated>`) are useless to edit.

## Interview questions

<details>
<summary>How to change an immutable tree?</summary>

Get a new one through `ReplaceNode` or `With…`. Untouched green nodes are shared, only the path to the root is created.

</details>

<details>
<summary>Why did the second replacement in a loop not work?</summary>

The node is taken from the former tree, the new one does not have it. `ReplaceNodes` or `TrackNodes` are needed.

</details>

<details>
<summary>In what is `SyntaxFactory` worse than `Parse…`?</summary>

It is wordier and without spaces. It is better where the parts are already ready nodes.

</details>

<details>
<summary>What does `Visit…` return to delete a node?</summary>

`null`, if the node is an element of a list or an optional part.

</details>

<details>
<summary>When should a rewriter call `base.Visit…`?</summary>

After the questions to the model about the old node and before building the replacement, so that nested code is handled too.

</details>

<details>
<summary>Why does the model throw `Syntax node is not within syntax tree` after an edit?</summary>

It belongs to the old tree. A new compilation with `ReplaceSyntaxTree` is needed.

</details>

<details>
<summary>What are `SyntaxAnnotation`s for?</summary>

To find a node after further edits and to pass instructions to formatting.

</details>

<details>
<summary>How not to spoil the layout?</summary>

Change the smallest node, carry the trivia over, format only what is new.

</details>

<details>
<summary>How to check that a bulk replacement is safe?</summary>

Compare the diagnostics before and after, the chosen overloads, run the tests; split it into small commits.

</details>

<details>
<summary>When is it better to edit the text?</summary>

The place is known exactly, a minimal difference is needed, the structure is not.

</details>

## Code review checklist

- The results of methods are used.
- There is no loop with a replacement of old nodes.
- The model is asked only about its own tree.
- Nested expressions are parenthesised when needed.
- Comments are not lost, there is a test.
- `NormalizeWhitespace` is only for what is new.
- The parsed text is checked for errors.

## Related materials

- [02 · Syntax trees](../02-syntax-trees/overview.en.md)
- [03 · The semantic model](../03-semantic-model/overview.en.md)

## Sources

- [Get started with syntax transformation](https://learn.microsoft.com/dotnet/csharp/roslyn-sdk/get-started/syntax-transformation)
- [SyntaxAnnotation](https://learn.microsoft.com/dotnet/api/microsoft.codeanalysis.syntaxannotation)
- [SourceText.WithChanges](https://learn.microsoft.com/dotnet/api/microsoft.codeanalysis.text.sourcetext.withchanges)
- [SyntaxFactory.ParseExpression](https://learn.microsoft.com/dotnet/api/microsoft.codeanalysis.csharp.syntaxfactory.parseexpression)
