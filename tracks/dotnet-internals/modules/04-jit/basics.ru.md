---
title: "04 · JIT-компиляция: базовая теория"
lang: ru
track: dotnet-internals
kind: module
doc: basics
slug: 04-jit
part: 1
tags: [dotnet, clr, jit, tiered-compilation, pgo, performance]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# 04 · JIT-компиляция: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [среда выполнения и IL](../01-runtime-and-il/overview.ru.md), [типы в памяти](../03-type-system-and-layout/overview.ru.md) · **Время:** ~1 ч

## О чём этот модуль

После выкладки сервис заказов первую минуту отвечает в пять раз медленнее. Потом всё хорошо, хотя код тот же. После модуля читатель умеет:

- объяснить, что происходит в эту минуту;
- увидеть, какие методы и на каком уровне скомпилированы;
- правильно измерять скорость.

## Модель: черновик и чистовик

Переводчику принесли толстую книгу, а читать нужно сейчас. Он быстро делает черновой перевод каждой страницы, когда до неё дошли. Если страницу открывают снова и снова, он садится и переводит её начисто — уже зная, какие места читают чаще. На редкие страницы время не тратит.

```mermaid
flowchart LR
  A["первый вызов"] --> B["уровень 0<br/>быстро, без оптимизаций"]
  B -->|"30 вызовов"| C["уровень 0 с приборами<br/>собирает профиль"]
  C -->|"ещё 30 вызовов,<br/>в фоновом потоке"| D["уровень 1<br/>оптимизирован"]
```

Это **многоуровневая компиляция** (tiered compilation). Переход выполняет фоновый поток и только когда запуск программы затих: примерно через 100 мс без новых методов на уровне 0.

## Смотрим на уровни

`app.cs`:

```csharp
long total = 0;
for (var i = 0; i < 300; i++) { total += Price.Total(120, i); Thread.Sleep(2); }
Console.WriteLine(total);

static class Price
{
    public static int Total(int price, int count) => price * WithGift(count);
    private static int WithGift(int count) => count + 1;
}
```

```bash
dotnet build app.cs -c Release -o out > build.txt
DOTNET_JitStdOutFile=jit.txt DOTNET_JitDisasmSummary=1 dotnet out/app.dll
grep "Price:" jit.txt
```

```text
5418000
   2: JIT compiled Price:Total(int,int) [Tier0, IL size=9, code size=35]
   3: JIT compiled Price:WithGift(int) [Tier0, IL size=4, code size=14]
   8: JIT compiled Price:Total(int,int) [Instrumented Tier0, IL size=9, code size=35]
   9: JIT compiled Price:WithGift(int) [Instrumented Tier0, IL size=4, code size=14]
  16: JIT compiled Price:Total(int,int) [Tier1, IL size=9, code size=7]
  17: JIT compiled Price:WithGift(int) [Tier1, IL size=4, code size=4]
```

Переменная `DOTNET_JitDisasmSummary` просит JIT записать каждую компиляцию; работает в обычном .NET, ничего ставить не нужно. В bash переменная пишется перед командой, в PowerShell — `$env:DOTNET_JitDisasmSummary = 1` отдельной строкой.

- `Tier0` — первый вызов: 35 байт машинного кода.
- `Instrumented Tier0` — тот же код с приборами.
- `Tier1` — 7 байт: в пять раз короче, и вызова `WithGift` внутри уже нет.

## Почему код стал короче

```bash
DOTNET_JitStdOutFile=asm.txt DOTNET_JitDisasm="Total" DOTNET_JitDisasmDiffable=1 dotnet out/app.dll
awk '/Assembly listing/{show = !/Instrumented/} show && !/^$/' asm.txt | grep -vE '^; .*(rsp|rbp|optimized|Emitting|minopt|Synth|inlinees|interruptible)|^G_M000'
```

```text
5418000
; Assembly listing for method Price:Total(int,int):int (Tier0)
; Tier0 code
       push     rbp
       sub      rsp, 32
       lea      rbp, [rsp+0x20]
       mov      dword ptr [rbp+0x10], ecx
       mov      dword ptr [rbp+0x18], edx

       mov      ecx, dword ptr [rbp+0x18]
       call     [Price:WithGift(int):int]
       imul     eax, dword ptr [rbp+0x10]

       add      rsp, 32
       pop      rbp
       ret

; Total bytes of code 35
; Assembly listing for method Price:Total(int,int):int (Tier1)
; Tier1 code
; No PGO data

       lea      eax, [rdx+0x01]
       imul     eax, ecx

       ret

; Total bytes of code 7
```

Читать всё не нужно, достаточно узнать главное.

- **На уровне 0** параметры сначала записываются в память (`mov dword ptr […]`), затем читаются обратно, и есть настоящий `call`.
- **На уровне 1** осталось: «прибавь единицу» (`lea`) и «умножь» (`imul`). Числа не покидали регистров.

