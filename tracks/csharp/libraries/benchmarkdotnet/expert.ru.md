---
title: "BenchmarkDotNet: экспертный уровень"
lang: ru
track: csharp
kind: library
doc: expert
slug: benchmarkdotnet
part: 2
tags: [benchmarkdotnet, toolchains, jit, tiered-compilation, statistics, interview-questions]
versions: ".NET 11, C# 15; BenchmarkDotNet 0.16.0-preview.2"
status: verified
updated: 2026-12-22
---

# BenchmarkDotNet: экспертный уровень

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Основы](basics.ru.md) · [2. Продвинутый](advanced.ru.md) · **3. Эксперт** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [основы](basics.ru.md) и [продвинутый](advanced.ru.md). **Время:** ~30 мин.

## Внутреннее устройство

BenchmarkDotNet не измеряет код в вашем процессе. Он:

1. находит методы с `[Benchmark]`;
2. **генерирует отдельный проект** с кодом-обёрткой для каждого бенчмарка (поэтому дочерняя сборка ищет `.csproj`);
3. собирает его в Release и запускает **отдельным процессом** (toolchain «по умолчанию» — для конкретной версии рантайма);
4. выполняет стадии: *Pilot* (подбор числа операций на итерацию), *Warmup*, *Actual* (измерения); по `OperationsPerInvoke` пересчитывает время на операцию;
5. считает статистику (среднее, доверительный интервал, стандартное отклонение), помечает выбросы;
6. дополняет данными диагностеров (`MemoryDiagnoser`: счётчики GC и `Allocated`).

Проверено косвенно: дочерний процесс в нашей среде действительно требовал доступа к `.csproj` (ошибка «Unable to find … and its subfolders» из глубокой папки); значения `IterationCount`, `WarmupCount`, `LaunchCount` печатались в заголовке отчёта.

Стадии видны в журнале запуска. Проверено в 0.16.0-preview.2: строки `WorkloadJitting`, `WorkloadPilot` (подбор числа операций: `1 op`, `16 op`, `32 op`…), `WorkloadWarmup`, `WorkloadActual`, `WorkloadResult` и `WorkloadExtra` — одна дополнительная итерация для каждого бенчмарка с `MemoryDiagnoser` (6 строк на 6 таких бенчмарков). Стадий `Overhead*`, которые описывает документация линейки 0.15, не было.

**In-process toolchain.** `[InProcess]` (или `--inProcess`) запускает бенчмарк через `InProcessEmitToolchain` прямо в процессе-хосте: проверено — в отчёте `Toolchain=InProcessEmitToolchain`, а в журнале для него нет строки `Benchmark Process … has exited`, которая есть у обычных заданий. Он быстрее стартует и не требует дочерней сборки, но бенчмарк делит процесс (состояние JIT, настройки GC, загруженный код) с самим BenchmarkDotNet, и сравнивать среды выполнения нельзя.

## Справочник

| Атрибут | Назначение |
|---|---|
| `[Benchmark]`, `Baseline = true`, `OperationsPerInvoke = n` | измеряемый метод; база сравнения; время делится на `n` операций |
| `[Params(…)]`, `[ParamsSource(nameof(…))]`, `[ParamsAllValues]` | значения поля/свойства: список, член, который их возвращает, все значения `bool`/`enum` |
| `[Arguments(…)]`, `[ArgumentsSource(nameof(…))]` | аргументы самого метода бенчмарка |
| `[GlobalSetup]`/`[GlobalCleanup]` | один раз на бенчмарк, вне замера |
| `[IterationSetup]`/`[IterationCleanup]` (`Target = …`) | перед каждой итерацией; вынуждает `InvocationCount = 1`, `UnrollFactor = 1` |
| `[BenchmarkCategory]`, `[GroupBenchmarksBy(…)]`, `[CategoriesColumn]` | группировка в отчёте и фильтр `--anyCategories` |
| `[SimpleJob(…)]`, `[ShortRunJob]`, `[MediumRunJob]`, `[LongRunJob]`, `[DryJob]`, `[InProcess]` | задания запуска |
| `[MemoryDiagnoser]`, `[ThreadingDiagnoser]`, `[ExceptionDiagnoser]`, `[DisassemblyDiagnoser]`, `[EventPipeProfiler(…)]` | диагносты: выделения, пул потоков и блокировки, исключения, ассемблер JIT, трасса |
| `[RankColumn]`, `[MedianColumn]`, `[MinColumn]`, `[MaxColumn]` | дополнительные столбцы |

| Параметр командной строки (`BenchmarkSwitcher`) | Что делает |
|---|---|
| `--list flat` | список бенчмарков без запуска |
| `--filter "*Bench.Concat*" "*Span*"` | запуск по маскам |
| `--job dry` / `short` / `medium` / `long` | добавить задание такого вида |
| `--exporters json csv` | дополнительные форматы отчёта |
| `--inProcess`, `--runtimes net10.0 net11.0`, `--memory` | toolchain, среды выполнения, `MemoryDiagnoser` |

Проверено (0.16.0-preview.2, .NET 11) с `BenchmarkSwitcher.FromAssembly(...).Run(args)`:

