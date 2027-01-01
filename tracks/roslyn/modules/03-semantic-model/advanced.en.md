---
title: "03 · The semantic model: advanced"
lang: en
track: roslyn
kind: module
doc: advanced
slug: 03-semantic-model
part: 1
tags: [roslyn, semantic-model, symbols, csharp, data-flow]
versions: ".NET 11, Microsoft.CodeAnalysis.CSharp 5.13"
status: draft
updated: 2027-01-01
---

# 03 · The semantic model: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basic theory](basics.en.md) · **Time:** ~1 h

## The type and the converted type

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

string source = """
    class Cart
    {
        void M(int count, decimal price, string? name)
        {
            decimal total = count;
            double ratio = count / 2;
            object box = count;
            System.Func<int, int> twice = x => x * 2;
        }
    }
    """;
SyntaxTree tree = CSharpSyntaxTree.ParseText(source);
var references = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
    .Split(Path.PathSeparator).Select(path => MetadataReference.CreateFromFile(path));
SemanticModel model = CSharpCompilation.Create("Shop", [tree], references).GetSemanticModel(tree);
foreach (var value in tree.GetRoot().DescendantNodes().OfType<EqualsValueClauseSyntax>().Select(item => item.Value))
{
    TypeInfo info = model.GetTypeInfo(value);
    Console.WriteLine($"{value}: {info.Type?.ToDisplayString() ?? "no type"} -> {info.ConvertedType} ({model.GetConversion(value)})");
}
```

```text
count: int -> decimal (ImplicitNumeric)
count / 2: int -> double (ImplicitNumeric)
count: int -> object (Boxing)
x => x * 2: no type -> System.Func<int, int> (AnonymousFunction)
```

`TypeInfo.Type` is the own type of an expression, `ConvertedType` is the one the place requires. The difference shows a hidden conversion:

- `count / 2` is first computed as `int` and then became `double`: the fraction is lost. The rule "an integer division is assigned to a fractional number" is built on this;
- `object box = count` is boxing, an allocation;
- a lambda and `null` have no type of their own, `Type` is `null`.

## Data flow

The question "can this loop be moved into a method?" is a question about variables: what has to be passed and what returned.

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

string source = """
    class Cart
    {
        int Total(int[] prices, int discount)
        {
            int sum = 0;
            int unused = 5;
            foreach (var price in prices) { sum += price; if (price < 0) return -1; }
            return sum - discount;
        }
    }
    """;
SyntaxTree tree = CSharpSyntaxTree.ParseText(source);
var references = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
    .Split(Path.PathSeparator).Select(path => MetadataReference.CreateFromFile(path));
SemanticModel model = CSharpCompilation.Create("Shop", [tree], references).GetSemanticModel(tree);
var loop = tree.GetRoot().DescendantNodes().OfType<ForEachStatementSyntax>().Single();

DataFlowAnalysis data = model.AnalyzeDataFlow(loop)!;
Console.WriteLine($"comes in: {Names(data.DataFlowsIn)}; goes out: {Names(data.DataFlowsOut)}; written: {Names(data.WrittenInside)}");
ControlFlowAnalysis control = model.AnalyzeControlFlow(loop)!;
Console.WriteLine($"returns inside: {control.ReturnStatements.Length}, end is reachable: {control.EndPointIsReachable}");

var body = tree.GetRoot().DescendantNodes().OfType<MethodDeclarationSyntax>().Single().Body!;
data = model.AnalyzeDataFlow(body)!;
Console.WriteLine($"declared, never read: {Names(data.VariablesDeclared.Except(data.ReadInside, SymbolEqualityComparer.Default).OfType<ISymbol>())}");

static string Names(IEnumerable<ISymbol> symbols) => string.Join(", ", symbols.Select(item => item.Name));
```

```text
comes in: prices, sum; goes out: sum; written: sum, price
returns inside: 1, end is reachable: True
declared, never read: unused
```

- `DataFlowsIn` becomes the parameters, `DataFlowsOut` the result.
- `ReturnStatements` inside the loop gets in the way of extraction: `return` would leave the wrong method.
- Declared but not read is a superfluous variable.

The analysis works within one method and does not know values: the condition `if (price < 0)` is considered possible both ways.

## `IOperation`: meaning without form

The notations `items.Count() == 0`, `0 == Enumerable.Count(items)` and `items is []` are different trees. The layer of operations shows the code after binding: the call of an extension is already unfolded into an ordinary one, names are replaced with symbols.

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;

