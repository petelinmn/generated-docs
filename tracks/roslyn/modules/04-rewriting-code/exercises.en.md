---
title: "Exercises: 04 · Rewriting code"
lang: en
track: roslyn
kind: module
doc: exercises
slug: 04-rewriting-code
part: 1
tags: [roslyn, syntax-rewriter, syntax-factory, refactoring, csharp]
versions: ".NET 11, Microsoft.CodeAnalysis.CSharp 5.13"
status: draft
updated: 2027-01-01
---

# Exercises: 04 · Rewriting code

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; hints and solutions are under spoilers.

## 1. sealed by default

**Task:** add `sealed` to classes without `sealed`, `abstract` and `static`. Why is this not enough for a real project?

<details>
<summary>Hint</summary>

The new token becomes the first: it takes the spaces that stood before the class.

</details>

<details>
<summary>Solution</summary>

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

var root = CSharpSyntaxTree.ParseText("""
    class OrderService { }
    class Cart { }
    sealed class Clock { }
    abstract class Handler { }
    """).GetRoot();
var types = root.DescendantNodes().OfType<ClassDeclarationSyntax>()
    .Where(item => !item.Modifiers.Any(token => token.Kind() is SyntaxKind.SealedKeyword or SyntaxKind.AbstractKeyword or SyntaxKind.StaticKeyword));
Console.WriteLine(root.ReplaceNodes(types, (_, type) =>
{
    var sealedToken = SyntaxFactory.Token(type.GetLeadingTrivia(), SyntaxKind.SealedKeyword, SyntaxFactory.TriviaList(SyntaxFactory.Space));
    return type.WithoutLeadingTrivia().WithModifiers(type.Modifiers.Insert(0, sealedToken));
}).ToFullString());
```

```text
sealed class OrderService { }
sealed class Cart { }
sealed class Clock { }
abstract class Handler { }
```

If someone inherits from a class, the code stops compiling. First collect all `BaseType`s over the compilation and exclude them. In a class with other modifiers the leading trivia lies on the first of them, and `WithoutLeadingTrivia` has to be applied to it too.

</details>

## 2. Remove regions

**Task:** delete `#region` and `#endregion`, keeping the code and ordinary comments.

<details>
<summary>Hint</summary>

Directives are trivia before tokens; the indent goes away together with them.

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
        #region fields
        int count; // items
        #endregion
        /* never used */
        int total;
    }
    """).GetRoot();
bool IsRegion(SyntaxTrivia trivia) => trivia.Kind() is SyntaxKind.RegionDirectiveTrivia or SyntaxKind.EndRegionDirectiveTrivia;

var tokens = root.DescendantTokens().Where(token => token.LeadingTrivia.Any(IsRegion));
Console.WriteLine(root.ReplaceTokens(tokens, (_, token) =>
{
    var kept = new List<SyntaxTrivia>();
    foreach (SyntaxTrivia trivia in token.LeadingTrivia)
    {
        if (!IsRegion(trivia)) kept.Add(trivia);
        else if (kept is [.., var last] && last.IsKind(SyntaxKind.WhitespaceTrivia)) kept.RemoveAt(kept.Count - 1);
    }
    return token.WithLeadingTrivia(kept);
}).ToFullString());
```

```text
class Cart
{
    int count; // items
    /* never used */
    int total;
}
```

</details>

## 3. Rename one method

**Task:** rename `Order.Log` to `Write` without touching `Logger.Log`.

<details>
<summary>Hint</summary>

Select the tokens by the symbol, then `ReplaceTokens`.

</details>

<details>
<summary>Solution</summary>

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

string source = """
    class Order
    {
        void Log(string text) { }
        void Save() { Log("save"); other.Log("x"); }
        Logger other = new();
    }
    class Logger { public void Log(string text) { } }
    """;
SyntaxTree tree = CSharpSyntaxTree.ParseText(source);
var references = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
    .Split(Path.PathSeparator).Select(path => MetadataReference.CreateFromFile(path));
var compilation = CSharpCompilation.Create("Shop", [tree], references);
SemanticModel model = compilation.GetSemanticModel(tree);
ISymbol target = compilation.GetTypeByMetadataName("Order")!.GetMembers("Log").Single();

var root = tree.GetRoot();
var tokens = root.DescendantNodes().OfType<IdentifierNameSyntax>()
    .Where(item => SymbolEqualityComparer.Default.Equals(model.GetSymbolInfo(item).Symbol, target))
    .Select(item => item.Identifier)
    .Concat(root.DescendantNodes().OfType<MethodDeclarationSyntax>()
        .Where(item => SymbolEqualityComparer.Default.Equals(model.GetDeclaredSymbol(item), target))
        .Select(item => item.Identifier))
    .ToArray();
Console.WriteLine(root.ReplaceTokens(tokens, (old, _) => SyntaxFactory.Identifier("Write").WithTriviaFrom(old)).ToFullString());
```

```text
class Order
{
    void Write(string text) { }
    void Save() { Write("save"); other.Log("x"); }
    Logger other = new();
}
class Logger { public void Log(string text) { } }
```

A full renaming is harder: other files, overrides, `nameof`, a conflict of names. `Renamer` from [module 12](../12-tooling/overview.en.md) does that.

</details>

## 4. A method for an enum

**Task:** create from an `enum` a class with a fast `ToText` without reflection.

<details>
<summary>Hint</summary>

Assemble a text and parse it with `ParseCompilationUnit`: errors are visible this way and spaces can be put.

</details>

<details>
<summary>Solution</summary>

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

string source = """
    enum OrderStatus { New, Paid, Sent }
    """;
var type = CSharpSyntaxTree.ParseText(source).GetRoot().DescendantNodes().OfType<EnumDeclarationSyntax>().Single();
string name = type.Identifier.Text;
string arms = string.Concat(type.Members.Select(item => $"{name}.{item.Identifier.Text} => \"{item.Identifier.Text}\", "));
var extension = SyntaxFactory.ParseCompilationUnit($$"""
    static class {{name}}Text { public static string ToText(this {{name}} value) => value switch { {{arms}} _ => value.ToString() }; }
    """);
Console.WriteLine(extension.ContainsDiagnostics);
Console.WriteLine(extension.NormalizeWhitespace().ToFullString());
```

```text
False
static class OrderStatusText
{
    public static string ToText(this OrderStatus value) => value switch
    {
        OrderStatus.New => "New",
        OrderStatus.Paid => "Paid",
        OrderStatus.Sent => "Sent",
        _ => value.ToString()};
}
```

One wants to update such code on every change of the `enum`, and that is a task for a generator.

</details>
