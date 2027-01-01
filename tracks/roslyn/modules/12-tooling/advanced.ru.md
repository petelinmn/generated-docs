---
title: "12 · Инструменты над решением: продвинутая теория"
lang: ru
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

# 12 · Инструменты над решением: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~40 мин

## Массовая правка с проверкой

Задача: заменить `DateTime.Now` на `TimeProvider` во всём проекте. Исходные файлы:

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

Инструмент:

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

- Документы берут из **текущего** `solution`, а не из первоначального `project`: иначе каждая следующая правка отменит прошлую.
- `ReplaceNodes` меняет все места файла разом.
- Файлы из `obj` пропущены: они создаются сборкой.
- До и после считаются ошибки компиляции; запись — только если их не стало больше.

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

Строка `"DateTime.Now"` не тронута, комментарии и `UtcNow` на месте. Замена выбрана с тем же смыслом — местное время. Менять местное время на UTC заодно с механической правкой нельзя: это изменение поведения, ему место в отдельном коммите.

## Когда загрузка неполная

Проект ссылается на несуществующий сосед:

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

Проект открылся, исключения нет, а код неполный. Правка на такой основе пропустит места, где тип неизвестен. Инструмент должен остановиться, если есть `Failure` или ошибки компиляции, которых нет в обычной сборке.

Частые причины: нет `restore`; другая версия SDK (`global.json`); не хватает workload; проект требует Visual Studio.

## Порядок безопасной правки

1. Чистый `git status`, отдельная ветка.
2. `restore`, загрузка, ноль ошибок.
3. Просмотр на нескольких файлах.
4. Запись, `dotnet format` для изменённых, сборка и тесты.
5. Механическая правка — отдельный коммит; в описании — сам инструмент или ссылка на него.
6. Хэш коммита — в `.git-blame-ignore-revs`, чтобы `git blame` показывал настоящих авторов.

## Поиск по смыслу

| Метод `SymbolFinder` | Ответ |
|---|---|
| `FindReferencesAsync` | все упоминания |
| `FindCallersAsync` | кто вызывает |
| `FindImplementationsAsync` | реализации интерфейса |
| `FindOverridesAsync` | переопределения |
| `FindDerivedClassesAsync` | наследники |
| `FindSourceDeclarationsAsync` | объявления по имени |

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| не читать `Workspace.Diagnostics` | неполный результат | остановиться |
| брать документ из старого `Solution` | правки теряются | всегда текущий |
| менять `obj` и сгенерированное | перезапишется | пропускать |
| `File.WriteAllText` без кодировки | BOM и переводы строк меняются | `TryApplyChanges` |
| всё в одном коммите | невозможно проверить | правка отдельно |

## Связанные материалы

- [04 · Изменение кода](../04-rewriting-code/overview.ru.md)
- [06 · Исправления кода](../06-code-fixes/overview.ru.md)
- [CI/CD](../../../cicd/overview.ru.md)

## Источники

- [Work with a workspace](https://learn.microsoft.com/dotnet/csharp/roslyn-sdk/work-with-workspace)
- [SymbolFinder](https://learn.microsoft.com/dotnet/api/microsoft.codeanalysis.findsymbols.symbolfinder)
- [git blame: ignore-revs-file](https://git-scm.com/docs/git-blame)
