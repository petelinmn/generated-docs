---
title: "12 · Tools over a solution: basics"
lang: en
track: roslyn
kind: module
doc: basics
slug: 12-tooling
part: 3
tags: [roslyn, msbuild, workspaces, refactoring, tooling]
versions: ".NET 11, Microsoft.CodeAnalysis.Workspaces.MSBuild 5.13"
status: draft
updated: 2027-01-01
---

# 12 · Tools over a solution: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [the semantic model](../03-semantic-model/overview.en.md), [code fixes](../06-code-fixes/overview.en.md) · **Time:** ~45 min

## What this module is about

It is time to call the method `Order.Pay` `PayAsync`. It is declared in one project, called in another, and also mentioned in `nameof`. A text replacement would touch other `Pay`s. In the past modules programs worked with strings of code and one project; here a tool opens a real solution.

After the module the reader can:

- load a solution with projects and packages;
- find all references to a method;
- rename it after looking at the difference first.

## Model: the plan of a building

Builders do not break a wall to learn what is behind it. They look at the plan: all pipes are visible there. A change is also made on the plan first, shown, and only then is a tool picked up. A `Solution` is the plan: a snapshot of all projects. Methods return a new plan, and the building, the files on disk, is changed by the single call `TryApplyChanges`.

```mermaid
flowchart LR
  F["files .slnx, .csproj, .cs"] -->|OpenSolutionAsync| W["Workspace"]
  W --> S1["Solution"]
  S1 -->|rename| S2["a new Solution"]
  S2 -->|GetChanges| D["the difference on the screen"]
  S2 -->|TryApplyChanges| F
```

## A solution to experiment on

Two projects. `Shop`:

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
    public int Total { get; set; }

    // Old name, kept for the site.
    public void Pay() { }
    public void Cancel() { }
}
```

And `Site`, which uses it:

`Site/Site.csproj`:

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net11.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
  </PropertyGroup>
  <ItemGroup>
    <ProjectReference Include="../Shop/Shop.csproj" />
  </ItemGroup>
</Project>
```

`Site/Page.cs`:

```csharp
using Shop;

namespace Site;

public class Page
{
    public void Buy(Order order)
    {
        order.Pay(); // the client is waiting
        Console.WriteLine(nameof(Order.Pay));
    }
}
```

The solution file:

`All.slnx`:

```xml
<Solution>
  <Project Path="Shop/Shop.csproj" />
  <Project Path="Site/Site.csproj" />
</Solution>
```

## The tool

`Tool/Tool.csproj`:

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net11.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
  </PropertyGroup>
  <ItemGroup>
    <PackageReference Include="Microsoft.CodeAnalysis.Workspaces.MSBuild" Version="5.13.0" />
    <PackageReference Include="Microsoft.CodeAnalysis.CSharp.Workspaces" Version="5.13.0" />
  </ItemGroup>
</Project>
```

The `Workspaces.MSBuild` package runs the real MSBuild from the installed SDK in a separate process, so it sees a project the same way as `dotnet build`. The second package adds C# support: without it `.csproj` projects do not open.

`Tool/Program.cs`:

```csharp
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.FindSymbols;
using Microsoft.CodeAnalysis.MSBuild;
using Microsoft.CodeAnalysis.Rename;
using Microsoft.CodeAnalysis.Text;

string command = args[0];
using var workspace = MSBuildWorkspace.Create();
using var failures = workspace.RegisterWorkspaceFailedHandler(failure => Console.Error.WriteLine(failure.Diagnostic));
Solution solution = await workspace.OpenSolutionAsync(args[1]);

