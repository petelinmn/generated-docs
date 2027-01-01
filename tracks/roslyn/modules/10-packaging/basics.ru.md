---
title: "10 · Упаковка и распространение: базовая теория"
lang: ru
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

# 10 · Упаковка и распространение: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [анализаторы](../05-analyzers/overview.ru.md), [исправления кода](../06-code-fixes/overview.ru.md) · **Время:** ~45 мин

## О чём этот модуль

Правило о пустом `catch` понравилось соседним командам. Копировать проект в каждый репозиторий нельзя: исправления разойдутся. Нужен пакет, который подключается одной строкой и сразу приносит правило, исправление и договорённость «это ошибка».

После модуля читатель умеет:

- собрать пакет с анализатором и исправлением;
- проверить его на отдельном проекте из локальной папки;
- смягчить правило в проекте, не трогая пакет.

## Модель: посылка с подписанными отделениями

Пакет NuGet — архив, в котором имя папки говорит, кому содержимое. `lib` — программе: эти сборки попадут в приложение. `analyzers/dotnet/cs` — компилятору C#. `build` — MSBuild: файлы настройки проекта. Положить правило в `lib` — всё равно что отправить инструкцию сборщику, а вложить её в ящик покупателя.

```mermaid
flowchart LR
  P["Shop.Analyzers.nupkg"] -->|analyzers/dotnet/cs| C["компилятор и редактор"]
  P -->|build| M["MSBuild"]
  P -.->|lib: пусто| A["приложение"]
```

## Правило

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

Рядом с проектом — журнал правил. Без него компилятор выдаёт `RS2008`. Выпущенные правила:

`Shop.Rules/AnalyzerReleases.Shipped.md`:

```markdown
## Release 1.0.0

### New Rules

Rule ID | Category | Severity | Notes
--------|----------|----------|-------
SHOP001 | Reliability | Warning | Empty catch
```

Ещё не выпущенные (пока пусто):

`Shop.Rules/AnalyzerReleases.Unshipped.md`:

```markdown
; Rules that are not released yet
```

Если изменить важность или удалить правило, не записав это в журнал, сборка предупредит: пользователи должны узнать об изменении.

## Исправление — отдельно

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

Исправлению нужен пакет `Workspaces`. В компиляторе командной строки этой библиотеки нет, поэтому сборка с правилом на неё не ссылается.

## Проект пакета

Третий проект ничего не компилирует, он только собирает посылку.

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

- `IncludeBuildOutput=false`: собственную пустую сборку не класть в `lib`.
- `DevelopmentDependency`: пакет нужен при разработке. У проекта-библиотеки он не станет зависимостью её пользователей.
- `SuppressDependenciesWhenPacking`: не объявлять зависимостей — компилятор уже содержит Roslyn.
- `PackagePath` указывает отделение посылки.

Настройки по умолчанию — два файла:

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

Файл `.props` MSBuild подключает сам, если он называется как пакет. `is_global` делает настройки общими для проекта, `global_level = -1` — самыми слабыми: их перекроет любая настройка пользователя.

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

В архиве — обе сборки и настройки, папки `lib` нет.

## Проверка на другом проекте

Проверять нужно сам пакет, а не ссылку на проект: ошибки упаковки видны только так. Источником служит локальная папка.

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

Отдельная папка кэша важна: иначе NuGet возьмёт прежнюю сборку той же версии `1.0.0`.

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

В коде правила важность — предупреждение, а здесь ошибка: сработал файл из пакета.

## Смягчить правило в своём проекте

```bash
printf 'root = true\n[*.cs]\ndotnet_diagnostic.SHOP001.severity = suggestion\n' > Shop/.editorconfig
dotnet build Shop
```

```text
    0 Error(s)
    0 Warning(s)
```

`.editorconfig` проекта сильнее настроек из пакета: сборка проходит, замечание осталось только в редакторе. Исправление тоже приехало с пакетом:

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

## Когда использовать

**Подходит:** общие правила для нескольких репозиториев; правила, сопровождающие библиотеку.

**Не подходит, лучше взять другое:**

- один репозиторий → ссылка на проект: изменение видно сразу;
- правила меняются каждый день → сначала обкатать в одном проекте.

| | Пакет | Ссылка на проект | Готовые правила и `.editorconfig` |
|---|---|---|---|
| Подключение | одна строка | путь внутри репозитория | файл |
| Версии | есть | нет, всегда текущая | версия SDK |
| Обновление | по решению команды | сразу у всех | вместе с SDK |
| Труд | выпуск, журнал | почти нет | почти нет |

## Попробуйте сами

<details>
<summary>Переименуйте `Shop.Analyzers.props` в `rules.props`. Что изменится?</summary>

MSBuild не подключит файл: имя должно совпадать с именем пакета. Правило останется предупреждением. Сборка пакета сообщит об этом.

</details>

<details>
<summary>Поменяйте `PackagePath` на `lib/netstandard2.0`. Сработает ли правило?</summary>

Нет: сборка станет обычной ссылкой приложения, компилятор её не загрузит как анализатор.

</details>

## Частые ошибки

- ❌ Проверять только через `ProjectReference` → ✅ поставить пакет в отдельный проект.
- ❌ Пересобрать ту же версию и удивляться старому поведению → ✅ новая версия или отдельный кэш.
- ❌ Правило и исправление в одной сборке → ✅ две сборки в одном пакете.

## Итоги

- Папка в пакете определяет, кто получит файл.
- Настройки пакета слабее настроек проекта.
- Журнал выпусков хранит историю правил.
- Пакет проверяют установкой.

**Дальше:** до сих пор компилятор работал над файлами проекта. Запускать код из строки и подменять вызовы — [модуль 11](../11-interceptors-and-scripting/overview.ru.md).

## Связанные материалы

- [05 · Анализаторы](../05-analyzers/overview.ru.md)
- [06 · Исправления кода](../06-code-fixes/overview.ru.md)
- [CI/CD](../../../cicd/overview.ru.md)

## Источники

- [NuGet: analyzer conventions](https://learn.microsoft.com/nuget/guides/analyzers-conventions)
- [Configuration files for code analysis rules](https://learn.microsoft.com/dotnet/fundamentals/code-analysis/configuration-files)
- [Release tracking analyzers](https://github.com/dotnet/roslyn-analyzers/blob/main/src/Microsoft.CodeAnalysis.Analyzers/ReleaseTrackingAnalyzers.Help.md)
