---
title: "05 · Analyzers: basics"
lang: en
track: roslyn
kind: module
doc: basics
slug: 05-analyzers
part: 2
tags: [roslyn, analyzers, diagnostics, editorconfig, static-analysis]
versions: ".NET 11, Microsoft.CodeAnalysis.CSharp 5.13"
status: draft
updated: 2027-01-01
---

# 05 · Analyzers: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [syntax trees](../02-syntax-trees/overview.en.md), [the semantic model](../03-semantic-model/overview.en.md) · **Time:** ~1 h

## What this module is about

The rule "time comes only from `TimeProvider`" already exists as a program ([module 03](../03-semantic-model/overview.en.md)). But someone has to remember to run it, and by that time the mistake has long been written. It is better if the compiler itself speaks of it: a wavy line in the editor and a line in the build output.

After the module the reader can:

- create a library with a rule and connect it to a project;
- choose what to subscribe to;
- turn a warning into a build error.

## Model: sensors on a conveyor

The compiler leads code along a conveyor: parsing, binding, emit. An analyzer is a set of sensors you attach to the needed places: "tell me when an access to a property passes by". There is one conveyor and any number of sensors. A sensor changes nothing, it only gives a signal.

```mermaid
flowchart LR
  C["compiler"] -->|a node, a symbol, an operation| A["analyzer"]
  A -->|Diagnostic| O["build output"]
  A -->|Diagnostic| I["editor"]
  E[".editorconfig"] -->|severity, options| A
```

The one who compiles loads the analyzer: `dotnet build`, Visual Studio, VS Code.

## A project with the rule

An analyzer is a separate library. Visual Studio may load it into .NET Framework, so the target is `netstandard2.0` and not `net11.0`.

`Shop.Rules/Shop.Rules.csproj`:

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>netstandard2.0</TargetFramework>
    <LangVersion>latest</LangVersion>
    <Nullable>enable</Nullable>
    <EnforceExtendedAnalyzerRules>true</EnforceExtendedAnalyzerRules>
    <NoWarn>$(NoWarn);RS2008</NoWarn>
  </PropertyGroup>
  <ItemGroup>
    <PackageReference Include="Microsoft.CodeAnalysis.CSharp" Version="5.0.0" PrivateAssets="all" />
  </ItemGroup>
</Project>
```

- The package version sets the oldest compiler version the rule works with. `5.0.0` suits the .NET 10 SDK and newer.
- `PrivateAssets="all"`: the package is needed only for building the rule.
- `EnforceExtendedAnalyzerRules` turns on a check of analyzers themselves: for example a ban on reading files.
- `RS2008` asks to keep a list of rule releases; it is needed for publishing, covered in [module 10](../10-packaging/overview.en.md).

The rule itself:

`Shop.Rules/LocalTimeAnalyzer.cs`:

```csharp
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;

namespace Shop.Rules;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class LocalTimeAnalyzer : DiagnosticAnalyzer
{
    private static readonly DiagnosticDescriptor Rule = new(
        id: "SHOP002",
        title: "Local time in the shop code",
        messageFormat: "Take the time from TimeProvider instead of '{0}'",
        category: "Reliability",
        defaultSeverity: DiagnosticSeverity.Warning,
        isEnabledByDefault: true,
        description: "Orders come from different time zones; local time depends on the server.",
        helpLinkUri: "https://wiki.shop.example/rules/SHOP002");

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => ImmutableArray.Create(Rule);

    public override void Initialize(AnalysisContext context)
    {
        context.EnableConcurrentExecution();
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.RegisterCompilationStartAction(start =>
        {
            INamedTypeSymbol? dateTime = start.Compilation.GetTypeByMetadataName("System.DateTime");
            if (dateTime is null) return;
            start.RegisterOperationAction(operation => Check(operation, dateTime), OperationKind.PropertyReference);
        });
    }

    private static void Check(OperationAnalysisContext context, INamedTypeSymbol dateTime)
    {
        IPropertySymbol property = ((IPropertyReferenceOperation)context.Operation).Property;
        if (property.Name is "Now" or "Today" && SymbolEqualityComparer.Default.Equals(property.ContainingType, dateTime))
            context.ReportDiagnostic(Diagnostic.Create(Rule, context.Operation.Syntax.GetLocation(), property.ToDisplayString()));
    }
}
```

Part by part:

- **`DiagnosticDescriptor`** is the passport of a rule. The id `SHOP002` is unique: the rule is configured and turned off by it. In `messageFormat` the name of the property takes the place of `{0}`.
- **`SupportedDiagnostics`** lists everything the analyzer may report. Nothing else can be reported.
- **`Initialize`** is called once and only subscribes. `EnableConcurrentExecution` allows the rule to be called from several threads, `GeneratedCodeAnalysisFlags.None` skips generated code.
- **`RegisterCompilationStartAction`** runs at the start of a compilation: the type `DateTime` is found here once. No such type means no work.
- **`RegisterOperationAction`** is a sensor for accesses to properties. First a cheap check of the name, then a comparison of symbols.

## Connecting

`Shop/Shop.csproj`:

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net11.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
  </PropertyGroup>
  <ItemGroup>
    <ProjectReference Include="../Shop.Rules/Shop.Rules.csproj" OutputItemType="Analyzer" ReferenceOutputAssembly="false" />
  </ItemGroup>
</Project>
```

