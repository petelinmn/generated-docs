---
title: "02 · Синтаксические деревья"
lang: ru
track: roslyn
kind: module
doc: overview
slug: 02-syntax-trees
part: 1
levels: [1, 2, 3, 4]
tags: [roslyn, syntax-tree, ast, csharp, trivia]
versions: ".NET 11, Microsoft.CodeAnalysis.CSharp 5.13"
status: draft
updated: 2027-01-01
---

# 02 · Синтаксические деревья

🌐 **Русский** · [English](overview.en.md)

> Дерево хранит файл целиком, до последнего пробела: в нём ищут, по нему сообщают место ошибки, из него собирают новый код.

## Коротко

Модуль о том, из чего состоит синтаксическое дерево C# и как находить в нём нужные места: вызовы, методы, пустые `catch`, комментарии.

## Ключевые идеи

- Узел (node) — конструкция языка, токен (token) — слово или знак, trivia — пробелы и комментарии.
- Дерево полное: из него восстанавливается исходный текст без потерь.
- `DescendantNodes().OfType<…>()` — основной способ поиска.
- Код с ошибками тоже разбирается: недостающее помечено `IsMissing`.
- Дерево знает, как написано, но не знает, что это значит: типы — в семантической модели.

## Минимальный пример

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

var root = CSharpSyntaxTree.ParseText("class Cart { int count; int Total() => 5; }").GetCompilationUnitRoot();
foreach (var method in root.DescendantNodes().OfType<MethodDeclarationSyntax>())
    Console.WriteLine(method.Identifier);
```

```text
Total
```

## Когда использовать и когда нет

| Вопрос | Достаточно дерева |
|---|---|
| есть ли пустой `catch` | да |
| сколько параметров у метода | да |
| какого типа переменная `var` | нет |
| тот ли это `DateTime` | нет |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | узлы, токены, trivia, поиск нужного места |
| [2. Продвинутая теория](advanced.ru.md) | обходчик, код с ошибками, образцы |
| [3. Экспертная теория](expert.ru.md) | красные и зелёные узлы, повторный разбор, справочник, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn roslyn 02-syntax-trees level 5` |
| 6. Тесты | пока не создан — `/learn roslyn 02-syntax-trees level 6` |

## Связанные материалы

- [01 · Компилятор как библиотека](../01-compiler-pipeline/overview.ru.md)
- [Компиляторы](../../../compilers/overview.ru.md)
