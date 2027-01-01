---
title: "06 · Проблемы с памятью: экспертная теория"
lang: ru
track: dotnet-internals
kind: module
doc: expert
slug: 06-memory-problems
part: 2
tags: [dotnet, clr, memory-leaks, diagnostics, finalizers, garbage-collection]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# 06 · Проблемы с памятью: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~50 мин

## Память вне кучи

`app.cs`:

```csharp
using System.Runtime.InteropServices;

nint[] blocks = new nint[100];
long managed = GC.GetTotalMemory(true), process = Private();
for (var i = 0; i < blocks.Length; i++)
{
    blocks[i] = Marshal.AllocHGlobal(1024 * 1024);
    Marshal.WriteByte(blocks[i], 1);
}
Console.WriteLine($"managed heap: +{(GC.GetTotalMemory(true) - managed) / 1024 / 1024} MB");
Console.WriteLine($"process: +{(Private() - process) / 1024 / 1024 / 10 * 10} MB");
foreach (nint block in blocks) Marshal.FreeHGlobal(block);

static long Private() { using var me = System.Diagnostics.Process.GetCurrentProcess(); return me.PrivateMemorySize64; }
```

```text
managed heap: +0 MB
process: +90 MB
```

Куча не выросла, процесс вырос на 100 МБ. Сборщик об этой памяти не знает и спешить не будет.

| Кто занимает | Как увидеть |
|---|---|
| родные библиотеки (картинки, криптография, базы) | инструменты системы, `GC.AddMemoryPressure` у обёрток |
| стеки потоков | число потоков |
| машинный код и типы | рост числа сборок в `dotnet-counters`, дамп: `dumpdomain` |
| буферы сокетов и файлов | число соединений |
| запас самой кучи | `TotalCommittedBytes` против `HeapSizeBytes` |

Рост «кода и типов» без новых версий программы — признак, что типы создаются на ходу: `XmlSerializer` с необычным конструктором, `Regex` с `Compiled` в цикле, `AssemblyLoadContext` на каждый запрос.

## Дополнить чужой объект

Словарь «объект → заметка» удерживает объекты. **Слабая таблица** — нет:

`app.cs`:

```csharp
using System.Runtime.CompilerServices;

var notes = new ConditionalWeakTable<Order, string>();
Add(notes);
GC.Collect();
Console.WriteLine($"notes left: {notes.Count()}");

[MethodImpl(MethodImplOptions.NoInlining)]
static void Add(ConditionalWeakTable<Order, string> notes)
{
    var order = new Order();
    notes.Add(order, "call before delivery");
    Console.WriteLine(notes.TryGetValue(order, out string? note) ? note : "no note");
}

class Order;
```

```text
call before delivery
notes left: 0
```

Запись исчезает вместе с ключом, даже если значение ссылается на ключ. В обычном словаре с `WeakReference` этого добиться нельзя.

## Порядок разбора

1. **Подтвердить рост:** куча после полных сборок за несколько часов. Отдельно — память процесса.
2. **Два снимка** `dotnet-gcdump` с промежутком под нагрузкой. Сравнить: какой тип вырос и примерно на сколько за запрос.
3. **Свой тип.** Вверху всегда `String` и `Byte[]`; ищите первый свой или библиотечный тип рядом.
4. **Дамп и `gcroot`** для двух-трёх экземпляров: пути совпадают?
5. **Исправить и проверить тем же способом.** Тест: создать тысячу, отпустить, собрать, сравнить.

| Команда `dotnet-dump analyze` | Что показывает |
|---|---|
| `eeheap -gc` | поколения и их размер |
| `dumpheap -stat` | типы по размеру |
| `dumpheap -mt <MT>` | объекты типа |
| `dumpobj <адрес>` | поля объекта |
| `gcroot <адрес>` | путь от корня |
| `finalizequeue` | очередь финализации |
| `dumpasync` | незавершённые async-методы |
| `gchandles` | закреплённые и сильные дескрипторы |

## Подвохи

- **Замыкание держит всё.** Две лямбды одного метода делят один объект с переменными: короткая удерживает то, что нужно длинной.
- **Строка-ключ** из большого текста: `Substring` копирует, `ReadOnlyMemory<char>` держит весь исходный текст.
- **`ThreadLocal` и `AsyncLocal`** живут в потоках пула и контекстах отложенных работ.
- **Сборка Debug** продлевает жизнь переменных до конца метода: тест на утечку запускают в Release.
- **`gcroot` ничего не нашёл** — объект уже мусор, он просто ещё не собран. Дамп не делает сборку.

## Вопросы с собеседований

<details>
<summary>Что такое утечка памяти в .NET?</summary>


Объекты достижимы, но больше не нужны.


</details>

<details>
<summary>Почему событие — причина утечки?</summary>


Издатель через делегат ссылается на подписчика.


</details>

<details>
<summary>Почему объект с финализатором живёт дольше?</summary>


Его сначала возвращают к жизни ради финализатора, а собирают в следующий раз.


</details>

<details>
<summary>Зачем `GC.SuppressFinalize` в `Dispose`?</summary>


Ресурс уже освобождён; объект можно собрать с первого раза.


</details>

<details>
<summary>Чем `dotnet-gcdump` отличается от `dotnet-dump`?</summary>


Первый хранит типы и связи, маленький; второй — всю память, со значениями.


</details>

<details>
<summary>Память процесса 2 ГБ, куча 300 МБ. Куда смотреть?</summary>


Родная память, потоки, типы, созданные на ходу, запас кучи.


</details>

<details>
<summary>Что делает `ArrayPool.Return` опасным?</summary>


Массив могут отдать другому, пока вы им пользуетесь.


</details>

<details>
<summary>Как проверить утечку тестом?</summary>


`WeakReference`, сборка, ожидание финализаторов, `IsAlive == false`; создание — в отдельном методе.


</details>

<details>
<summary>Что такое `ConditionalWeakTable`?</summary>


Связь «объект — данные», которая не удерживает ключ.


</details>

<details>
<summary>Почему `String` вверху списка ни о чём не говорит?</summary>


Строки держит кто-то другой; нужен владелец.


</details>

## Чек-лист code review

- Каждая подписка на долгоживущий издатель снимается.
- У кэшей есть предел и срок.
- `IDisposable` в `using` или принадлежит владельцу с `Dispose`.
- Нет своих финализаторов.
- Массивы пула возвращаются один раз в `finally`.
- Службы не держат зависимостей с меньшим сроком жизни.

## Связанные материалы

- [Сборщик мусора](../05-gc/overview.ru.md)
- [Потоки и пул потоков](../07-threads-and-thread-pool/overview.ru.md)
- [Делегаты и события](../../../csharp/modules/09-delegates-events-lambdas/overview.ru.md)
- [Наблюдаемость](../../../observability/overview.ru.md)

## Источники

- [SOS debugging extension](https://learn.microsoft.com/dotnet/core/diagnostics/sos-debugging-extension)
- [ConditionalWeakTable](https://learn.microsoft.com/dotnet/api/system.runtime.compilerservices.conditionalweaktable-2)
- [Weak references](https://learn.microsoft.com/dotnet/standard/garbage-collection/weak-references)
