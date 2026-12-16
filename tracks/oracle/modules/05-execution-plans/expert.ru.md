---
title: "Планы выполнения: экспертная теория"
lang: ru
track: oracle
kind: module
doc: expert
slug: 05-execution-plans
part: 1
tags: [oracle, execution-plan, dbms-xplan, join, nested-loops, hash-join, cardinality]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Планы выполнения: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

## Две разные вещи: `EXPLAIN PLAN` и курсор

`EXPLAIN PLAN` разбирает оператор заново и не видит значений связанных переменных; план в Shared Pool может быть другим. Истину показывает `DISPLAY_CURSOR` или `V$SQL_PLAN`.

```sql
CREATE TABLE customers (id NUMBER PRIMARY KEY, city VARCHAR2(20));
CREATE TABLE orders (id NUMBER PRIMARY KEY, customer_id NUMBER NOT NULL REFERENCES customers, total NUMBER);
INSERT INTO customers SELECT level, CASE WHEN level <= 10 THEN 'Perm' ELSE 'Other' END FROM dual CONNECT BY level <= 10000;
INSERT INTO orders SELECT level, MOD(level, 10000) + 1, MOD(level, 500) FROM dual CONNECT BY level <= 200000;
COMMIT;
CREATE INDEX orders_customer_ix ON orders (customer_id);
BEGIN
  DBMS_STATS.GATHER_TABLE_STATS(USER, 'CUSTOMERS', method_opt => 'FOR ALL COLUMNS SIZE 254');
  DBMS_STATS.GATHER_TABLE_STATS(USER, 'ORDERS');
END;
/
```

## Top-N

```sql
EXPLAIN PLAN FOR SELECT id, total FROM orders ORDER BY id DESC FETCH FIRST 5 ROWS ONLY;
SELECT * FROM TABLE(DBMS_XPLAN.DISPLAY(format => 'BASIC +PREDICATE'));
```

```text
Explained.

PLAN_TABLE_OUTPUT
----------------------------------------------------------------------------------------------------------------------------------
Plan hash value: 2185854768

-----------------------------------------------------
| Id  | Operation                     | Name        |
-----------------------------------------------------
|   0 | SELECT STATEMENT              |             |
|*  1 |  COUNT STOPKEY                |             |
|   2 |   VIEW                        |             |
|   3 |    TABLE ACCESS BY INDEX ROWID| ORDERS      |
|   4 |     INDEX FULL SCAN DESCENDING| SYS_C008933 |
-----------------------------------------------------

Predicate Information (identified by operation id):
---------------------------------------------------

   1 - filter(ROWNUM<=5)

16 rows selected.
```

`ORDER BY id DESC FETCH FIRST 5` не сортирует 200 000 строк: индекс по ключу читается с конца и останавливается после пяти (`COUNT STOPKEY`).

## Преобразования запроса

```sql
EXPLAIN PLAN FOR
SELECT COUNT(*) FROM customers c WHERE NOT EXISTS (SELECT 1 FROM orders o WHERE o.customer_id = c.id);
SELECT * FROM TABLE(DBMS_XPLAN.DISPLAY(format => 'BASIC +PREDICATE'));
```

```text
Explained.

PLAN_TABLE_OUTPUT
----------------------------------------------------------------------------------------------------------------------------------
Plan hash value: 851744257

-----------------------------------------------------
| Id  | Operation              | Name               |
-----------------------------------------------------
|   0 | SELECT STATEMENT       |                    |
|   1 |  SORT AGGREGATE        |                    |
|*  2 |   HASH JOIN ANTI       |                    |
|   3 |    INDEX FAST FULL SCAN| SYS_C008931        |
|   4 |    INDEX FAST FULL SCAN| ORDERS_CUSTOMER_IX |
-----------------------------------------------------

Predicate Information (identified by operation id):
---------------------------------------------------

   2 - access("O"."CUSTOMER_ID"="C"."ID")

16 rows selected.
```

Подзапрос `NOT EXISTS` превратился в соединение `HASH JOIN ANTI`, а таблицы не читались вовсе: хватило индексов (`INDEX FAST FULL SCAN`).

## Адаптивные планы

Строка `this is an adaptive plan` в примечании означает, что Oracle отложил выбор способа соединения до выполнения и мог переключиться, увидев реальное число строк.

## Справочник

| Способ | Команда |
|---|---|
| предполагаемый план | `EXPLAIN PLAN FOR …` + `DBMS_XPLAN.DISPLAY` |
| последний выполненный | `DBMS_XPLAN.DISPLAY_CURSOR(format => 'ALLSTATS LAST')` + хинт `GATHER_PLAN_STATISTICS` |
| по `SQL_ID` | `DBMS_XPLAN.DISPLAY_CURSOR(sql_id, child)` |
| из AWR | `DBMS_XPLAN.DISPLAY_AWR` (нужна лицензия Diagnostics Pack) |
| в SQL\*Plus | `SET AUTOTRACE TRACEONLY EXPLAIN STATISTICS` |

