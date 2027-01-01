---
title: "05 · Сборщик мусора: продвинутая теория"
lang: ru
track: dotnet-internals
kind: module
doc: advanced
slug: 05-gc
part: 2
tags: [dotnet, clr, garbage-collection, memory, performance]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# 05 · Сборщик мусора: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~50 мин

## Отдельные кучи

`app.cs`:

```csharp
Show("84 975 bytes", new byte[84_975]);
Show("84 976 bytes", new byte[84_976]);
Show("10 000 doubles", new double[10_000]);
Show("11 000 doubles", new double[11_000]);
Show("pinned array", GC.AllocateArray<byte>(100, pinned: true));
Show("string literal", "tea");

string[] names = ["gen0", "gen1", "gen2", "LOH", "POH"];
GC.Collect();
var info = GC.GetGCMemoryInfo();
for (var i = 0; i < names.Length; i++)
    Console.WriteLine($"{names[i]}: {info.GenerationInfo[i].SizeAfterBytes / 1024} KB");

static void Show(string title, object item) => Console.WriteLine($"{title,-15} generation {GC.GetGeneration(item)}");
```

```text
84 975 bytes    generation 0
84 976 bytes    generation 2
10 000 doubles  generation 0
11 000 doubles  generation 2
pinned array    generation 2
string literal  generation 2147483647
gen0: 0 KB
gen1: 177 KB
gen2: 0 KB
LOH: 169 KB
POH: 8 KB
```

- **LOH** (large object heap) — объекты от 85 000 байт вместе со служебными. Они сразу считаются поколением 2, и обычно их не перемещают. `84 975 + 24` байта ещё помещаются в обычную кучу, на байт больше — уже нет.
- **POH** (pinned object heap) — массивы, которые нельзя двигать: их адрес отдан родному коду.
- **Строковые литералы** лежат в замороженной куче: они живут до конца программы, и сборщик их не проверяет.

Большой временный массив — худший случай: он дорог при создании (память обнуляется) и исчезает только при полной сборке.

## Режим рабочей станции и серверный

`app.cs`:

```csharp
#:property PublishAot=false
using System.Diagnostics;

long start = Stopwatch.GetTimestamp();
Parallel.For(0, 8, _ =>
{
    var recent = new Queue<string>();
    for (var i = 0; i < 1_500_000; i++)
    {
        recent.Enqueue(i.ToString());
        if (recent.Count > 20_000) recent.Dequeue();
    }
});
var info = GC.GetGCMemoryInfo(GCKind.Any);
Console.WriteLine($"{Stopwatch.GetElapsedTime(start).TotalMilliseconds,5:0} ms, collections {GC.CollectionCount(0),4}, " +
                  $"pauses {GC.GetTotalPauseDuration().TotalMilliseconds,5:0} ms, committed {info.TotalCommittedBytes / 1024 / 1024} MB");
```

```bash
dotnet build app.cs -c Release -o out > build.txt
echo "workstation: $(DOTNET_gcServer=0 dotnet out/app.dll)"
echo "server:      $(DOTNET_gcServer=1 dotnet out/app.dll)"
```

```text
workstation:   380 ms, collections   37, pauses   318 ms, committed 21 MB
server:        217 ms, collections   25, pauses   131 ms, committed 54 MB
```

Числа — с одной машины; важна разница.

| | Рабочая станция | Сервер |
|---|---|---|
| Куч | одна | по числу ядер, меняется по нагрузке |
| Кто собирает | поток, которому не хватило места | свой поток на каждую кучу |
| Память | меньше | больше |
| Подходит | настольные программы, мелкие контейнеры | веб-сервис на нескольких ядрах |

ASP.NET Core включает серверный режим сам. С .NET 9 он ещё и подстраивает число куч под нагрузку (**DATAS**), поэтому в покое занимает меньше памяти, чем раньше. Задать режим: `<ServerGarbageCollection>true</ServerGarbageCollection>` или `DOTNET_gcServer=1`.

## Предел памяти

`app.cs`:

```csharp
#:property PublishAot=false
using System.Runtime;

var info = GC.GetGCMemoryInfo();
Console.WriteLine($"server: {GCSettings.IsServerGC}, latency: {GCSettings.LatencyMode}, limit: {info.TotalAvailableMemoryBytes / 1024 / 1024} MB");
try
{
    var list = new List<byte[]>();
    while (list.Count < 300) list.Add(new byte[1024 * 1024]);
    Console.WriteLine($"{list.Count} MB kept");
}
catch (OutOfMemoryException) { Console.WriteLine("OutOfMemoryException"); }
```

```bash
dotnet build app.cs -c Release -o out > build.txt
dotnet out/app.dll | sed 's/limit: .*/limit: all memory/'
DOTNET_gcServer=1 dotnet out/app.dll | sed 's/limit: .*/limit: all memory/'
DOTNET_GCHeapHardLimit=0x8000000 dotnet out/app.dll
```

```text
server: False, latency: Interactive, limit: all memory
300 MB kept
server: True, latency: Interactive, limit: all memory
300 MB kept
server: False, latency: Interactive, limit: 128 MB
OutOfMemoryException
```

Предел `0x8000000` — это 128 МБ. Программа не растёт до бесконечности, а чаще собирает мусор и, если не помогло, бросает `OutOfMemoryException`.

В контейнере с ограничением памяти среда сама берёт пределом кучи 75% от него. Остаток нужен потокам, коду, родным библиотекам. Если контейнер убивает система (код 137), а `OutOfMemoryException` не было, — память ушла **мимо** управляемой кучи или предел кучи слишком велик.

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| серверный режим в контейнере с одним ядром | лишняя память | режим рабочей станции |
| массивы 90–100 КБ в цикле | полные сборки | пул, куски по 80 КБ |
| `List<T>` без ёмкости для миллиона строк | десятки перевыделений в LOH | `new List<T>(count)` |
| огромный словарь-кэш | каждая полная сборка обходит его | предел, внешний кэш |
| `GC.Collect` по таймеру | полные паузы | убрать |

## Связанные материалы

- [Типы в памяти](../03-type-system-and-layout/overview.ru.md)
- [Проблемы с памятью](../06-memory-problems/overview.ru.md)
- [Память и сборщик мусора в C#](../../../csharp/modules/12-memory-and-gc/overview.ru.md)
- [Span и Memory](../../../csharp/modules/12a-span-and-memory/overview.ru.md)
- [Операционные системы](../../../operating-systems/overview.ru.md)

## Источники

- [The large object heap](https://learn.microsoft.com/dotnet/standard/garbage-collection/large-object-heap)
- [Workstation and server garbage collection](https://learn.microsoft.com/dotnet/standard/garbage-collection/workstation-server-gc)
- [DATAS](https://learn.microsoft.com/dotnet/standard/garbage-collection/datas)
