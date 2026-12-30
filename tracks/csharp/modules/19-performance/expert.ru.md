---
title: "Производительность: экспертная теория"
lang: ru
track: csharp
kind: module
doc: expert
slug: 19-performance
part: 3
tags: [performance, jit, tiered-compilation, native-aot, simd, gc-modes, microbenchmark-pitfalls, interview-questions]
versions: ".NET 11, C# 15; BenchmarkDotNet 0.16.0-preview.2"
status: verified
updated: 2026-12-30
---

# Производительность: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md) · [5–6. Код и тесты](code/)

**Пререквизиты:** [базовая](basics.ru.md) и [продвинутая](advanced.ru.md) теория. **Время:** ~1,5 ч.

## JIT и ступенчатая компиляция

Код .NET компилируется в IL, а в машинный код его превращает JIT при первом вызове. Чтобы приложение быстро стартовало и при этом хорошо работало на горячих участках, используется **ступенчатая компиляция** (tiered compilation): метод сначала компилируется быстро и без сложных оптимизаций (tier 0), а когда он оказывается «горячим», перекомпилируется оптимизированно (tier 1). Горячие циклы в долго выполняющихся методах заменяются на лету (OSR, on-stack replacement). Динамический PGO (profile-guided optimization) собирает статистику выполнения на ранних ступенях и использует её для оптимизации: девиртуализации вызовов, расположения кода.

Следствия для измерений: первые вызовы метода медленнее установившихся; поэтому бенчмарки прогревают код, а `Stopwatch` вокруг одного вызова ничего не доказывает. Режимы **ReadyToRun** (предкомпилированный код, быстрее старт, затем перекомпиляция горячих методов) и **Native AOT** (полностью предкомпилированный исполняемый файл) убирают часть расходов старта.

Ступени наблюдались через `EventListener` на событиях JIT провайдера `Microsoft-Windows-DotNETRuntime` (ключевое слово `0x10`): событие `MethodLoadVerbose` несёт ступень в битах 7–9 поля `MethodFlags`. Метод `Hot` вызвали один раз, затем после паузы 29 раз, 1 раз и ещё 30 раз:

```text
default (TieredPGO on):  Hot: Tier0 → after 30 counted calls Tier0 instrumented → after 30 more Tier1
DOTNET_TieredPGO=0:      Hot: Tier0 → after 30 counted calls Tier1
a method with a loop:    Loop: Tier0 → Tier1 OSR during the same call
AggressiveOptimization:  Aggressive: Optimized at once, no tiers
```

Вызовы считаются только после задержки подсчёта: самый первый вызов, сделанный, пока runtime ещё JIT-компилировал новые методы, не засчитался. Так же проверены настройки:

| Настройка | Переменная окружения | Свойство MSBuild → `runtimeconfig.json` | По умолчанию | Проверенный эффект |
|---|---|---|---|---|
| ступенчатая компиляция | `DOTNET_TieredCompilation` | `TieredCompilation` → `System.Runtime.TieredCompilation` | вкл. | `0`: каждый метод сразу Optimized |
| быстрый JIT (Tier0) | `DOTNET_TC_QuickJit` | `TieredCompilationQuickJit` → `System.Runtime.TieredCompilation.QuickJit` | вкл. | `0`: сразу Optimized |
| быстрый JIT для методов с циклами | `DOTNET_TC_QuickJitForLoops` | `TieredCompilationQuickJitForLoops` → `System.Runtime.TieredCompilation.QuickJitForLoops` | вкл. (с OSR) | `0`: метод с циклом сразу Optimized, без OSR |
| динамический PGO | `DOTNET_TieredPGO` | `TieredPGO` → `System.Runtime.TieredPGO` | вкл. | `0`: нет инструментированной ступени |
| порог вызовов | `DOTNET_TC_CallCountThreshold` | — | 30 | `5`: переход на следующую ступень после 5 вызовов |
| для одного метода | — | `[MethodImpl(MethodImplOptions.AggressiveOptimization)]` | — | сразу Optimized |

Свойства MSBuild проверены по сгенерированному `runtimeconfig.json`; пороги — детали реализации runtime и могут меняться между версиями.

## Native AOT

