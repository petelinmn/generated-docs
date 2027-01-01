---
title: "12 · Инструменты над решением: экспертная теория"
lang: ru
track: roslyn
kind: module
doc: expert
slug: 12-tooling
part: 3
tags: [roslyn, msbuild, workspaces, refactoring, tooling]
versions: ".NET 11, Microsoft.CodeAnalysis.Workspaces.MSBuild 5.13"
status: draft
updated: 2027-01-01
---

# 12 · Инструменты над решением: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~40 мин

## Как устроен MSBuildWorkspace

1. Отдельный процесс (`BuildHost`) находит SDK с учётом `global.json` и загружает его MSBuild. До Roslyn 4.9 MSBuild загружался в сам инструмент, и требовался `Microsoft.Build.Locator`.
2. Для каждого проекта выполняется **пробная сборка** (design-time build): цели MSBuild отрабатывают до вызова компилятора, но без него. Результат — аргументы командной строки компилятора.
3. Из аргументов строятся `ProjectInfo`: документы, ссылки, параметры, анализаторы.
4. Ссылки между проектами превращаются в `ProjectReference`; сами компиляции создаются при первом запросе.

Следствия: загрузка большого решения занимает минуты; нестандартные цели в `.csproj` выполняются, то есть **открытие чужого решения запускает чужой код**.

## Мультитаргетинг

Проект с `<TargetFrameworks>net11.0;netstandard2.0</TargetFrameworks>` загружается как **два** `Project` с одинаковым путём и именами `Shop(net11.0)`, `Shop(netstandard2.0)`. Один файл — два документа.

- Разбирать нужно оба: под `#if` у них разный код.
- Одинаковую правку вносят во все связанные документы: `document.GetLinkedDocumentIds()`.
- Неактивная ветка `#if` — это trivia: узлов в ней нет, и правка её пропустит.

## Размер и скорость

- Обходите проекты по одному: `solution.GetProjectDependencyGraph().GetTopologicallySortedProjects()`.
- Не храните `Compilation` и `SemanticModel` всех проектов: накапливайте данные, как в [модуле 09](../09-performance/overview.ru.md).
- Файлы одного проекта можно анализировать параллельно: снимки неизменяемы.
- `solution.WithDocumentSyntaxRoot` в цикле на тысячи файлов дёшев, а `GetCompilationAsync` после каждого — нет: проверяйте в конце.

## Справочник: API решения

| Член | Назначение |
|---|---|
| `OpenSolutionAsync`, `OpenProjectAsync` | загрузить |
| `solution.GetDocument(id)` | документ текущего снимка |
| `WithDocumentText`, `WithDocumentSyntaxRoot` | новый снимок |
| `AddDocument`, `RemoveDocument` | добавить, удалить файл |
| `GetChanges(old)` | что изменилось |
| `TryApplyChanges` | записать |
| `GetProjectDependencyGraph` | порядок проектов |
| `project.AnalyzerReferences` | правила проекта |
| `document.GetTextChangesAsync(old)` | разница по тексту |
| `GetSourceGeneratedDocumentsAsync` | файлы генераторов, только чтение |

## Запуск правил над решением

Анализаторы проекта уже загружены в `AnalyzerReferences`. Правила запускают через `compilation.WithAnalyzers(...)`, а исправления — через `FixAllContext`. Это и делает `dotnet format`. Свой запуск нужен, когда требуются особые условия: например, править только файлы из списка.

## Подвохи

- **Версии Roslyn:** все пакеты `Microsoft.CodeAnalysis.*` в инструменте одной версии. Новый синтаксис проекта требует новой версии.
- **`TryApplyChanges` и `.csproj`:** поддержаны документы и простые ссылки; сложное правьте как XML.
- **Глобальные `using`** лежат в `obj/…/GlobalUsings.g.cs`: без `restore` и сборки типы из них неизвестны.
- **Razor, XAML:** ссылки из разметки видны лишь через созданный код, переименование их не меняет.
- **Регистр пути и символьные ссылки** могут дать один файл дважды.

## Вопросы с собеседований

<details>
<summary>Чем `MSBuildWorkspace` отличается от `AdhocWorkspace`?</summary>

Первый загружает настоящие проекты через MSBuild и пишет на диск, второй живёт в памяти.

</details>

<details>
<summary>Почему после `RenameSymbolAsync` файлы не изменились?</summary>

Возвращён новый снимок. Запись — `workspace.TryApplyChanges(solution)`.

</details>

<details>
<summary>Проект открылся, но ссылок находится мало. Почему?</summary>

Загрузка неполная: смотрите `Workspace.Diagnostics` и ошибки компиляции.

</details>

<details>
<summary>Что такое design-time build?</summary>

Выполнение целей MSBuild без компиляции, чтобы узнать файлы, ссылки и параметры.

</details>

<details>
<summary>Опасно ли открывать чужое решение?</summary>

Да: цели MSBuild, анализаторы и генераторы выполняют код.

</details>

<details>
<summary>Почему одно нарушение видно дважды?</summary>

Проект с двумя целевыми платформами загружен как два проекта.

</details>

<details>
<summary>Можно ли удалить метод без ссылок?</summary>

Только если он не открытый и не вызывается отражением, разметкой, тестами или другим решением.

</details>

<details>
<summary>Как сохранить `git blame` после массовой правки?</summary>

Отдельный коммит и `.git-blame-ignore-revs`.

</details>

<details>
<summary>Когда инструмент, а когда анализатор?</summary>

Инструмент — разово и по всему решению; анализатор — чтобы нарушение не вернулось.

</details>

<details>
<summary>Почему нужен `restore` до загрузки?</summary>

Список пакетов и глобальные `using` создаются восстановлением и сборкой.

</details>

## Чек-лист code review

- Ошибки загрузки останавливают инструмент.
- Есть режим просмотра, запись — по явному ключу.
- Используется текущий `Solution`.
- Связанные документы и `#if` учтены.
- Число ошибок компиляции до и после сравнивается.
- Механическая правка отделена от смысловой.

## Связанные материалы

- [04 · Изменение кода](../04-rewriting-code/overview.ru.md)
- [06 · Исправления кода](../06-code-fixes/overview.ru.md)
- [CI/CD](../../../cicd/overview.ru.md)

## Источники

- [Work with a workspace](https://learn.microsoft.com/dotnet/csharp/roslyn-sdk/work-with-workspace)
- [Solution](https://learn.microsoft.com/dotnet/api/microsoft.codeanalysis.solution)
- [Design-time builds](https://github.com/dotnet/project-system/blob/main/docs/design-time-builds.md)