| Операция | Смысл |
|---|---|
| `NESTED LOOPS` | для каждой строки слева поиск справа |
| `HASH JOIN` | хеш-таблица по меньшему набору, проход по большему |
| `MERGE JOIN` | слияние отсортированных наборов |
| `… SEMI`, `… ANTI` | `EXISTS`, `NOT EXISTS` |
| `SORT ORDER BY`, `HASH GROUP BY` | сортировка и группировка |
| `VIEW`, `COUNT STOPKEY` | подзапрос, остановка после N строк |

Форматы `DISPLAY`: `BASIC`, `TYPICAL`, `ALL`; добавки `+PREDICATE`, `+COST`, `+OUTLINE`, `+HINT_REPORT`.

## Подвохи

### Подвох 1. `DISPLAY_CURSOR` показывает не тот запрос

При включённом `SERVEROUTPUT` последним выполненным оказывается `BEGIN DBMS_OUTPUT.GET_LINES…`. Выключите вывод или укажите `sql_id`.

### Подвох 2. `EXPLAIN PLAN` расходится с реальностью

Он не подсматривает значения связанных переменных и не учитывает адаптацию.

### Подвох 3. `A-Rows` больше `E-Rows` не всегда ошибка оценки

Во внутренней ветке nested loops `E-Rows` — на один запуск, а `A-Rows` — суммарно: сравнивайте `E-Rows × Starts`.

## Чек-лист code review

- [ ] Для медленного запроса приложен фактический план, а не только `EXPLAIN PLAN`
- [ ] Проверены расхождения `E-Rows × Starts` и `A-Rows`
- [ ] Понятно, почему выбраны полные сканирования
- [ ] Внутри nested loops есть индексный доступ
- [ ] Нет неожиданных `MERGE JOIN CARTESIAN`
- [ ] Для постраничной выдачи нет полной сортировки

## Вопросы с собеседований

**1. Как читать план?**

<details><summary>Ответ</summary>

От самых вложенных шагов наружу; у соединения первый ребёнок — внешняя сторона.

</details>

**2. Чем `EXPLAIN PLAN` отличается от `DISPLAY_CURSOR`?**

<details><summary>Ответ</summary>

Оценка против реально выполненного плана.

</details>

**3. Когда выгоден nested loops, а когда hash join?**

<details><summary>Ответ</summary>

Мало строк и индекс против больших наборов с соединением по равенству.

</details>

**4. Что такое `access` и `filter`?**

<details><summary>Ответ</summary>

Условие, ограничивающее поиск, против условия отсева.

</details>

**5. Что значит `Starts = 1000`?**

<details><summary>Ответ</summary>

Шаг выполнился 1000 раз.

</details>

**6. Подвох: можно ли сравнивать `Cost` двух разных запросов?**

<details><summary>Ответ</summary>

Нет смысла: это внутренняя оценка конкретного запроса.

</details>

**7. Как получить план уже выполняющегося запроса?**

<details><summary>Ответ</summary>

По `SQL_ID` из `V$SESSION` через `DISPLAY_CURSOR`.

</details>

**8. Что такое adaptive plan?**

<details><summary>Ответ</summary>

План с запасными ветками, выбор делается во время выполнения.

</details>

**9. Всегда ли `FULL TABLE SCAN` плохо?**

<details><summary>Ответ</summary>

Нет, при чтении большой доли таблицы это лучший способ.

</details>

**10. Что делает `COUNT STOPKEY`?**

<details><summary>Ответ</summary>

Останавливает получение строк после нужного количества.

</details>

## Шпаргалка

```text
EXPLAIN PLAN FOR ...; DBMS_XPLAN.DISPLAY       -- estimate
/*+ GATHER_PLAN_STATISTICS */ + DISPLAY_CURSOR('ALLSTATS LAST')
SET SERVEROUTPUT OFF before DISPLAY_CURSOR
compare E-Rows*Starts with A-Rows
access narrows, filter discards
```

## Связанные материалы

- [Базовая](basics.ru.md)
- [Продвинутая](advanced.ru.md)

## Источники

- [SQL Tuning Guide: Generating and Displaying Execution Plans](https://docs.oracle.com/en/database/oracle/oracle-database/26/tgsql/generating-and-displaying-execution-plans.html)
- [SQL Tuning Guide: Joins](https://docs.oracle.com/en/database/oracle/oracle-database/26/tgsql/joins.html)
- [PL/SQL Packages: DBMS_XPLAN](https://docs.oracle.com/en/database/oracle/oracle-database/26/arpls/DBMS_XPLAN.html)
