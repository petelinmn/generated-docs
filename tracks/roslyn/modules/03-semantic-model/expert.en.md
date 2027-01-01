---
title: "03 · The semantic model: expert"
lang: en
track: roslyn
kind: module
doc: expert
slug: 03-semantic-model
part: 1
tags: [roslyn, semantic-model, symbols, csharp, data-flow]
versions: ".NET 11, Microsoft.CodeAnalysis.CSharp 5.13"
status: draft
updated: 2027-01-01
---

# 03 · The semantic model: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced theory](advanced.en.md) · **Time:** ~45 min

## When there is no symbol

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

string source = """
    using System.Collections.Generic;
    class Cart
    {
        List<int> ids = new();
        void Add(int a) { }
        void M() { Add("x"); Missing(); ids.Add(1); }
    }
    """;
SyntaxTree tree = CSharpSyntaxTree.ParseText(source);
var references = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
    .Split(Path.PathSeparator).Select(path => MetadataReference.CreateFromFile(path));
var compilation = CSharpCompilation.Create("Shop", [tree], references);
SemanticModel model = compilation.GetSemanticModel(tree);
var calls = tree.GetRoot().DescendantNodes().OfType<InvocationExpressionSyntax>().ToArray();

foreach (var call in calls.Take(2))
{
    SymbolInfo info = model.GetSymbolInfo(call);
    Console.WriteLine($"{call}: symbol {info.Symbol?.ToString() ?? "null"}, {info.CandidateReason}, candidates {info.CandidateSymbols.Length}");
}
var add = (IMethodSymbol)model.GetSymbolInfo(calls[2]).Symbol!;
ISymbol declared = compilation.GetTypeByMetadataName("System.Collections.Generic.List`1")!.GetMembers("Add").Single();
Console.WriteLine($"{add} = {declared}: {SymbolEqualityComparer.Default.Equals(add, declared)}");
Console.WriteLine($"through OriginalDefinition: {SymbolEqualityComparer.Default.Equals(add.OriginalDefinition, declared)}");
Console.WriteLine(compilation.GetTypeByMetadataName("List<int>") is null);
```

```text
Add("x"): symbol null, OverloadResolutionFailure, candidates 1
Missing(): symbol null, None, candidates 0
System.Collections.Generic.List<int>.Add(int) = System.Collections.Generic.List<T>.Add(T): False
through OriginalDefinition: True
True
```

- `Add("x")`: the method exists, the argument does not fit. `Symbol` is `null`, the reason is `OverloadResolutionFailure`, there is one candidate.
- `Missing()`: there is no such name at all, and no candidates either.
- `List<int>.Add` and `List<T>.Add` are different symbols: the first has a type substituted. The original declaration is `OriginalDefinition`; compare through it if the rule concerns any `List<T>`.
- `GetTypeByMetadataName` expects the name from the metadata: `` List`1 ``, and a nested type goes through `+`: `Shop.Cart+Line`.

## How the model is arranged

`GetSemanticModel` costs almost nothing. Binding runs on a question and is remembered at the level of a statement or a method body. Hence:

- ten questions about one method are cheaper than one question about each of ten;
- two models of one tree do not share memory: an analyzer takes `context.SemanticModel` and does not create a new one;
- symbols of declarations are common for the whole compilation, while local variables belong to a model;
- a model holds the whole compilation, so a cache is no place for it.

For imaginary code there are `GetSpeculativeSymbolInfo` and `TryGetSpeculativeSemanticModel`: "what would this expression mean here?". This is how a fix checks that a replacement does not change the chosen overload.

## Reference of symbols

| Interface | What | Useful |
|---|---|---|
| `INamedTypeSymbol` | a class, a structure, an interface, an `enum`, a delegate | `TypeArguments`, `Constructors`, `AllInterfaces`, `IsRecord` |
| `IMethodSymbol` | a method, a constructor, an operator, an accessor | `MethodKind`, `Parameters`, `ReturnType`, `IsExtensionMethod`, `ReducedFrom` |
| `IPropertySymbol`, `IFieldSymbol`, `IEventSymbol` | members | `Type`, `IsReadOnly`, `SetMethod` |
| `ILocalSymbol`, `IParameterSymbol` | variables, parameters | `Type`, `RefKind`, `HasExplicitDefaultValue` |
| `IArrayTypeSymbol`, `ITypeParameterSymbol` | `T[]`, `T` | `ElementType`; constraints |
| `INamespaceSymbol`, `IAssemblySymbol` | containers | `GetMembers()`, `GetTypeByMetadataName` |

