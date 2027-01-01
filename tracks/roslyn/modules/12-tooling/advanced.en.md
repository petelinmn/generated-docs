---
title: "12 · Tools over a solution: advanced"
lang: en
track: roslyn
kind: module
doc: advanced
slug: 12-tooling
part: 3
tags: [roslyn, msbuild, workspaces, refactoring, tooling]
versions: ".NET 11, Microsoft.CodeAnalysis.Workspaces.MSBuild 5.13"
status: draft
updated: 2027-01-01
---

# 12 · Tools over a solution: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basic theory](basics.en.md) · **Time:** ~40 min

## A bulk edit with a check

The task: replace `DateTime.Now` with `TimeProvider` over the whole project. The source files:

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
    // local time of the server
    public DateTime Created { get; } = DateTime.Now; // never changes
    public DateTime Paid { get; set; } = DateTime.UtcNow;
}
```

`Shop/Cart.cs`:

```csharp
namespace Shop;

public class Cart
{
    public TimeSpan Age(DateTime opened) => DateTime.Now - opened;
    public string Text => "DateTime.Now";
}
```

The tool:

`app.cs`:

```csharp
#:package Microsoft.CodeAnalysis.Workspaces.MSBuild@5.13.0
#:package Microsoft.CodeAnalysis.CSharp.Workspaces@5.13.0
#:property PublishAot=false
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.MSBuild;
using Microsoft.CodeAnalysis.Simplification;

using var workspace = MSBuildWorkspace.Create();
Project project = await workspace.OpenProjectAsync("Shop/Shop.csproj");
Solution solution = project.Solution;
int before = await Errors(solution, project.Id);

foreach (DocumentId id in project.DocumentIds)
{
    Document document = solution.GetDocument(id)!;
    if (document.FilePath!.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}")) continue;
    SyntaxNode root = (await document.GetSyntaxRootAsync())!;
    SemanticModel model = (await document.GetSemanticModelAsync())!;
    var places = root.DescendantNodes().OfType<MemberAccessExpressionSyntax>()
        .Where(node => node.Name.Identifier.ValueText == "Now" && model.GetSymbolInfo(node).Symbol?.ContainingType.SpecialType == SpecialType.System_DateTime).ToList();
    if (places.Count == 0) continue;

    SyntaxNode changed = root.ReplaceNodes(places, (node, _) => SyntaxFactory.ParseExpression("global::System.TimeProvider.System.GetLocalNow().DateTime")
        .WithTriviaFrom(node).WithAdditionalAnnotations(Simplifier.Annotation));
    Document result = await Simplifier.ReduceAsync(document.WithSyntaxRoot(changed), Simplifier.Annotation);
    solution = result.Project.Solution;
    Console.WriteLine($"{document.Name}: {places.Count}");
}

int after = await Errors(solution, project.Id);
Console.WriteLine($"errors: {before} -> {after}");
if (after <= before) Console.WriteLine($"written: {workspace.TryApplyChanges(solution)}");

static async Task<int> Errors(Solution solution, ProjectId id) =>
    (await solution.GetProject(id)!.GetCompilationAsync())!.GetDiagnostics().Count(item => item.Severity == DiagnosticSeverity.Error);
```

```text
Cart.cs: 1
Order.cs: 1
errors: 0 -> 0
written: True
```

- Documents are taken from the **current** `solution` and not from the original `project`: otherwise every next edit cancels the past one.
- `ReplaceNodes` changes all places of a file at once.
- Files from `obj` are skipped: the build creates them.
- Compile errors are counted before and after; writing happens only if there are no more of them.

```bash
cat Shop/Order.cs Shop/Cart.cs
```

```text
namespace Shop;

public class Order
{
    // local time of the server
    public DateTime Created { get; } = TimeProvider.System.GetLocalNow().DateTime; // never changes
    public DateTime Paid { get; set; } = DateTime.UtcNow;
}
namespace Shop;

public class Cart
{
    public TimeSpan Age(DateTime opened) => TimeProvider.System.GetLocalNow().DateTime - opened;
    public string Text => "DateTime.Now";
}
```

The string `"DateTime.Now"` is untouched, the comments and `UtcNow` are in place. The replacement was chosen with the same meaning, local time. Local time must not be changed to UTC along with a mechanical edit: that is a change of behaviour and belongs in a separate commit.

## When loading is incomplete

A project refers to a neighbour that does not exist:

`Shop/Shop.csproj`:

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net11.0</TargetFramework>
  </PropertyGroup>
  <ItemGroup>
    <ProjectReference Include="../Missing/Missing.csproj" />
  </ItemGroup>
</Project>
```

`Shop/Order.cs`:

```csharp
public class Order { public Missing.Price Total; }
```

`app.cs`:

```csharp
#:package Microsoft.CodeAnalysis.Workspaces.MSBuild@5.13.0
#:package Microsoft.CodeAnalysis.CSharp.Workspaces@5.13.0
#:property PublishAot=false
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.MSBuild;

using var workspace = MSBuildWorkspace.Create();
Project project = await workspace.OpenProjectAsync("Shop/Shop.csproj");
Compilation compilation = (await project.GetCompilationAsync())!;
Console.WriteLine($"opened: {project.Name}, errors: {compilation.GetDiagnostics().Count(item => item.Severity == DiagnosticSeverity.Error)}");
foreach (WorkspaceDiagnostic failure in workspace.Diagnostics)
    Console.WriteLine($"{failure.Kind}: {failure.Message.Split("Missing").Length > 1}");
```

```text
opened: Shop, errors: 1
Failure: True
Failure: True
```

The project opened, there is no exception, and the code is incomplete. An edit on such a basis misses places where a type is unknown. A tool has to stop if there is a `Failure` or compile errors that an ordinary build does not have.

Frequent reasons: no `restore`; another SDK version (`global.json`); a missing workload; a project that requires Visual Studio.

## The order of a safe edit

1. A clean `git status`, a separate branch.
2. `restore`, loading, zero errors.
3. A preview on several files.
4. Writing, `dotnet format` for the changed ones, a build and tests.
5. A mechanical edit is a separate commit; its description holds the tool itself or a link to it.
6. The commit hash goes into `.git-blame-ignore-revs` so that `git blame` shows the real authors.

## Searching by meaning

| `SymbolFinder` method | Answer |
|---|---|
| `FindReferencesAsync` | all mentions |
| `FindCallersAsync` | who calls |
| `FindImplementationsAsync` | implementations of an interface |
| `FindOverridesAsync` | overrides |
| `FindDerivedClassesAsync` | descendants |
| `FindSourceDeclarationsAsync` | declarations by name |

## Typical mistakes

| Mistake | What it threatens | The right way |
|---|---|---|
| not reading `Workspace.Diagnostics` | an incomplete result | stop |
| taking a document from an old `Solution` | edits are lost | always the current one |
| changing `obj` and generated files | they are overwritten | skip them |
| `File.WriteAllText` without an encoding | the BOM and line endings change | `TryApplyChanges` |
| everything in one commit | impossible to check | the edit separately |

## Related materials

- [04 · Rewriting code](../04-rewriting-code/overview.en.md)
- [06 · Code fixes](../06-code-fixes/overview.en.md)
- [CI/CD](../../../cicd/overview.en.md)

## Sources

- [Work with a workspace](https://learn.microsoft.com/dotnet/csharp/roslyn-sdk/work-with-workspace)
- [SymbolFinder](https://learn.microsoft.com/dotnet/api/microsoft.codeanalysis.findsymbols.symbolfinder)
- [git blame: ignore-revs-file](https://git-scm.com/docs/git-blame)
