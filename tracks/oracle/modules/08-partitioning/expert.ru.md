---
title: "Секционирование: экспертная теория"
lang: ru
track: oracle
kind: module
doc: expert
slug: 08-partitioning
part: 2
tags: [oracle, partitioning, partition-pruning, local-index, global-index, interval-partitioning]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Секционирование: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

## Списки и хеш

```sql
CREATE TABLE c (id NUMBER, country VARCHAR2(2))
PARTITION BY LIST (country)
(PARTITION p_ru VALUES ('RU'), PARTITION p_de VALUES ('DE'));
INSERT INTO c VALUES (1, 'RU');
INSERT INTO c VALUES (2, 'FR');
ALTER TABLE c ADD PARTITION p_other VALUES (DEFAULT);
INSERT INTO c VALUES (2, 'FR');
```

```text
Table created.

1 row created.

INSERT INTO c VALUES (2, 'FR')
            *
ERROR at line 1:
ORA-14400: no partition found in table LEARN.C for inserted partition key "FR"
Help: https://docs.oracle.com/error-help/db/ora-14400/

Table altered.

1 row created.
```

Без секции `DEFAULT` строка с неизвестным значением отвергается.

```sql
CREATE TABLE h (id NUMBER) PARTITION BY HASH (id) PARTITIONS 4;
INSERT INTO h SELECT level FROM dual CONNECT BY level <= 10000;
BEGIN DBMS_STATS.GATHER_TABLE_STATS(USER, 'H'); END;
/
SELECT partition_position AS pos, num_rows FROM user_tab_partitions WHERE table_name = 'H' ORDER BY 1;
```

```text
Table created.

10000 rows created.

PL/SQL procedure successfully completed.

       POS   NUM_ROWS
---------- ----------
         1       2471
         2       2527
         3       2521
         4       2481
```

Хеш распределяет строки равномерно; число секций берут степенью двойки.

## Изменение ключа

```sql
CREATE TABLE sales (id NUMBER, sold DATE NOT NULL, region VARCHAR2(10), amount NUMBER)
PARTITION BY RANGE (sold) INTERVAL (NUMTOYMINTERVAL(1, 'MONTH'))
(PARTITION p0 VALUES LESS THAN (DATE '2026-01-01'));
INSERT INTO sales
SELECT level, DATE '2026-01-01' + MOD(level, 90), CASE MOD(level, 2) WHEN 0 THEN 'EU' ELSE 'US' END, 1
FROM dual CONNECT BY level <= 9000;
COMMIT;
BEGIN DBMS_STATS.GATHER_TABLE_STATS(USER, 'SALES'); END;
/
SET LONG 20
SELECT partition_position AS pos, num_rows, high_value FROM user_tab_partitions WHERE table_name = 'SALES' ORDER BY partition_position;
SET LONG 80
```

```sql
UPDATE sales SET sold = DATE '2026-05-05' WHERE id = 62;
ALTER TABLE sales ENABLE ROW MOVEMENT;
UPDATE sales SET sold = DATE '2026-05-05' WHERE id = 62;
ROLLBACK;
```

```text
UPDATE sales SET sold = DATE '2026-05-05' WHERE id = 62
       *
ERROR at line 1:
ORA-14402: updating partition key column would cause a partition change
Help: https://docs.oracle.com/error-help/db/ora-14402/

Table altered.

1 row updated.

Rollback complete.
```

Строка не может переехать в другую секцию, пока не включён `ROW MOVEMENT`: переезд меняет `ROWID`.

## Справочник

| Вид | Ключ | Когда |
|---|---|---|
| range | диапазоны | даты, архивирование |
| interval | range с автосозданием | непрерывный поток |
| list | перечень значений | регион, статус |
| hash | хеш-функция | равномерность, нет естественного диапазона |
| composite | два уровня, например range-hash | крупные таблицы |
| reference | по внешнему ключу родителя | родитель и потомок вместе |

| Операция | Что делает |
|---|---|
| `ADD`, `DROP`, `TRUNCATE PARTITION` | управление секциями |
| `SPLIT`, `MERGE` | разделить и объединить |
| `MOVE PARTITION` | перестроить сегмент |
| `EXCHANGE PARTITION` | обмен с таблицей |

| Индекс | Плюсы | Минусы |
|---|---|---|
| local | переживает операции с секциями | поиск не по ключу обходит все секции |
| global | один обход | требует обслуживания |

Уникальный локальный индекс обязан включать ключ секционирования.

## Подвохи

### Подвох 1. Функция над ключом

`TO_CHAR(sold, …)` читает все секции (пример выше). Пишите диапазон по самому столбцу.

### Подвох 2. `UNUSABLE` глобальный индекс

Запросы получат ошибку или перейдут на полное сканирование, а уникальный индекс запретит DML.

### Подвох 3. Секционирование не ускоряет всё

Поиск по неключевому столбцу через локальный индекс проверяет каждую секцию.

## Чек-лист code review

- [ ] Ключ секционирования участвует в частых запросах
- [ ] Условия заданы по самому ключу
- [ ] Выбраны локальные индексы, где возможно
- [ ] Операции с секциями делаются с `UPDATE GLOBAL INDEXES`
- [ ] Есть план создания и удаления секций
- [ ] Проверена лицензия на опцию

## Вопросы с собеседований

**1. Что такое partition pruning?**

<details><summary>Ответ</summary>

Чтение только секций, подходящих под условие.

</details>

**2. Локальный против глобального индекса?**

<details><summary>Ответ</summary>

Разбит вместе с таблицей против единого.

</details>

**3. Что такое interval partitioning?**

<details><summary>Ответ</summary>

Автоматическое создание секций по интервалу.

</details>

**4. Зачем `EXCHANGE PARTITION`?**

<details><summary>Ответ</summary>

Мгновенная загрузка и архивирование.

</details>

**5. Подвох: можно ли обновить ключ секционирования?**

<details><summary>Ответ</summary>

Только при `ENABLE ROW MOVEMENT`, если строка меняет секцию.

</details>

**6. Что происходит с глобальным индексом при `DROP PARTITION`?**

<details><summary>Ответ</summary>

Становится `UNUSABLE` без `UPDATE GLOBAL INDEXES`.

</details>

**7. Когда выбирать hash?**

<details><summary>Ответ</summary>

Когда нужен равномерный разброс и устранение горячих блоков.

</details>

**8. Как понять, что отсечение сработало?**

<details><summary>Ответ</summary>

`Pstart`/`Pstop` в плане.

</details>

**9. Ускоряет ли секционирование OLTP?**

<details><summary>Ответ</summary>

Обычно не само по себе: главное — управляемость.

</details>

**10. Нужна ли лицензия?**

<details><summary>Ответ</summary>

В Enterprise Edition это отдельная опция.

</details>

## Шпаргалка

```text
RANGE [INTERVAL] / LIST / HASH / composite
prune: condition on the key itself
local index by default
partition DDL: UPDATE GLOBAL INDEXES
EXCHANGE PARTITION for bulk load/archive
```

## Связанные материалы

- [Базовая](basics.ru.md)
- [Продвинутая](advanced.ru.md)

## Источники

- [VLDB and Partitioning Guide](https://docs.oracle.com/en/database/oracle/oracle-database/26/vldbg/index.html)
- [SQL Language Reference: ALTER TABLE](https://docs.oracle.com/en/database/oracle/oracle-database/26/sqlrf/ALTER-TABLE.html)
