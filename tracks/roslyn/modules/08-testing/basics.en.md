---
title: "08 · Testing: basics"
lang: en
track: roslyn
kind: module
doc: basics
slug: 08-testing
part: 2
tags: [roslyn, testing, analyzers, source-generators, snapshot-testing, xunit]
versions: ".NET 11, Microsoft.CodeAnalysis.Testing 1.1.4, xUnit v3 4.0"
status: draft
updated: 2027-01-01
---

# 08 · Testing: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [analyzers](../05-analyzers/overview.en.md), [code fixes](../06-code-fixes/overview.en.md), [generators](../07-source-generators/overview.en.md) · **Time:** ~45 min

## What this module is about

[The rule `SHOP002`](../05-analyzers/overview.en.md) looks for `DateTime.Now`, and [the fix](../06-code-fixes/overview.en.md) changes it to `TimeProvider`. A mistake in them is noticed by the whole team at once: a false remark stops someone else's build, a wrong edit spoils someone else's code. At the same time they are convenient to check: the input is text, the output is a list of diagnostics or a new text. No database, no network.

After the module the reader can:

- write a test in which the place of the mistake is marked in the code;
- check a fix, "fix all" included;
- choose samples on which the rule has to be silent.

## Model: a dictation with a key

A teacher gives a dictation and holds a key: the same text with the mistakes underlined. The checker (the rule) underlines on their own, then the sheets are compared. It is bad both to miss a mistake and to underline a right word. The markup `[|…|]` in a test is the underlining from the key.

```mermaid
flowchart LR
  T["text with markup"] -->|remove the brackets| C["code"]
  T -->|places of the brackets| E["expected diagnostics"]
  C --> A["analyzer"] --> F["found diagnostics"]
  E --> V{"equal?"}
  F --> V
```

## Preparation

A folder with three parts: the run configuration, the rule and the tests.

`global.json`:

```json
{ "test": { "runner": "Microsoft.Testing.Platform" } }
```

`Shop.Rules/Shop.Rules.csproj`:

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>netstandard2.0</TargetFramework>
    <LangVersion>latest</LangVersion>
    <Nullable>enable</Nullable>
    <EnforceExtendedAnalyzerRules>true</EnforceExtendedAnalyzerRules>
    <NoWarn>$(NoWarn);RS2008;RS1038</NoWarn>
  </PropertyGroup>
  <ItemGroup>
    <PackageReference Include="Microsoft.CodeAnalysis.CSharp.Workspaces" Version="5.0.0" PrivateAssets="all" />
  </ItemGroup>
</Project>
```

The rule and the fix are in one assembly here to keep the example shorter; `RS1038` warns about exactly that. For shipping they are separated, see [module 10](../10-packaging/overview.en.md).

`Shop.Rules/LocalTime.cs`:

```csharp
using System.Collections.Immutable;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;
using Microsoft.CodeAnalysis.Simplification;

namespace Shop.Rules;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class LocalTimeAnalyzer : DiagnosticAnalyzer
{
    private static readonly DiagnosticDescriptor Rule = new("SHOP002", "Local time", "Take the time from TimeProvider instead of '{0}'", "Reliability", DiagnosticSeverity.Warning, true);
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => ImmutableArray.Create(Rule);

    public override void Initialize(AnalysisContext context)
    {
        context.EnableConcurrentExecution();
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.RegisterOperationAction(operation =>
        {
            IPropertySymbol property = ((IPropertyReferenceOperation)operation.Operation).Property;
            if (property.Name == "Now" && property.ContainingType.SpecialType == SpecialType.System_DateTime)
                operation.ReportDiagnostic(Diagnostic.Create(Rule, operation.Operation.Syntax.GetLocation(), property.ToDisplayString()));
        }, OperationKind.PropertyReference);
    }
}

[ExportCodeFixProvider(LanguageNames.CSharp)]
public sealed class LocalTimeFix : CodeFixProvider
{
    public override ImmutableArray<string> FixableDiagnosticIds => ImmutableArray.Create("SHOP002");
    public override FixAllProvider GetFixAllProvider() => WellKnownFixAllProviders.BatchFixer;

