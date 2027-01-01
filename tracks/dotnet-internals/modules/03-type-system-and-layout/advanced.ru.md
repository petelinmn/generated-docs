---
title: "03 · Типы в памяти: продвинутая теория"
lang: ru
track: dotnet-internals
kind: module
doc: advanced
slug: 03-type-system-and-layout
part: 1
tags: [dotnet, clr, memory-layout, boxing, type-system]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# 03 · Типы в памяти: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~45 мин

## Строка кэша

Процессор читает память не байтами, а **строками кэша** по 64 байта. Взяв первую точку из массива структур, он получает ещё три даром. Объекты, разбросанные по куче, такой выгоды не дают: каждый — новая строка. Подробнее — [память и кэш](../../../computer-architecture/overview.ru.md).

Отсюда два приёма:

- **горячее отдельно от холодного:** если цикл читает только цену, а в записи ещё описание и фото, вынесите цену в свой массив;
- **поля, которые читают вместе, — рядом.** У класса порядок выбирает среда, у структуры — вы.

Обратная беда — **ложное разделение** (false sharing): два потока пишут в разные счётчики, которые попали в одну строку кэша, и ядра отбирают её друг у друга. Счётчики разносят на 64 байта или дают каждому потоку свой и складывают в конце.

## Массив внутри структуры

Несколько значений одного типа без выделения массива:

`app.cs`:

```csharp
using System.Runtime.CompilerServices;

var week = new Week();
week[0] = 12;
week[6] = 30;
int total = 0;
foreach (int orders in week) total += orders;
Console.WriteLine($"{total} orders, {Unsafe.SizeOf<Week>()} bytes, no array");

[InlineArray(7)]
struct Week { private int _first; }
```

```text
42 orders, 28 bytes, no array
```

Семь `int` лежат подряд прямо в структуре. Среда проверяет границы, как у массива. Компилятор пользуется тем же приёмом для `params ReadOnlySpan<T>` и литералов `[a, b, c]`.

## Статические поля и когда они готовы

`app.cs`:

```csharp
Console.WriteLine("start");
Console.WriteLine(Eager.Name);
Console.WriteLine(Lazy.Name);
try { Broken.Touch(); } catch (Exception error) { Console.WriteLine($"{error.GetType().Name} <- {error.InnerException!.GetType().Name}"); }
try { Broken.Touch(); } catch (Exception error) { Console.WriteLine($"again: {error.GetType().Name}"); }

static class Eager { public static readonly string Name = Say("field initializer"); static string Say(string text) { Console.WriteLine($"  {text}"); return "eager"; } }
static class Lazy { public static readonly string Name; static Lazy() { Console.WriteLine("  static constructor"); Name = "lazy"; } }
static class Broken { private static readonly int Limit = int.Parse("ten"); public static void Touch() => Console.WriteLine(Limit); }
```

```text
start
  field initializer
eager
  static constructor
lazy
TypeInitializationException <- FormatException
again: TypeInitializationException
```

- `Eager` с инициализаторами и без статического конструктора: среда может подготовить поля в любой момент до первого чтения.
- `Lazy` с явным `static Lazy()`: конструктор выполнится точно перед первым обращением.
- `Broken`: ошибка в инициализаторе завёрнута в `TypeInitializationException`, и тип испорчен **до конца работы**: повторной попытки не будет. Поэтому чтение настроек и сеть в статических полях опасны.

Статический конструктор выполняется один раз и под блокировкой. Два типа, ждущие друг друга в двух потоках, могут увидеть поле ещё пустым.

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| структура в `Dictionary` без `IEquatable<T>` | упаковка и рефлексия в `Equals` | `readonly record struct` |
| `enum` или структура в строке формата `string.Format` | упаковка | интерполяция |
| `readonly`-поле с изменяемой структурой | метод меняет копию | `readonly struct` |
| `foreach` по `IEnumerable<T>` вместо `List<T>` | перечислитель упакован | конкретный тип в горячем коде |
| порядок полей «по алфавиту» в большой структуре | пустоты | по убыванию размера или `LayoutKind.Auto` |

## Связанные материалы

- [Загрузка сборок](../02-assembly-loading/overview.ru.md)
- [JIT-компиляция](../04-jit/overview.ru.md)
- [Память и сборщик мусора](../../../csharp/modules/12-memory-and-gc/overview.ru.md)
- [Взаимодействие и unsafe](../../../csharp/modules/20a-interop-and-unsafe/overview.ru.md)
- [Архитектура компьютера](../../../computer-architecture/overview.ru.md)

## Источники

- [InlineArrayAttribute](https://learn.microsoft.com/dotnet/api/system.runtime.compilerservices.inlinearrayattribute)
- [Static constructors](https://learn.microsoft.com/dotnet/csharp/programming-guide/classes-and-structs/static-constructors)
- [Unsafe.SizeOf](https://learn.microsoft.com/dotnet/api/system.runtime.compilerservices.unsafe.sizeof)
