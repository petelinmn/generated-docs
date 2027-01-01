---
title: "03 · Семантическая модель"
lang: ru
track: roslyn
kind: module
doc: overview
slug: 03-semantic-model
part: 1
levels: [1, 2, 3, 4]
tags: [roslyn, semantic-model, symbols, csharp, data-flow]
versions: ".NET 11, Microsoft.CodeAnalysis.CSharp 5.13"
status: draft
updated: 2027-01-01
---

# 03 · Семантическая модель

🌐 **Русский** · [English](overview.en.md)

> Дерево знает, как написано. Семантическая модель знает, что это значит: чей это метод и какого типа выражение.

## Коротко

Модуль о вопросах к компилятору: что обозначает имя, какой тип у выражения, кто предок класса, куда текут данные.

## Ключевые идеи

- `SemanticModel` отвечает на вопросы об узлах одного дерева в составе `Compilation`.
- Символ (`ISymbol`) — это сам тип, метод или переменная, а не место в тексте.
- Использование — `GetSymbolInfo`, объявление — `GetDeclaredSymbol`, тип выражения — `GetTypeInfo`.
- Символы сравнивают через `SymbolEqualityComparer`, а не по имени.
- `IOperation` показывает смысл одинаково для разных записей.

## Минимальный пример

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

var tree = CSharpSyntaxTree.ParseText("class Cart { void M() { var total = 5 * 2m; } }");
var references = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
    .Split(Path.PathSeparator).Select(path => MetadataReference.CreateFromFile(path));
SemanticModel model = CSharpCompilation.Create("Shop", [tree], references).GetSemanticModel(tree);
var expression = tree.GetRoot().DescendantNodes().OfType<BinaryExpressionSyntax>().Single();
Console.WriteLine(model.GetTypeInfo(expression).Type);
```

```text
decimal
```

## Когда использовать и когда нет

| Вопрос | Чем ответить |
|---|---|
| `Now` — это `System.DateTime.Now`? | `GetSymbolInfo` |
| какой тип скрыт за `var`? | `GetTypeInfo` |
| пуст ли `catch`? | хватит дерева |
| какое значение будет у переменной? | никак: это известно только при запуске |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | символы, типы, привязка имён, правило про `DateTime.Now` |
| [2. Продвинутая теория](advanced.ru.md) | преобразования, потоки данных, `IOperation`, проверка `null` |
| [3. Экспертная теория](expert.ru.md) | неудачная привязка, обобщения, справочник символов, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn roslyn 03-semantic-model level 5` |
| 6. Тесты | пока не создан — `/learn roslyn 03-semantic-model level 6` |

## Связанные материалы

- [01 · Компилятор как библиотека](../01-compiler-pipeline/overview.ru.md)
- [02 · Синтаксические деревья](../02-syntax-trees/overview.ru.md)
- [C#: рефлексия и генераторы](../../../csharp/modules/20-reflection-and-source-generators/overview.ru.md)
