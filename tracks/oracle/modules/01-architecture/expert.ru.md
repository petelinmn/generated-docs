---
title: "Архитектура Oracle: экспертная теория"
lang: ru
track: oracle
kind: module
doc: expert
slug: 01-architecture
part: 1
tags: [oracle, instance, sga, pga, multitenant, pluggable-database, tablespace, segment, data-dictionary]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Архитектура Oracle: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

## Путь запроса

1. Серверный процесс получает текст SQL и ищет его в Shared Pool по точному совпадению.
2. Нашёл — **мягкий разбор** (soft parse): план переиспользуется. Нет — **жёсткий разбор** (hard parse): проверка, оптимизация, новый курсор.
3. Нужные блоки берутся из Buffer Cache или читаются с диска.

Различие литералов и связанных переменных (bind variables) видно напрямую:

```sql
CREATE TABLE p (id NUMBER);
BEGIN
  FOR i IN 1..100 LOOP
    EXECUTE IMMEDIATE 'SELECT /* lit */ COUNT(*) FROM p WHERE id = ' || i;
    EXECUTE IMMEDIATE 'SELECT /* bind */ COUNT(*) FROM p WHERE id = :b' USING i;
  END LOOP;
END;
/
SELECT CASE WHEN sql_text LIKE '%/* lit */%' THEN 'literals' ELSE 'bind' END AS kind,
       COUNT(*) AS cursors, SUM(executions) AS executions
FROM v$sql
WHERE (sql_text LIKE 'SELECT /* lit */%' OR sql_text LIKE 'SELECT /* bind */%')
  AND parsing_schema_name = 'LEARN'
GROUP BY CASE WHEN sql_text LIKE '%/* lit */%' THEN 'literals' ELSE 'bind' END
ORDER BY 1;
```

```text
Table created.

PL/SQL procedure successfully completed.

KIND        CURSORS EXECUTIONS
-------- ---------- ----------
bind              1        100
literals        100        100
```

Сто разных литералов дали сто курсоров и сто жёстких разборов; с переменной `:b` курсор один.

## High water mark

Сегмент помнит, докуда он когда-либо заполнялся. `DELETE` эту отметку не опускает, поэтому полное сканирование читает те же блоки и после удаления всех строк.

```sql
CREATE TABLE h (id NUMBER, pad VARCHAR2(100));
INSERT INTO h SELECT level, RPAD('x', 100, 'x') FROM dual CONNECT BY level <= 10000;
COMMIT;
SELECT blocks FROM user_segments WHERE segment_name = 'H';
DELETE FROM h;
COMMIT;
SELECT blocks FROM user_segments WHERE segment_name = 'H';
TRUNCATE TABLE h;
SELECT blocks FROM user_segments WHERE segment_name = 'H';
```

```text
Table created.

10000 rows created.

Commit complete.

    BLOCKS
----------
       256

10000 rows deleted.

Commit complete.

    BLOCKS
----------
       256

Table truncated.

    BLOCKS
----------
         8
```

## Справочник

| Представление | Что показывает |
|---|---|
| `V$INSTANCE`, `V$DATABASE` | экземпляр и база, режим журнала |
| `V$PDBS` | подключаемые базы |
| `V$SESSION`, `V$PROCESS` | сеансы и процессы |
| `V$SQL` | курсоры в Shared Pool |
| `V$PARAMETER` | параметры инициализации |
| `V$SGAINFO`, `V$PGASTAT` | память |
| `USER_SEGMENTS`, `USER_TABLESPACES` | занятое место |
| `USER_OBJECTS`, `USER_TAB_COLUMNS` | объекты и столбцы |

Значения параметров на этом стенде (в другой установке они свои):

```sql
SELECT name, value FROM v$parameter WHERE name IN ('undo_retention', 'undo_tablespace', 'open_cursors', 'processes', 'max_string_size', 'db_block_size', 'compatible') ORDER BY name;
SELECT log_mode, force_logging, flashback_on FROM v$database;
SELECT group#, bytes / 1024 / 1024 AS mb, status FROM v$log ORDER BY group#;
```

```text
NAME                       VALUE
-------------------------- --------------------
compatible                 23.6.0
db_block_size              8192
max_string_size            STANDARD
open_cursors               300
processes                  200
undo_retention             900
undo_tablespace            UNDOTBS1

7 rows selected.

LOG_MODE     FORCE_LOGGING                           FLASHBACK_ON
------------ --------------------------------------- ------------------
ARCHIVELOG   YES                                     NO

    GROUP#         MB STATUS
---------- ---------- ----------------
         1        200 CURRENT
         2        200 UNUSED
         3        200 UNUSED
```

Где вы находитесь:

```sql
SELECT SYS_CONTEXT('USERENV', 'CON_ID') AS con_id, SYS_CONTEXT('USERENV', 'DB_NAME') AS db_name,
       SYS_CONTEXT('USERENV', 'SERVICE_NAME') AS service FROM dual;
SELECT con_id, name, open_mode FROM v$pdbs;
```

```text
CON_ID DB_NAME    SERVICE
------ ---------- ----------
3      FREEPDB1   freepdb1

    CON_ID NAME                       OPEN_MODE
---------- -------------------------- ------------
########## FREEPDB1                   READ WRITE
```

