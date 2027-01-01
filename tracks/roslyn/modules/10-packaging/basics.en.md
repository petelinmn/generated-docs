---
title: "10 · Packaging and distribution: basics"
lang: en
track: roslyn
kind: module
doc: basics
slug: 10-packaging
part: 3
tags: [roslyn, nuget, packaging, editorconfig, analyzers]
versions: ".NET 11 (SDK 11.0.101), Microsoft.CodeAnalysis.CSharp 5.0"
status: draft
updated: 2027-01-01
---

# 10 · Packaging and distribution: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [analyzers](../05-analyzers/overview.en.md), [code fixes](../06-code-fixes/overview.en.md) · **Time:** ~45 min

## What this module is about

Neighbouring teams liked the rule about an empty `catch`. The project cannot be copied to every repository: corrections would diverge. A package is needed that is connected with one line and brings the rule, the fix and the agreement "this is an error" at once.

After the module the reader can:

- build a package with an analyzer and a fix;
- check it on a separate project from a local folder;
- soften a rule in a project without touching the package.

## Model: a parcel with labelled compartments

A NuGet package is an archive in which the name of a folder says whom the contents are for. `lib` is for the program: these assemblies get into the application. `analyzers/dotnet/cs` is for the C# compiler. `build` is for MSBuild: files that configure a project. Putting a rule into `lib` is like writing an instruction for the assembler and packing it into the customer's box.

```mermaid
flowchart LR
  P["Shop.Analyzers.nupkg"] -->|analyzers/dotnet/cs| C["compiler and editor"]
  P -->|build| M["MSBuild"]
  P -.->|lib: empty| A["application"]
```

## The rule

`Shop.Rules/Shop.Rules.csproj`:

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>netstandard2.0</TargetFramework>
    <LangVersion>latest</LangVersion>
    <Nullable>enable</Nullable>
    <EnforceExtendedAnalyzerRules>true</EnforceExtendedAnalyzerRules>
  </PropertyGroup>
  <ItemGroup>
    <PackageReference Include="Microsoft.CodeAnalysis.CSharp" Version="5.0.0" PrivateAssets="all" />
    <AdditionalFiles Include="AnalyzerReleases.*.md" />
  </ItemGroup>
</Project>
```

`Shop.Rules/EmptyCatchAnalyzer.cs`:

```csharp
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Shop.Rules;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class EmptyCatchAnalyzer : DiagnosticAnalyzer
{
    private static readonly DiagnosticDescriptor Rule = new("SHOP001", "Empty catch", "The error is swallowed", "Reliability", DiagnosticSeverity.Warning, true);
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => ImmutableArray.Create(Rule);

    public override void Initialize(AnalysisContext context)
    {
        context.EnableConcurrentExecution();
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.RegisterSyntaxNodeAction(node =>
        {
            if (node.Node is CatchClauseSyntax { Block.Statements.Count: 0 } clause)
                node.ReportDiagnostic(Diagnostic.Create(Rule, clause.CatchKeyword.GetLocation()));
        }, SyntaxKind.CatchClause);
    }
}
```

Next to the project there is a log of rules. Without it the compiler gives `RS2008`. The released rules:

`Shop.Rules/AnalyzerReleases.Shipped.md`:

```markdown
## Release 1.0.0

### New Rules

Rule ID | Category | Severity | Notes
--------|----------|----------|-------
SHOP001 | Reliability | Warning | Empty catch
```

Not released yet (empty so far):

`Shop.Rules/AnalyzerReleases.Unshipped.md`:

```markdown
; Rules that are not released yet
```

If the severity is changed or a rule is removed without writing it into the log, the build warns: users have to learn about the change.

## The fix is separate

`Shop.Rules.Fixes/Shop.Rules.Fixes.csproj`:

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>netstandard2.0</TargetFramework>
    <LangVersion>latest</LangVersion>
    <Nullable>enable</Nullable>
  </PropertyGroup>
  <ItemGroup>
    <PackageReference Include="Microsoft.CodeAnalysis.CSharp.Workspaces" Version="5.0.0" PrivateAssets="all" />
  </ItemGroup>
</Project>
```

