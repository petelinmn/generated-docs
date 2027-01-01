---
title: "10 · Packaging and distribution: expert"
lang: en
track: roslyn
kind: module
doc: expert
slug: 10-packaging
part: 3
tags: [roslyn, nuget, packaging, editorconfig, analyzers]
versions: ".NET 11 (SDK 11.0.101), Microsoft.CodeAnalysis.CSharp 5.0"
status: draft
updated: 2027-01-01
---

# 10 · Packaging and distribution: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced theory](advanced.en.md) · **Time:** ~40 min

## One rule for several Roslyn versions

When a new compiler feature is needed and old users cannot be abandoned, several assemblies are put into a package:

```text
analyzers/dotnet/roslyn4.8/cs/Shop.Rules.dll
analyzers/dotnet/roslyn5.0/cs/Shop.Rules.dll
```

The SDK chooses the newest folder that does not exceed the version of its compiler. The assemblies come from one source code: projects with different versions of `Microsoft.CodeAnalysis.CSharp` and the symbol `#if ROSLYN_5_0_OR_GREATER`. The tests are run for each.

⚠️ SDKs older than 6.0 do not know such folders. If a package has both `analyzers/dotnet/cs` and `roslyn…`, an old compiler sees all assemblies at once.

## Reference: package folders

| Folder | Who receives it |
|---|---|
| `analyzers/dotnet/cs` | the C# compiler |
| `analyzers/dotnet/vb` | the Visual Basic compiler |
| `analyzers/dotnet` | both |
| `analyzers/dotnet/roslynX.Y/cs` | a compiler not older than X.Y |
| `build/<Package>.props`, `.targets` | a project with a direct reference |
| `buildTransitive/` | also projects that received the package through another one |
| `lib/<tfm>/` | the application: for example attributes for a generator |

## A generator and a library in one package

A generator often needs attributes and helper classes at run time. The options:

- the generator itself creates the attributes: the simplest, but a conflict is possible in several assemblies with `InternalsVisibleTo`;
- a library with attributes in `lib`, the generator in `analyzers`: one package, one version.

In the second case `DevelopmentDependency` is **not** set: the application needs the library.

## Dependencies of an analyzer

The compiler does not read package dependencies for analyzers. Someone else's library is put next to it:

```xml
<PackageReference Include="Some.Parser" Version="1.2.3" PrivateAssets="all" GeneratePathProperty="true" />
<None Include="$(PkgSome_Parser)/lib/netstandard2.0/Some.Parser.dll" Pack="true" PackagePath="analyzers/dotnet/cs" Visible="false" />
```

It is better to do without them: another analyzer may bring a different version of the same library, and the code itself increases the risk. An analyzer runs on the machine of every developer and in CI with all their rights.

## Trust in a package

- A package with an analyzer is a program that runs during a build. Check the author and pin the version.
- `packages.lock.json` and `--locked-mode` in CI notice a substitution.
- `packageSourceMapping` does not let the internal `Shop.Analyzers` be taken from the public gallery.
- Publish from CI and not from a personal machine: the process itself is in [the CI/CD track](../../../cicd/overview.en.md).

## Gotchas

- **The assembly version** has to grow together with the package version: Visual Studio tells assemblies apart by name and version and may keep the old one.
- **`NU5128`** reports a missing `lib`: for such a package that is normal.
- **Language folders** (`ru/Shop.Rules.resources.dll`) are packed too, otherwise there is no translation of messages.
- **`dotnet format`** loads rules from a package but needs a successful `restore`.
- **Multi-targeting:** a rule runs for every target framework, and one violation appears twice.

## Interview questions

<details>
<summary>Why must the assembly of a rule not lie in `lib`?</summary>

From `lib` it gets into the application, and the compiler does not load it.

</details>

<details>
<summary>Which version of `Microsoft.CodeAnalysis.CSharp` to choose?</summary>

The minimum of the supported ones: an older compiler does not load a new assembly.

</details>

<details>
<summary>What is `DevelopmentDependency`?</summary>

The package is needed only during development and is not passed further along dependencies.

</details>

<details>
<summary>How to make a rule an error without changing the code?</summary>

A `.globalconfig` in the package or an `.editorconfig` in the project.

</details>

<details>
<summary>Who wins: the `.globalconfig` of a package or `.editorconfig`?</summary>

`.editorconfig`.

</details>

<details>
<summary>What is `AnalyzerReleases.Shipped.md` for?</summary>

The history of rules for users; the compiler checks it against the code.

</details>

<details>
<summary>May a new warning be added in a patch release?</summary>

Better not: with `TreatWarningsAsErrors` the build stops.

</details>

<details>
<summary>Why does a fix lie in a separate assembly?</summary>

It needs Workspaces, which the command-line compiler does not have.

</details>

<details>
<summary>How to support two Roslyn versions?</summary>

The folders `analyzers/dotnet/roslynX.Y/cs`.

</details>

<details>
<summary>What does a team risk by connecting someone else's analyzer?</summary>

It runs arbitrary code during a build with the rights of the user or CI.

</details>

## Code review checklist

- The assemblies are in `analyzers/dotnet/cs`, there is no `lib` folder or it is needed.
- The Roslyn version is the minimum promised one.
- The fix is separated, there are no superfluous dependencies.
- The package settings are easy to override.
- The log of rules is updated, the version matches the change.
- The package is installed and checked in a separate project.

## Related materials

- [05 · Analyzers](../05-analyzers/overview.en.md)
- [06 · Code fixes](../06-code-fixes/overview.en.md)
- [CI/CD](../../../cicd/overview.en.md)

## Sources

- [NuGet: analyzer conventions](https://learn.microsoft.com/nuget/guides/analyzers-conventions)
- [Roslyn NuGet packages and Visual Studio versions](https://learn.microsoft.com/visualstudio/extensibility/roslyn-version-support)
- [Package source mapping](https://learn.microsoft.com/nuget/consume-packages/package-source-mapping)
