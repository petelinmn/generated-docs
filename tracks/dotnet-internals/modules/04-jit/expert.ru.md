---
title: "04 · JIT-компиляция: экспертная теория"
lang: ru
track: dotnet-internals
kind: module
doc: expert
slug: 04-jit
part: 1
tags: [dotnet, clr, jit, tiered-compilation, pgo, performance]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# 04 · JIT-компиляция: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~50 мин

## Долгий цикл: OSR

Метод вызван один раз, но крутит цикл минуту. По числу вызовов он до уровня 1 не дойдёт. Поэтому счётчик стоит и в цикле, а код заменяется на ходу — **замена на стеке** (on-stack replacement, OSR).

`app.cs`:

```csharp
long sum = 0;
for (long i = 0; i < 300_000_000; i++) sum += i % 7;
Console.WriteLine(sum);
```

```bash
dotnet build app.cs -c Release -o out > build.txt
DOTNET_JitStdOutFile=jit.txt DOTNET_JitDisasmSummary=1 dotnet out/app.dll
grep "Main" jit.txt
```

```text
899999997
   1: JIT compiled Program:<Main>$(System.String[]) [Instrumented Tier0, IL size=36, code size=196]
   2: JIT compiled Program:<Main>$(System.String[]) [Tier1-OSR @0x14 with Synthesized PGO, IL size=36, code size=112]
```

`@0x14` — место в IL, с которого продолжил новый код. Он приспособлен к середине цикла и бывает хуже обычного уровня 1.

## Анализ убегания

Если объект не покидает метод, его можно не создавать в куче.

`app.cs`:

```csharp
using System.Runtime.CompilerServices;

long used = 0;
for (var i = 0; i < 200; i++)
{
    long before = GC.GetAllocatedBytesForCurrentThread();
    Run(i);
    used = GC.GetAllocatedBytesForCurrentThread() - before;
    if (i == 10) Console.WriteLine($"before optimization: {used} bytes");
    Thread.Sleep(2);
}
Console.WriteLine($"after: {used} bytes");

[MethodImpl(MethodImplOptions.NoInlining)]
static int Run(int x)
{
    var point = new Point(x, 1);
    return point.X + point.Y;
}

class Point(int x, int y) { public int X => x; public int Y => y; }
```

```text
before optimization: 24 bytes
after: 0 bytes
```

До оптимизации — 24 байта, после — ноль: поля `Point` стали регистрами. Работает это, когда JIT видит всю жизнь объекта: конструктор и методы встроены, ссылка никуда не записана и не передана в невстроенный вызов. Одна запись в журнал — и объект снова в куче. В новых версиях .NET случаев становится больше, но закладывать на это расчёт памяти не стоит.

## Справочник: переменные

| Переменная | Что делает |
|---|---|
| `DOTNET_TieredCompilation=0` | сразу полная оптимизация |
| `DOTNET_TieredPGO=0` | без профиля |
| `DOTNET_TC_QuickJitForLoops=0` | методы с циклами минуют уровень 0 |
| `DOTNET_ReadyToRun=0` | не использовать готовый код |
| `DOTNET_JitDisasmSummary=1` | список компиляций |
| `DOTNET_JitDisasm="Имя Класс:*"` | ассемблер методов |
| `DOTNET_JitStdOutFile=путь` | куда писать |
| `DOTNET_JitDisasmDiffable=1` | без адресов, удобно сравнивать |
| `DOTNET_EnableAVX2=0` | проверить код для слабых процессоров |

Первые четыре существуют и как свойства проекта (`TieredCompilation`, `TieredPGO`, `TieredCompilationQuickJitForLoops`). Остальные — для диагностики.

## Справочник: что умеет JIT

| Оптимизация | Суть |
|---|---|
| встраивание | тело вместо вызова |
| девиртуализация | виртуальный вызов → прямой |
| сворачивание констант | вычислено при компиляции; `static readonly` на уровне 1 — тоже константа |
| вынос из цикла | неизменное считается один раз |
| клонирование цикла | быстрая версия без проверок и запасная |
| удаление мёртвого кода | `if (typeof(T) == typeof(int))` исчезает |
| распределение регистров | переменные без памяти |

Сворачивание `static readonly` — причина, по которой флаги настроек держат в таких полях: после прогрева проверка исчезает.

## Подвохи

- **Первый замер врёт**, даже если цикл большой: это OSR.
- **Отладчик** отключает оптимизации загруженных модулей: под ним скорость не меряют.
- **Освобождение раньше конца метода.** В оптимизированном коде переменная перестаёт держать объект после последнего использования, а не в конце блока.
- **Гонка видна только на уровне 1:** цикл `while (!stop)` может стать бесконечным, потому что поле прочитали один раз. Нужен `Volatile` или `CancellationToken`.
- **Разные процессоры — разный код:** на сервере без AVX-512 путь другой.

## Вопросы с собеседований

<details>
<summary>Что такое многоуровневая компиляция?</summary>


Быстрый код при первом вызове и оптимизированный — для частых методов, в фоне.


</details>

<details>
<summary>Зачем нужен профиль?</summary>


Чтобы встроить частый тип за проверкой, разложить ветки по частоте, подготовить быстрый путь.


</details>

<details>
<summary>Почему метод с долгим циклом не застревает на уровне 0?</summary>


OSR заменяет код посреди цикла.


</details>

<details>
<summary>Чем ReadyToRun отличается от Native AOT?</summary>


В первом остаются IL и JIT, и код улучшается; во втором JIT нет.


</details>

<details>
<summary>Почему JIT убирает `if` по `static readonly`-полю?</summary>


После инициализации поле не меняется, на уровне 1 это константа.


</details>

<details>
<summary>Когда `new` не выделяет память в куче?</summary>


Когда анализ убегания доказал, что объект не покидает метод.


</details>

<details>
<summary>Помогает ли `sealed`?</summary>


Да: вызов становится прямым и встраивается без догадок; проверка типа дешевле.


</details>

<details>
<summary>Почему цикл `for (i < items.Length)` лучше `for (i != count)`?</summary>


Из первого следует, что индекс в границах, и проверка не нужна.


</details>

<details>
<summary>Как увидеть машинный код в обычном .NET?</summary>


Переменная `DOTNET_JitDisasm`, отдельная сборка среды не нужна.


</details>

<details>
<summary>Сервис медленный первую минуту. Что предложить?</summary>


ReadyToRun, прогрев настоящими запросами до включения в балансировщик, меньше работы при старте.


</details>

## Чек-лист code review

- `AggressiveInlining` и `AggressiveOptimization` подтверждены замером.
- Замеры сделаны BenchmarkDotNet в Release.
- Горячие классы `sealed`.
- Редкие и ошибочные пути вынесены из горячих методов.
- Флаги остановки читаются через `Volatile` или токен.
- Прогрев похож на настоящую нагрузку.

## Связанные материалы

- [Среда выполнения и IL](../01-runtime-and-il/overview.ru.md)
- [Типы в памяти](../03-type-system-and-layout/overview.ru.md)
- [Производительность](../../../csharp/modules/19-performance/overview.ru.md)
- [Компиляторы](../../../compilers/overview.ru.md)
- [Архитектура компьютера](../../../computer-architecture/overview.ru.md)

## Источники

- [On-stack replacement design](https://github.com/dotnet/runtime/blob/main/docs/design/features/OnStackReplacement.md)
- [RyuJIT overview](https://github.com/dotnet/runtime/blob/main/docs/design/coreclr/jit/ryujit-overview.md)
- [What's new in the .NET 10 runtime](https://learn.microsoft.com/dotnet/core/whats-new/dotnet-10/runtime)
