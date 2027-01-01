---
title: "10 · Инструменты диагностики: базовая теория"
lang: ru
track: dotnet-internals
kind: module
doc: basics
slug: 10-diagnostics-tools
part: 3
tags: [dotnet, clr, diagnostics, eventpipe, dotnet-trace, dotnet-counters, dotnet-dump]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# 10 · Инструменты диагностики: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [сборщик мусора](../05-gc/overview.ru.md), [пул потоков](../07-threads-and-thread-pool/overview.ru.md) · **Время:** ~50 мин

## О чём этот модуль

Сервис заказов в рабочей среде стал медленным. Отладчик там не подключить, переписать код нельзя. Но среда .NET умеет отвечать на вопросы снаружи. После модуля читатель умеет:

- выбрать инструмент по вопросу;
- прочитать счётчики и отчёт трассы;
- не навредить работающей программе.

## Модель: приём у врача

Сначала измеряют температуру и давление: быстро, дёшево, безвредно. Если что-то не так, делают кардиограмму — запись за несколько секунд. И только потом снимок, ради которого нужно замереть. Никто не начинает с операции.

```mermaid
flowchart LR
  A["счётчики<br/>что не так?"] --> B["стеки<br/>где стоят потоки?"]
  A --> C["трасса<br/>где время?"]
  A --> D["снимок кучи<br/>какие объекты?"]
  D --> E["дамп<br/>что внутри, кто держит?"]
```

## Установка

```text
dotnet tool install -g dotnet-counters
dotnet tool install -g dotnet-trace
dotnet tool install -g dotnet-stack
dotnet tool install -g dotnet-gcdump
dotnet tool install -g dotnet-dump
```

`dotnet-counters ps` показывает программы .NET, к которым можно подключиться, и их номера. Инструмент должен работать от того же пользователя, что и программа.

## Температура: счётчики

В [примере из обзора](overview.ru.md) счётчики записаны в файл. Для наблюдения вживую есть `dotnet-counters monitor -p <номер>`: таблица обновляется раз в секунду.

| Счётчик | На что смотреть |
|---|---|
| `dotnet.process.cpu.time` | 1.0 = одно ядро занято полностью |
| `dotnet.gc.heap.total_allocated` | сотни МБ/с — много мусора |
| `dotnet.gc.collections`, `gen2` | частые полные сборки |
| `dotnet.gc.pause.time` | доля времени в паузах |
| `dotnet.thread_pool.queue.length` | больше нуля подолгу — [голодание](../07-threads-and-thread-pool/overview.ru.md) |
| `dotnet.thread_pool.thread.count` | растёт без остановки — кто-то ждёт |
| `dotnet.exceptions` | тысячи — скрытые ошибки |
| `dotnet.monitor.lock_contentions` | спор за блокировки |

Своя метрика `shop.orders.created` объявлена двумя строками через `Meter` и видна рядом с системными. Она отвечает на главный вопрос: работает ли **дело**, а не процесс.

## Кардиограмма: трасса

```bash
pid=$(grep -oE '[0-9]+' log.txt)
dotnet-trace collect -p $pid --duration 00:00:05 -o cpu.nettrace > log2.txt
dotnet-trace report cpu.nettrace topN -n 5 | cut -c1-110
kill $(cat job.txt)
```

```text
Top 5 Functions (Exclusive)                                                  Inclusive           Exclusive
1. WaitHandle.WaitForMultipleObjectsIgnoringSyncContext(int*,int32,bool,i    50%                 50%
2. app!Shop.Price(int32)                                                     44.91%              44.91%
3. SpanHelpers.MemmoveNative(unsigned int8&,unsigned int8&,unsigned int)     4.4%                4.4%
4. DefaultInterpolatedStringHandler.AppendFormatted(!!0)                     4.35%               0.34%
5. SpanHelpers.Memmove(unsigned int8&,unsigned int8&,unsigned int)           0.17%               0.17%
```

Трасса много раз в секунду записывает, что выполняет каждый поток. `topN` показывает, где заставали чаще.

- **Exclusive** — время в самом методе, **Inclusive** — вместе с вызванными.
- Первая строка — поток, который **ждал**: в этой программе это служебный поток. Ожидания пропускают.
- Вторая — `Shop.Price`: почти всё остальное время. Вот и ответ.

Файл `.nettrace` открывают в Visual Studio, PerfView, а с `--format Speedscope` — на [speedscope.app](https://www.speedscope.app/) в виде «пламени».

## Снимок

Снимок кучи и дамп разобраны в [модуле 06](../06-memory-problems/overview.ru.md), стеки — в [модуле 07](../07-threads-and-thread-pool/overview.ru.md).

## Сколько это стоит программе

| Инструмент | Нагрузка | Останавливает процесс |
|---|---|---|
| `dotnet-counters` | почти нет | нет |
| `dotnet-stack` | малая | на миг |
| `dotnet-trace` | проценты | нет |
| `dotnet-gcdump` | полная сборка мусора | на время сборки |
| `dotnet-dump` | запись всей памяти | да, на секунды |

## Когда использовать

**Подходит:** рабочая система, где код менять нельзя.

**Не подходит:** поиск ошибки в логике (журнал и отладчик), сравнение алгоритмов (BenchmarkDotNet).

| Вместо `dotnet-*` | Когда лучше |
|---|---|
| OpenTelemetry и графики | постоянное наблюдение за многими серверами |
| профилировщик в Visual Studio или Rider | машина разработчика |
| PerfView, `perf` | время в ядре и родном коде |

## Попробуйте сами

<details>
<summary>Уберите вызов `Shop.Report()`. Какой счётчик упадёт?</summary>


Выделения и сборки поколения 0: `Price` не создаёт объектов.


</details>

<details>
<summary>Добавьте в цикл `Thread.Sleep(10)`. Что покажет процессор и что трасса?</summary>


Процессор упадёт, а доля ожидания в трассе вырастет. `Price` останется первым среди работающих.


</details>

## Ошибки новичка

- ❌ Начать с дампа → ✅ со счётчиков.
- ❌ Читать первую строку `topN` как виновника → ✅ отбросить ожидания.
- ❌ Выложить дамп в общий чат → ✅ в нём пароли и данные покупателей.
- ❌ Мерить пять секунд после запуска → ✅ после прогрева.

## Итоги

- Вопрос выбирает инструмент.
- Счётчики почти бесплатны, дамп останавливает процесс.
- Своя метрика важнее системных.

**Дальше:** JIT, рефлексия и часть этих инструментов исчезают, если собрать программу заранее, — [модуль 11](../11-native-aot-and-trimming/overview.ru.md).

## Связанные материалы

- [Проблемы с памятью](../06-memory-problems/overview.ru.md)
- [Разбор инцидентов](../12-investigations/overview.ru.md)
- [Наблюдаемость](../../../observability/overview.ru.md)
- [Наблюдаемость в .NET](../../../csharp/modules/22-observability/overview.ru.md)
- [Kubernetes](../../../kubernetes/overview.ru.md)

## Источники

- [dotnet-counters](https://learn.microsoft.com/dotnet/core/diagnostics/dotnet-counters)
- [dotnet-trace](https://learn.microsoft.com/dotnet/core/diagnostics/dotnet-trace)
- [Built-in runtime metrics](https://learn.microsoft.com/dotnet/core/diagnostics/built-in-metrics-runtime)
