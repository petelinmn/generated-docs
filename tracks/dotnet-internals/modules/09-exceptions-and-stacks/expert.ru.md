---
title: "09 · Исключения и стек: экспертная теория"
lang: ru
track: dotnet-internals
kind: module
doc: expert
slug: 09-exceptions-and-stacks
part: 3
tags: [dotnet, clr, exceptions, stack-trace, crash]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# 09 · Исключения и стек: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~50 мин

## Последние слова

Необработанное исключение завершает процесс. Перед этим есть два события и возможность сохранить дамп.

`app.cs`:

```csharp
#:property PublishAot=false
AppDomain.CurrentDomain.UnhandledException += (_, e) => Console.WriteLine($"last words: {((Exception)e.ExceptionObject).Message}");
TaskScheduler.UnobservedTaskException += (_, e) => Console.WriteLine($"nobody awaited: {e.Exception.InnerException!.Message}");

Forget();
Thread.Sleep(100);
GC.Collect();
GC.WaitForPendingFinalizers();

Shop.Reserve();

static void Forget() => Task.Run(() => throw new TimeoutException("the bank is silent"));
static class Shop { public static void Reserve() => throw new InvalidOperationException("no tea"); }
```

```bash
dotnet build app.cs -c Release -o out > build.txt 2>&1
DOTNET_DbgEnableMiniDump=1 DOTNET_DbgMiniDumpType=2 DOTNET_DbgMiniDumpName=crash.dmp dotnet out/app.dll > log.txt 2>&1 || echo "the process failed"
head -3 log.txt
ls crash.dmp
dotnet-dump analyze crash.dmp -c "pe" -c exit | tail -14
```

```text
the process failed
nobody awaited: the bank is silent
last words: no tea
[createdump] Writing minidump with heap for process 41240 to file crash.dmp
crash.dmp
Loading core dump: crash.dmp ...
Exception object: 000002176e802278
Exception type:   System.InvalidOperationException
Message:          no tea
InnerException:   <none>
StackTrace (generated):
    SP               IP               Function
    0000004D0537E4C0 00007FFB70754E7F app!Shop.Reserve()+0x3f
    0000004D0537E500 00007FFB7075374D app!Program.<Main>$(System.String[])+0x1bd

StackTraceString: <none>
HResult: 80131509
```

- **`UnobservedTaskException`** — задача упала, её никто не ждал, и сборщик её убрал. Процесс это **не** завершает. Событие приходит поздно и не всегда: это сигнал, а не обработчик.
- **`UnhandledException`** — последний шанс записать. Остановить завершение нельзя.
- **`DOTNET_DbgEnableMiniDump=1`** — среда сама запишет дамп. Команда `pe` показала тип, сообщение и место. `DOTNET_DbgMiniDumpType`: 1 — малый, 2 — с кучей, 4 — полный.

Для сервиса в контейнере это обязательная настройка: после падения других улик не будет. Папка для дампа должна пережить контейнер.

## Глубокая рекурсия

Стек главного потока — 8 МБ в Linux, 1,5 МБ у потоков .NET в Windows (у главного — сколько задано программе). Длинный список или вложенный JSON от злоумышленника его исчерпает.

`app.cs`:

```csharp
using System.Runtime.CompilerServices;

Node list = new(null);
for (var i = 0; i < 1_000_000; i++) list = new(list);
try { Console.WriteLine(Recursive(list)); }
catch (InsufficientExecutionStackException) { Console.WriteLine("too deep, but the process is alive"); }
Console.WriteLine(Loop(list));

static int Recursive(Node? node)
{
    RuntimeHelpers.EnsureSufficientExecutionStack();
    return node is null ? 0 : Recursive(node.Next) + 1;
}
static int Loop(Node? node) { int count = 0; for (; node is not null; node = node.Next) count++; return count; }

class Node(Node? next) { public Node? Next => next; }
```

```text
too deep, but the process is alive
1000001
```

`EnsureSufficientExecutionStack` бросает обычное исключение, пока место ещё есть. Надёжнее цикл или явный предел глубины; у `JsonSerializer` он есть — `MaxDepth`, 64 по умолчанию.

## Как среда находит обработчик

