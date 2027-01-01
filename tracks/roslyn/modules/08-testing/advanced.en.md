---
title: "08 · Testing: advanced"
lang: en
track: roslyn
kind: module
doc: advanced
slug: 08-testing
part: 2
tags: [roslyn, testing, analyzers, source-generators, snapshot-testing, xunit]
versions: ".NET 11, Microsoft.CodeAnalysis.Testing 1.1.4, xUnit v3 4.0"
status: draft
updated: 2027-01-01
---

# 08 · Testing: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basic theory](basics.en.md) · **Time:** ~45 min

## How to read a report

The examples below are single-file programs: without xUnit a test throws an `InvalidOperationException` with a report. The line `PublishAot=false` is needed because the library creates types at run time.

```csharp
#:package Microsoft.CodeAnalysis.CSharp.Analyzer.Testing@1.1.4
#:package Microsoft.CodeAnalysis.CSharp.Workspaces@5.13.0
#:package System.Security.Cryptography.Pkcs@11.*
#:property RunAnalyzers=false
#:property PublishAot=false
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Testing;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Testing;

foreach (string source in new[]
{
    "class [|order|] { }",
    "class {|#0:order|} { }",
    "class order { }",
    "class [|order|] { Cart cart; }",
})
{
    var test = new CSharpAnalyzerTest<NameAnalyzer, DefaultVerifier> { TestCode = source };
    if (source.Contains("#0"))
        test.ExpectedDiagnostics.Add(new DiagnosticResult("SHOP007", DiagnosticSeverity.Warning).WithLocation(0).WithArguments("Order"));
    try { await test.RunAsync(); Console.WriteLine($"OK    {source}"); }
    catch (InvalidOperationException error) { Console.WriteLine($"FAIL  {source}\n{error.Message.Trim()}"); }
}

[DiagnosticAnalyzer(LanguageNames.CSharp)]
class NameAnalyzer : DiagnosticAnalyzer
{
    static readonly DiagnosticDescriptor Rule = new("SHOP007", "Class name", "Class '{0}' must start with a capital letter", "Naming", DiagnosticSeverity.Warning, true);
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => [Rule];
    public override void Initialize(AnalysisContext context)
    {
        context.EnableConcurrentExecution();
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.RegisterSymbolAction(symbol =>
        {
            if (char.IsLower(symbol.Symbol.Name[0]))
                symbol.ReportDiagnostic(Diagnostic.Create(Rule, symbol.Symbol.Locations[0], symbol.Symbol.Name));
        }, SymbolKind.NamedType);
    }
}
```

```text
OK    class [|order|] { }
FAIL  class {|#0:order|} { }
Expected diagnostic message arguments to match

Expected diagnostic:
    // /0/Test0.cs(1,7,1,12): warning SHOP007
VerifyCS.Diagnostic().WithSpan(1, 7, 1, 12).WithArguments("Order"),

Actual diagnostic:
    // /0/Test0.cs(1,7): warning SHOP007: Class 'order' must start with a capital letter
VerifyCS.Diagnostic().WithSpan(1, 7, 1, 12).WithArguments("order"),
FAIL  class order { }
Mismatch between number of diagnostics returned, expected "0" actual "1"

Diagnostics:
// /0/Test0.cs(1,7): warning SHOP007: Class 'order' must start with a capital letter
VerifyCS.Diagnostic().WithSpan(1, 7, 1, 12).WithArguments("order"),
FAIL  class [|order|] { Cart cart; }
Mismatch between number of diagnostics returned, expected "1" actual "2"

Diagnostics:
// /0/Test0.cs(1,7): warning SHOP007: Class 'order' must start with a capital letter
VerifyCS.Diagnostic().WithSpan(1, 7, 1, 12).WithArguments("order"),
// /0/Test0.cs(1,15): error CS0246: The type or namespace name 'Cart' could not be found (are you missing a using directive or an assembly reference?)
DiagnosticResult.CompilerError("CS0246").WithSpan(1, 15, 1, 19).WithArguments("Cart"),
```

Four cases:

1. The place matches, the test passed.
2. The place is right, but the argument of the message is different. This catches a `'{0}'` with a wrong name.
3. The markup was forgotten. The report gives a ready line `WithSpan(...)`.
4. The sample does not compile: the type `Cart` is not declared. A compiler error counts as an extra diagnostic.

## Markup

