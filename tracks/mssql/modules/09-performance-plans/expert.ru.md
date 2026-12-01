---
title: "Производительность и планы: экспертная теория"
lang: ru
track: mssql
kind: module
doc: expert
slug: 09-performance-plans
part: 2
tags: [mssql,performance,execution-plan,statistics,parameter-sniffing,query-store]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Производительность и планы: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

Запрос разбирается, оптимизируется по стоимости и превращается в план, который кэшируется. Операторы запрашивают строки друг у друга; колоночные индексы позволяют обрабатывать их пакетами (batch mode). Сортировки и хэши получают память заранее (memory grant): при недооценке они «проливаются» в `tempdb`.

## Операторы, на которые смотрят

| Оператор | Что означает |
|---|---|
| Index Seek / Scan | поиск или чтение целиком |
| Key Lookup | индекс не покрывает запрос |
| Nested Loops, Hash Match, Merge Join | способ соединения |
| Sort, Hash Aggregate | требуют памяти |
| Parallelism | обмен между потоками |
| Предупреждения | пролив в `tempdb`, неявное преобразование |

## Настройки

| Параметр | Значение на новом контейнере | Смысл |
|---|---|---|
| `max degree of parallelism` | 0 | без ограничения со стороны настройки |
| `cost threshold for parallelism` | 5 | порог параллельного плана |
| `max server memory (MB)` | 2147483647 | без ограничения |
| `optimize for ad hoc workloads` | 0 | кэш одноразовых планов |

```sql
SELECT name, value_in_use FROM sys.configurations
WHERE name IN ('max degree of parallelism', 'cost threshold for parallelism',
               'max server memory (MB)', 'optimize for ad hoc workloads');
```

Значения по умолчанию на production обычно пересматривают с измерениями.

## Статистика ожиданий

`sys.dm_os_wait_stats` показывает, чего ждали потоки с запуска сервера: ввода-вывода, блокировок, процессора. Это способ понять, где узкое место, прежде чем гадать.

## Подвохи

- Локальная переменная не даёт оптимизатору значения при компиляции (в отличие от параметра): оценка строится по средней плотности, пока нет `OPTION (RECOMPILE)`.
- Устаревшая статистика даёт неверные оценки.
- `SELECT *` мешает покрывающим индексам.
- Подсказки индексов переживают изменения данных и превращаются в проблему.

## Компромиссы

Точный план каждый раз стоит компиляции; общий кэшированный — дёшев, но может не подойти. Сначала меняйте индексы и запрос, подсказки — в конце.

## Вопросы с собеседований

**1. Что такое план выполнения?**

<details><summary>Ответ</summary>

Выбранный оптимизатором порядок операторов.

</details>

**2. Чем оценочный отличается от фактического?**

<details><summary>Ответ</summary>

Фактический содержит реальное число строк и появляется после выполнения.

</details>

**3. Что такое parameter sniffing?**

<details><summary>Ответ</summary>

Использование значений параметров при компиляции; план затем переиспользуется.

</details>

**4. Как с ним бороться?**

<details><summary>Ответ</summary>

Индекс, `RECOMPILE`, `OPTIMIZE FOR`, PSP, Query Store.

</details>

**5. Зачем статистика?**

<details><summary>Ответ</summary>

Для оценки числа строк.

</details>

**6. Что такое Query Store?**

<details><summary>Ответ</summary>

История планов и показателей в базе.

</details>

**7. Что значит большое расхождение оценки и факта?**

<details><summary>Ответ</summary>

Проблема со статистикой или с самим условием.

</details>

**8. Что такое memory grant?**

<details><summary>Ответ</summary>

Память, выделенная запросу под сортировки и хэши.

</details>

**9. Подвох: всегда ли seek лучше scan?**

<details><summary>Ответ</summary>

Нет: на перекошенном значении seek с lookup дал 150089 чтений против 1629.

</details>

**10. С чего начать поиск узкого места на сервере?**

<details><summary>Ответ</summary>

Со статистики ожиданий и самых затратных запросов в Query Store.

</details>

## Шпаргалка

- Измерить → план → исправить → измерить.
- Смотреть на оценки против факта.
- Query Store включён — пользуйтесь.

## Источники

- [Query processing architecture guide](https://learn.microsoft.com/sql/relational-databases/query-processing-architecture-guide?view=sql-server-ver16)
- [sys.dm_os_wait_stats](https://learn.microsoft.com/sql/relational-databases/system-dynamic-management-views/sys-dm-os-wait-stats-transact-sql?view=sql-server-ver16)
- [Query hints](https://learn.microsoft.com/sql/t-sql/queries/hints-transact-sql-query?view=sql-server-ver16)

## Связанные материалы

- [Эксплуатация](../14-operations/overview.ru.md)