`OutputItemType="Analyzer"` says: pass this assembly to the compiler and not to the program. `ReferenceOutputAssembly="false"` means do not refer to it from the code of the shop.

`Shop/Order.cs`:

```csharp
using Clock = System.DateTime;

namespace Shop;

public class Order
{
    public DateTime Created { get; } = Clock.Now;
    public DateTime Paid { get; set; } = DateTime.UtcNow;
    public DateTime Day => DateTime.Today;
}
```

```bash
dotnet build Shop
```

```text
Order.cs(7,40): warning SHOP002: Take the time from TimeProvider instead of 'System.DateTime.Now' (https://wiki.shop.example/rules/SHOP002)
Order.cs(9,28): warning SHOP002: Take the time from TimeProvider instead of 'System.DateTime.Today' (https://wiki.shop.example/rules/SHOP002)
```

- `Now` through the alias `Clock` and `Today` are found. `UtcNow` is allowed.
- The file, the line, the column and a page with an explanation are given.
- The same places are underlined in the editor. After a change of the rule the editor sometimes has to be restarted: it holds the former assembly.

## From a warning to an error

Warnings pile up and people stop reading them. When the old places are fixed, the rule is made strict with an `.editorconfig` file:

`Shop/sample.editorconfig`:

```ini
root = true

[*.cs]
dotnet_diagnostic.SHOP002.severity = error
```

Here the file is called `sample.editorconfig` to show the build before and after; in a project it is `.editorconfig` at once.

```bash
cp Shop/sample.editorconfig Shop/.editorconfig
dotnet build Shop
```

```text
Order.cs(7,40): error SHOP002: Take the time from TimeProvider instead of 'System.DateTime.Now' (https://wiki.shop.example/rules/SHOP002)
Order.cs(9,28): error SHOP002: Take the time from TimeProvider instead of 'System.DateTime.Today' (https://wiki.shop.example/rules/SHOP002)
```

| The `severity` value | What happens |
|---|---|
| `error` | the build fails |
| `warning` | a line in the output |
| `suggestion` | in the editor only |
| `silent` | not visible, but the fix is available |
| `none` | the rule is off |

## When to use

**Fits:** the rule is unambiguous, it is broken regularly, and the price of a mistake is noticeable.

**Does not fit, better take something else:**

- the rule already exists: the `CAxxxx` set from .NET, StyleCop, Roslynator → turn it on;
- "the method is badly named" → a review: a machine does not judge meaning;
- forbid several methods → `Microsoft.CodeAnalysis.BannedApiAnalyzers`: a list in a text file without code.

| | Your own analyzer | Ready rules | Review | Architecture test |
|---|---|---|---|---|
| When it is visible | at once | at once | hours later | when tests are run |
| Understands types | yes | yes | yes | yes |
| Effort | days | minutes | every time | hours |
| Knows your domain | yes | no | yes | yes |

## Try it yourself

<details>
<summary>Add the line `string title = "DateTime.Now";` to `Order`. Will the rule fire?</summary>

No: it is a string literal, there is no access to a property.

</details>

<details>
<summary>Remove `OutputItemType="Analyzer"`. What changes?</summary>

There will be no warnings: the project builds, but the compiler does not learn about the rule.

</details>

<details>
<summary>Write `System.Func<DateTime> now = () => DateTime.Now;`. Will it be found?</summary>

Yes: an operation is found inside a lambda too.

</details>

## Common mistakes

- ❌ `TargetFramework` `net11.0` → ✅ `netstandard2.0`: otherwise Visual Studio may fail to load the rule.
- ❌ `error` at once in a big project → ✅ a warning, fixing the old places, then an error.
- ❌ The message "bad time" → ✅ what is wrong and what to replace it with.

## Summary

- An analyzer subscribes to events of the compiler and returns a `Diagnostic`.
- The library is `netstandard2.0`, it is connected with `OutputItemType="Analyzer"`.
- The severity is controlled by `.editorconfig`.

**Next:** the rule points at a mistake, but it has to be fixed by hand. A "Fix" button is added by [module 06](../06-code-fixes/overview.en.md).

## Related materials

- [03 · The semantic model](../03-semantic-model/overview.en.md)
- [C#: modern C#](../../../csharp/modules/11-modern-csharp/overview.en.md)
- [CI/CD](../../../cicd/overview.en.md)

## Sources

- [Tutorial: Write your first analyzer and code fix](https://learn.microsoft.com/dotnet/csharp/roslyn-sdk/tutorials/how-to-write-csharp-analyzer-code-fix)
- [DiagnosticAnalyzer](https://learn.microsoft.com/dotnet/api/microsoft.codeanalysis.diagnostics.diagnosticanalyzer)
- [Configure code analysis rules](https://learn.microsoft.com/dotnet/fundamentals/code-analysis/configuration-options)
