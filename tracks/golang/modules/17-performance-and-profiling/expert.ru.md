---
title: "17 · Производительность и профилирование: экспертная теория"
lang: ru
track: golang
kind: module
doc: expert
slug: 17-performance-and-profiling
part: 3
tags: [golang, performance, benchmarking, profiling, pprof, pgo]
versions: "Go 1.27"
status: draft
updated: 2026-12-08
---

# 17 · Производительность и профилирование: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Оптимизация по профилю

PGO использует CPU-профиль из production, чтобы активнее встраивать горячие функции и девиртуализировать вызовы интерфейсов.

1. Собрать и запустить сервис обычным образом.
2. Снять представительный CPU-профиль.
3. Положить его как `default.pgo` в каталог пакета `main` и пересобрать: `-pgo=auto` действует по умолчанию.
4. Повторять периодически: профиль может быть от предыдущей версии кода.

По документации Go, типичный выигрыш — примерно 2–14% CPU.

> ⚠️ Проверить: 

## Виды профилей

| Профиль | Что показывает |
|---|---|
| `cpu` | где тратится процессорное время |
| `heap` | живые и все выделения |
| `allocs` | то же, по умолчанию все выделения |
| `goroutine` | стеки всех горутин |
| `goroutineleak` | горутины, заблокированные навсегда (Go 1.27) |
| `block` | ожидание на синхронизации |
| `mutex` | конкуренция за мьютексы |
| `threadcreate` | создание потоков ОС |

## Порядок оптимизации

1. Сформулировать цель: задержка, пропускная способность, память.
2. Измерить и найти узкое место.
3. Сначала убрать лишнюю работу: алгоритм, повторные вычисления, лишние запросы.
4. Затем аллокации: ёмкости, буферы, переиспользование.
5. Затем конкуренцию: размер критических секций, шардирование.
6. Только после этого — `unsafe`, ручной разворот циклов и прочее.

Частые находки: компиляция регулярного выражения в цикле, `fmt.Sprintf` на горячем пути, преобразования `string` ↔ `[]byte`, новый HTTP-клиент на запрос, чтение всего файла вместо потока.

## Вопросы с собеседований

<details><summary>1. Что делает `b.Loop`?</summary>

Управляет итерациями и не даёт выбросить вызов.

→ [основы](basics.ru.md#бенчмарки)

</details>

<details><summary>2. Зачем несколько размеров входа?</summary>

Поведение зависит от размера.

→ [основы](basics.ru.md#бенчмарки)

</details>

<details><summary>3. Чем `flat` отличается от `cum`?</summary>

`cum` включает вызванные функции.

→ [основы](basics.ru.md#cpu-профиль)

</details>

<details><summary>4. Какой индекс для поиска утечки?</summary>

`inuse_space`.

→ [продвинутая](advanced.ru.md#профиль-кучи)

</details>

<details><summary>5. Можно ли открыть pprof наружу?</summary>

Нет.

→ [продвинутая](advanced.ru.md#профили-работающего-сервиса)

</details>

<details><summary>6. Что показывает трассировка, чего нет в CPU-профиле?</summary>

Ожидание и расписание во времени.

→ [продвинутая](advanced.ru.md#трассировка-выполнения)

</details>

<details><summary>7. Что нужно для PGO?</summary>

CPU-профиль в `default.pgo`.

→ [эксперт](expert.ru.md#оптимизация-по-профилю)

</details>

<details><summary>8. Какой профиль покажет конкуренцию за мьютекс?</summary>

`mutex`.

→ [эксперт](expert.ru.md#виды-профилей)

</details>

<details><summary>9. Что оптимизировать первым?</summary>

Лишнюю работу и алгоритм.

→ [эксперт](expert.ru.md#порядок-оптимизации)

</details>

<details><summary>10. Нужно ли измерять после?</summary>

Да, иначе неизвестно, помогло ли.

→ [эксперт](expert.ru.md#порядок-оптимизации)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [07 · Тестирование](../../modules/07-testing/overview.ru.md)
- [15 · Память и сборщик мусора](../../modules/15-memory-and-gc/overview.ru.md)
- [16 · Планировщик и модель памяти](../../modules/16-scheduler-and-memory-model/overview.ru.md)
- [Производительность в .NET](../../../csharp/modules/19-performance/overview.ru.md)
- [Производительность Python](../../../python/modules/18-performance/overview.ru.md)

## Источники

- [Profiling Go programs](https://go.dev/blog/pprof)
- [Diagnostics](https://go.dev/doc/diagnostics)
- [testing: benchmarks](https://pkg.go.dev/testing#hdr-Benchmarks)
- [net/http/pprof](https://pkg.go.dev/net/http/pprof)
- [Profile-guided optimization](https://go.dev/doc/pgo)
- [Execution tracer](https://go.dev/blog/execution-traces-2024)
