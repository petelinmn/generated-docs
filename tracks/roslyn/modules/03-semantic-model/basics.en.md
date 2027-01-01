---
title: "03 · The semantic model: basics"
lang: en
track: roslyn
kind: module
doc: basics
slug: 03-semantic-model
part: 1
tags: [roslyn, semantic-model, symbols, csharp, data-flow]
versions: ".NET 11, Microsoft.CodeAnalysis.CSharp 5.13"
status: draft
updated: 2027-01-01
---

# 03 · The semantic model: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [syntax trees](../02-syntax-trees/overview.en.md) · **Time:** ~1 h

## What this module is about

The shop sells in different countries, and `DateTime.Now` in orders led to confusion with time zones. The rule: take time only through `TimeProvider`. [The tree](../02-syntax-trees/overview.en.md) finds the text `DateTime.Now` but misses the alias `Clock.Now` and blames a foreign class with the same name. Meaning is needed, not notation.

After the module the reader can:

- find out which method exactly is called and what type an expression has;
- study types: ancestors, interfaces, properties;
- write a rule that a coincidence of names will not fool.

## Model: names and people

The text of a contract says "Smith". There are many of them, and only the card index tells who is meant. The tree is the text of the contract, a symbol is the card of a person. "Smith", "the director" and "the former" in different lines may point to one card, and two "Smiths" to different ones.

```mermaid
flowchart LR
  N1["node: Clock.Now"] -->|GetSymbolInfo| S["symbol: the property<br>System.DateTime.Now"]
  N2["node: System.DateTime.Now"] -->|GetSymbolInfo| S
  N3["node: Shop.DateTime.Now"] -->|GetSymbolInfo| X["another symbol:<br>Shop.DateTime.Now"]
```

The compilation builds the card index: it needs all files and [references](../01-compiler-pipeline/overview.en.md). That is why the model is taken from it: `compilation.GetSemanticModel(tree)`.

## Three questions to the model

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

string source = """
    using System;
    using System.Collections.Generic;
    class DateTime { public static string Now => "fake"; }
    class Order
    {
        List<decimal> prices = [];
        void Save(int id) { }
        void Save(string name) { }
        void Run()
        {
            Save("tea");
            prices.Add(5);
            var first = DateTime.Now;
            var second = System.DateTime.Now;
        }
    }
    """;
SyntaxTree tree = CSharpSyntaxTree.ParseText(source);
var references = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
    .Split(Path.PathSeparator).Select(path => MetadataReference.CreateFromFile(path));
var compilation = CSharpCompilation.Create("Shop", [tree], references);
SemanticModel model = compilation.GetSemanticModel(tree);

foreach (var call in tree.GetRoot().DescendantNodes().OfType<InvocationExpressionSyntax>())
    Console.WriteLine($"{call}  ->  {model.GetSymbolInfo(call).Symbol}");
foreach (var variable in tree.GetRoot().DescendantNodes().OfType<VariableDeclaratorSyntax>().Where(item => item.Parent!.Parent is LocalDeclarationStatementSyntax))
    Console.WriteLine($"{variable}  ->  {((ILocalSymbol)model.GetDeclaredSymbol(variable)!).Type}");
```

```text
Save("tea")  ->  Order.Save(string)
prices.Add(5)  ->  System.Collections.Generic.List<decimal>.Add(decimal)
first = DateTime.Now  ->  string
second = System.DateTime.Now  ->  System.DateTime
```

- `GetSymbolInfo(call)` found the right overload: for `"tea"` it is `Save(string)` and not `Save(int)`.
- `prices.Add` is a method of `List<decimal>`, it is described in an assembly and there is no source. The symbol exists all the same.
- The same text `DateTime.Now` gave `string`: the nearest class `DateTime` is our own. The full name leads to the system one.
- `GetDeclaredSymbol` is applied to a declaration: here to a variable. This is how the type behind `var` is found out.

| Question | Method | To which node |
|---|---|---|
| what does this name or call denote? | `GetSymbolInfo` | a use |
| what is declared here? | `GetDeclaredSymbol` | a declaration |
| what type does the expression have? | `GetTypeInfo` | an expression |

## A rule that cannot be fooled

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

string source = """
    using Clock = System.DateTime;
    class Order
    {
        object created = Clock.Now;
        object fake = Shop.DateTime.Now;
        object utc = System.DateTime.UtcNow;
    }
    namespace Shop { class DateTime { public static int Now => 0; } }
    """;
SyntaxTree tree = CSharpSyntaxTree.ParseText(source);
var references = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
    .Split(Path.PathSeparator).Select(path => MetadataReference.CreateFromFile(path));
var compilation = CSharpCompilation.Create("Shop", [tree], references);
SemanticModel model = compilation.GetSemanticModel(tree);

ISymbol now = compilation.GetTypeByMetadataName("System.DateTime")!.GetMembers("Now").Single();
foreach (var access in tree.GetRoot().DescendantNodes().OfType<MemberAccessExpressionSyntax>())
    if (SymbolEqualityComparer.Default.Equals(model.GetSymbolInfo(access).Symbol, now))
        Console.WriteLine($"local time: {access}");
```

