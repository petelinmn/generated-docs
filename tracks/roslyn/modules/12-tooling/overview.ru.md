---
title: "12 · Инструменты над решением"
lang: ru
track: roslyn
kind: module
doc: overview
slug: 12-tooling
part: 3
levels: [1, 2, 3, 4]
tags: [roslyn, msbuild, workspaces, refactoring, tooling]
versions: ".NET 11, Microsoft.CodeAnalysis.Workspaces.MSBuild 5.13"
status: draft
updated: 2027-01-01
---

# 12 · Инструменты над решением

🌐 **Русский** · [English](overview.en.md)

> Решение целиком — тоже данные: его можно открыть программой, спросить «кто это вызывает?» и изменить сотню файлов за один проход.

## Коротко

Модуль о `MSBuildWorkspace`: загрузка настоящих проектов, поиск ссылок, переименование и массовая правка с проверкой результата.

## Ключевые идеи

- `MSBuildWorkspace` читает `.slnx`, `.sln` и `.csproj` с настоящими пакетами и ссылками.
- `Solution` неизменяем; на диск изменения попадают только через `TryApplyChanges`.
- `SymbolFinder` ищет по смыслу во всех проектах.
- Ошибки загрузки не бросают исключений: их нужно читать.
- Безопасная правка: показать разницу, проверить компиляцию, затем записать.

## Минимальный пример

Решение в памяти; с настоящим отличается только строкой открытия.

```csharp
#:package Microsoft.CodeAnalysis.CSharp.Workspaces@5.13.0
#:property PublishAot=false
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.FindSymbols;

using var workspace = new AdhocWorkspace();
Project shop = workspace.AddProject("Shop", LanguageNames.CSharp)
    .AddMetadataReference(MetadataReference.CreateFromFile(typeof(object).Assembly.Location))
    .AddDocument("Order.cs", "class Order { public void Pay() { } }").Project
    .AddDocument("Page.cs", "class Page { void Buy(Order order) => order.Pay(); }").Project;

ISymbol pay = (await shop.GetCompilationAsync())!.GetTypeByMetadataName("Order")!.GetMembers("Pay").Single();
foreach (var reference in await SymbolFinder.FindReferencesAsync(pay, shop.Solution))
    foreach (var place in reference.Locations)
        Console.WriteLine($"{place.Document.Name} {place.Location.GetLineSpan().StartLinePosition}");
```

```text
Page.cs 0,44
```

## Когда использовать и когда нет

| Ситуация | Решение |
|---|---|
| разовая правка сотен файлов | свой инструмент |
| отчёт: зависимости, неиспользуемое | свой инструмент |
| правило, нужное постоянно | анализатор с исправлением |
| правка в трёх местах | редактор |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | открыть решение, найти ссылки, переименовать с просмотром |
| [2. Продвинутая теория](advanced.ru.md) | массовая правка с проверкой компиляции, ошибки загрузки |
| [3. Экспертная теория](expert.ru.md) | устройство Workspace, мультитаргетинг, справочник, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn roslyn 12-tooling level 5` |
| 6. Тесты | пока не создан — `/learn roslyn 12-tooling level 6` |

## Связанные материалы

- [04 · Изменение кода](../04-rewriting-code/overview.ru.md)
- [06 · Исправления кода](../06-code-fixes/overview.ru.md)
- [CI/CD](../../../cicd/overview.ru.md)