string source = """
    using System.Collections.Generic;
    using System.Linq;
    class Cart
    {
        bool A(List<int> items) => items.Count() == 0;
        bool B(List<int> items) => 0 == Enumerable.Count(items);
        void C(int x) { x += 5; x++; }
    }
    """;
SyntaxTree tree = CSharpSyntaxTree.ParseText(source);
var references = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
    .Split(Path.PathSeparator).Select(path => MetadataReference.CreateFromFile(path));
SemanticModel model = CSharpCompilation.Create("Shop", [tree], references).GetSemanticModel(tree);
foreach (var node in tree.GetRoot().DescendantNodes().OfType<ArrowExpressionClauseSyntax>())
{
    var invocation = model.GetOperation(node)!.Descendants().OfType<IInvocationOperation>().Single();
    Console.WriteLine($"{invocation.Syntax}: {invocation.TargetMethod.ContainingType.Name}.{invocation.TargetMethod.Name}, arguments: {invocation.Arguments.Length}");
}
foreach (var node in tree.GetRoot().DescendantNodes().OfType<ExpressionStatementSyntax>())
    Console.WriteLine($"{node.Expression}: {model.GetOperation(node.Expression)!.Kind}");
```

```text
items.Count(): Enumerable.Count, arguments: 1
Enumerable.Count(items): Enumerable.Count, arguments: 1
x += 5: CompoundAssignment
x++: Increment
```

- Both calls of `Count` are the same operation `IInvocationOperation` with a `TargetMethod` and one argument. By the tree two forms would have to be handled.
- `x += 5` and `x++` stayed different operations: the simplification does not reach the bytecode.

| | Nodes | `IOperation` |
|---|---|---|
| The form of notation | matters | hardly matters |
| C# and Visual Basic | different classes | common ones |
| Default and named arguments | look for them yourself | in `Arguments`, with `ArgumentKind` |
| Price | lower | higher: binding is needed |

If a rule is about calls, assignments and conversions, take operations. If it is about form, take nodes.

## The `null` check

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

string source = """
    #nullable enable
    class Cart
    {
        void M(string? note)
        {
            _ = note;
            if (note is null) return;
            _ = note;
        }
    }
    """;
SyntaxTree tree = CSharpSyntaxTree.ParseText(source);
var references = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
    .Split(Path.PathSeparator).Select(path => MetadataReference.CreateFromFile(path));
var compilation = CSharpCompilation.Create("Shop", [tree], references);
SemanticModel model = compilation.GetSemanticModel(tree);
foreach (var assignment in tree.GetRoot().DescendantNodes().OfType<AssignmentExpressionSyntax>())
    Console.WriteLine($"{assignment.Right}: {model.GetTypeInfo(assignment.Right).Nullability.FlowState}");

ITypeSymbol text = compilation.GetSpecialType(SpecialType.System_String);
ITypeSymbol nullable = text.WithNullableAnnotation(NullableAnnotation.Annotated);
Console.WriteLine($"{text.Equals(nullable, SymbolEqualityComparer.Default)} {text.Equals(nullable, SymbolEqualityComparer.IncludeNullability)}");
```

```text
note: MaybeNull
note: NotNull
True False
```

One variable, but after the `if` the compiler knows that it is not `null`. This is `Nullability.FlowState` of `GetTypeInfo`. The mark of the type itself is `NullableAnnotation` of the symbol. The default comparison does not take it into account: `string` and `string?` are equal; if the difference matters, there is `SymbolEqualityComparer.IncludeNullability`.

## Typical mistakes

| Mistake | What it threatens | The right way |
|---|---|---|
| `type.ToString() == "decimal"` | depends on the output format | `SpecialType.System_Decimal` |
| asking the model about every node | slow | sift by the tree first: the name `Now` |
| `GetMembers()` and expecting inherited ones | properties of ancestors are missed | walk `BaseType` |
| reading the `Type` of a lambda | `null` | `ConvertedType` |
| creating a compilation for every file | long, no types of neighbours | one compilation per project |

## Related materials

- [01 · The compiler as a library](../01-compiler-pipeline/overview.en.md)
- [02 · Syntax trees](../02-syntax-trees/overview.en.md)
- [C#: reflection and source generators](../../../csharp/modules/20-reflection-and-source-generators/overview.en.md)

## Sources

- [Data flow and control flow: SemanticModel](https://learn.microsoft.com/dotnet/api/microsoft.codeanalysis.semanticmodel)
- [IOperation](https://learn.microsoft.com/dotnet/api/microsoft.codeanalysis.ioperation)
- [CSharpExtensions.GetConversion](https://learn.microsoft.com/dotnet/api/microsoft.codeanalysis.csharp.csharpextensions.getconversion)