```text
local time: Clock.Now
```

- The needed symbol is taken from the compilation: `GetTypeByMetadataName("System.DateTime")`, then `GetMembers("Now")`.
- Every access through a dot is turned into a symbol and compared.
- The alias `Clock` is recognised, our own `Shop.DateTime` is not touched, `UtcNow` is another property.

`SymbolEqualityComparer.Default` compares symbols by their essence. The `==` operator compares references to objects and sometimes gives a false "not equal".

## What a symbol knows

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

string source = """
    namespace Shop;
    public interface IPriced { decimal Price { get; } }
    public record Product(string Name, decimal Price) : IPriced;
    public class Gift : Product { public Gift() : base("gift", 0) { } public string? Note { get; init; } }
    """;
var references = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
    .Split(Path.PathSeparator).Select(path => MetadataReference.CreateFromFile(path));
var compilation = CSharpCompilation.Create("Shop", [CSharpSyntaxTree.ParseText(source)], references);
INamedTypeSymbol gift = compilation.GetTypeByMetadataName("Shop.Gift")!;

Console.WriteLine($"{gift.Name}, {gift.TypeKind}, {gift.DeclaredAccessibility}, namespace {gift.ContainingNamespace}");
Console.WriteLine($"base: {gift.BaseType}");
Console.WriteLine($"interfaces: {string.Join(", ", gift.AllInterfaces.Select(item => item.Name))}");
for (INamedTypeSymbol? type = gift; type is { SpecialType: not SpecialType.System_Object }; type = type.BaseType)
    foreach (IPropertySymbol property in type.GetMembers().OfType<IPropertySymbol>().Where(item => item.DeclaredAccessibility == Accessibility.Public))
        Console.WriteLine($"  {property.Type} {property.Name} from {type.Name}");
```

```text
Gift, Class, Public, namespace Shop
base: Shop.Product
interfaces: IPriced, IEquatable
  string? Note from Gift
  string Name from Product
  decimal Price from Product
```

- `BaseType` and `AllInterfaces` show inheritance, including the indirect one. `IEquatable` was added by the compiler: that is how records are made.
- `GetMembers()` returns only what is declared in the type itself. The inherited part is collected by going up `BaseType`.
- `SpecialType` is a quick way to recognise `object`, `string`, `decimal` without a search by name.

Generators stand on such a traversal: they read the properties of a type and write the conversion code.

## When to use

**Fits:** forbidding a specific method, checking the types of parameters, searching for implementations of an interface, unused methods.

**Does not fit, better take something else:**

- style, nesting, comments → [the tree](../02-syntax-trees/overview.en.md): faster and without references;
- a value at run time → a debugger, tests.

| | `SemanticModel` | Tree | Reflection |
|---|---|---|---|
| Sees types | yes | no | yes |
| Sees method bodies | yes | yes | no |
| Works while the code is not built | yes | yes | no |
| Reads `internal` and `private` | yes | yes | with special flags |
| The code has to be run | no | no | yes |

## Try it yourself

<details>
<summary>Add `using static System.DateTime;` and an access `Now` to the source of the rule. Will the program find it?</summary>

No: it is an `IdentifierNameSyntax`, and only accesses through a dot are enumerated. Enumerating `IdentifierNameSyntax` is more reliable: the name `Now` is present in both notations.

</details>

<details>
<summary>In the first example replace `Save("tea")` with `Save(5m)`. What is printed?</summary>

An empty place: there is no suitable overload, `Symbol` is `null`. The options lie in `CandidateSymbols`.

</details>

<details>
<summary>Remove `references`. What becomes of `prices.Add(5)`?</summary>

The symbol will be `null`: the compilation does not know `List<T>`.

</details>

## Common mistakes

- ❌ `symbol.Name == "Now"` → ✅ compare the whole symbol through `SymbolEqualityComparer`.
- ❌ `GetSymbolInfo` for a declaration → ✅ `GetDeclaredSymbol`.
- ❌ Taking the model of one tree for a node from another → ✅ `compilation.GetSemanticModel(node.SyntaxTree)`.

## Summary

- A symbol is the thing, a node is the notation.
- Three questions: a use, a declaration, a type.
- A known type is taken through `GetTypeByMetadataName`.
- `null` instead of a symbol is an ordinary answer for code with an error.

**Next:** the places are found, it is time to change the code. How to correct an immutable tree is in [module 04](../04-rewriting-code/overview.en.md).

## Related materials

- [01 · The compiler as a library](../01-compiler-pipeline/overview.en.md)
- [02 · Syntax trees](../02-syntax-trees/overview.en.md)
- [C#: reflection and source generators](../../../csharp/modules/20-reflection-and-source-generators/overview.en.md)

## Sources

- [Work with semantics](https://learn.microsoft.com/dotnet/csharp/roslyn-sdk/work-with-semantics)
- [Get started with semantic analysis](https://learn.microsoft.com/dotnet/csharp/roslyn-sdk/get-started/semantic-analysis)
- [SymbolEqualityComparer](https://learn.microsoft.com/dotnet/api/microsoft.codeanalysis.symbolequalitycomparer)
