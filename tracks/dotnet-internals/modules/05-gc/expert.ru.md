---
title: "05 · Сборщик мусора: экспертная теория"
lang: ru
track: dotnet-internals
kind: module
doc: expert
slug: 05-gc
part: 2
tags: [dotnet, clr, garbage-collection, memory, performance]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# 05 · Сборщик мусора: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~50 мин

## Шаги сборки

1. **Остановка.** Потоки доходят до безопасного места и замирают.
2. **Пометка** (mark): обход от корней, живые отмечены.
3. **План** (plan): сколько места освободится и стоит ли уплотнять.
4. **Перемещение и правка ссылок** (relocate, compact) — или **подметание** (sweep): дыры записаны в список свободных.
5. Потоки продолжают работу.

При сборке поколения 0 обходить поколение 2 нельзя: исчезнет весь выигрыш. Но старый объект может ссылаться на молодой:

`app.cs`:

```csharp
using System.Runtime.CompilerServices;

var cache = new Cache();
GC.Collect(); GC.Collect();
Console.WriteLine($"cache is in generation {GC.GetGeneration(cache)}");
WeakReference young = Put(cache);
GC.Collect(0);
Console.WriteLine($"a young object held only by an old one: alive {young.IsAlive}, generation {GC.GetGeneration(cache.Last!)}");

[MethodImpl(MethodImplOptions.NoInlining)]
static WeakReference Put(Cache cache) { cache.Last = new byte[10]; return new WeakReference(cache.Last); }

class Cache { public byte[]? Last; }
```

```text
cache is in generation 2
a young object held only by an old one: alive True, generation 1
```

Каждая запись ссылки в поле идёт через **барьер записи** (write barrier) — несколько инструкций, которые отмечают участок старой кучи в **таблице карт** (card table). Сборка молодых просматривает только отмеченные участки. Следствие: массовое изменение ссылок в старых объектах делает даже молодые сборки дороже.

## Фоновая сборка

Полная сборка в основном идёт **в фоне** (background GC): программа работает, пока старшее поколение помечается, паузы — только в начале и в конце. Во время неё возможны обычные молодые сборки. Фоновая не уплотняет; когда мешают дыры или память кончается, случается полная **блокирующая**.

## Регионы

С .NET 7 куча на 64-битных системах состоит из регионов (обычно по 4 МБ), а не из больших сегментов. Регион целиком принадлежит одному поколению и может сменить его без копирования. Пустые регионы возвращаются системе.

## Когда объект умирает

`app.cs`:

```csharp
using System.Runtime.CompilerServices;

Run();

[MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.AggressiveOptimization)]
static void Run()
{
    var file = new Handle();
    GC.Collect();
    GC.WaitForPendingFinalizers();
    Console.WriteLine("the method is still running");
}

class Handle { ~Handle() => Console.WriteLine("the finalizer has already run"); }
```

```text
the finalizer has already run
the method is still running
```

Финализатор сработал **до конца метода**: после последнего использования переменная `file` не корень. Если объект держит родной ресурс, которым ещё пользуются, поставьте `GC.KeepAlive(file)` в конце или, лучше, `SafeHandle`.

## Справочник настроек

| `runtimeconfig.json` / переменная | Что делает |
|---|---|
| `System.GC.Server` / `DOTNET_gcServer` | серверный режим |
| `System.GC.Concurrent` / `DOTNET_gcConcurrent` | фоновая сборка, по умолчанию да |
| `System.GC.HeapHardLimit` / `DOTNET_GCHeapHardLimit` | предел кучи; в переменной — шестнадцатеричное число |
| `System.GC.HeapHardLimitPercent` | предел в процентах |
| `System.GC.HeapCount` | число куч сервера |
| `System.GC.ConserveMemory` | 0–9: охотнее уплотнять |
| `System.GC.LOHThreshold` | порог больших объектов |
| `System.GC.RetainVM` | не возвращать память системе |
| `DOTNET_GCgen0size` | бюджет поколения 0 |