`Shop.Rules.Fixes/RethrowFix.cs`:

```csharp
using System.Collections.Immutable;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Formatting;

namespace Shop.Rules;

[ExportCodeFixProvider(LanguageNames.CSharp)]
public sealed class RethrowFix : CodeFixProvider
{
    public override ImmutableArray<string> FixableDiagnosticIds => ImmutableArray.Create("SHOP001");
    public override FixAllProvider GetFixAllProvider() => WellKnownFixAllProviders.BatchFixer;

    public override async Task RegisterCodeFixesAsync(CodeFixContext context)
    {
        SyntaxNode root = (await context.Document.GetSyntaxRootAsync(context.CancellationToken).ConfigureAwait(false))!;
        BlockSyntax block = root.FindToken(context.Span.Start).Parent!.FirstAncestorOrSelf<CatchClauseSyntax>()!.Block;
        context.RegisterCodeFix(CodeAction.Create("Rethrow", _ => Task.FromResult(context.Document.WithSyntaxRoot(root.ReplaceNode(block,
            block.AddStatements(SyntaxFactory.ThrowStatement()).WithAdditionalAnnotations(Formatter.Annotation)))), "Rethrow"), context.Diagnostics);
    }
}
```

The fix needs the `Workspaces` package. The command-line compiler does not have this library, so the assembly with the rule does not refer to it.

## The package project

The third project compiles nothing, it only packs the parcel.

`Shop.Rules.Package/Shop.Rules.Package.csproj`:

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>netstandard2.0</TargetFramework>
    <PackageId>Shop.Analyzers</PackageId>
    <Version>1.0.0</Version>
    <Authors>Shop</Authors>
    <Description>Rules of the shop team</Description>
    <DevelopmentDependency>true</DevelopmentDependency>
    <IncludeBuildOutput>false</IncludeBuildOutput>
    <SuppressDependenciesWhenPacking>true</SuppressDependenciesWhenPacking>
    <NoWarn>$(NoWarn);NU5128</NoWarn>
  </PropertyGroup>
  <ItemGroup>
    <ProjectReference Include="../Shop.Rules/Shop.Rules.csproj" />
    <ProjectReference Include="../Shop.Rules.Fixes/Shop.Rules.Fixes.csproj" />
  </ItemGroup>
  <ItemGroup>
    <None Include="$(OutputPath)Shop.Rules.dll;$(OutputPath)Shop.Rules.Fixes.dll" Pack="true" PackagePath="analyzers/dotnet/cs" Visible="false" />
    <None Include="Shop.Analyzers.props" Pack="true" PackagePath="build" />
    <None Include="shop.globalconfig" Pack="true" PackagePath="build" />
  </ItemGroup>
</Project>
```

- `IncludeBuildOutput=false`: do not put its own empty assembly into `lib`.
- `DevelopmentDependency`: the package is needed during development. In a library project it does not become a dependency of the library's users.
- `SuppressDependenciesWhenPacking`: declare no dependencies, the compiler already contains Roslyn.
- `PackagePath` gives the compartment of the parcel.

The default settings are two files:

`Shop.Rules.Package/Shop.Analyzers.props`:

```xml
<Project>
  <ItemGroup>
    <GlobalAnalyzerConfigFiles Include="$(MSBuildThisFileDirectory)shop.globalconfig" />
  </ItemGroup>
</Project>
```

`Shop.Rules.Package/shop.globalconfig`:

```ini
is_global = true
global_level = -1
dotnet_diagnostic.SHOP001.severity = error
```

MSBuild connects the `.props` file itself if it is named after the package. `is_global` makes the settings common for a project, `global_level = -1` makes them the weakest: any setting of the user overrides them.

```bash
dotnet pack Shop.Rules.Package -o packages
unzip -Z1 packages/Shop.Analyzers.1.0.0.nupkg
```

```text
Successfully created package 'packages\Shop.Analyzers.1.0.0.nupkg'.
Shop.Analyzers.nuspec
analyzers/dotnet/cs/Shop.Rules.Fixes.dll
analyzers/dotnet/cs/Shop.Rules.dll
build/Shop.Analyzers.props
build/shop.globalconfig
```

The archive has both assemblies and the settings, and no `lib` folder.

## A check on another project

The package itself has to be checked and not a reference to a project: only this way are packing mistakes visible. A local folder serves as the source.

`Shop/nuget.config`:

```xml
<configuration>
  <config>
    <add key="globalPackagesFolder" value="../cache" />
  </config>
  <packageSources>
    <add key="team" value="../packages" />
  </packageSources>