- `--list flat` вывел все 16 бенчмарков как `Class.Method`; `--filter` с двумя масками запустил только их;
- `[ArgumentsSource]` и `[Arguments(10), Arguments(20)]` дали по строке на набор (столбцы `s`, `n`); `[ParamsAllValues]` на `bool` — `False` и `True`; `[ParamsSource]` — `8` и `64`;
- `[IterationSetup(Target = nameof(SortCopy))]` вынес метод в отдельное задание с `InvocationCount = 1`, `UnrollFactor = 1`, и BenchmarkDotNet предупредил `MinIterationTime`: итерация из одного вызова слишком коротка для точного замера;
- `OperationsPerInvoke = 16` для цикла из 16 шагов дал `0.96 ns` на операцию;
- `[ExceptionDiagnoser]` показал `Exceptions 1.0000` у метода, бросающего исключение, `[ThreadingDiagnoser]` — `Completed Work Items 1.0167` у `Task.Run`;
- по умолчанию результаты — `*-report-github.md`, `*-report.csv`, `*-report.html` в `BenchmarkDotNet.Artifacts/results`; `--exporters json` добавил `*-report-full-compressed.json`;
- на время запуска BenchmarkDotNet переключил схему питания Windows на «Высокая производительность» (`Setup power plan` в журнале) и затем вернул прежнюю.

## Грани и подвохи

**1. Только Release.** Проверено: в Debug отказ.

**2. Абсолютные цифры не переносимы.** Время зависит от процессора, питания, версии JIT; сравнивайте `Ratio`.

**3. Выбросы и шум.** Проверено: отчёт сообщает `1 outlier was removed`; при малом `iterationCount` доверительный интервал широкий (`Error 4950 нс` при `Mean 48 979 нс` для `N=1000`).

**4. Аллокации точнее времени.** `Allocated` детерминирован (проверено: `12576 B` на `N=100`), время плавает.

**5. Подготовка внутри бенчмарка.** Попадает в замер; выносите в `[GlobalSetup]`.

**6. Версия BenchmarkDotNet и версия рантайма.** Проверено: 0.15.8 не распознал .NET 11, 0.16.0-preview.2 — да.

**7. Tiered compilation и PGO.** Код сначала компилируется быстро и без оптимизаций, затем перекомпилируется; прогрев BenchmarkDotNet нужен именно для этого. Результаты «первого запуска» в приложении могут отличаться от стационарных.

**8. Dead code elimination.** Неиспользованный результат теоретически может быть вырезан; всегда возвращайте значение (на нашем цикле разницы не было — полагаться нельзя).

**9. Микро vs макро.** Выигрыш в наносекундах не значим, если метод вызывается редко; сначала профилируйте приложение.

**10. Параллельные запуски.** Не запускайте бенчмарки одновременно с другой нагрузкой на машине — шум. Проверено: повторный запуск примера из [базового уровня](basics.ru.md) при загрузке CPU другими программами на 43 % дал `Concat N=100 — 3,076.9 ns` вместо `904.1 ns` и `Error`, в разы больший `StdDev`, а `Allocated` не изменился (`12576 B`, `768 B`, `1025976 B`, `4576 B`).

**11. `[IterationSetup]` искажает короткие бенчмарки.** Он вынуждает один вызов на итерацию (`InvocationCount = 1`) и предупреждение `MinIterationTime` (проверено); для методов в микросекунды готовьте данные в `[GlobalSetup]` или удлиняйте итерацию.

**12. `Dry` измеряет холодный старт.** `--job dry` дал `89,100 ns` для метода с установившимся временем `2.2 ns` (проверено): один вызов без прогрева включает JIT-компиляцию. Он нужен, чтобы проверить, что бенчмарки запускаются, а не ради цифр.

**13. `[InProcess]` не изолирован.** Бенчмарк живёт в процессе-хосте (проверено: дочернего процесса нет); разные среды выполнения и настройки уровня процесса так не сравнить.

## Компромиссы и альтернативы

| Подход | Плюсы | Минусы |
|---|---|---|
| BenchmarkDotNet | достоверные микробенчмарки, статистика, диагностеры | долго, только микро-уровень |
| `Stopwatch` вручную | быстро и просто | прогрев, шум, GC — ненадёжно |
| Профилировщики (dotnet-trace, PerfView) | находят узкие места в реальном приложении | не дают точных сравнений вариантов |
| Нагрузочные тесты (k6, NBomber) | реальные сценарии | не про отдельный метод |
| Встроенные счётчики и метрики | в продакшене | косвенные |

## Чек-лист code review

- Собран и запущен ли проект в Release, на целевой среде выполнения, с версией BenchmarkDotNet, которая её распознаёт?
- Возвращают ли бенчмарки результат или используют `Consumer`, чтобы ничего не выбросилось как мёртвый код?
- Подготовка — в `[GlobalSetup]`, а `[IterationSetup]` — только там, где состояние действительно нужно обновлять?
- Есть ли `Baseline` и `[MemoryDiagnoser]`; делаются ли выводы по `Ratio` и `Allocated`, а не по абсолютным наносекундам?
- Реалистичны ли и параметризованы ли размеры входа (`[Params]`, `[Arguments]`)?
- Используются ли укороченные задания (`SimpleJob` с малыми числами, `Dry`) только для проверки, а не для публикуемых цифр?
- Сравнение — на одной машине без фоновой нагрузки, и окружение записано вместе с результатами?