Common to all: `Name`, `ContainingType`, `ContainingNamespace`, `DeclaredAccessibility`, `GetAttributes()`, `Locations`, `DeclaringSyntaxReferences`, `IsImplicitlyDeclared`.

## A name for output

| Call | `List<int>` |
|---|---|
| `Name` | `List` |
| `MetadataName` | `` List`1 `` |
| `ToDisplayString()` | `System.Collections.Generic.List<int>` |
| `ToDisplayString(SymbolDisplayFormat.MinimallyQualifiedFormat)` | `List<int>` |
| `ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat)` | `global::System.Collections.Generic.List<int>` |
| `GetDocumentationCommentId()` | `T:System.Collections.Generic.List{System.Int32}` or a similar notation for documentation |

Generators write types in the full form with `global::`: then the code does not depend on `using` and foreign names.

## Gotchas

- **An alias:** for `Clock` in `Clock.Now` the model returns the type itself; the alias object is given by `GetAliasInfo`.
- **An extension method** in the notation `items.Count()` is a "reduced" symbol: it has no `this` parameter. The original is `ReducedFrom`.
- **Partial classes:** a symbol has several `DeclaringSyntaxReferences`; a node from another file requires its own model.
- **A type from two assemblies:** `GetTypeByMetadataName` returns `null` if the name is ambiguous; all options are given by `GetTypesByMetadataName`.
- **Code with an error:** an unknown type is not `null` but an `IErrorTypeSymbol` with `TypeKind.Error`.
- **Implicit members:** the default constructor and the methods of a record are in `GetMembers()`; `IsImplicitlyDeclared` sifts them out.

## Interview questions

<details>
<summary>How does a symbol differ from a node?</summary>

A node is a place in the text of one file. A symbol is the thing: one for all mentions, and it exists even without source code.

</details>

<details>
<summary>How does `GetSymbolInfo` differ from `GetDeclaredSymbol`?</summary>

The first is for the use of a name, the second is for the place of a declaration.

</details>

<details>
<summary>Why must symbols not be compared with `==`?</summary>

That is a comparison of references. Symbols equal in meaning may be different objects, for example constructed generic types.

</details>

<details>
<summary>What is `OriginalDefinition`?</summary>

The declaration without substituted types: `List<T>.Add` for `List<int>.Add`.

</details>

<details>
<summary>How does `Type` differ from `ConvertedType`?</summary>

The own type of an expression and the type after the implicit conversion to the required one.

</details>

<details>
<summary>When is `Symbol` `null` while the code is almost right?</summary>

An overload is not chosen, there is no access, the name is ambiguous. The reason is in `CandidateReason`.

</details>

<details>
<summary>What is `IOperation` for?</summary>

To analyse the meaning independently of the notation and the language: calls, assignments, conversions.

</details>

<details>
<summary>Will the flow analysis find a `null` from another method?</summary>

No, it is within one method. Only the signature and attributes such as `NotNullWhen` are known about another.

</details>

<details>
<summary>How to check that a method overrides `ToString`?</summary>

`method.OverriddenMethod` and a climb up the chain to the method of `System.Object`.

</details>

<details>
<summary>How to speed up a rule based on semantics?</summary>

A cheap selection by the tree first, find the known types once per compilation, take the ready model.

</details>

## Code review checklist

- `SymbolEqualityComparer` compares symbols.
- Known types are taken through `GetTypeByMetadataName`, the result is checked for `null`.
- `OriginalDefinition` and `ReducedFrom` are taken into account.
- There is a selection by the tree before a question to the model.
- `Symbol == null` does not bring the code down.
- Models and symbols are not kept between compilations.
- Operations are chosen for meaning, nodes for form.

## Related materials

- [01 · The compiler as a library](../01-compiler-pipeline/overview.en.md)
- [02 · Syntax trees](../02-syntax-trees/overview.en.md)
- [C#: reflection and source generators](../../../csharp/modules/20-reflection-and-source-generators/overview.en.md)

## Sources

- [Work with semantics](https://learn.microsoft.com/dotnet/csharp/roslyn-sdk/work-with-semantics)
- [CandidateReason](https://learn.microsoft.com/dotnet/api/microsoft.codeanalysis.candidatereason)
- [SymbolDisplayFormat](https://learn.microsoft.com/dotnet/api/microsoft.codeanalysis.symboldisplayformat)
- [Compilation.GetTypeByMetadataName](https://learn.microsoft.com/dotnet/api/microsoft.codeanalysis.compilation.gettypebymetadataname)
