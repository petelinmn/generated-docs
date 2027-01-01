---
title: "05 · Сборщик мусора"
lang: ru
track: dotnet-internals
kind: module
doc: overview
slug: 05-gc
part: 2
levels: [1, 2, 3, 4]
tags: [dotnet, clr, garbage-collection, memory, performance]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# 05 · Сборщик мусора

🌐 **Русский** · [English](overview.en.md)

> Сборщик не ищет мусор. Он ищет живое, а всё остальное считает свободным местом. Поэтому тысяча брошенных объектов почти ничего не стоит, а тысяча сохранённых стоит дорого.

## Коротко

Модуль о том, когда запускается сборка мусора, от чего зависит пауза и какие настройки действительно меняют дело.

## Ключевые идеи

- Живым считается то, до чего можно дойти от **корней**: переменных, статических полей.
- Куча делится на **поколения**: большинство объектов умирает молодыми, и проверяют в основном молодых.
- Цена сборки — в выживших: их нужно обойти и переместить.
- Большие объекты (от 85 000 байт) живут отдельно и собираются редко.
- Есть два режима: для рабочей станции и для сервера.

## Минимальный пример

`app.cs`:

```csharp
Run("short-lived", keep: false);
Run("kept in a list", keep: true);

static void Run(string title, bool keep)
{
    GC.Collect();
    var list = new List<byte[]>();
    int[] before = [GC.CollectionCount(0), GC.CollectionCount(1), GC.CollectionCount(2)];
    TimeSpan pause = GC.GetTotalPauseDuration();
    for (var i = 0; i < 300_000; i++)
    {
        var buffer = new byte[1000];
        if (keep) list.Add(buffer);
    }
    TimeSpan total = GC.GetTotalPauseDuration() - pause;
    Console.WriteLine($"{title}: gen0 {GC.CollectionCount(0) - before[0]}, gen1 {GC.CollectionCount(1) - before[1]}, " +
                      $"gen2 {GC.CollectionCount(2) - before[2]}, pauses {total.TotalMilliseconds:0} ms");
    GC.KeepAlive(list);
}
```

```text
short-lived: gen0 24, gen1 0, gen2 0, pauses 1 ms
kept in a list: gen0 28, gen1 27, gen2 4, pauses 69 ms
```

Выделено одинаково — по 300 МБ. Брошенные массивы стоили пары миллисекунд пауз, сохранённые — в десятки раз больше.

## Когда применять и когда нет

| Ситуация | Что делать |
|---|---|
| обычный сервис | настройки по умолчанию |
| долгие паузы | меньше выделять и не держать лишнего; затем режимы |
| контейнер с пределом памяти | проверить, видит ли предел среда |
| `GC.Collect()` «на всякий случай» | не нужно |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | поколения, корни, цена сборки |
| [2. Продвинутая теория](advanced.ru.md) | LOH и POH, серверный режим, предел памяти в контейнере |
| [3. Экспертная теория](expert.ru.md) | карты, регионы, фоновая сборка, настройки, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn dotnet-internals 05-gc level 5` |
| 6. Тесты | пока не создан — `/learn dotnet-internals 05-gc level 6` |

## Связанные материалы

- [Типы в памяти](../03-type-system-and-layout/overview.ru.md)
- [Проблемы с памятью](../06-memory-problems/overview.ru.md)
- [Память и сборщик мусора в C#](../../../csharp/modules/12-memory-and-gc/overview.ru.md)
- [Span и Memory](../../../csharp/modules/12a-span-and-memory/overview.ru.md)
- [Операционные системы](../../../operating-systems/overview.ru.md)
- [07 · Аллокаторы (Rust systems)](../../../rust-systems/modules/07-allocators/overview.ru.md)
