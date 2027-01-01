---
title: "05 · Сборщик мусора: базовая теория"
lang: ru
track: dotnet-internals
kind: module
doc: basics
slug: 05-gc
part: 2
tags: [dotnet, clr, garbage-collection, memory, performance]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# 05 · Сборщик мусора: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [типы в памяти](../03-type-system-and-layout/overview.ru.md), [память и GC в C#](../../../csharp/modules/12-memory-and-gc/overview.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Раз в несколько секунд сервис заказов отвечает на 80 мс дольше обычного. В это время работал сборщик мусора. Отключить его нельзя, зато можно понять, за что он берёт плату. После модуля читатель умеет:

- объяснить, какой объект сборщик считает живым;
- сказать, что происходит с объектом от поколения 0 до 2;
- посмотреть, сколько сборок было и сколько заняли паузы.

## Модель: стол и архив

На столе накапливаются бумаги. Когда стол полон, вы не разбираете мусор. Вы берёте нужные листы, перекладываете их на полку, а остальное сметаете разом. Полка заполняется медленнее, её разбирают реже. За полкой — архив: туда попадает то, что пережило две уборки, и разбирать его долго.

```mermaid
flowchart LR
  N["new"] --> G0["поколение 0<br/>стол"]
  G0 -->|"пережил сборку"| G1["поколение 1<br/>полка"]
  G1 -->|"пережил ещё одну"| G2["поколение 2<br/>архив"]
  G0 -->|"не нужен"| X["место свободно"]
  G1 --> X
  G2 --> X
```

Расчёт строится на простом наблюдении: большинство объектов нужны доли секунды — строка ответа, список позиций, временный массив. Они умирают на столе.

## Поколения

`app.cs`:

```csharp
var order = new Order(1001);
Console.WriteLine($"new order: generation {GC.GetGeneration(order)}");
GC.Collect();
Console.WriteLine($"after one collection: {GC.GetGeneration(order)}");
GC.Collect();
Console.WriteLine($"after two: {GC.GetGeneration(order)}");
GC.Collect();
Console.WriteLine($"after three: {GC.GetGeneration(order)}");
Console.WriteLine(order);

record Order(int Number);
```

```text
new order: generation 0
after one collection: 1
after two: 2
after three: 2
Order { Number = 1001 }
```

Объект не меняется, меняется только его «возраст». Дальше второго поколения идти некуда.

| Сборка | Что проверяет | Как часто |
|---|---|---|
| поколения 0 | только новые объекты | часто, доли миллисекунды |
| поколения 1 | 0 и 1 | реже |
| поколения 2, полная | всю кучу | редко, дольше всего |

## Кто считается живым

Сборщик начинает с **корней** (roots): локальные переменные работающих методов, статические поля, ссылки из родного кода. От них идёт по ссылкам дальше. До чего дошёл — живое.

`app.cs`:

```csharp
using System.Runtime.CompilerServices;

WeakReference lost = Create(out Order kept);
GC.Collect();
Console.WriteLine($"without references: alive {lost.IsAlive}");
Console.WriteLine($"cycle of two objects: alive {Cycle().IsAlive}");
Console.WriteLine(kept.Number);

[MethodImpl(MethodImplOptions.NoInlining)]
static WeakReference Create(out Order kept)
{
    kept = new Order { Number = 1 };
    return new WeakReference(new Order { Number = 2 });
}

[MethodImpl(MethodImplOptions.NoInlining)]
static WeakReference Cycle()
{
    WeakReference first = Make();
    GC.Collect();
    return first;

    [MethodImpl(MethodImplOptions.NoInlining)]
    static WeakReference Make()
    {
        var a = new Order { Number = 3 };
        a.Linked = new Order { Number = 4, Linked = a };
        return new WeakReference(a);
    }
}

class Order { public int Number; public Order? Linked; }
```

```text
without references: alive False
cycle of two objects: alive False
1
```

- Объект без ссылок исчез.
- Два объекта, ссылающихся **друг на друга**, тоже исчезли: от корней к ним пути нет. В языках со счётчиками ссылок такая пара осталась бы навсегда.

