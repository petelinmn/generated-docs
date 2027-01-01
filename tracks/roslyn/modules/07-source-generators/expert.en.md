---
title: "07 · Incremental generators: expert"
lang: en
track: roslyn
kind: module
doc: expert
slug: 07-source-generators
part: 2
tags: [roslyn, source-generators, incremental-generators, code-generation, csharp]
versions: ".NET 11, Microsoft.CodeAnalysis.CSharp 5.13"
status: draft
updated: 2027-01-01
---

# 07 · Incremental generators: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced theory](advanced.en.md) · **Time:** ~1 h

## When a generator fails

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
#:property RunAnalyzers=false
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

Run(new BrokenGenerator(), "class Cart { } class Order { }");
Run(new SameNameGenerator(), "class Cart { } class Order { }");

static void Run(IIncrementalGenerator generator, string source)
{
    var references = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
        .Split(Path.PathSeparator).Select(path => MetadataReference.CreateFromFile(path));
    var compilation = CSharpCompilation.Create("Shop", [CSharpSyntaxTree.ParseText(source, path: "Shop.cs")], references,
        new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
    GeneratorDriver driver = CSharpGeneratorDriver.Create(generator)
        .RunGeneratorsAndUpdateCompilation(compilation, out Compilation result, out ImmutableArray<Diagnostic> reported);
    foreach (SyntaxTree tree in driver.GetRunResult().GeneratedTrees)
        Console.WriteLine($"// {Path.GetFileName(tree.FilePath)}\n{tree}");
    foreach (Diagnostic diagnostic in reported.Concat(result.GetDiagnostics()).Where(item => item.Severity >= DiagnosticSeverity.Warning))
        Console.WriteLine(diagnostic);
}

[Generator]
class BrokenGenerator : IIncrementalGenerator
{
    public void Initialize(IncrementalGeneratorInitializationContext context) =>
        context.RegisterSourceOutput(context.CompilationProvider, (output, compilation) =>
            output.AddSource("Total.g.cs", $"// {compilation.GetTypeByMetadataName("Missing")!.Name}"));
}

[Generator]
class SameNameGenerator : IIncrementalGenerator
{
    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        var names = context.SyntaxProvider.CreateSyntaxProvider((node, _) => node is ClassDeclarationSyntax, (match, _) => ((ClassDeclarationSyntax)match.Node).Identifier.Text);
        context.RegisterSourceOutput(names, (output, name) => output.AddSource("Text.g.cs", $"// {name}"));
    }
}
```

```text
warning CS8785: Generator 'BrokenGenerator' failed to generate source. It will not contribute to the output and compilation errors may occur as a result. Exception was of type 'NullReferenceException' with message 'Object reference not set to an instance of an object.'.
System.NullReferenceException: Object reference not set to an instance of an object.
   at BrokenGenerator.<>c.<Initialize>b__0_0(SourceProductionContext output, Compilation compilation) in app.cs:line 30
   at Microsoft.CodeAnalysis.UserFunctionExtensions.<>c__DisplayClass3_0`2.<WrapUserAction>b__0(TInput1 input1, TInput2 input2, CancellationToken token)
-----

warning CS8785: Generator 'SameNameGenerator' failed to generate source. It will not contribute to the output and compilation errors may occur as a result. Exception was of type 'ArgumentException' with message 'The hintName 'Text.g.cs' of the added source file must be unique within a generator. (Parameter 'hintName')'.
System.ArgumentException: The hintName 'Text.g.cs' of the added source file must be unique within a generator. (Parameter 'hintName')
   at Microsoft.CodeAnalysis.AdditionalSourcesCollection.Add(String hintName, SourceText source)
   at Microsoft.CodeAnalysis.AbstractSourceOutputNode`1.AppendOutputs(IncrementalExecutionContext context, CancellationToken cancellationToken)
-----
```

An exception turns into the warning `CS8785`, and the generator adds **nothing**, not even the files created before the error. Then dozens of "type not found" errors appear, and the reason gets lost among them. Look for `CS8785` first; in a project make it an error: `<WarningsAsErrors>CS8785</WarningsAsErrors>`.

The second case is the same file name for two types. The namespace is included in the name.

## Edge cases

The `EnumText` generator from the basic theory is written for a simple enum. What breaks it:

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
#:property RunAnalyzers=false
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

var compilation = CSharpCompilation.Create("Shop", [CSharpSyntaxTree.ParseText("""
    enum State { New = 1, Created = 1 }
    class Outer { enum Inner { One } }
    static class Text { static string Of(State value) => value switch { State.New => "New", State.Created => "Created", _ => "" }; }
    """)], ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!).Split(Path.PathSeparator).Select(path => MetadataReference.CreateFromFile(path)),
    new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
foreach (Diagnostic diagnostic in compilation.GetDiagnostics()) Console.WriteLine(diagnostic);
INamedTypeSymbol inner = compilation.GetTypeByMetadataName("Outer+Inner")!;
Console.WriteLine($"{inner.ContainingNamespace.ToDisplayString()} | {inner.ContainingType} | {inner.Name}");
```

