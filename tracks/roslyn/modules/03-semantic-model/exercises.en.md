---
title: "Exercises: 03 · The semantic model"
lang: en
track: roslyn
kind: module
doc: exercises
slug: 03-semantic-model
part: 1
tags: [roslyn, semantic-model, symbols, csharp, data-flow]
versions: ".NET 11, Microsoft.CodeAnalysis.CSharp 5.13"
status: draft
updated: 2027-01-01
---

# Exercises: 03 · The semantic model

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; hints and solutions are under spoilers.

## 1. Money is decimal only

**Task:** find properties and fields of type `double` or `float` that have `price` in their name.

<details>
<summary>Hint</summary>

`GetMembers()` and `SpecialType`.

</details>

<details>
<summary>Solution</summary>

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

string source = """
    class Product { public double Price { get; set; } public decimal Cost { get; set; } public float oldPrice; public double Weight { get; set; } }
    """;
SyntaxTree tree = CSharpSyntaxTree.ParseText(source);
var references = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
    .Split(Path.PathSeparator).Select(path => MetadataReference.CreateFromFile(path));
var compilation = CSharpCompilation.Create("Shop", [tree], references);
foreach (ISymbol member in compilation.GetTypeByMetadataName("Product")!.GetMembers().Where(item => !item.IsImplicitlyDeclared))
{
    ITypeSymbol? type = member switch { IPropertySymbol property => property.Type, IFieldSymbol field => field.Type, _ => null };
    if (type?.SpecialType is SpecialType.System_Double or SpecialType.System_Single
        && member.Name.Contains("price", StringComparison.OrdinalIgnoreCase))
        Console.WriteLine($"{member}: use decimal instead of {type}");
}
```

```text
Product.Price: use decimal instead of double
Product.oldPrice: use decimal instead of float
```

`Weight` is a `double` too, but it is not money. Without the check of the name the rule would get in the way.

</details>

## 2. All handlers

**Task:** list the classes that implement `IHandler` directly or through an ancestor, except abstract ones.

<details>
<summary>Hint</summary>

`AllInterfaces` and not `Interfaces`.

</details>

<details>
<summary>Solution</summary>

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

string source = """
    interface IHandler { }
    abstract class Handler : IHandler { }
    class SaveOrder : Handler { }
    class PayOrder : IHandler { }
    class Cart { }
    """;
SyntaxTree tree = CSharpSyntaxTree.ParseText(source);
var references = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
    .Split(Path.PathSeparator).Select(path => MetadataReference.CreateFromFile(path));
var compilation = CSharpCompilation.Create("Shop", [tree], references);
INamedTypeSymbol handler = compilation.GetTypeByMetadataName("IHandler")!;
foreach (INamedTypeSymbol type in compilation.Assembly.GlobalNamespace.GetTypeMembers())
    if (type is { TypeKind: TypeKind.Class, IsAbstract: false } && type.AllInterfaces.Contains(handler, SymbolEqualityComparer.Default))
        Console.WriteLine(type);
```

```text
SaveOrder
PayOrder
```

This is how a generator builds registration in a dependency container without reflection.

</details>

## 3. A forgotten await

**Task:** find calls that returned a `Task` whose result is not used. An assignment `_ =` counts as deliberate.

<details>
<summary>Hint</summary>

A statement that consists of one call; the type of the result is `Task` or its descendant such as `Task<T>`.

</details>

<details>
<summary>Solution</summary>

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

string source = """
    using System.Threading.Tasks;
    class Order
    {
        Task SaveAsync() => Task.CompletedTask;
        void Log() { }
        async Task Run() { SaveAsync(); await SaveAsync(); Log(); _ = SaveAsync(); }
    }
    """;
SyntaxTree tree = CSharpSyntaxTree.ParseText(source);
var references = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
    .Split(Path.PathSeparator).Select(path => MetadataReference.CreateFromFile(path));
var compilation = CSharpCompilation.Create("Shop", [tree], references);
SemanticModel model = compilation.GetSemanticModel(tree);
INamedTypeSymbol task = compilation.GetTypeByMetadataName("System.Threading.Tasks.Task")!;
foreach (var statement in tree.GetRoot().DescendantNodes().OfType<ExpressionStatementSyntax>())
    if (statement.Expression is InvocationExpressionSyntax call && IsTask(model.GetTypeInfo(call).Type))
        Console.WriteLine($"not awaited: {call}");

bool IsTask(ITypeSymbol? type)
{
    for (; type is not null; type = type.BaseType)
        if (SymbolEqualityComparer.Default.Equals(type, task)) return true;
    return false;
}
```

```text
not awaited: SaveAsync()
```

`ValueTask` is a structure, it needs a separate check. The compiler warns about this itself (`CS4014`), but only in methods with `async`.

</details>

## 4. Methods nobody calls

**Task:** find the methods that nobody mentions. Which of those found must not be deleted?

<details>
<summary>Hint</summary>

The set of declared symbols minus the set of used ones.

</details>

<details>
<summary>Solution</summary>

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

string source = """
    class Cart { public void Clear() { } public int Count() => 0; void Old() { } }
    class Page { void Show(Cart cart) { cart.Count(); } }
    """;
SyntaxTree tree = CSharpSyntaxTree.ParseText(source);
var references = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
    .Split(Path.PathSeparator).Select(path => MetadataReference.CreateFromFile(path));
SemanticModel model = CSharpCompilation.Create("Shop", [tree], references).GetSemanticModel(tree);
var nodes = tree.GetRoot().DescendantNodes().ToArray();
var declared = nodes.OfType<MethodDeclarationSyntax>().Select(item => model.GetDeclaredSymbol(item)!);
var used = nodes.OfType<IdentifierNameSyntax>().Select(item => model.GetSymbolInfo(item).Symbol?.OriginalDefinition).OfType<IMethodSymbol>()
    .ToHashSet<IMethodSymbol>(SymbolEqualityComparer.Default);
foreach (var method in declared.Where(item => !used.Contains(item)))
    Console.WriteLine($"{method.ToDisplayString()}: {method.DeclaredAccessibility}");
```

```text
Cart.Clear(): Public
Cart.Old(): Private
Page.Show(Cart): Private
```

The private `Old` may be deleted. The public `Clear` may be called by other assemblies, reflection or a serializer: one compilation is not enough for a conclusion.

</details>