`PublishAot=true` компилирует приложение заранее в машинный код без JIT. Проверено: консольное приложение «hello» опубликовано командой `dotnet publish -c Release` (нужен компонент C++ toolchain для платформы), получен самостоятельный `aot.exe` размером около 900 КБ (923 136 байт) без установленного runtime; `RuntimeFeature.IsDynamicCodeSupported` там `False` (под JIT — `True`, `IsDynamicCodeCompiled` — `True`). Плюсы: быстрый старт, небольшой размер, нет JIT. Ограничения: нет динамической генерации кода (`Reflection.Emit`, часть выражений), рефлексия ограничена обрезкой (trimming), нужны генераторы исходников (JSON, регулярные выражения, привязка конфигурации), и публикация — под конкретную платформу. Подходит для CLI, serverless и контейнеров с быстрым стартом; неудобно для приложений, активно использующих рефлексию ([20 · Рефлексия и генераторы кода](../20-reflection-and-source-generators/overview.ru.md)).

## SIMD и векторизация

Современные процессоры обрабатывают несколько значений одной инструкцией (SIMD). В .NET: `Vector<T>` (размер зависит от машины), `Vector128/256/512<T>`, и векторизованные методы BCL (`Span.IndexOf`, `SequenceEqual`, `Sum` у некоторых типов, `SearchValues`). Проверено: на тестовой машине `Vector.IsHardwareAccelerated == True`, `Vector<int>.Count == 8` (256 бит); сумма 1000 чисел через `Vector<int>` совпала с `Sum()` (`499500`):

```csharp
static int SumVec(int[] a)
{
    var acc = Vector<int>.Zero; int i = 0;
    for (; i <= a.Length - Vector<int>.Count; i += Vector<int>.Count) acc += new Vector<int>(a, i);
    int s = Vector.Sum(acc);
    for (; i < a.Length; i++) s += a[i];            // the tail that did not fit a whole vector
    return s;
}
```

Писать SIMD вручную стоит только для самых горячих ядер после замера; чаще достаточно готовых методов BCL.

## Режимы GC

| Режим | Особенность |
|---|---|
| Workstation, concurrent (по умолчанию в проверенной среде: `ServerGC=False`, `LatencyMode=Interactive`) | малые паузы для интерактивных приложений |
| Server | отдельные кучи и потоки GC на ядро; выше пропускная способность, больше памяти |
| Non-concurrent | без фонового GC; меньше накладных расходов |
| `GCSettings.LatencyMode` / `GC.TryStartNoGCRegion` | временные ограничения на сборки в критических участках |

Режим задают в `runtimeconfig.json` (`System.GC.Server`, `System.GC.Concurrent`), свойствами MSBuild `ServerGarbageCollection` и `ConcurrentGarbageCollection` (проверено: `<ServerGarbageCollection>true</ServerGarbageCollection>` записал `"System.GC.Server": true`, и `GCSettings.IsServerGC` стал `True`) или переменными окружения. Подробно о поколениях и режимах — в [12 · Память и GC](../12-memory-and-gc/expert.ru.md).

## Ловушки микробенчмарков

- **Устранение мёртвого кода.** Если результат вычисления не используется, JIT может выбросить его: возвращайте значение из бенчмарка.
- **Свёртывание констант.** Константный вход позволяет вычислить результат на этапе компиляции: данные берут из полей/`GlobalSetup`.
- **Прогрев и ступени JIT.** Измеряйте после стабилизации; BenchmarkDotNet это делает.
- **Шум машины.** Фоновые процессы, режимы питания, термоограничения: закройте лишнее, сравнивайте отношения.
- **Нерепрезентативные данные.** Размер и форма входа влияют на результат (`[Params]`).
- **Разброс.** `ShortRun` даёт большую погрешность (в проверенных запусках `Error` составлял десятки процентов): для выводов нужен полный режим.
- **Измерение не того.** Микробенчмарк не показывает влияния на GC всего приложения — смотрите выделения.

## Справочник