</configuration>
```

A separate cache folder matters: otherwise NuGet takes the former build of the same version `1.0.0`.

`Shop/Shop.csproj`:

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net11.0</TargetFramework>
  </PropertyGroup>
  <ItemGroup>
    <PackageReference Include="Shop.Analyzers" Version="1.0.0" PrivateAssets="all" />
  </ItemGroup>
</Project>
```

`Shop/Order.cs`:

```csharp
public class Order
{
    public void Save() { try { System.Console.WriteLine("saved"); } catch { } }
}
```

```bash
dotnet build Shop
```

```text
Order.cs(3,69): error SHOP001: The error is swallowed
```

In the code of the rule the severity is a warning, and here it is an error: the file from the package worked.

## Softening a rule in your project

```bash
printf 'root = true\n[*.cs]\ndotnet_diagnostic.SHOP001.severity = suggestion\n' > Shop/.editorconfig
dotnet build Shop
```

```text
    0 Error(s)
    0 Warning(s)
```

The `.editorconfig` of a project is stronger than the settings from a package: the build passes, the remark stays only in the editor. The fix came with the package too:

```bash
printf 'root = true\n[*.cs]\ndotnet_diagnostic.SHOP001.severity = warning\n' > Shop/.editorconfig
dotnet format analyzers Shop/Shop.csproj --diagnostics SHOP001 --severity warn
cat Shop/Order.cs
```

```text
public class Order
{
    public void Save() { try { System.Console.WriteLine("saved"); } catch { throw; } }
}
```

## When to use

**Fits:** common rules for several repositories; rules that accompany a library.

**Does not fit, better take something else:**

- one repository → a reference to the project: a change is visible at once;
- the rules change every day → try them out in one project first.

| | Package | Project reference | Ready rules and `.editorconfig` |
|---|---|---|---|
| Connecting | one line | a path inside the repository | a file |
| Versions | present | none, always the current one | the SDK version |
| Update | by the team's decision | at once for everyone | together with the SDK |
| Effort | a release, a log | almost none | almost none |

## Try it yourself

<details>
<summary>Rename `Shop.Analyzers.props` to `rules.props`. What changes?</summary>

MSBuild does not connect the file: the name has to match the name of the package. The rule stays a warning. Packing reports this.

</details>

<details>
<summary>Change `PackagePath` to `lib/netstandard2.0`. Does the rule work?</summary>

No: the assembly becomes an ordinary reference of the application, the compiler does not load it as an analyzer.

</details>

## Common mistakes

- ❌ Checking only through a `ProjectReference` → ✅ install the package into a separate project.
- ❌ Rebuilding the same version and wondering at the old behaviour → ✅ a new version or a separate cache.
- ❌ The rule and the fix in one assembly → ✅ two assemblies in one package.

## Summary

- A folder in a package determines who receives a file.
- Package settings are weaker than project settings.
- The release log keeps the history of rules.
- A package is checked by installing it.

**Next:** so far the compiler worked on files of a project. Running code from a string and replacing calls is in [module 11](../11-interceptors-and-scripting/overview.en.md).

## Related materials

- [05 · Analyzers](../05-analyzers/overview.en.md)
- [06 · Code fixes](../06-code-fixes/overview.en.md)
- [CI/CD](../../../cicd/overview.en.md)

## Sources

- [NuGet: analyzer conventions](https://learn.microsoft.com/nuget/guides/analyzers-conventions)
- [Configuration files for code analysis rules](https://learn.microsoft.com/dotnet/fundamentals/code-analysis/configuration-files)
- [Release tracking analyzers](https://github.com/dotnet/roslyn-analyzers/blob/main/src/Microsoft.CodeAnalysis.Analyzers/ReleaseTrackingAnalyzers.Help.md)
