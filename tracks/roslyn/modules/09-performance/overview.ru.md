---
title: "09 · Производительность"
lang: ru
track: roslyn
kind: module
doc: overview
slug: 09-performance
part: 3
levels: [1, 2, 3, 4]
tags: [roslyn, performance, incremental-generators, caching, analyzers]
versions: ".NET 11, Microsoft.CodeAnalysis.CSharp 5.13"
status: draft
updated: 2027-01-01
---

# 09 · Производительность

🌐 **Русский** · [English](overview.en.md)

> Расширение компилятора запускается после каждой нажатой клавиши. Секунда, незаметная в сборке, в редакторе превращается в «почему всё зависает».

## Коротко

Модуль о том, как не тормозить чужую работу: сравнимые модели в генераторах, узкие подписки в анализаторах, измерение и память.

## Ключевые идеи

- Сначала измерение: `ReportAnalyzer` показывает время каждого расширения.
- Генератор экономит работу, только если модели равны по содержимому.
- `ImmutableArray<T>` сравнивается по ссылке и ломает кэш.
- Символ в модели удерживает в памяти всю старую компиляцию.
- Дешёвая проверка имени — до дорогого вопроса о смысле.

## Минимальный пример

```csharp
using System.Collections.Immutable;

var first = new Model("Cart", ["Id", "Total"]);
var second = new Model("Cart", ["Id", "Total"]);
Console.WriteLine($"ImmutableArray in a record: {first == second}");
Console.WriteLine($"the same as one string:     {new Flat("Cart", "Id,Total") == new Flat("Cart", "Id,Total")}");

record Model(string Name, ImmutableArray<string> Properties);
record Flat(string Name, string Properties);
```

```text
ImmutableArray in a record: False
the same as one string:     True
```

## Когда использовать и когда нет

| Ситуация | Решение |
|---|---|
| генератор в пакете или большом проекте | проверить кэш тестом |
| правило на вызовы и имена | узкая подписка, проверка имени первой |
| одноразовый инструмент | не оптимизировать |
| медленная сборка | сначала отчёт, потом правки |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | почему тормозит редактор, равенство моделей, замер сборки |
| [2. Продвинутая теория](advanced.ru.md) | массив со сравнением, цена отбора, быстрые анализаторы |
| [3. Экспертная теория](expert.ru.md) | память, устройство кэша, справочник, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn roslyn 09-performance level 5` |
| 6. Тесты | пока не создан — `/learn roslyn 09-performance level 6` |

## Связанные материалы

- [05 · Анализаторы](../05-analyzers/overview.ru.md)
- [07 · Инкрементальные генераторы](../07-source-generators/overview.ru.md)
- [08 · Тестирование](../08-testing/overview.ru.md)