Для каждого метода JIT пишет таблицу: диапазоны машинного кода, защищённые `try`, и адреса обработчиков. Поэтому `try` без исключения почти бесплатен: таблицу никто не читает. Платим только при `throw`: кадр за кадром среда ищет метод по адресу возврата, его таблицу, восстанавливает регистры. С .NET 9 этот механизм написан на управляемом коде и работает в несколько раз быстрее прежнего.

Косвенная цена `try` всё же есть: метод с ним хуже встраивается, а переменные, нужные в `catch`, чаще живут в памяти.

## Справочник

| Средство | Для чего |
|---|---|
| `catch … when (…)` | отбор без раскрутки |
| `ExceptionDispatchInfo.Throw(e)` | бросить, сохранив трассу |
| `error.Data["order"]` | приложить данные |
| `Environment.FailFast(text)` | завершить немедленно, с дампом |
| `[DoesNotReturn]` | подсказка компилятору о методе с `throw` |

| Код выхода | Что значит |
|---|---|
| 134 (Linux) | необработанное исключение, `FailFast`, переполнение: сигнал SIGABRT |
| 139 (Linux) | ошибка доступа к памяти |
| 137 (Linux) | убит, чаще из-за памяти |
| `0xE0434352` (Windows) | необработанное исключение .NET |
| `0xC00000FD` (Windows) | переполнение стека |
| `0xC0000005` (Windows) | ошибка доступа к памяти |

## Подвохи

- **Фильтр, который сам бросил исключение,** считается вернувшим `false`; его ошибка пропадает.
- **`finally` в `async`-методе** выполняется, только если метод продолжили.
- **Исключение в `Dispose`** заменит исходное.
- **`ThreadAbortException`** больше нет; отмена — `CancellationToken`.
- **`catch` без типа** ловит и то, что бросил не C#.
- **`OutOfMemoryException`** ловится, но для журнала тоже нужна память.

## Вопросы с собеседований

<details>
<summary>Что выполнится раньше: `when` или `finally` внутреннего метода?</summary>


`when`: поиск идёт до раскрутки.


</details>

<details>
<summary>Чем `throw` отличается от `throw ex`?</summary>


Второй начинает трассу заново.


</details>

<details>
<summary>Можно ли поймать переполнение стека?</summary>


Нет, процесс завершается сразу.


</details>

<details>
<summary>Почему `try` почти бесплатен, а `throw` дорогой?</summary>


Обработчики описаны таблицами; их читают только при исключении.


</details>

<details>
<summary>Что с исключением в `Task.Run`, которую никто не ждал?</summary>


Остаётся в задаче; позже может сработать `UnobservedTaskException`. Процесс живёт.


</details>

<details>
<summary>А в `new Thread`?</summary>


Завершит процесс.


</details>

<details>
<summary>Как получить дамп при падении контейнера?</summary>


`DOTNET_DbgEnableMiniDump`, имя файла на подключённом томе.


</details>

<details>
<summary>Когда уместен `FailFast`?</summary>


Когда данные в памяти испорчены и продолжать опаснее, чем упасть.


</details>

<details>
<summary>Сколько исключений бросит `await Task.WhenAll` трёх упавших задач?</summary>


Одно; все три — в `Exception.InnerExceptions`.


</details>

<details>
<summary>Почему в трассе нет метода, который точно вызывался?</summary>


Встроен JIT, скрыт атрибутом или завершился хвостовым вызовом.


</details>

## Чек-лист code review

- `throw;`, а не `throw error;`.
- Нет пустых `catch`.
- Ожидаемые исходы — без исключений.
- В журнал идёт исключение целиком, один раз.
- `Dispose` и `finally` не бросают.
- У рекурсии по чужим данным есть предел.
- В рабочей среде включён аварийный дамп.

## Связанные материалы

- [Инструменты диагностики](../10-diagnostics-tools/overview.ru.md)
- [Устройство async](../08-async-internals/overview.ru.md)
- [Исключения в C#](../../../csharp/modules/08-exceptions/overview.ru.md)

## Источники

- [Collect dumps on crash](https://learn.microsoft.com/dotnet/core/diagnostics/collect-dumps-crash)
- [Book of the Runtime: exceptions](https://github.com/dotnet/runtime/blob/main/docs/design/coreclr/botr/exceptions.md)
- [What's new in the .NET 9 runtime](https://learn.microsoft.com/dotnet/core/whats-new/dotnet-9/runtime)