`WeakReference` — слабая ссылка: позволяет посмотреть на объект, но не удерживает его.

## За что платим

Вернёмся к [примеру из обзора](overview.ru.md). Сравните вторую часть вывода.

- **Короткоживущие:** только сборки поколения 0. Каждая находила почти пустой стол.
- **Сохранённые в списке:** каждую сборку сотни килобайт переезжали на полку, потом в архив. Паузы выросли в десятки раз.

Вывод: **выделять дёшево, хранить дорого**. Хуже всего объекты «среднего возраста»: они доживают до поколения 2 и тут же становятся не нужны.

## Сколько это стоило

`GC.CollectionCount(n)` — число сборок поколения `n` и выше, `GC.GetTotalPauseDuration()` — сумма пауз с начала работы. Снаружи то же показывает `dotnet-counters`, о нём — [модуль 10](../10-diagnostics-tools/overview.ru.md).

Пауз до 5% времени обычно не замечают. Больше 10% — повод искать причину.

## Когда использовать

| Способ уменьшить нагрузку | Когда подходит | Чем платим |
|---|---|---|
| не выделять: `Span<T>`, `StringBuilder` | горячий путь | код сложнее |
| [пул массивов](../06-memory-problems/overview.ru.md) | большие временные буферы | нужно вернуть |
| структуры вместо классов | мелкие данные в массивах | копирование |
| кэш поменьше и с пределом | много живых объектов | промахи |
| другой режим сборщика | после всего остального | память |

**Не нужно** бороться за каждое выделение в коде, который работает раз в минуту.

## Попробуйте сами

<details>
<summary>Замените массив `new byte[1000]` на `new byte[100_000]`. Что изменится у короткоживущих?</summary>


Появятся сборки поколения 2: такие массивы идут в кучу больших объектов, а её проверяют только при полной сборке.


</details>

<details>
<summary>В первом примере уберите последнюю строку с `order`. Какое поколение покажет третья строка?</summary>


Вывод не изменится: переменная нужна ещё в `GC.GetGeneration(order)`. Но после последнего использования объект считается ненужным, даже если метод ещё работает.


</details>

<details>
<summary>Вызовите `GC.Collect()` перед каждым выделением. Станет ли лучше?</summary>


Намного хуже: полная сборка тысячи раз, и всё живое сразу окажется в поколении 2.


</details>

## Ошибки новичка

- ❌ `GC.Collect()` после каждой операции → ✅ сборщик сам знает, когда выгодно.
- ❌ `x = null` в конце метода → ✅ не нужно, переменная и так уже не держит объект.
- ❌ «Память не вернулась системе — значит, утечка» → ✅ среда оставляет запас.
- ❌ Финализатор «для очистки» → ✅ `IDisposable`; финализатор продлевает жизнь объекта.

## Итоги

- Живое — то, до чего можно дойти от корней.
- Молодые проверяются часто и дёшево, старые — редко и дорого.
- Платим за выживших, а не за выброшенных.
- Число сборок и паузы можно узнать из программы.

**Дальше:** что делать, если память растёт и не возвращается, — [модуль 06](../06-memory-problems/overview.ru.md).

## Связанные материалы

- [Типы в памяти](../03-type-system-and-layout/overview.ru.md)
- [Проблемы с памятью](../06-memory-problems/overview.ru.md)
- [Память и сборщик мусора в C#](../../../csharp/modules/12-memory-and-gc/overview.ru.md)
- [Span и Memory](../../../csharp/modules/12a-span-and-memory/overview.ru.md)
- [Операционные системы](../../../operating-systems/overview.ru.md)

## Источники

- [Fundamentals of garbage collection](https://learn.microsoft.com/dotnet/standard/garbage-collection/fundamentals)
- [GC.CollectionCount](https://learn.microsoft.com/dotnet/api/system.gc.collectioncount)
- [Garbage collection and performance](https://learn.microsoft.com/dotnet/standard/garbage-collection/performance)
