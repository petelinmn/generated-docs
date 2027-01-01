---
title: "10 · Упаковка и распространение: продвинутая теория"
lang: ru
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

# 10 · Упаковка и распространение: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~40 мин

## Версия компилятора

Анализатор загружается в компилятор пользователя. Если правило собрано с более новой версией Roslyn, чем есть у него, загрузить его нельзя.

Генератор ниже ссылается на `5.13.0`:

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

`CS9057` — предупреждение, а ошибка `CS0103` — его следствие: генератор не запущен, типа нет. Для анализатора было бы ещё тише: правило просто не работает.

Какой компилятор установлен:

```bash
sdk="$(dotnet --list-sdks | tail -1 | sed -E 's/^([^ ]+) \[(.*)\]$/\2\/\1/')"
dotnet "$sdk/Roslyn/bincore/csc.dll" -version
```

```text
5.12.0-1.26569.104 (d203efbcc95e6e682202de9bfe890a1bfd20a3f9)
```

Поэтому в проекте с правилом версия пакета — **минимальная**, которую вы обещаете поддерживать, а не последняя. В тестах, наоборот, берут новую: она проверяет, что старое правило работает в новом компиляторе.

| Roslyn | SDK, в котором появился |
|---|---|
| 4.8 | .NET 8 (8.0.100) |
| 4.12 | .NET 9 (9.0.100) |
| 5.0 | .NET 10 (10.0.100) |

Дополнительные выпуски SDK (`8.0.200`, `8.0.300`) приносят более новые версии; Visual Studio использует свой компилятор. Точные соответствия — в документе из источников.

## Чьи настройки сильнее

| Источник | Сила |
|---|---|
| `DiagnosticDescriptor` в коде | самый слабый |
| `.globalconfig` пакета, `global_level = -1` | |
| `.globalconfig` проекта, `global_level = 100` по умолчанию | |
| `.editorconfig` | |
| `#pragma`, `SuppressMessage` | самый сильный |

Два файла `.globalconfig` одного уровня с разными значениями одного ключа отменяют друг друга: компилятор предупредит и не применит ни одно. Поэтому у файла из пакета уровень отрицательный.

## Изменения между версиями

Пользователь с `TreatWarningsAsErrors` получает остановленную сборку от любого нового предупреждения. Отсюда порядок:

| Изменение | Версия | Как смягчить |
|---|---|---|
| новое правило | минорная | выпустить как `suggestion` |
| повысить важность | мажорная | предупредить выпуском раньше |
| меньше ложных срабатываний | исправление | — |
| правило находит больше | минорная | описать в журнале |
| удалить правило | мажорная | запись `Removed Rules` в журнале |

Код удалённого правила повторно не используют: в проектах остались его подавления.

## Подключить ко всем проектам

В `Directory.Build.props` в корне репозитория:

```xml
<Project>
  <ItemGroup>
    <PackageReference Include="Shop.Analyzers" Version="1.0.0" PrivateAssets="all" />
  </ItemGroup>
</Project>
```

При централизованном управлении версиями вместо этого пишут `GlobalPackageReference` в `Directory.Packages.props`.

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| последняя версия Roslyn в правиле | `CS9057` у пользователей | минимальная поддерживаемая |
| нет `DevelopmentDependency` и `PrivateAssets` | правило получают чужие проекты | указать оба |
| важность `error` в коде правила | труднее внедрять | предупреждение, ошибка — настройкой |
| библиотека-помощник не упакована | `CS8032` | положить рядом в `analyzers/dotnet/cs` |

## Связанные материалы

- [05 · Анализаторы](../05-analyzers/overview.ru.md)
- [06 · Исправления кода](../06-code-fixes/overview.ru.md)
- [CI/CD](../../../cicd/overview.ru.md)

## Источники

- [Roslyn NuGet packages and Visual Studio versions](https://learn.microsoft.com/visualstudio/extensibility/roslyn-version-support)
- [Global AnalyzerConfig](https://learn.microsoft.com/dotnet/fundamentals/code-analysis/configuration-files#global-analyzerconfig)
- [CS9057](https://learn.microsoft.com/dotnet/csharp/language-reference/compiler-messages/source-generator-errors)