| Notation | Meaning |
|---|---|
| `[\|code\|]` | a diagnostic of the only rule |
| `{\|SHOP001:code\|}` | a diagnostic with this id |
| `{\|#0:code\|}` | a place with a number; the details are in `ExpectedDiagnostics` |
| `$$` | the position of the cursor (for refactorings) |

A compiler id can be expected too: `{|CS0246:Cart|}`. It is needed for samples with errors.

## Options of a rule

```csharp
#:package Microsoft.CodeAnalysis.CSharp.Analyzer.Testing@1.1.4
#:package Microsoft.CodeAnalysis.CSharp.Workspaces@5.13.0
#:package System.Security.Cryptography.Pkcs@11.*
#:property RunAnalyzers=false
#:property PublishAot=false
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Testing;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Testing;

foreach (var (limit, source) in new[]
{
    ("2", "class Cart { void [|Add|](int a, int b, int c) { } }"),
    ("3", "class Cart { void Add(int a, int b, int c) { } }"),
    ("many", "class Cart { void Add(int a, int b, int c) { } }"),
})
{
    var test = new CSharpAnalyzerTest<ParameterCountAnalyzer, DefaultVerifier>
    {
        TestState =
        {
            Sources = { source },
            AnalyzerConfigFiles = { ("/.editorconfig", $"root = true\n[*.cs]\nshop.max_parameters = {limit}\n") },
        },
    };
    await test.RunAsync();
    Console.WriteLine($"max_parameters = {limit}: passed");
}

[DiagnosticAnalyzer(LanguageNames.CSharp)]
class ParameterCountAnalyzer : DiagnosticAnalyzer
{
    static readonly DiagnosticDescriptor Rule = new("SHOP003", "Too many parameters", "'{0}' has too many parameters", "Design", DiagnosticSeverity.Warning, true);
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => [Rule];
    public override void Initialize(AnalysisContext context)
    {
        context.EnableConcurrentExecution();
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.RegisterSymbolAction(symbol =>
        {
            var method = (IMethodSymbol)symbol.Symbol;
            if (method.Locations[0].SourceTree is not { } tree) return;
            AnalyzerConfigOptions options = symbol.Options.AnalyzerConfigOptionsProvider.GetOptions(tree);
            int limit = options.TryGetValue("shop.max_parameters", out string? text) && int.TryParse(text, out int value) ? value : 4;
            if (method.Parameters.Length > limit)
                symbol.ReportDiagnostic(Diagnostic.Create(Rule, method.Locations[0], method.Name));
        }, SymbolKind.Method);
    }
}
```

```text
max_parameters = 2: passed
max_parameters = 3: passed
max_parameters = many: passed
```

The last case is a wrong value: the rule did not fail and took the default limit. `TestState` also has `AdditionalFiles`, `AdditionalReferences` and `OutputKind`; the last is needed for top-level code.

Language options are changed through `SolutionTransforms`: the C# version, `nullable`, `#if` symbols.

## A generator: exact comparison

```csharp
#:package Microsoft.CodeAnalysis.CSharp.SourceGenerators.Testing@1.1.4
#:package Microsoft.CodeAnalysis.CSharp.Workspaces@5.13.0
#:package System.Security.Cryptography.Pkcs@11.*
#:property RunAnalyzers=false
#:property PublishAot=false
using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.CSharp.Testing;
using Microsoft.CodeAnalysis.Testing;
using Microsoft.CodeAnalysis.Text;

foreach (string name in new[] { "Cart", "Basket" })
{
    var test = new CSharpSourceGeneratorTest<NameGenerator, DefaultVerifier>
    {
        TestState =
        {
            Sources = { "partial class Cart { string Show() => TypeName; }" },
            GeneratedSources = { (typeof(NameGenerator), "Cart.g.cs", SourceText.From($"partial class Cart {{ public const string TypeName = \"{name}\"; }}", Encoding.UTF8)) },
        },
    };
    try { await test.RunAsync(); Console.WriteLine("passed"); }
    catch (InvalidOperationException error) { Console.WriteLine(error.Message.Trim()); }
}

[Generator]
public class NameGenerator : IIncrementalGenerator
{
    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        var names = context.SyntaxProvider.CreateSyntaxProvider((node, _) => node is ClassDeclarationSyntax, (match, _) => ((ClassDeclarationSyntax)match.Node).Identifier.Text);
        context.RegisterSourceOutput(names, (output, name) => output.AddSource($"{name}.g.cs", SourceText.From($"partial class {name} {{ public const string TypeName = \"{name}\"; }}", Encoding.UTF8)));
    }
}
```

