---
title: "Exercises: 12 · Tools over a solution"
lang: en
track: roslyn
kind: module
doc: exercises
slug: 12-tooling
part: 3
tags: [roslyn, msbuild, workspaces, refactoring, tooling]
versions: ".NET 11, Microsoft.CodeAnalysis.Workspaces.MSBuild 5.13"
status: draft
updated: 2027-01-01
---

# Exercises: 12 · Tools over a solution

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; hints and solutions are under spoilers.

## 1. A list of the public API

**Task:** write all public types and members of a project to `api.txt`, one per line and in a constant order, so that a change of the API is visible in a PR. Check on this project:

`Shop/Shop.csproj`:

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net11.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
  </PropertyGroup>
</Project>
```

`Shop/Order.cs`:

```csharp
namespace Shop;

public class Order
{
    public int Id { get; init; }
    internal int Version { get; set; }
    public decimal Total(decimal discount) => 100 - discount;
}
internal class Cache { public void Clear() { } }
```

<details>
<summary>Hint</summary>

A recursive traversal of `GlobalNamespace`; skip members created by the compiler and property accessors.

</details>

<details>
<summary>Solution</summary>

`app.cs`:

```csharp
#:package Microsoft.CodeAnalysis.Workspaces.MSBuild@5.13.0
#:package Microsoft.CodeAnalysis.CSharp.Workspaces@5.13.0
#:property PublishAot=false
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.MSBuild;

using var workspace = MSBuildWorkspace.Create();
Project project = await workspace.OpenProjectAsync("Shop/Shop.csproj");
var lines = new List<string>();
Visit((await project.GetCompilationAsync())!.Assembly.GlobalNamespace);
lines.Sort(StringComparer.Ordinal);
File.WriteAllLines("api.txt", lines);
Console.WriteLine(string.Join("\n", lines));

void Visit(INamespaceOrTypeSymbol container)
{
    foreach (ISymbol member in container.GetMembers())
    {
        if (member is INamespaceSymbol space) { Visit(space); continue; }
        if (member.DeclaredAccessibility != Accessibility.Public || member.IsImplicitlyDeclared) continue;
        if (member is IMethodSymbol { AssociatedSymbol: not null }) continue; // accessors are shown with their property
        lines.Add(member.ToDisplayString(SymbolDisplayFormat.CSharpErrorMessageFormat) + (member is IPropertySymbol property ? $" : {property.Type}" : member is IMethodSymbol method ? $" : {method.ReturnType}" : ""));
        if (member is INamedTypeSymbol type) Visit(type);
    }
}
```

```text
Shop.Order
Shop.Order.Id : int
Shop.Order.Total(decimal) : decimal
```

`internal` and its members did not get in. For a real library add `protected` members of public unsealed classes. A ready means is `Microsoft.CodeAnalysis.PublicApiAnalyzers`.

</details>

## 2. A migration plan

**Task:** in a solution of 60 projects the method `Log(string)` is replaced with `Log(Level, string)`. The level depends on the place: `Error` in a `catch`, otherwise `Info`. Make a plan.

<details>
<summary>Hint</summary>

What do semantics decide and what does syntax? How to release in parts?

</details>

<details>
<summary>Solution</summary>

1. Add the new overload next to the old one: the solution builds at every step.
2. The tool: `FindReferencesAsync` for the old symbol; for every call `FirstAncestorOrSelf<CatchClauseSyntax>()`, the border is a lambda or a local function.
3. A preview by projects; doubtful places go into a report and not into the edit.
4. Writing and a commit per group of projects, a build and tests.
5. Mark the old overload `[Obsolete]`, then remove it.
6. So that the calls do not come back: an analyzer or `BannedApiAnalyzers`.

</details>

## 3. Review someone else's tool

**Task:** a colleague shows code: it opens a solution, changes files in a loop and writes them with `File.WriteAllText(document.FilePath, root.ToString())`. What are the remarks?

<details>
<summary>Hint</summary>

Lost trivia, encoding, loading, generated files, a preview.

</details>

<details>
<summary>Solution</summary>

- `ToString()` of the root loses the trivia at the start and the end of the file: `ToFullString()` is needed, or better `TryApplyChanges`;
- the encoding and the BOM may change;
- load failures and compile errors are not checked;
- files in `obj` are touched;
- a linked file in two projects is written twice, the second write erases the first;
- there is no preview mode.

</details>