Тело `WithGift` подставлено на место вызова. Это **встраивание** (inlining), важнейшая оптимизация: вместе с ней исчезают лишние проверки, выделения и чтения.

## Компилируется только нужное

`app.cs`:

```csharp
using System.Runtime;

long compiled = JitInfo.GetCompiledMethodCount();
Price.Total(120, 2);
Console.WriteLine($"the first call compiled methods: {JitInfo.GetCompiledMethodCount() > compiled}");
compiled = JitInfo.GetCompiledMethodCount();
Price.Total(120, 3);
Console.WriteLine($"the second one: {JitInfo.GetCompiledMethodCount() - compiled}");

static class Price
{
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static int Total(int price, int count) => price * count;
}
```

```text
the first call compiled methods: True
the second one: 0
```

Метод без вызовов не компилируется вовсе. Второй вызов работает с готовым кодом.

## Заранее готовый код

`app.cs`:

```csharp
#:property PublishAot=false
using System.Text.Json;
Console.WriteLine(JsonSerializer.Serialize(new { order = 1001, total = 900 }));
Console.WriteLine($"compiled by the JIT: {System.Runtime.JitInfo.GetCompiledMethodCount() / 100 * 100}+");
```

```bash
dotnet build app.cs -c Release -o out > build.txt
dotnet out/app.dll
DOTNET_ReadyToRun=0 dotnet out/app.dll
```

```text
{"order":1001,"total":900}
compiled by the JIT: 100+
{"order":1001,"total":900}
compiled by the JIT: 2800+
```

Библиотеки .NET поставляются в виде **ReadyToRun**: рядом с IL лежит готовый машинный код, примерно как промежуточный уровень. Вторая команда запрещает его использовать — и JIT компилирует в десятки раз больше методов. Свой сервис публикуют так же: `<PublishReadyToRun>true</PublishReadyToRun>`. Файлы вырастут, запуск ускорится; частые методы всё равно дойдут до уровня 1.

## Когда использовать

| Способ | Запуск | Скорость в работе | Цена |
|---|---|---|---|
| обычный JIT | медленнее | лучшая, с профилем | — |
| ReadyToRun | быстрее | та же после прогрева | размер файлов |
| Native AOT | мгновенный | хорошая, без профиля | нет генерации кода и части рефлексии |
| прогрев перед приёмом запросов | как был | сразу хорошая | сложнее выкладка |

**Не подходит:** отключать уровни (`TieredCompilation=false`) «для скорости». Запуск станет дольше, а профиля не будет.

## Попробуйте сами

<details>
<summary>Уберите `Thread.Sleep(2)` в примере `Price`. Появится ли `Tier1`?</summary>


Скорее всего нет: 300 вызовов пройдут за микросекунды, и программа закончится раньше, чем проснётся фоновый поток.


</details>

<details>
<summary>Запустите с `DOTNET_TieredCompilation=0`. Что будет в списке?</summary>


По одной строке на метод с пометкой `FullOpts`: сразу полная оптимизация.


</details>

<details>
<summary>Поставьте `[MethodImpl(MethodImplOptions.NoInlining)]` на `WithGift`. Что изменится на уровне 1?</summary>


Вернётся `call`.


</details>

## Ошибки новичка

- ❌ Мерить скорость одним запуском с `Stopwatch` → ✅ [BenchmarkDotNet](../../../csharp/modules/19-performance/overview.ru.md).
- ❌ Мерить сборку Debug → ✅ Release: в Debug оптимизации отключены на всех уровнях.
- ❌ `AggressiveInlining` на всём подряд → ✅ JIT решает сам, а лишний код вытесняет полезный из кэша.
- ❌ Делать выводы по первому запросу → ✅ после прогрева.

## Итоги

- Метод компилируется при первом вызове и улучшается, если его вызывают часто.
- Уровень 1 знает, как метод использовали.
- Встраивание убирает вызовы и открывает остальные оптимизации.
- ReadyToRun ускоряет запуск, не мешая уровню 1.

**Дальше:** часть выделений JIT убирает, остальные достаются сборщику мусора — [модуль 05](../../overview.ru.md#дорожная-карта).

## Связанные материалы

- [Среда выполнения и IL](../01-runtime-and-il/overview.ru.md)
- [Типы в памяти](../03-type-system-and-layout/overview.ru.md)
- [Производительность](../../../csharp/modules/19-performance/overview.ru.md)
- [Компиляторы](../../../compilers/overview.ru.md)
- [Архитектура компьютера](../../../computer-architecture/overview.ru.md)

## Источники

- [Runtime configuration: compilation](https://learn.microsoft.com/dotnet/core/runtime-config/compilation)
- [ReadyToRun compilation](https://learn.microsoft.com/dotnet/core/deploying/ready-to-run)
- [Tiered compilation design](https://github.com/dotnet/runtime/blob/main/docs/design/features/tiered-compilation.md)