```text
passed
Context: Source generator application
Context: Verifying source generated files
content of 'app\NameGenerator\Cart.g.cs' did not match. Diff shown with expected as baseline:
-partial class Cart { public const string TypeName = "Basket"; }
+partial class Cart { public const string TypeName = "Cart"; }
```

The second pass deliberately expects another name: the report shows the difference line by line. The file name, the text and the encoding are compared, so both the generator and the test pass a `SourceText` with `Encoding.UTF8`.

The way is good for short files. For long ones the expected text in a test is inconvenient to maintain.

## A generator: snapshots

A snapshot is the expected text in a separate file that a human has read and accepted once.

`app.cs`:

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
#:property RunAnalyzers=false
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

var compilation = CSharpCompilation.Create("Shop", [CSharpSyntaxTree.ParseText("partial class Cart { } partial class Order { }")]);
GeneratorDriver driver = CSharpGeneratorDriver.Create(new NameGenerator()).RunGenerators(compilation);
string actual = string.Join("\n", driver.GetRunResult().GeneratedTrees.Select(tree => $"// {Path.GetFileName(tree.FilePath)}\n{tree}"));
Console.WriteLine(Snapshot.Matches("names", actual) ? "passed" : "FAILED: compare names.received.txt with names.verified.txt");

static class Snapshot
{
    public static bool Matches(string name, string actual)
    {
        string verified = $"{name}.verified.txt", received = $"{name}.received.txt";
        if (File.Exists(verified) && File.ReadAllText(verified).ReplaceLineEndings() == actual.ReplaceLineEndings())
        {
            File.Delete(received);
            return true;
        }
        File.WriteAllText(received, actual);
        return false;
    }
}

[Generator]
class NameGenerator : IIncrementalGenerator
{
    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        var names = context.SyntaxProvider.CreateSyntaxProvider((node, _) => node is ClassDeclarationSyntax, (match, _) => ((ClassDeclarationSyntax)match.Node).Identifier.Text);
        context.RegisterSourceOutput(names, (output, name) => output.AddSource($"{name}.g.cs", $"partial class {name} {{ public const string TypeName = \"{name}\"; }}"));
    }
}
```

```text
FAILED: compare names.received.txt with names.verified.txt
```

The first run: there is no snapshot, the test failed and wrote the received text. We read it, accept it and run again:

```bash
cat names.received.txt; echo
mv names.received.txt names.verified.txt   # a human has read it and agrees
dotnet run app.cs
```

```text
// Cart.g.cs
partial class Cart { public const string TypeName = "Cart"; }
// Order.g.cs
partial class Order { public const string TypeName = "Order"; }
passed
```

- The file `*.verified.txt` is kept in the repository: a change of the created code is visible in a PR.
- `*.received.txt` is added to `.gitignore`.
- A snapshot checks "has not changed" and not "is right". Accepting a mistake is as easy as accepting a right text.

A ready library for this is Verify with the package `Verify.SourceGenerators`: it opens the comparison and manages the files itself. Version 33 requires a sponsorship or grounds for an exemption to be stated at build time, so read the terms first.

## Typical mistakes

| Mistake | What it threatens | The right way |
|---|---|---|
| a snapshot instead of a check of the build | the created code does not compile, the test is green | check the compilation too |
| accepting snapshots without looking | a mistake is fixed in place | read the difference in a PR |
| `WithSpan` with line numbers | an empty line breaks the test | markup |
| checking `GetMessage()` in the system language | fails on a colleague's machine | compare the id and the arguments |
| one test for the whole rule | it is unclear what broke | one case, one test |

## Related materials

- [05 · Analyzers](../05-analyzers/overview.en.md)
- [06 · Code fixes](../06-code-fixes/overview.en.md)
- [07 · Incremental generators](../07-source-generators/overview.en.md)

## Sources

- [Microsoft.CodeAnalysis.Testing](https://github.com/dotnet/roslyn/blob/main/src/RoslynSdk/Microsoft.CodeAnalysis.Testing/README.md)
- [Testing source generators: cookbook](https://github.com/dotnet/roslyn/blob/main/docs/features/source-generators.cookbook.md#unit-testing-of-generators)
- [Verify: maintenance fee](https://github.com/VerifyTests/Verify/blob/main/docs/maintenance-fee.md)