## Вопросы с собеседований

<details><summary>1. Зачем BenchmarkDotNet, если есть `Stopwatch`?</summary>

Прогрев JIT, много итераций, статистика, учёт GC, изоляция процесса — `Stopwatch` по одному запуску даёт ненадёжные цифры.

</details>

<details><summary>2. Почему бенчмарки запускают в Release?</summary>

В Debug код не оптимизирован; BenchmarkDotNet отказывается работать (проверено).

</details>

<details><summary>3. Что означают `Mean`, `Error`, `StdDev`, `Ratio`?</summary>

Среднее; половина 99,9% доверительного интервала; стандартное отклонение; отношение к базовому бенчмарку.

</details>

<details><summary>4. Как измерить выделения памяти?</summary>

`[MemoryDiagnoser]`: `Gen0/Gen1/Allocated` (проверено: 12 576 B против 768 B).

</details>

<details><summary>5. Зачем `[GlobalSetup]`?</summary>

Подготовить данные один раз вне замера.

</details>

<details><summary>6. Что такое `Baseline` и `Ratio`?</summary>

База сравнения и относительное время (проверено: `Builder` = 0,02 от `Concat` при N=1000).

</details>

<details><summary>7. Как BenchmarkDotNet изолирует бенчмарки?</summary>

Генерирует отдельный проект на каждый бенчмарк и запускает отдельный процесс.

</details>

<details><summary>8. Зачем возвращать значение из бенчмарка?</summary>

Чтобы JIT не удалил вычисление как мёртвый код.

</details>

<details><summary>9. Подвох: оптимизация даёт 5% на микробенчмарке, но приложение не стало быстрее. Почему?</summary>

Метод не горячий; узкое место в другом месте (БД, сеть, аллокации в иной части). Нужен профилировщик.

</details>

<details><summary>10. Подвох: бенчмарк при `N=1000` показал огромную разницу, а при `N=10` почти нет. Что делать?</summary>

Параметризовать `[Params]` реалистичными размерами; сложность алгоритма проявляется на больших данных (проверено: 5× при 100, 65× при 1000).

</details>

<details><summary>11. Подвох: на CI тот же бенчмарк даёт другие цифры. Почему?</summary>

Другая машина/нагрузка/питание; сравнивайте `Ratio` и `Allocated` на одной и той же среде и не используйте абсолютные пороги.

</details>

<details><summary>12. Что делают `WorkloadPilot` и `WorkloadWarmup`?</summary>

Пилот подбирает, сколько операций нужно на итерацию, чтобы она длилась достаточно долго (в журнале `1 op`, `16 op`, `32 op`…); прогрев гоняет итерации, пока JIT не закончит свои уровни, и только потом `WorkloadActual` измеряет (проверено по журналу).

</details>

<details><summary>13. Подвох: бенчмарк `Math.Sqrt(i)` в цикле так же быстр, как пустой цикл. Почему?</summary>

Результат не используется, и JIT удалил вычисление как мёртвый код (проверено: `Ratio 0.92` против пустого цикла и `5.59`, когда сумма возвращается). Верните значение или передайте его в `Consumer.Consume`.

</details>

<details><summary>14. Когда уместен `[InProcess]`?</summary>

Когда дочерняя сборка невозможна или слишком медленна (ограниченные среды, быстрые проверки). Цена — отсутствие изоляции: бенчмарк идёт в процессе самого BenchmarkDotNet (проверено: `InProcessEmitToolchain`, дочернего процесса нет), поэтому сравнивать среды выполнения и настройки процесса нельзя.

</details>

## Связанные материалы

- Назад: [продвинутый](advanced.ru.md). Проверьте себя: [квиз](quiz.ru.md) и [упражнения](exercises.ru.md).
- [19 · Производительность](../../modules/19-performance/overview.ru.md)
- [12 · Память и GC](../../modules/12-memory-and-gc/overview.ru.md)
- [22 · Наблюдаемость](../../modules/22-observability/overview.ru.md) — метрики в проде.

## Источники

- [BenchmarkDotNet: How it works](https://benchmarkdotnet.org/articles/guides/how-it-works.html)
- [BenchmarkDotNet: Toolchains](https://benchmarkdotnet.org/articles/configs/toolchains.html)
- [.NET: Tiered compilation](https://learn.microsoft.com/dotnet/core/runtime-config/compilation)
- [BenchmarkDotNet: параметризация](https://benchmarkdotnet.org/articles/features/parameterization.html)
- [BenchmarkDotNet: аргументы командной строки](https://benchmarkdotnet.org/articles/guides/console-args.html)
- [BenchmarkDotNet: диагносты](https://benchmarkdotnet.org/articles/configs/diagnosers.html)
