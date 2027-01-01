---
title: "04 · Изменение кода"
lang: ru
track: roslyn
kind: module
doc: overview
slug: 04-rewriting-code
part: 1
levels: [1, 2, 3, 4]
tags: [roslyn, syntax-rewriter, syntax-factory, refactoring, csharp]
versions: ".NET 11, Microsoft.CodeAnalysis.CSharp 5.13"
status: draft
updated: 2027-01-01
---

# 04 · Изменение кода

🌐 **Русский** · [English](overview.en.md)

> Дерево нельзя поправить, но можно получить новое с заменённой частью. Остальной текст останется нетронутым до пробела.

## Коротко

Модуль о том, как менять код программой: заменять, добавлять и удалять узлы, не портя комментарии и отступы.

## Ключевые идеи

- Каждая правка возвращает новый корень; старый цел.
- `ReplaceNode` — для одного места, `ReplaceNodes` — для многих сразу, `CSharpSyntaxRewriter` — для правил по видам узлов.
- Новый узел проще получить разбором текста, чем собирать через `SyntaxFactory`.
- Пробелы и комментарии переносят сами: `WithTriviaFrom`.
- После правки узлы и семантическая модель старого дерева к новому не подходят.

## Минимальный пример

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

var root = CSharpSyntaxTree.ParseText("double price = 5;").GetRoot();
var type = root.DescendantNodes().OfType<PredefinedTypeSyntax>().Single();
var changed = root.ReplaceNode(type, SyntaxFactory.ParseTypeName("decimal").WithTriviaFrom(type));
Console.WriteLine(changed.ToFullString());
```

```text
decimal price = 5;
```

## Когда использовать и когда нет

| Задача | Чем |
|---|---|
| заменить вызов с учётом типов | правка дерева |
| переименовать один метод сейчас | команда IDE |
| создать новый файл | строка или генератор |
| выровнять код | `dotnet format` |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | замена узлов, `CSharpSyntaxRewriter`, сохранение оформления |
| [2. Продвинутая теория](advanced.ru.md) | создание узлов, несколько правок подряд, удаление |
| [3. Экспертная теория](expert.ru.md) | пометки, устаревшая модель, справочник, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn roslyn 04-rewriting-code level 5` |
| 6. Тесты | пока не создан — `/learn roslyn 04-rewriting-code level 6` |

## Связанные материалы

- [02 · Синтаксические деревья](../02-syntax-trees/overview.ru.md)
- [03 · Семантическая модель](../03-semantic-model/overview.ru.md)
