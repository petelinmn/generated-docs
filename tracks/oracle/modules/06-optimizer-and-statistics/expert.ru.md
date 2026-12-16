---
title: "Оптимизатор и статистика: экспертная теория"
lang: ru
track: oracle
kind: module
doc: expert
slug: 06-optimizer-and-statistics
part: 2
tags: [oracle, optimizer, statistics, histogram, cardinality, hint, dbms-stats]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Оптимизатор и статистика: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

## Как оценивается число строк

Для равенства без гистограммы — `num_rows / num_distinct`. Для нескольких условий селективности перемножаются. Для соединения — произведение наборов, делённое на большее из чисел различных значений ключей. Стоимость складывается из ожидаемых чтений блоков и процессорной работы.

```sql
SELECT name, value FROM v$parameter
WHERE name IN ('optimizer_mode', 'optimizer_adaptive_plans', 'optimizer_adaptive_statistics') ORDER BY name;
```

```text
NAME                               VALUE
---------------------------------- --------------------
optimizer_adaptive_plans           TRUE
optimizer_adaptive_statistics      FALSE
optimizer_mode                     ALL_ROWS
```

## Хинты

```sql
CREATE TABLE t (id NUMBER PRIMARY KEY, status VARCHAR2(10), city VARCHAR2(20), country VARCHAR2(20), pad VARCHAR2(50));
INSERT INTO t SELECT level,
  CASE WHEN level <= 100 THEN 'error' ELSE 'ok' END,
  CASE MOD(level, 10) WHEN 0 THEN 'Perm' ELSE 'Berlin' END,
  CASE MOD(level, 10) WHEN 0 THEN 'RU' ELSE 'DE' END,
  RPAD('x', 50, 'x')
FROM dual CONNECT BY level <= 100000;
COMMIT;
CREATE INDEX t_status_ix ON t (status);
```

```sql
EXPLAIN PLAN FOR SELECT /*+ FULL(t) */ * FROM t WHERE id = 1;
SELECT * FROM TABLE(DBMS_XPLAN.DISPLAY(format => 'BASIC'));
EXPLAIN PLAN FOR SELECT /*+ FULL(typo) */ * FROM t WHERE id = 1;
SELECT * FROM TABLE(DBMS_XPLAN.DISPLAY(format => 'BASIC +HINT_REPORT'));
```

```text
Explained.

PLAN_TABLE_OUTPUT
----------------------------------------------------------------------------------------------------------------------------------
Plan hash value: 1601196873

----------------------------------
| Id  | Operation         | Name |
----------------------------------
|   0 | SELECT STATEMENT  |      |
|   1 |  TABLE ACCESS FULL| T    |
----------------------------------

8 rows selected.

Explained.

PLAN_TABLE_OUTPUT
----------------------------------------------------------------------------------------------------------------------------------
Plan hash value: 3743549303

---------------------------------------------------
| Id  | Operation                   | Name        |
---------------------------------------------------
|   0 | SELECT STATEMENT            |             |
|   1 |  TABLE ACCESS BY INDEX ROWID| T           |
|   2 |   INDEX UNIQUE SCAN         | SYS_C008935 |
---------------------------------------------------

Hint Report (identified by operation id / Query Block Name / Object Alias):
Total hints for statement: 1 (N - Unresolved (1))
---------------------------------------------------------------------------

   1 -  SEL$1
         N -  FULL(typo)

16 rows selected.
```

Хинт — указание внутри комментария `/*+ … */`. Неверный хинт **молча игнорируется**; отчёт `+HINT_REPORT` показывает, что не применилось. Правильный путь для стабильности планов — SQL Plan Baselines, а не хинты по всему коду.

## Справочник

| Представление | Что показывает |
|---|---|
| `USER_TABLES` | `num_rows`, `blocks`, `last_analyzed` |
| `USER_TAB_COL_STATISTICS` | `num_distinct`, `num_nulls`, `histogram` |
| `USER_TAB_STATISTICS` | `stale_stats` |
| `USER_STAT_EXTENSIONS` | группы столбцов |