| Что | Инструмент / API |
|---|---|
| Микробенчмарки | BenchmarkDotNet (`[Benchmark]`, `[MemoryDiagnoser]`, `[Params]`) |
| Выделения | `GC.GetAllocatedBytesForCurrentThread`, `GC.GetTotalAllocatedBytes`, `MemoryDiagnoser` |
| Сборки | `GC.CollectionCount(n)` (проверено: от 16 до 22 сборок gen0 на 200 тыс. выделений по 1 КБ в разных запусках — число зависит от машины) |
| Буферы | `ArrayPool<T>`, `stackalloc`, `Span<T>`, `MemoryPool<T>` |
| Векторизация | `Vector<T>`, `Vector128/256/512`, `SearchValues` |
| Старт и размер | ReadyToRun, trimming, Native AOT |
| Диагностика | `dotnet-counters`, `dotnet-trace`, `dotnet-dump`, PerfView |
| Настройки JIT | `TieredCompilation`, `TieredPGO`, `TieredCompilationQuickJit`, `TieredCompilationQuickJitForLoops`, `[MethodImpl(AggressiveOptimization)]` |
| Настройка GC | `System.GC.Server`, `System.GC.Concurrent`, `GCSettings` |

## Подвохи

**1. Оптимизация без замера.** Самый частый источник усложнения кода без выгоды.

**2. Debug и Release.** Debug может быть на порядок медленнее; результаты BenchmarkDotNet в Debug запрещены.

**3. Абсолютные числа с чужой машины.** Сравнивайте отношения и выделения.

**4. LINQ «всегда медленный».** Выделения LINQ на 1000 элементов (48 Б) невелики; в большинстве мест он уместен. Цикл быстрее в ~3 раза, но важен ли он в вашем горячем пути — решает профиль.

**5. `static`-лямбда против лямбды с захватом.** 0 против 80 байт на вызов (проверено): в горячем коде избегайте захвата.

**6. Закрытая коллекция как `IEnumerable<T>`.** `foreach` по `List<int>` через интерфейс выделяет 40 байт (боксированный перечислитель), через тип `List<int>` — 0 (проверено).

**7. `params object[]`.** Каждый вызов с аргументами — выделение массива и упаковка (120 байт на три числа); `params ReadOnlySpan<T>` — 0 (проверено).

**8. Пул без возврата.** `ArrayPool` быстр, пока вы возвращаете буферы; забытый `Return` превращает его в обычное выделение.

**9. Пустые счётчики у file-based app.** `dotnet run app.cs` по умолчанию собирает с `PublishAot=true`, и в его `runtimeconfig.json` стоит `"System.Diagnostics.Tracing.EventSource.IsSupported": false`. `dotnet-counters collect` для такого процесса записал CSV из одной строки заголовка; после `#:property PublishAot=false` — 30 метрик `System.Runtime` (проверено).

## Чек-лист code review

- Оптимизация сопровождается замером: профилем или результатом BenchmarkDotNet в Release с `[MemoryDiagnoser]`, до и после.
- Бенчмарк возвращает результат, берёт данные из полей или `[GlobalSetup]` и покрывает реалистичные размеры (`[Params]`).
- Горячие пути не выделяют память без нужды: нет захватывающих лямбд, упаковки, `params object[]`, LINQ и склейки строк в циклах.
- Арендованные буферы возвращаются в `finally`, не используются после `Return`, и от них не ждут обнулённости и точного размера.
- `stackalloc` — только для малых ограниченных размеров.
- На серверных путях нет блокирующих ожиданий (`.Result`, `.Wait()`).
- У низкоуровневого кода (`Vector<T>`, `Unsafe`, ручные циклы) есть тест на корректность и бенчмарк, доказывающий выигрыш.

## Компромиссы и альтернативы

| Подход | Плюсы | Минусы |
|---|---|---|
| Читаемый код с LINQ | проще поддерживать | выделения в горячем пути |
| Ручные циклы, пулы, `Span` | меньше выделений | сложнее и хрупче |
| Native AOT | старт и размер | ограничения рефлексии и динамического кода |
| ReadyToRun | быстрее старт | больше размер сборок |
| Server GC | пропускная способность | больше памяти |
| Кэширование результатов | убирает работу | инвалидация и память |

## Вопросы с собеседований

<details><summary>1. Как вы подходите к оптимизации производительности?</summary>

Измеряю: профилировщик показывает узкое место, бенчмарк сравнивает варианты, метрики (выделения, сборки GC) показывают побочные эффекты. Затем правлю одно место и измеряю снова. Без измерения оптимизировать нельзя.

