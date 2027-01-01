---
title: "10 · Packaging and distribution"
lang: en
track: roslyn
kind: module
doc: overview
slug: 10-packaging
part: 3
levels: [1, 2, 3, 4]
tags: [roslyn, nuget, packaging, editorconfig, analyzers]
versions: ".NET 11 (SDK 11.0.101), Microsoft.CodeAnalysis.CSharp 5.0"
status: draft
updated: 2027-01-01
---

# 10 · Packaging and distribution

🌐 [Русский](overview.ru.md) · **English**

> A rule is useful when it is connected with one line. A NuGet package delivers the rule, the fix and the settings together.

## In brief

The module is about building a package with an analyzer, checking it on another project and not breaking the build of those who have another compiler version.

## Key ideas

- Assemblies are put into the package folder `analyzers/dotnet/cs` and not into `lib`.
- A rule and a fix are different assemblies.
- Default settings are shipped as a `.globalconfig` file and `.props`.
- The version of `Microsoft.CodeAnalysis` sets the oldest suitable compiler.
- A new rule in an update may stop someone else's build: a log and versions are needed.

## Minimal example

Two lines of a project tell a package with an analyzer from an ordinary library:

```xml
<IncludeBuildOutput>false</IncludeBuildOutput>
<None Include="$(OutputPath)$(AssemblyName).dll" Pack="true" PackagePath="analyzers/dotnet/cs" Visible="false" />
```

The full project with a fix and settings is in [the basic theory](basics.en.md).

## When to use it and when not

| Situation | Solution |
|---|---|
| rules for several repositories | a NuGet package |
| one repository | a `ProjectReference` with `OutputItemType="Analyzer"` |
| rules for your own library | put them into the package of the library itself |
| only settings of ready rules | `.editorconfig` or a package with `.globalconfig` |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | a NuGet package with a rule and a fix, connecting and configuring |
| [2. Advanced](advanced.en.md) | settings inside a package, compiler versions, a log of rules |
| [3. Expert](expert.en.md) | several Roslyn versions, dependencies, reference, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn roslyn 10-packaging level 5` |
| 6. Tests | not created yet — `/learn roslyn 10-packaging level 6` |

## Related materials

- [05 · Analyzers](../05-analyzers/overview.en.md)
- [06 · Code fixes](../06-code-fixes/overview.en.md)
- [CI/CD](../../../cicd/overview.en.md)