    public override async Task RegisterCodeFixesAsync(CodeFixContext context)
    {
        SyntaxNode root = (await context.Document.GetSyntaxRootAsync(context.CancellationToken).ConfigureAwait(false))!;
        SyntaxNode access = root.FindNode(context.Span, getInnermostNodeForTie: true);
        context.RegisterCodeFix(CodeAction.Create("Use TimeProvider", _ =>
        {
            SyntaxNode value = SyntaxFactory.ParseExpression("global::System.TimeProvider.System.GetUtcNow().UtcDateTime")
                .WithTriviaFrom(access).WithAdditionalAnnotations(Simplifier.Annotation);
            return Task.FromResult(context.Document.WithSyntaxRoot(root.ReplaceNode(access, value)));
        }, equivalenceKey: "UseTimeProvider"), context.Diagnostics);
    }
}
```

The test project:

`Shop.Rules.Tests/Shop.Rules.Tests.csproj`:

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net11.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
  </PropertyGroup>
  <ItemGroup>
    <PackageReference Include="xunit.v3" Version="4.0.4" />
    <PackageReference Include="Microsoft.CodeAnalysis.CSharp.CodeFix.Testing" Version="1.1.4" />
    <PackageReference Include="Microsoft.CodeAnalysis.CSharp.Workspaces" Version="5.13.0" />
    <PackageReference Include="System.Security.Cryptography.Pkcs" Version="11.*" />
    <Using Include="Xunit" />
    <ProjectReference Include="../Shop.Rules/Shop.Rules.csproj" />
  </ItemGroup>
</Project>
```

- It is an ordinary `net11.0` project; the rule is connected by a plain reference without `OutputItemType`: the tests need its classes.
- `Microsoft.CodeAnalysis.CSharp.Workspaces` is given explicitly. Otherwise the testing library takes a very old version of the compiler that does not understand new syntax.
- `System.Security.Cryptography.Pkcs` is given to replace an outdated version with a known vulnerability brought in by the testing library.

## Tests

`Shop.Rules.Tests/LocalTimeTests.cs`:

```csharp
using Microsoft.CodeAnalysis.CSharp.Testing;
using Microsoft.CodeAnalysis.Testing;
using Shop.Rules;

namespace Shop.Rules.Tests;

public class LocalTimeTests
{
    private static Task Check(string source, string? fixedSource = null)
    {
        var test = new CSharpCodeFixTest<LocalTimeAnalyzer, LocalTimeFix, DefaultVerifier>
        {
            TestCode = source,
            ReferenceAssemblies = ReferenceAssemblies.Net.Net90,
        };
        if (fixedSource is not null) test.FixedCode = fixedSource;
        return test.RunAsync(TestContext.Current.CancellationToken);
    }

    [Fact]
    public Task Local_time_is_replaced() => Check(
        """
        using System;
        class Order { DateTime created = [|DateTime.Now|]; /* local */ }
        """,
        """
        using System;
        class Order { DateTime created = TimeProvider.System.GetUtcNow().UtcDateTime; /* local */ }
        """);

    [Theory]
    [InlineData("System.DateTime.UtcNow")]
    [InlineData("new Clock().Now")]
    public Task Other_time_is_allowed(string value) => Check(
        $$"""
        class Clock { public System.DateTime Now => default; }
        class Order { object created = {{value}}; }
        """);

    [Fact]
    public Task All_places_are_fixed() => Check(
        """
        using System;
        class Order { DateTime a = [|DateTime.Now|]; DateTime b = [|DateTime.Now|]; }
        """,
        """
        using System;
        class Order { DateTime a = TimeProvider.System.GetUtcNow().UtcDateTime; DateTime b = TimeProvider.System.GetUtcNow().UtcDateTime; }
        """);
}
```

Let us look:

