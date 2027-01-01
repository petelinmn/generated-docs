---
title: "10 · Packaging and distribution: advanced"
lang: en
track: roslyn
kind: module
doc: advanced
slug: 10-packaging
part: 3
tags: [roslyn, nuget, packaging, editorconfig, analyzers]
versions: ".NET 11 (SDK 11.0.101), Microsoft.CodeAnalysis.CSharp 5.0"
status: draft
updated: 2027-01-01
---

# 10 · Packaging and distribution: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basic theory](basics.en.md) · **Time:** ~40 min

## The compiler version

An analyzer is loaded into the user's compiler. If a rule is built with a newer Roslyn version than the user has, it cannot be loaded.

The generator below refers to `5.13.0`:

`New.Rules/New.Rules.csproj`:

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>netstandard2.0</TargetFramework>
  </PropertyGroup>
  <ItemGroup>
    <PackageReference Include="Microsoft.CodeAnalysis.CSharp" Version="5.13.0" PrivateAssets="all" />
  </ItemGroup>
</Project>
```

`New.Rules/Generator.cs`:

```csharp
using Microsoft.CodeAnalysis;

[Generator]
public sealed class NameGenerator : IIncrementalGenerator
{
    public void Initialize(IncrementalGeneratorInitializationContext context) =>
        context.RegisterPostInitializationOutput(output => output.AddSource("ShopInfo.g.cs", "static class ShopInfo { public const string Name = \"Tea shop\"; }"));
}
```

`Shop/Shop.csproj`:

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net11.0</TargetFramework>
  </PropertyGroup>
  <ItemGroup>
    <ProjectReference Include="../New.Rules/New.Rules.csproj" OutputItemType="Analyzer" ReferenceOutputAssembly="false" />
  </ItemGroup>
</Project>
```

`Shop/Page.cs`:

```csharp
class Page { public string Title => ShopInfo.Name; }
```

```bash
dotnet build Shop
```

```text
error CS0103: The name 'ShopInfo' does not exist in the current context
warning CS9057: Analyzer assembly 'New.Rules.dll' cannot be used because it references version '5.13.0.0' of the compiler, which is newer than the currently running version '5.12.0.0'.
```

`CS9057` is a warning, and the error `CS0103` is its consequence: the generator did not run, there is no type. With an analyzer it would be even quieter: the rule simply does not work.

Which compiler is installed:

```bash
sdk="$(dotnet --list-sdks | tail -1 | sed -E 's/^([^ ]+) \[(.*)\]$/\2\/\1/')"
dotnet "$sdk/Roslyn/bincore/csc.dll" -version
```

```text
5.12.0-1.26569.104 (d203efbcc95e6e682202de9bfe890a1bfd20a3f9)
```

So in a project with a rule the package version is the **minimum** you promise to support and not the latest. In tests, on the contrary, a new one is taken: it checks that an old rule works in a new compiler.

| Roslyn | The SDK it appeared in |
|---|---|
| 4.8 | .NET 8 (8.0.100) |
| 4.12 | .NET 9 (9.0.100) |
| 5.0 | .NET 10 (10.0.100) |

Additional SDK releases (`8.0.200`, `8.0.300`) bring newer versions; Visual Studio uses its own compiler. The exact correspondence is in the document from the sources.

## Whose settings are stronger

| Source | Strength |
|---|---|
| `DiagnosticDescriptor` in code | the weakest |
| the `.globalconfig` of a package, `global_level = -1` | |
| the `.globalconfig` of a project, `global_level = 100` by default | |
| `.editorconfig` | |
| `#pragma`, `SuppressMessage` | the strongest |

Two `.globalconfig` files of one level with different values of one key cancel each other: the compiler warns and applies neither. That is why a file from a package has a negative level.

## Changes between versions

A user with `TreatWarningsAsErrors` gets a stopped build from any new warning. Hence the order:

| Change | Version | How to soften it |
|---|---|---|
| a new rule | minor | release it as a `suggestion` |
| raise the severity | major | warn one release earlier |
| fewer false positives | patch | — |
| a rule finds more | minor | describe it in the log |
| remove a rule | major | a `Removed Rules` entry in the log |

The id of a removed rule is not used again: its suppressions remain in projects.

## Connecting to all projects

In `Directory.Build.props` in the root of a repository:

```xml
<Project>
  <ItemGroup>
    <PackageReference Include="Shop.Analyzers" Version="1.0.0" PrivateAssets="all" />
  </ItemGroup>
</Project>
```

With central package management a `GlobalPackageReference` in `Directory.Packages.props` is written instead.

## Typical mistakes

| Mistake | What it threatens | The right way |
|---|---|---|
| the latest Roslyn version in a rule | `CS9057` for users | the minimum supported one |
| no `DevelopmentDependency` and `PrivateAssets` | other projects receive the rule | give both |
| the severity `error` in the code of a rule | harder to introduce | a warning, an error through settings |
| a helper library is not packed | `CS8032` | put it next to the rule in `analyzers/dotnet/cs` |

## Related materials

- [05 · Analyzers](../05-analyzers/overview.en.md)
- [06 · Code fixes](../06-code-fixes/overview.en.md)
- [CI/CD](../../../cicd/overview.en.md)

## Sources

- [Roslyn NuGet packages and Visual Studio versions](https://learn.microsoft.com/visualstudio/extensibility/roslyn-version-support)
- [Global AnalyzerConfig](https://learn.microsoft.com/dotnet/fundamentals/code-analysis/configuration-files#global-analyzerconfig)
- [CS9057](https://learn.microsoft.com/dotnet/csharp/language-reference/compiler-messages/source-generator-errors)