</details>

<details><summary>2. Почему нельзя измерять `Stopwatch` одним запуском?</summary>

Первый вызов включает JIT-компиляцию и прогрев, разброс велик, оптимизации JIT меняются по ступеням. Нужны прогрев, много итераций и статистика — BenchmarkDotNet.

</details>

<details><summary>3. Что такое ступенчатая компиляция?</summary>

Метод сначала компилируется быстро (tier 0), горячий — перекомпилируется оптимизированно (tier 1); циклы заменяются на лету (OSR); динамический PGO использует профиль выполнения.

</details>

<details><summary>4. Что такое давление на GC и как его снизить?</summary>

Большое число выделений вызывает частые сборки (проверено: от 16 до 22 сборок gen0 на 200 тыс. выделений по 1 КБ в разных запусках — число зависит от машины). Снижают: пулы, `Span`/`stackalloc`, структуры, отказ от упаковки и лишних строк/LINQ в горячем пути.

</details>

<details><summary>5. Когда `StringBuilder`, а когда `+`?</summary>

`+` для нескольких фиксированных кусков (компилятор оптимизирует); в цикле — `StringBuilder` или `string.Concat/Join` (проверено: 50 склеек — 7968 против 1176 и 304 байт).

</details>

<details><summary>6. Что такое Native AOT и каковы его ограничения?</summary>

Предварительная компиляция в машинный код без JIT: быстрый старт и малый размер, без установленного runtime. Ограничения: нет динамической генерации кода, рефлексия и обрезка требуют генераторов и аннотаций.

</details>

<details><summary>7. Для чего `ArrayPool<T>` и какие у него риски?</summary>

Переиспользование больших массивов вместо выделений. Риски: не вернули (`Return`), использовали после возврата, не обнулён, длина больше запрошенной.

</details>

<details><summary>8. Что делает `[MemoryDiagnoser]`?</summary>

Добавляет в отчёт число сборок по поколениям и выделенную память на операцию — самые стабильные числа бенчмарка.

</details>

<details><summary>9. Что даёт SIMD?</summary>

Обработку нескольких значений одной инструкцией: `Vector<T>`, `Vector128/256/512`, векторизованные методы BCL. Выигрыш на длинных данных; вручную — только для самых горячих ядер.

</details>

<details><summary>10. Вопрос с подвохом: быстрее ли цикл по `Span`, чем по массиву?</summary>

Нет: в проверенном замере цикл по `int[]` и по `Span<int>` дали одинаковое время (254 нс) — JIT убирает проверки границ в обоих случаях. Выигрыш `Span` — в отсутствии копий.

</details>

<details><summary>11. Вопрос с подвохом: бенчмарк показал огромное ускорение, но в приложении ничего не изменилось. Почему?</summary>

Возможно, JIT выбросил неиспользуемый результат или константы свернулись; либо участок не горячий в реальной нагрузке. Нужны возвращаемое значение, реалистичные входные данные и профиль приложения.

</details>

<details><summary>12. Вопрос с подвохом: почему BenchmarkDotNet в Debug отказывается работать?</summary>

Debug-сборка не оптимизирована, результаты бессмысленны; программа сообщает «built without optimization enabled» (проверено).

</details>

## Связанные материалы

- Назад: [продвинутая теория](advanced.ru.md). Проверка: [квиз](quiz.ru.md) и [упражнения](exercises.ru.md).
- [12 · Память и GC](../12-memory-and-gc/overview.ru.md) — GC и поколения.
- [12a · Span и Memory](../12a-span-and-memory/overview.ru.md) — буферы без копий.
- [20 · Рефлексия и генераторы кода](../20-reflection-and-source-generators/overview.ru.md) — генераторы для AOT.
- [22 · Наблюдаемость](../22-observability/overview.ru.md) — метрики производительности в продакшене.

## Источники

- [Ступенчатая компиляция](https://learn.microsoft.com/dotnet/core/runtime-config/compilation)
- [Native AOT](https://learn.microsoft.com/dotnet/core/deploying/native-aot/)
- [Конфигурация GC](https://learn.microsoft.com/dotnet/core/runtime-config/garbage-collector)
- [Векторизация: `System.Numerics.Vector`](https://learn.microsoft.com/dotnet/standard/simd)