| `GCSettings.LatencyMode` | Смысл |
|---|---|
| `Interactive` | обычный, фоновая сборка включена |
| `Batch` | без фоновой: больше пропускная способность |
| `SustainedLowLatency` | избегать блокирующих полных сборок |
| `NoGCRegion` | участок без сборок, если хватит заявленной памяти |

`app.cs`:

```csharp
using System.Runtime;

bool started = GC.TryStartNoGCRegion(20_000_000);
int before = GC.CollectionCount(0);
for (var i = 0; i < 10_000; i++) _ = new byte[1000];
Console.WriteLine($"started {started}, collections inside: {GC.CollectionCount(0) - before}");
if (GCSettings.LatencyMode == GCLatencyMode.NoGCRegion) GC.EndNoGCRegion();
```

```text
started True, collections inside: 0
```

## Подвохи

- **`GC.GetTotalMemory(false)`** включает мусор. Для сравнения вызывайте с `true`.
- **Память процесса** не равна куче: есть код JIT, стеки, родные буферы.
- **Объекты с финализатором** живут на одну сборку дольше — [модуль 06](../06-memory-problems/overview.ru.md).
- **Закреплённые через `fixed` объекты** мешают уплотнять молодые регионы; долгое закрепление — в POH.
- **Замер выделений в потоке** не видит выделений в других потоках: есть `GC.GetTotalAllocatedBytes`.
- **Один большой массив ссылок** в поколении 2 — длинная пометка, даже если он не меняется.

## Вопросы с собеседований

<details>
<summary>Что такое корни?</summary>


Места, откуда начинается обход: стек и регистры, статические поля, `GCHandle`, очередь финализации.


</details>

<details>
<summary>Зачем поколения?</summary>


Большинство объектов умирает молодыми; чаще проверять стоит только новые.


</details>

<details>
<summary>Как сборка поколения 0 узнаёт о ссылках из поколения 2?</summary>


По таблице карт, которую заполняет барьер записи.


</details>

<details>
<summary>Чем плохи большие временные массивы?</summary>


Их место освобождает только полная сборка, а куча дробится.


</details>

<details>
<summary>Чем серверный режим отличается от режима рабочей станции?</summary>


Несколько куч и потоков сборки, большие бюджеты: реже и короче паузы, больше памяти.


</details>

<details>
<summary>Может ли быть утечка при сборщике мусора?</summary>


Да: объект достижим, но никому не нужен.


</details>

<details>
<summary>Соберёт ли сборщик цикл из двух объектов?</summary>


Да, если до них нет пути от корней.


</details>

<details>
<summary>Что делает `GC.KeepAlive`?</summary>


Ничего, кроме того, что считается использованием: объект жив до этой строки.


</details>

<details>
<summary>Контейнер убит с кодом 137, исключения не было. Почему?</summary>


Процесс вышел за предел контейнера раньше, чем за предел кучи: родная память, стеки, большая доля.


</details>

<details>
<summary>Когда оправдан `GC.Collect`?</summary>


Почти никогда: в тестах на утечки или один раз после выгрузки огромных данных.


</details>

## Чек-лист code review

- Нет `GC.Collect` в рабочем коде.
- Большие буферы берутся из пула и возвращаются.
- У коллекций задана ёмкость, когда размер известен.
- Кэши ограничены по размеру.
- Режим и предел кучи соответствуют контейнеру.
- Родные ресурсы — в `SafeHandle`.

## Связанные материалы

- [Типы в памяти](../03-type-system-and-layout/overview.ru.md)
- [Проблемы с памятью](../06-memory-problems/overview.ru.md)
- [Память и сборщик мусора в C#](../../../csharp/modules/12-memory-and-gc/overview.ru.md)
- [Span и Memory](../../../csharp/modules/12a-span-and-memory/overview.ru.md)
- [Операционные системы](../../../operating-systems/overview.ru.md)

## Источники

- [Book of the Runtime: garbage collection](https://github.com/dotnet/runtime/blob/main/docs/design/coreclr/botr/garbage-collection.md)
- [Runtime configuration: garbage collector](https://learn.microsoft.com/dotnet/core/runtime-config/garbage-collector)
- [Latency modes](https://learn.microsoft.com/dotnet/standard/garbage-collection/latency)
