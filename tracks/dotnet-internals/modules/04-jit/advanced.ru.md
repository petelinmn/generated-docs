---
title: "04 · JIT-компиляция: продвинутая теория"
lang: ru
track: dotnet-internals
kind: module
doc: advanced
slug: 04-jit
part: 1
tags: [dotnet, clr, jit, tiered-compilation, pgo, performance]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# 04 · JIT-компиляция: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~50 мин

## Профиль: PGO

Скидки считает интерфейс, и вызов через него обычно не встраивается: класс неизвестен. Но приборы заметили, что приходит всегда `Winter`.

`app.cs`:

```csharp
using System.Diagnostics;
using System.Runtime.CompilerServices;

IDiscount[] discounts = [.. Enumerable.Repeat(new Winter(), 1000)];
for (var i = 0; i < 400; i++) { Shop.Sum(discounts); Thread.Sleep(1); }
double best = double.MaxValue;
for (var i = 0; i < 2000; i++)
{
    long start = Stopwatch.GetTimestamp();
    Shop.Sum(discounts);
    best = Math.Min(best, Stopwatch.GetElapsedTime(start).TotalNanoseconds);
}
Console.WriteLine($"{best / 1000:0.0} ns per call");

static class Shop
{
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static int Sum(IDiscount[] items) { int sum = 0; foreach (IDiscount item in items) sum += item.Apply(900); return sum; }
}
interface IDiscount { int Apply(int price); }
sealed class Winter : IDiscount { public int Apply(int price) => price - 100; }
sealed class Summer : IDiscount { public int Apply(int price) => price - 50; }
```

```bash
dotnet build app.cs -c Release -o out > build.txt
echo "with PGO:    $(dotnet out/app.dll)"
echo "without PGO: $(DOTNET_TieredPGO=0 dotnet out/app.dll)"
```

```text
with PGO:    0.4 ns per call
without PGO: 3.5 ns per call
```

Время — с одной машины, важно отношение. Уровень 1 построил примерно такой код:

```csharp
if (item.GetType() == typeof(Winter)) sum += 900 - 100;   // inlined body
else sum += item.Apply(900);                              // the honest call
```

Это **защищённая девиртуализация** (guarded devirtualization) — часть профильной оптимизации (profile-guided optimization, PGO). Она включена по умолчанию. Выводы:

- интерфейс с одной частой реализацией почти ничего не стоит;
- профиль собирается в начале: если прогревать сервис не теми запросами, код оптимизируется под них;
- `sealed` на классе помогает и без профиля.

## Проверки границ

Каждое обращение `items[i]` сначала сравнивает `i` с длиной. JIT убирает сравнение, если может доказать, что оно лишнее.

`app.cs`:

```csharp
using System.Runtime.CompilerServices;

int[] prices = [120, 300, 900];
Console.WriteLine(Shop.ByLength(prices) + Shop.ByCount(prices, 3));

static class Shop
{
    [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.NoInlining)]
    public static int ByLength(int[] items)
    {
        int sum = 0;
        for (int i = 0; i < items.Length; i++) sum += items[i];
        return sum;
    }

    [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.NoInlining)]
    public static int ByCount(int[] items, int count)
    {
        int sum = 0;
        for (int i = 0; i != count; i++) sum += items[i];
        return sum;
    }
}
```

```bash
dotnet build app.cs -c Release -o out > build.txt
DOTNET_JitStdOutFile=asm.txt DOTNET_JitDisasm="ByLength ByCount" DOTNET_JitDisasmDiffable=1 dotnet out/app.dll
grep -E 'listing|RNGCHK|cmp|code size' asm.txt
```

```text
2640
; Assembly listing for method Shop:ByLength(int[]):int (FullOpts)
; Assembly listing for method Shop:ByCount(int[],int):int (FullOpts)
       cmp      dword ptr [rcx+0x08], edx
       cmp      r8d, edx
       cmp      r8d, dword ptr [rcx+0x08]
       cmp      r8d, edx
       call     CORINFO_HELP_RNGCHKFAIL
```

- В `ByLength` одно сравнение — условие цикла. Проверки внутри нет.
- В `ByCount` сравнений три и есть `RNGCHKFAIL`: `count` может оказаться больше длины.

Чтобы помочь: цикл до `items.Length` или `foreach`; массив — в локальной переменной, а не в поле; `Span<T>` и срез нужной длины до цикла.

## Что мешает встраиванию

| Помеха | Что делать |
|---|---|
| метод большой (IL больше примерно 100 байт) | вынести редкую часть: ошибку, медленный путь |
| `throw` внутри маленького метода | отдельный метод `Throw…` |
| `try/catch` | держать снаружи горячего метода |
| виртуальный вызов без частого типа | `sealed`, обобщённый параметр-структура |
| рекурсия | цикл |

`AggressiveInlining` поднимает порог, но не обязывает. Ставят после измерения.

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| `AggressiveOptimization` «для скорости» | метод минует уровни: нет профиля | не ставить; только для опытов |
| цикл с пустым результатом в замере | JIT выбросит работу | вернуть или использовать результат |
| замер внутри `Main` | сравнивается код OSR | отдельный метод |
| прогрев одним запросом | уровень 1 не наступит | сотни запросов разных видов |
| считать инструкции | процессор исполняет их параллельно | время |

## Связанные материалы

- [Среда выполнения и IL](../01-runtime-and-il/overview.ru.md)
- [Типы в памяти](../03-type-system-and-layout/overview.ru.md)
- [Производительность](../../../csharp/modules/19-performance/overview.ru.md)
- [Компиляторы](../../../compilers/overview.ru.md)
- [Архитектура компьютера](../../../computer-architecture/overview.ru.md)

## Источники

- [Dynamic PGO design](https://github.com/dotnet/runtime/blob/main/docs/design/features/DynamicPgo.md)
- [Viewing JIT dumps and disassembly](https://github.com/dotnet/runtime/blob/main/docs/design/coreclr/jit/viewing-jit-dumps.md)
- [What's new in the .NET 11 runtime](https://learn.microsoft.com/dotnet/core/whats-new/dotnet-11/runtime)