- **`Check`** is the common part. `ReferenceAssemblies` sets which .NET version a sample is compiled with. Here it is .NET 9: it already has `TimeProvider`. The library downloads the assemblies at the first run.
- **`Local_time_is_replaced`** checks three things at once: the diagnostic is at the right place, the edit gives the right text, and after the edit the rule is silent. The comment in the sample checks that it has not been lost.
- **`Other_time_is_allowed`** holds samples where the rule has to be silent. The second is the most important: the property is also called `Now`, but belongs to another type. A text search would be wrong.
- **`All_places_are_fixed`** has two violations. The library applies the fix one by one and then once more through "fix all"; both ways have to give the same result.

```bash
dotnet test --project Shop.Rules.Tests
```

```text
Running tests from Shop.Rules.Tests\bin\Debug\net11.0\Shop.Rules.Tests.dll (net11.0|x64)
Shop.Rules.Tests\bin\Debug\net11.0\Shop.Rules.Tests.dll (net11.0|x64) passed [+4/x0/?0] (5s 678ms)
Test run summary: Passed!
  total: 4
  failed: 0
  succeeded: 4
  skipped: 0
  duration: 7s 938ms
```

The time includes downloading the .NET 9 assemblies and starting the compiler; the following runs are faster.

## What to check in a rule

| Group | Example for `SHOP002` |
|---|---|
| the ordinary case | `DateTime.Now` |
| another notation | the alias `using Clock = System.DateTime;` |
| similar but right | `new Clock().Now`, `DateTime.UtcNow` |
| an unusual place | a lambda, a field initializer, an attribute |
| code with an error | an unfinished `DateTime.` |

The third group needs the most tests: false positives annoy more than misses.

## When to use

**Fits:** any rule, fix or generator used by someone besides its author.

**Does not fit, better take something else:**

- a rule for a one-off search → looking at the output is enough;
- check how an editor behaves → by hand in the experimental instance of Visual Studio.

| | The testing library | Your own run through `WithAnalyzers` | A check on a big project |
|---|---|---|---|
| Places of mistakes | markup in the text | compare yourself | by eye |
| Fixes, "fix all" | yes | write yourself | through `dotnet format` |
| Unexpected code | no | no | yes |
| Speed | fractions of a second per test | the same | minutes |

It is best to combine the first and the last: tests for every commit, a big project before a release.

## Try it yourself

<details>
<summary>Remove the brackets `[|` and `|]` in the first test. What does the report say?</summary>

0 diagnostics were expected, 1 was received. The report shows a ready line with the place that can be pasted into the test.

</details>

<details>
<summary>Make a typo in a sample: `DateTme x;`. Does the test pass?</summary>

No: a compile error of the sample is a diagnostic too, and it was not expected.

</details>

<details>
<summary>Remove `WithTriviaFrom(access)` from the fix. Does the first test fail?</summary>

No: the comment stands after the semicolon and does not belong to the node. To catch the mistake, a sample with a comment right at the expression is needed.

</details>

## Common mistakes

- ❌ Only samples with a violation → ✅ no fewer samples where the rule is silent.
- ❌ A huge sample from production code → ✅ several lines per idea.
- ❌ Not giving the Workspaces version → ✅ the same version as the team's compiler.

## Summary

- Markup in the text replaces line numbers.
- A test of a fix checks the diagnostic, the edit and the absence of repeated remarks.
- Samples without a violation matter more than samples with one.

**Next:** the tests pass, but the editor has become sluggish. Why, and how to measure it, is in [module 09](../09-performance/overview.en.md).

## Related materials

- [05 · Analyzers](../05-analyzers/overview.en.md)
- [06 · Code fixes](../06-code-fixes/overview.en.md)
- [07 · Incremental generators](../07-source-generators/overview.en.md)

## Sources

- [Microsoft.CodeAnalysis.Testing](https://github.com/dotnet/roslyn/blob/main/src/RoslynSdk/Microsoft.CodeAnalysis.Testing/README.md)
- [Testing: basic use cases](https://github.com/dotnet/roslyn/blob/main/src/RoslynSdk/Microsoft.CodeAnalysis.Testing/README.md#basic-use-cases)
- [Tutorial: Write your first analyzer and code fix](https://learn.microsoft.com/dotnet/csharp/roslyn-sdk/tutorials/how-to-write-csharp-analyzer-code-fix)