Ограничения бесплатной редакции Free: не более 2 ядер CPU, 2 ГБ оперативной памяти и 12 ГБ пользовательских данных, один экземпляр на окружение.

## Отличия от PostgreSQL

| | Oracle | PostgreSQL |
|---|---|---|
| Схема | совпадает с пользователем | отдельный объект |
| Старые версии строк | в undo | в самой таблице, убирает `VACUUM` |
| Имена без кавычек | верхний регистр | нижний регистр |
| Модель процессов | серверные и фоновые процессы, общая SGA | процесс на соединение, shared buffers |

## Подвохи

### Подвох 1. `DELETE` не освобождает место

После удаления всех 10 000 строк сегмент остался в 256 блоков (пример выше). Освобождают `TRUNCATE`, `ALTER TABLE … SHRINK SPACE` или `MOVE`.

### Подвох 2. Пустая таблица не имеет сегмента

В `USER_SEGMENTS` её нет, поэтому отчёт о размерах по этому представлению такие таблицы пропустит. Список таблиц берите из `USER_TABLES`.

### Подвох 3. Литералы в SQL из приложения

Каждое новое значение — новый курсор и жёсткий разбор: CPU и защёлки Shared Pool. Заодно это путь к SQL-инъекции.

## Чек-лист code review

- [ ] Подключение идёт к сервису PDB, а не к корневому контейнеру
- [ ] Приложение не работает под `SYS`/`SYSTEM` и не имеет `DBA`
- [ ] Значения передаются связанными переменными
- [ ] Имена объектов не заключены в кавычки
- [ ] Табличное пространство и квота схемы заданы явно

## Вопросы с собеседований

**1. Чем экземпляр отличается от базы данных?**

<details><summary>Ответ</summary>

База — файлы на диске. Экземпляр — SGA и фоновые процессы. Без экземпляра файлы лежат мёртвым грузом; в RAC одну базу обслуживают несколько экземпляров.

</details>

**2. Что такое CDB и PDB?**

<details><summary>Ответ</summary>

CDB — контейнерная база с общими процессами, SGA и redo. PDB — подключаемая база внутри неё со своими данными, пользователями и словарём.

</details>

**3. Что лежит в SGA и что в PGA?**

<details><summary>Ответ</summary>

SGA общая: Buffer Cache, Shared Pool, Redo Buffers. PGA личная у каждого серверного процесса: сортировки, хеш-таблицы, состояние сеанса.

</details>

**4. Чего ждёт `COMMIT`?**

<details><summary>Ответ</summary>

Записи redo процессом `LGWR` на диск. Блоки данных пишутся позже процессом `DBW0`.

</details>

**5. Сегмент, экстент, блок — что это?**

<details><summary>Ответ</summary>

Сегмент — всё место объекта, состоит из экстентов; экстент — соседние блоки; блок — единица ввода-вывода.

</details>

**6. Жёсткий и мягкий разбор?**

<details><summary>Ответ</summary>

Жёсткий: курсора нет, нужны оптимизация и план. Мягкий: курсор найден в Shared Pool.

</details>

**7. Подвох: `DELETE` всех строк ускорит полное сканирование?**

<details><summary>Ответ</summary>

Нет: high water mark остаётся, читаются те же блоки.

</details>

**8. Что такое `ROWID` и можно ли хранить его как ключ?**

<details><summary>Ответ</summary>

Физический адрес строки. Ключом не служит: перемещение строки или таблицы меняет адрес.

</details>

**9. Чем `USER_`, `ALL_` и `DBA_` отличаются?**

<details><summary>Ответ</summary>

Свои объекты; доступные вам; все объекты базы (нужны привилегии).

</details>

**10. Почему таблица, созданная как `"Users"`, «не находится»?**

<details><summary>Ответ</summary>

Имя в кавычках хранится с учётом регистра, а `Users` без кавычек превращается в `USERS`.

</details>

## Шпаргалка

```text
instance = SGA + background processes; database = files
CDB -> PDB (connect to the PDB service: FREEPDB1)
tablespace -> segment -> extent -> block
V$... runtime, USER_/ALL_/DBA_ dictionary
COMMIT waits for LGWR, not for DBWn
DELETE keeps the high water mark, TRUNCATE resets it
```

## Связанные материалы

- [Базовая](basics.ru.md)
- [Продвинутая](advanced.ru.md)

## Источники

- [Database Concepts: Introduction](https://docs.oracle.com/en/database/oracle/oracle-database/26/cncpt/introduction-to-oracle-database.html)
- [Database Concepts: Oracle Instance](https://docs.oracle.com/en/database/oracle/oracle-database/26/cncpt/oracle-database-instance.html)
- [Database Concepts: Memory Architecture](https://docs.oracle.com/en/database/oracle/oracle-database/26/cncpt/memory-architecture.html)
- [Database Concepts: Process Architecture](https://docs.oracle.com/en/database/oracle/oracle-database/26/cncpt/process-architecture.html)
- [Database Concepts: Logical Storage Structures](https://docs.oracle.com/en/database/oracle/oracle-database/26/cncpt/logical-storage-structures.html)
- [Database Free: Licensing Restrictions](https://docs.oracle.com/en/database/oracle/oracle-database/26/xeinl/licensing-restrictions.html)