| `DBMS_STATS` | Действие |
|---|---|
| `GATHER_TABLE_STATS`, `GATHER_SCHEMA_STATS` | сбор |
| `CREATE_EXTENDED_STATS` | статистика по группе или выражению |
| `LOCK_TABLE_STATS` | заморозить |
| `RESTORE_TABLE_STATS` | вернуть прежнюю |
| `SET_TABLE_PREFS` | настройки таблицы, например `STALE_PERCENT` |

| Гистограмма | Когда |
|---|---|
| frequency | различных значений мало |
| top-frequency | несколько значений покрывают почти всё |
| height-balanced, hybrid | значений много |

| Хинт | Что просит |
|---|---|
| `FULL(t)`, `INDEX(t ix)` | способ доступа |
| `LEADING`, `USE_NL`, `USE_HASH` | порядок и способ соединения |
| `FIRST_ROWS(n)` | быстро отдать первые строки |

## Подвохи

### Подвох 1. Неверный хинт не даёт ошибки

Опечатка в имени таблицы — и хинт проигнорирован (пример выше). Проверяйте `+HINT_REPORT`.

### Подвох 2. Хинт по имени таблицы при псевдониме

Если в запросе у таблицы есть псевдоним, хинт должен называть псевдоним: `INDEX(o …)`, а не `INDEX(orders …)`.

### Подвох 3. Статистика «нет строк» на временной или только что загруженной таблице

Статистика, собранная на пустой таблице, заставит считать её крошечной и выбрать nested loops.

## Чек-лист code review

- [ ] После массовой загрузки статистика собирается
- [ ] `method_opt` не отключает гистограммы без причины
- [ ] Для связанных столбцов есть расширенная статистика
- [ ] Каждый хинт объяснён комментарием и проверен `HINT_REPORT`
- [ ] Перекошенные столбцы учтены
- [ ] Изменение настроек статистики согласовано

## Вопросы с собеседований

**1. Что такое cardinality и селективность?**

<details><summary>Ответ</summary>

Оценка числа строк и доля строк, проходящих условие.

</details>

**2. Зачем гистограммы?**

<details><summary>Ответ</summary>

Чтобы оценивать перекошенные значения.

</details>

**3. Почему оптимизатор ошибается на связанных столбцах?**

<details><summary>Ответ</summary>

Перемножает селективности как независимые.

</details>

**4. Как это исправить?**

<details><summary>Ответ</summary>

Расширенная статистика по группе столбцов.

</details>

**5. Когда статистика считается устаревшей?**

<details><summary>Ответ</summary>

После изменения доли строк выше `STALE_PERCENT` (10% по умолчанию).

</details>

**6. Подвох: что будет при ошибке в хинте?**

<details><summary>Ответ</summary>

Ничего видимого: хинт игнорируется.

</details>

**7. Что такое `OPTIMIZER_MODE`?**

<details><summary>Ответ</summary>

`ALL_ROWS` — минимизировать общее время, `FIRST_ROWS_n` — быстрее первые строки.

</details>

**8. Как зафиксировать хороший план?**

<details><summary>Ответ</summary>

SQL Plan Management (baselines), SQL Profile.

</details>

**9. Что такое динамическая статистика?**

<details><summary>Ответ</summary>

Выборка из таблицы во время разбора, когда обычной статистики не хватает.

</details>

**10. Можно ли вернуть старую статистику?**

<details><summary>Ответ</summary>

Да, `DBMS_STATS.RESTORE_TABLE_STATS`.

</details>

## Шпаргалка

```text
bad estimate -> bad plan: check E-Rows vs A-Rows first
skew -> histogram
correlated columns -> extended statistics
stale after ~10% changes
wrong hint is silently ignored (+HINT_REPORT)
```

## Связанные материалы

- [Базовая](basics.ru.md)
- [Продвинутая](advanced.ru.md)

## Источники

- [SQL Tuning Guide: Optimizer Statistics Concepts](https://docs.oracle.com/en/database/oracle/oracle-database/26/tgsql/optimizer-statistics-concepts.html)
- [SQL Tuning Guide: Histograms](https://docs.oracle.com/en/database/oracle/oracle-database/26/tgsql/histograms.html)
- [PL/SQL Packages: DBMS_STATS](https://docs.oracle.com/en/database/oracle/oracle-database/26/arpls/DBMS_STATS.html)
