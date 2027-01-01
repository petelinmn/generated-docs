---
title: "03 · Типы в памяти: базовая теория"
lang: ru
track: dotnet-internals
kind: module
doc: basics
slug: 03-type-system-and-layout
part: 1
tags: [dotnet, clr, memory-layout, boxing, type-system]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# 03 · Типы в памяти: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [структуры и записи](../../../csharp/modules/05-interfaces-structs-records/overview.ru.md), [память и GC](../../../csharp/modules/12-memory-and-gc/overview.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Сервис заказов держит в памяти миллион точек доставки: два числа по 8 байт, всего 16 МБ. Диспетчер задач показывает 40. Откуда лишнее? После модуля читатель умеет:

- посчитать размер объекта и структуры;
- объяснить, что такое выравнивание и упаковка;
- измерить выделение памяти в программе.

## Модель: посылки и ячейки

Объект — посылка: кроме вещей есть коробка и наклейка. Наклейка говорит, что внутри (тип), на коробке есть место для пометок склада. Даже пустая посылка занимает место на полке, и полки нарезаны шагом в 8 байт.

Структура — сама вещь без коробки. Её кладут прямо в ячейку. Но если вещь попросили «оформить как посылку», её копируют в коробку: это **упаковка**.

```mermaid
flowchart LR
  R["переменная<br/>ссылка, 8 байт"] --> O
  subgraph O["объект Order в куче: 24 байта"]
    direction TB
    H["заголовок — 8"] --- T["указатель на тип — 8"] --- F["Number: int — 4"] --- P["пусто — 4"]
  end
```

- **Заголовок** (object header) нужен `lock` и `GetHashCode`; из восьми байт используются четыре, остальные — выравнивание.
- **Указатель на тип** ведёт к **таблице методов** (method table): по ней среда знает тип, размер и методы объекта.

## Считаем размеры

Разберём вывод [примера из обзора](overview.ru.md). Он измеряет, сколько байт выделил поток: `GC.GetAllocatedBytesForCurrentThread` до и после.

| Что | Расчёт | Итого |
|---|---|---|
| `new object()` | 8 + 8 + 0, но минимум 24 | 24 |
| класс с `int` | 8 + 8 + 4 + 4 пустых | 24 |
| класс с `int` и `long` | 8 + 8 + 8 + 4 + 4 пустых | 32 |
| `byte[1]` | 8 + 8 + 8 (длина) + 1 + 7 пустых | 32 |
| `int[10]` | 24 + 40 | 64 |
| `string[10]` | 24 + 10 ссылок по 8 | 104, и это без самих строк |
| строка из 3 букв | 8 + 8 + 4 (длина) + 3·2 + 2 (нуль в конце) = 28 | 32 |

Общее правило: сложить и округлить вверх до 8.

Теперь вернёмся к миллиону точек. Объект — 16 служебных байт и 16 полезных, да ещё ссылка в массиве:

`app.cs`:

```csharp
#:property NoWarn=CS0649
using System.Diagnostics;

var points = new PointClass[1_000_000];
var values = new PointStruct[1_000_000];
long before = GC.GetTotalMemory(true);
for (var i = 0; i < points.Length; i++) points[i] = new() { X = i };
Console.WriteLine($"classes: {Math.Round((double)(GC.GetTotalMemory(true) - before) / points.Length) + 8} bytes per item");
Console.WriteLine($"structs: 16 bytes per item");
var random = new Random(1);
random.Shuffle(points);                 // as in a program that works for a long time
for (var pass = 0; pass < 3; pass++) { Sum1(points); Sum2(values); }
Console.WriteLine($"walking is slower with classes: {Time(() => Sum1(points)) > 3 * Time(() => Sum2(values))}");

static long Sum1(PointClass[] items) { long sum = 0; foreach (var item in items) sum += item.X; return sum; }
static long Sum2(PointStruct[] items) { long sum = 0; foreach (var item in items) sum += item.X; return sum; }
static double Time(Func<long> action)
{
    var best = double.MaxValue;
    for (var i = 0; i < 20; i++) { var start = Stopwatch.GetTimestamp(); action(); best = Math.Min(best, Stopwatch.GetElapsedTime(start).TotalMilliseconds); }
    return best;
}
class PointClass { public long X; public long Y; }
struct PointStruct { public long X; public long Y; }
```

```text
classes: 40 bytes per item
structs: 16 bytes per item
walking is slower with classes: True
```

Структур в массиве — ровно 16 байт на точку. Сумма по объектам считается дольше: они разбросаны, и за каждым процессор идёт в память отдельно.

## Выравнивание

Процессору удобно читать 8-байтное число по адресу, кратному восьми. Поэтому между полями структуры остаются пустоты.

`app.cs`:

```csharp
#:property NoWarn=CS0649
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

Console.WriteLine($"Bad:    {Unsafe.SizeOf<Bad>()} bytes");
Console.WriteLine($"Good:   {Unsafe.SizeOf<Good>()} bytes");
Console.WriteLine($"Auto:   {Unsafe.SizeOf<Auto>()} bytes");
Console.WriteLine($"Packed: {Unsafe.SizeOf<Packed>()} bytes");
Bad bad = default;
Console.WriteLine($"Bad: Gift at {Offset(ref bad, ref bad.Gift)}, Price at {Offset(ref bad, ref bad.Price)}, Paid at {Offset(ref bad, ref bad.Paid)}");

static long Offset<T>(ref Bad start, ref T field) => Unsafe.ByteOffset(ref Unsafe.As<Bad, byte>(ref start), ref Unsafe.As<T, byte>(ref field));

struct Bad { public bool Gift; public long Price; public bool Paid; }
struct Good { public long Price; public bool Gift; public bool Paid; }
[StructLayout(LayoutKind.Auto)] struct Auto { public bool Gift; public long Price; public bool Paid; }
[StructLayout(LayoutKind.Sequential, Pack = 1)] struct Packed { public bool Gift; public long Price; public bool Paid; }
```