switch (command)
{
    case "list":
        foreach (Project project in solution.Projects)
        {
            Compilation compilation = (await project.GetCompilationAsync())!;
            int errors = compilation.GetDiagnostics().Count(item => item.Severity == DiagnosticSeverity.Error);
            Console.WriteLine($"{project.Name}: {project.Documents.Count(item => item.Folders is not ["obj", ..])} files, {errors} errors");
        }
        break;

    case "unused":
        foreach (Project project in solution.Projects)
        foreach (INamedTypeSymbol type in (await project.GetCompilationAsync())!.Assembly.GlobalNamespace.GetNamespaceMembers().SelectMany(item => item.GetTypeMembers()))
        foreach (IMethodSymbol method in type.GetMembers().OfType<IMethodSymbol>().Where(item => item.MethodKind == MethodKind.Ordinary))
        {
            var references = await SymbolFinder.FindReferencesAsync(method, solution);
            Console.WriteLine($"{method.ToDisplayString()}: {references.Sum(item => item.Locations.Count())} references");
        }
        break;

    case "rename":
        ISymbol symbol = (await solution.Projects.First().GetCompilationAsync())!.GetTypeByMetadataName(args[2])!.GetMembers(args[3]).Single();
        Solution changed = await Renamer.RenameSymbolAsync(solution, symbol, new SymbolRenameOptions(), args[4]);
        foreach (DocumentId id in changed.GetChanges(solution).GetProjectChanges().SelectMany(item => item.GetChangedDocuments()))
        {
            Document before = solution.GetDocument(id)!, after = changed.GetDocument(id)!;
            SourceText old = await before.GetTextAsync(), fresh = await after.GetTextAsync();
            Console.WriteLine(before.Name);
            foreach (int line in (await after.GetTextChangesAsync(before)).Select(change => old.Lines.GetLineFromPosition(change.Span.Start).LineNumber).Distinct())
                Console.WriteLine($"  - {old.Lines[line].ToString().Trim()}\n  + {fresh.Lines[line].ToString().Trim()}");
        }
        if (args.Contains("--apply")) Console.WriteLine($"applied: {workspace.TryApplyChanges(changed)}");
        break;
}
```

- **`OpenSolutionAsync`** loads all projects. Before that the solution has to be restored (`dotnet restore`): otherwise packages are not found.
- **`RegisterWorkspaceFailedHandler`** prints load failures. Without it the tool would silently work with incomplete code.
- **`list`** is a check: if the compilation has errors, further answers are unreliable.

```bash
dotnet restore All.slnx -v q
dotnet build Tool -v q -o bin
dotnet bin/Tool.dll list All.slnx
```

```text
Shop: 1 files, 0 errors
Site: 1 files, 0 errors
```

## Who calls a method

```bash
dotnet bin/Tool.dll unused All.slnx
```

```text
Shop.Order.Pay(): 2 references
Shop.Order.Cancel(): 0 references
Site.Page.Buy(Shop.Order): 0 references
```

`Pay` has two references: a call and `nameof`. Nobody uses `Cancel`, a candidate for removal. `Page.Buy` has zero too, but that is not yet a reason to remove it: the method may be called by reflection, by markup or by another solution.

## Renaming with a preview

First without writing:

```bash
dotnet bin/Tool.dll rename All.slnx Shop.Order Pay PayAsync
grep -c PayAsync Site/Page.cs || true
```

```text
Order.cs
  - public void Pay() { }
  + public void PayAsync() { }
Page.cs
  - order.Pay(); // the client is waiting
  + order.PayAsync(); // the client is waiting
  - Console.WriteLine(nameof(Order.Pay));
  + Console.WriteLine(nameof(Order.PayAsync));
0
```

Three places in two files are shown. The zero at the end is the number of mentions of `PayAsync` on disk: the file is untouched. Now with `--apply`:

```bash
dotnet bin/Tool.dll rename All.slnx Shop.Order Pay PayAsync --apply
cat Site/Page.cs
dotnet build All.slnx
```

```text
applied: True
using Shop;

namespace Site;

public class Page
{
    public void Buy(Order order)
    {
        order.PayAsync(); // the client is waiting
        Console.WriteLine(nameof(Order.PayAsync));
    }
}
    0 Warning(s)
    0 Error(s)
```

The comment and the indents are kept, the solution builds. The tool did not change the comment `// Old name` in `Order.cs`: it does not understand the text of comments.

## When to use

**Fits:** moving to a new version of a library, renaming across projects, reports on dependencies and dead code, one-off edits of hundreds of files.

**Does not fit, better take something else:**

- the edit will be needed tomorrow too → [an analyzer with a fix](../06-code-fixes/overview.en.md) and `dotnet format`;
- one renaming → the `F2` key in an editor;
- replacing text in documentation → `sed`.

| | Your own tool | A fix + `dotnet format` | An editor | `sed` |
|---|---|---|---|---|
| Understands types | yes | yes | yes | no |
| Several projects | yes | yes | yes | yes |
| Your own conditions and reports | any | limited | no | no |
| Repeatability | yes | yes | no | yes |
| Effort | hours | hours | seconds | minutes |

## Try it yourself

<details>
<summary>Add a method `Pay` of its own to `Page`. Is it renamed?</summary>

No: it is another symbol.

</details>

<details>
<summary>Add a method `PayAsync` without parameters to `Order` and run `rename`. What happens?</summary>

The names clash. `Renamer` does not stop you: the result does not build. That is why the compilation is checked after an edit.

</details>

## Common mistakes

- ❌ Forgetting `dotnet restore` → ✅ restoring is the first step.
- ❌ Writing without a preview → ✅ first the difference and a clean `git status`.
- ❌ Trusting zero references → ✅ take reflection, markup and other solutions into account.

## Summary

- `MSBuildWorkspace` opens a solution the way a build sees it.
- `SymbolFinder` and `Renamer` work by meaning and across project borders.
- Only `TryApplyChanges` writes to disk.

This is the last module of the roadmap. The path of the track: read code → understand the meaning → change it → check with a rule → fix → create → test → ship → apply to a whole solution. A good continuation is to take a real agreement of your team and lead it through all these steps.

## Related materials

- [04 · Rewriting code](../04-rewriting-code/overview.en.md)
- [06 · Code fixes](../06-code-fixes/overview.en.md)
- [CI/CD](../../../cicd/overview.en.md)

## Sources

- [Work with a workspace](https://learn.microsoft.com/dotnet/csharp/roslyn-sdk/work-with-workspace)
- [SymbolFinder](https://learn.microsoft.com/dotnet/api/microsoft.codeanalysis.findsymbols.symbolfinder)
- [Renamer](https://learn.microsoft.com/dotnet/api/microsoft.codeanalysis.rename.renamer)