```text
(3,89): error CS8510: The pattern is unreachable. It has already been handled by a previous arm of the switch expression or it is impossible to match.
<global namespace> | Outer | Inner
```

- **Two names for one value.** The second arm of the `switch` is unreachable, the created code does not compile. Repeated values are dropped by `ConstantValue`.
- **A type without a namespace.** `ToDisplayString()` returns `<global namespace>`: check `IsGlobalNamespace`.
- **A nested type.** Without `ContainingType` the name is wrong: `Inner` instead of `Outer.Inner`. A private nested type is not accessible from a neighbouring class at all.
- **Names that are keywords.** A field `@class` has to be written with `@` in the text: `SyntaxFacts.GetKeywordKind` helps to recognise it.
- **Generic types.** Parameters and constraints are needed.

## A review example

In a PR a generator creates a `Print` method for every class. Remarks on `BadPrinter`:

1. **Important.** The name of the file and of the class is the short type name, and `DistinctBy` hides the clash: nothing is created for the second `Order`, and nobody learns about it.
2. **Important.** The created class lies outside the namespace, so `Order` is not found: the project does not build.
3. **Important.** `ClassDeclarationSyntax` nodes go along the pipeline, and `Collect` gathers all of them: an edit of any file recreates everything.
4. **Minor.** The type of a property is taken from the text: `DateTime` without a namespace.

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
#:property RunAnalyzers=false
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

const string Source = """
    using System;
    namespace Shop.Domain { public class Order { public DateTime Paid { get; set; } } }
    namespace Shop.Api { public class Order { public int Id { get; set; } } }
    """;
Console.WriteLine("=== before");
Run(new BadPrinter(), Source);
Console.WriteLine("=== after");
Run(new GoodPrinter(), Source);

static void Run(IIncrementalGenerator generator, string source)
{
    var references = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
        .Split(Path.PathSeparator).Select(path => MetadataReference.CreateFromFile(path));
    var compilation = CSharpCompilation.Create("Shop", [CSharpSyntaxTree.ParseText(source, path: "Shop.cs")], references,
        new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
    GeneratorDriver driver = CSharpGeneratorDriver.Create(generator)
        .RunGeneratorsAndUpdateCompilation(compilation, out Compilation result, out ImmutableArray<Diagnostic> reported);
    foreach (SyntaxTree tree in driver.GetRunResult().GeneratedTrees)
        Console.WriteLine($"// {Path.GetFileName(tree.FilePath)}\n{tree}");
    foreach (Diagnostic diagnostic in reported.Concat(result.GetDiagnostics()).Where(item => item.Severity >= DiagnosticSeverity.Warning))
        Console.WriteLine(diagnostic);
}

[Generator]
class BadPrinter : IIncrementalGenerator
{
    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        var types = context.SyntaxProvider.CreateSyntaxProvider((node, _) => node is ClassDeclarationSyntax, (match, _) => (ClassDeclarationSyntax)match.Node);
        context.RegisterSourceOutput(types.Collect(), (output, all) =>
        {
            foreach (var type in all.DistinctBy(item => item.Identifier.Text))
                output.AddSource(type.Identifier.Text + ".g.cs", $$"""
                    static class {{type.Identifier.Text}}Printer
                    {
                        public static string Print({{type.Identifier.Text}} value) => "{{string.Join(", ", type.Members.OfType<PropertyDeclarationSyntax>().Select(item => $"{item.Type} {item.Identifier.Text}"))}}";
                    }
                    """);
        });
    }
}

[Generator]
class GoodPrinter : IIncrementalGenerator
{
    record Model(string Namespace, string Name, string Properties);

    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        var models = context.SyntaxProvider.CreateSyntaxProvider((node, _) => node is ClassDeclarationSyntax, (match, token) =>
        {
            var type = (INamedTypeSymbol)match.SemanticModel.GetDeclaredSymbol(match.Node, token)!;
            return new Model(type.ContainingNamespace.ToDisplayString(), type.Name,
                string.Join(", ", type.GetMembers().OfType<IPropertySymbol>().Select(item => $"{item.Type} {item.Name}")));
        });
        context.RegisterSourceOutput(models, (output, model) => output.AddSource($"{model.Namespace}.{model.Name}Printer.g.cs", $$"""
            // <auto-generated/>
            namespace {{model.Namespace}}
            {
                internal static class {{model.Name}}Printer
                {
                    public static string Print({{model.Name}} value) => "{{model.Properties}}";
                }
            }
            """));
    }
}
```

```text
=== before
// Order.g.cs
static class OrderPrinter
{
    public static string Print(Order value) => "DateTime Paid";
}
app\BadPrinter\Order.g.cs(3,32): error CS0246: The type or namespace name 'Order' could not be found (are you missing a using directive or an assembly reference?)
=== after
// Shop.Domain.OrderPrinter.g.cs
// <auto-generated/>
namespace Shop.Domain
{
    internal static class OrderPrinter
    {
        public static string Print(Order value) => "System.DateTime Paid";
    }
}
// Shop.Api.OrderPrinter.g.cs
// <auto-generated/>
namespace Shop.Api
{
    internal static class OrderPrinter
    {
        public static string Print(Order value) => "int Id";
    }
}
```

The corrected variant builds and creates a file for each `Order`. The next step is a selection by an attribute instead of all classes of the project.

## Reference: what to register

| Method | When it runs | What it can do |
|---|---|---|
| `RegisterPostInitializationOutput` | once, before analysis | constant code; the other steps see it |
| `RegisterSourceOutput` | when data changes | files and diagnostics |
| `RegisterImplementationSourceOutput` | the same, but an editor may skip it | code that does not affect signatures |

`ForAttributeWithMetadataName` takes a name in metadata form: a nested type through `+`, a generic one with the number of parameters, `` Shop.MapAttribute`1 ``. `GeneratorAttributeSyntaxContext` has `TargetNode`, `TargetSymbol`, `SemanticModel` and `Attributes`.