```text
Bad:    24 bytes
Good:   16 bytes
Auto:   16 bytes
Packed: 10 bytes
Bad: Gift at 0, Price at 8, Paid at 16
```

- `Bad`: после `Gift` пропущено 7 байт, после `Paid` — ещё 7.
- `Good`: большое поле первым, и два `bool` встали рядом.
- `Auto` — среда сама переставила поля. У **классов** она делает это всегда, у структур — только по просьбе: структуры часто передают в C, где порядок важен.
- `Packed` без пустот, но доступ к невыровненному полю бывает медленнее.

## Упаковка

`app.cs`:

```csharp
int count = 42;
object box = count;            // a copy in a new object
count++;
Console.WriteLine($"variable {count}, box {box}, back {(int)box}");
try { Console.WriteLine((long)box); } catch (InvalidCastException error) { Console.WriteLine(error.Message); }

Measure("interface", () => { IPrice price = new Price(900); return price.Value; });
Measure("list of objects", () => { var list = new List<object>(4) { 1, 2, 3 }; return list.Count; });
Measure("list of int", () => { var list = new List<int>(4) { 1, 2, 3 }; return list.Count; });

static void Measure(string title, Func<int> action)
{
    for (var i = 0; i < 300; i++) { action(); Thread.Sleep(1); }       // give the JIT time to optimize
    long before = GC.GetAllocatedBytesForCurrentThread();
    for (var i = 0; i < 1000; i++) action();
    Console.WriteLine($"{title}: {(GC.GetAllocatedBytesForCurrentThread() - before) / 1000} bytes");
}

interface IPrice { int Value { get; } }
readonly record struct Price(int Value) : IPrice;
```

```text
variable 43, box 42, back 42
Unable to cast object of type 'System.Int32' to type 'System.Int64'.
interface: 0 bytes
list of objects: 160 bytes
list of int: 72 bytes
```

- После `count++` в коробке осталось 42: это копия.
- Достать можно только тот же тип. `(long)box` — ошибка, нужно `(long)(int)box`.
- Список `object` стоил 160 байт против 72: к массиву ссылок добавились три коробки.
- Строка `interface: 0` — сюрприз: JIT увидел, что коробка не покидает метод, и убрал её. Об этом — [модуль 04](../04-jit/overview.ru.md). Рассчитывать на это в общем случае нельзя.

## Когда использовать

| Вариант | Память на точку | Подходит | Не подходит |
|---|---|---|---|
| класс | 40 байт с ссылкой | объект с поведением, общий для многих | миллионы мелких значений |
| структура | 16 | мелкие неизменяемые данные, массивы | больше 16–24 байт при частой передаче |
| два массива `long[]` | 16 | цикл читает одно поле из многих | код, где нужна точка целиком |

Сначала выбирайте по смыслу, а раскладку меняйте, когда измерение показало проблему.

## Попробуйте сами

<details>
<summary>Добавьте в `WithInt` поле `public byte B`. Вырастет ли объект?</summary>


Нет: байт встанет в пустые 4. Останется 24.


</details>

<details>
<summary>Сколько займёт `bool[1000]` и `new List<bool>(1000)`?</summary>


`bool` — целый байт: 24 + 1000 = 1024. У списка ещё 32 байта на сам объект.


</details>

<details>
<summary>Что напечатает `(int)box == count` в примере с упаковкой?</summary>


`False`: 42 и 43.


</details>

## Ошибки новичка

- ❌ «Структуры лежат на стеке» → ✅ там, где объявлены: поле класса лежит в куче вместе с объектом.
- ❌ Список `object` или `ArrayList` для чисел → ✅ `List<int>`.
- ❌ Большая изменяемая структура → ✅ класс или маленькая `readonly struct`.
- ❌ `Marshal.SizeOf` для размера в .NET → ✅ `Unsafe.SizeOf<T>()`: первый отвечает для мира C, где `bool` — 4 байта.

## Итоги

- К полям объекта добавьте 16 байт и округлите до 8; минимум 24.
- Структура занимает свои поля и пустоты между ними.
- Упаковка — новый объект и копия.
- Массив структур компактнее и ближе процессору.

**Дальше:** кто решил убрать коробку и когда методы становятся быстрыми — [модуль 04](../04-jit/overview.ru.md).

## Связанные материалы

- [Загрузка сборок](../02-assembly-loading/overview.ru.md)
- [JIT-компиляция](../04-jit/overview.ru.md)
- [Память и сборщик мусора](../../../csharp/modules/12-memory-and-gc/overview.ru.md)
- [Взаимодействие и unsafe](../../../csharp/modules/20a-interop-and-unsafe/overview.ru.md)
- [Архитектура компьютера](../../../computer-architecture/overview.ru.md)

## Источники

- [Boxing and unboxing](https://learn.microsoft.com/dotnet/csharp/programming-guide/types/boxing-and-unboxing)
- [StructLayoutAttribute](https://learn.microsoft.com/dotnet/api/system.runtime.interopservices.structlayoutattribute)
- [Choosing between class and struct](https://learn.microsoft.com/dotnet/standard/design-guidelines/choosing-between-class-and-struct)
