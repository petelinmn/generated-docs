---
title: "12 · Инструменты над решением: базовая теория"
lang: ru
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

# 12 · Инструменты над решением: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [семантическая модель](../03-semantic-model/overview.ru.md), [исправления кода](../06-code-fixes/overview.ru.md) · **Время:** ~45 мин

## О чём этот модуль

Метод `Order.Pay` пора назвать `PayAsync`. Он объявлен в одном проекте, вызывается в другом, а ещё упоминается в `nameof`. Замена по тексту заденет чужие `Pay`. В прошлых модулях программы работали со строками кода и одним проектом; здесь инструмент откроет настоящее решение.

После модуля читатель умеет:

- загрузить решение с проектами и пакетами;
- найти все ссылки на метод;
- переименовать его, сначала посмотрев разницу.

## Модель: чертёж здания

Строители не ломают стену, чтобы узнать, что за ней. Они смотрят чертёж: на нём видны все трубы. Правку тоже сначала делают на чертеже, показывают и лишь потом берут инструмент. `Solution` — чертёж: снимок всех проектов. Методы возвращают новый чертёж, а здание — файлы на диске — меняет единственный вызов `TryApplyChanges`.

```mermaid
flowchart LR
  F["файлы .slnx, .csproj, .cs"] -->|OpenSolutionAsync| W["Workspace"]
  W --> S1["Solution"]
  S1 -->|переименовать| S2["новый Solution"]
  S2 -->|GetChanges| D["разница на экране"]
  S2 -->|TryApplyChanges| F
```

## Подопытное решение

Два проекта. `Shop`:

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

И `Site`, который его использует:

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

Файл решения:

`All.slnx`:

```xml
<Solution>
  <Project Path="Shop/Shop.csproj" />
  <Project Path="Site/Site.csproj" />
</Solution>
```

## Инструмент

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

Пакет `Workspaces.MSBuild` запускает настоящий MSBuild из установленного SDK в отдельном процессе, поэтому видит проект так же, как `dotnet build`. Второй пакет добавляет поддержку C#: без него проекты `.csproj` не откроются.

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

- **`OpenSolutionAsync`** загружает все проекты. Перед этим решение нужно восстановить (`dotnet restore`): иначе не найдутся пакеты.
- **`RegisterWorkspaceFailedHandler`** печатает ошибки загрузки. Без него инструмент молча работал бы с неполным кодом.
- **`list`** — проверка: если в компиляции есть ошибки, дальнейшие ответы ненадёжны.

```bash
dotnet restore All.slnx -v q
dotnet build Tool -v q -o bin
dotnet bin/Tool.dll list All.slnx
```

```text
Shop: 1 files, 0 errors
Site: 1 files, 0 errors
```

## Кто вызывает метод

```bash
dotnet bin/Tool.dll unused All.slnx
```

```text
Shop.Order.Pay(): 2 references
Shop.Order.Cancel(): 0 references
Site.Page.Buy(Shop.Order): 0 references
```

У `Pay` две ссылки: вызов и `nameof`. `Cancel` никто не использует — кандидат на удаление. У `Page.Buy` тоже ноль, но это ещё не повод удалять: метод может вызываться отражением, разметкой или другим решением.

## Переименование с просмотром

Сначала без записи:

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

Показаны три места в двух файлах. Ноль в конце — число упоминаний `PayAsync` на диске: файл не тронут. Теперь с `--apply`:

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

Комментарий и отступы сохранены, решение собирается. Комментарий `// Old name` в `Order.cs` инструмент не менял: текст комментариев он не понимает.

## Когда использовать

**Подходит:** переход на новую версию библиотеки, переименования через проекты, отчёты о зависимостях и мёртвом коде, одноразовые правки сотен файлов.

**Не подходит, лучше взять другое:**

- правка нужна и завтра → [анализатор с исправлением](../06-code-fixes/overview.ru.md) и `dotnet format`;
- одно переименование → клавиша `F2` в редакторе;
- замена текста в документации → `sed`.

| | Свой инструмент | Исправление + `dotnet format` | Редактор | `sed` |
|---|---|---|---|---|
| Понимает типы | да | да | да | нет |
| Несколько проектов | да | да | да | да |
| Свои условия и отчёты | любые | ограничены | нет | нет |
| Повторяемость | да | да | нет | да |
| Труд | часы | часы | секунды | минуты |

## Попробуйте сами

<details>
<summary>Добавьте в `Page` собственный метод `Pay`. Переименуется ли он?</summary>

Нет: это другой символ.

</details>

<details>
<summary>Добавьте в `Order` метод `PayAsync` без параметров и запустите `rename`. Что будет?</summary>

Имена столкнутся. `Renamer` не остановит вас: результат не соберётся. Поэтому после правки проверяют компиляцию.

</details>

## Частые ошибки

- ❌ Забыть `dotnet restore` → ✅ восстановление — первый шаг.
- ❌ Записывать без просмотра → ✅ сначала разница и чистый `git status`.
- ❌ Верить нулю ссылок → ✅ учесть отражение, разметку, другие решения.

## Итоги

- `MSBuildWorkspace` открывает решение таким, каким его видит сборка.
- `SymbolFinder` и `Renamer` работают по смыслу и через границы проектов.
- На диск пишет только `TryApplyChanges`.

Это последний модуль дорожной карты. Путь трека: прочитать код → понять смысл → изменить → проверить правилом → исправить → создать → протестировать → поставить → применить ко всему решению. Хорошее продолжение — взять реальную договорённость своей команды и провести её по всем этим шагам.

## Связанные материалы

- [04 · Изменение кода](../04-rewriting-code/overview.ru.md)
- [06 · Исправления кода](../06-code-fixes/overview.ru.md)
- [CI/CD](../../../cicd/overview.ru.md)

## Источники

- [Work with a workspace](https://learn.microsoft.com/dotnet/csharp/roslyn-sdk/work-with-workspace)
- [SymbolFinder](https://learn.microsoft.com/dotnet/api/microsoft.codeanalysis.findsymbols.symbolfinder)
- [Renamer](https://learn.microsoft.com/dotnet/api/microsoft.codeanalysis.rename.renamer)