## How the cache works

Every step keeps its past values. A new value is compared with the old one through `Equals`; if they are equal, the following steps do not run. Hence:

- `predicate` is repeated only for changed files, while `transform` is repeated for all selected nodes: the meaning of a node might have changed because of an edit in another file. The gain starts after it;
- a model is a `record` of strings, numbers and other such models;
- `ImmutableArray<T>` compares references to the array and not the elements.

Measurement and the price are in [module 09](../09-performance/overview.en.md), a check by a test is in [module 08](../08-testing/overview.en.md).

## Gotchas

- **There is no chain of generators.** If your code places `[JsonSerializable]`, the `System.Text.Json` generator does not see it.
- **An attribute created by a generator in two projects** with `InternalsVisibleTo` gives the warning `CS0436`. `AddEmbeddedAttributeDefinition` (Roslyn 4.14) or a separate assembly with attributes helps.
- **Visual Studio holds the generator assembly** loaded: after an edit the editor is restarted, or the check is done from the command line.
- **Files from `EmitCompilerGeneratedFiles`** inside the project folder but outside `obj` are compiled a second time: exclude them through `<Compile Remove="…" />`.
- **Dependencies** of a generator are packed next to it: they do not come by themselves.

## Interview questions

<details>
<summary>Can a generator change an existing method?</summary>

No, it only adds a file. Extension is done through `partial`, and a call is replaced by interceptors.

</details>

<details>
<summary>In what is `IIncrementalGenerator` better than `ISourceGenerator`?</summary>

A pipeline with a cache: only the changed part runs. The old interface ran as a whole on every edit.

</details>

<details>
<summary>Why must an `ISymbol` not be kept in a model?</summary>

Symbols belong to a compilation: after an edit they are different, the comparison does not work, and the old compilation stays in memory.

</details>

<details>
<summary>Why is `predicate` needed if there is `transform`?</summary>

It is called without a semantic model and cheaply drops unsuitable nodes.

</details>

<details>
<summary>Do generators see each other's code?</summary>

No. The exception is code from `RegisterPostInitializationOutput`.

</details>

<details>
<summary>A generator failed. What does a developer see?</summary>

The warning `CS8785` and errors about missing types.

</details>

<details>
<summary>In what is a generator better than reflection?</summary>

No price at run time, mistakes are visible at build time, trimming and Native AOT work.

</details>

<details>
<summary>How to pass a JSON schema to a generator?</summary>

`AdditionalFiles` and `AdditionalTextsProvider`.

</details>

<details>
<summary>Why is `global::` written in created code?</summary>

The name does not clash with the types and namespaces of the user.

</details>

<details>
<summary>How to debug a generator?</summary>

With a test on `CSharpGeneratorDriver`: an ordinary breakpoint. Or `Debugger.Launch()` in `Initialize`.

</details>

## Code review checklist

- There are no nodes, symbols, `Location` or ordinary collections in the model.
- The selection is by an attribute, `predicate` does no extra work.
- The file name is unique and includes the namespace.
- Type names have `global::`, strings are escaped.
- Nested and generic types and the global namespace are taken into account.
- Wrong data gives a diagnostic and not an exception.
- The result is the same for the same input.

## Related materials

- [03 · The semantic model](../03-semantic-model/overview.en.md)
- [05 · Analyzers](../05-analyzers/overview.en.md)
- [C#: reflection and source generators](../../../csharp/modules/20-reflection-and-source-generators/overview.en.md)

## Sources

- [Incremental generators](https://github.com/dotnet/roslyn/blob/main/docs/features/incremental-generators.md)
- [Incremental generators cookbook](https://github.com/dotnet/roslyn/blob/main/docs/features/incremental-generators.cookbook.md)
- [SyntaxValueProvider.ForAttributeWithMetadataName](https://learn.microsoft.com/dotnet/api/microsoft.codeanalysis.syntaxvalueprovider.forattributewithmetadataname)
