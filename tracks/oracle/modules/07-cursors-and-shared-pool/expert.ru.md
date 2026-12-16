---
title: "Курсоры и Shared Pool: экспертная теория"
lang: ru
track: oracle
kind: module
doc: expert
slug: 07-cursors-and-shared-pool
part: 2
tags: [oracle, shared-pool, parsing, bind-variable, adaptive-cursor-sharing, cursor-sharing]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Курсоры и Shared Pool: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

## Мягкий, жёсткий и «никакой» разбор

1. **Жёсткий**: курсора нет — синтаксис, права, оптимизация.
2. **Мягкий**: курсор найден, проверяются права.
3. Без разбора: сеанс держит курсор открытым и только выполняет. PL/SQL кэширует курсоры статического SQL сам.

```sql
CREATE TABLE t (id NUMBER PRIMARY KEY, status VARCHAR2(10), pad VARCHAR2(50));
INSERT INTO t SELECT level, CASE WHEN level <= 100 THEN 'error' ELSE 'ok' END, RPAD('x', 50, 'x')
FROM dual CONNECT BY level <= 100000;
COMMIT;
CREATE INDEX t_status_ix ON t (status);
BEGIN DBMS_STATS.GATHER_TABLE_STATS(USER, 'T', method_opt => 'FOR COLUMNS SIZE 254 status'); END;
/
```

```sql
SELECT COUNT(*) FROM t WHERE id = 1;
select count(*) from t where id = 1;
SELECT COUNT(*)  FROM t WHERE id = 1;
SELECT sql_text, executions FROM v$sql
WHERE UPPER(sql_text) LIKE 'SELECT COUNT(*)%FROM T WHERE ID = 1' AND parsing_schema_name = 'LEARN'
ORDER BY sql_text;
```

## CURSOR_SHARING

```sql
ALTER SESSION SET cursor_sharing = FORCE;
SELECT COUNT(*) FROM t WHERE id = 111;
SELECT sql_text FROM v$sql WHERE sql_text LIKE 'SELECT COUNT(*) FROM t WHERE id = :"SYS%' AND parsing_schema_name = 'LEARN';
ALTER SESSION SET cursor_sharing = EXACT;
```

```text
Session altered.

  COUNT(*)
----------
         1

SQL_TEXT
--------------------------------
SELECT COUNT(*) FROM t WHERE id
= :"SYS_B_0"

Session altered.
```

`FORCE` заменяет литералы системными переменными `:"SYS_B_0"`. Это пластырь для приложения, которое нельзя исправить: планы могут ухудшиться.

## Инвалидация

```sql
SELECT COUNT(*) FROM t WHERE id = 1;
SELECT invalidations, loads FROM v$sql WHERE sql_text = 'SELECT COUNT(*) FROM t WHERE id = 1';
ALTER TABLE t ADD note VARCHAR2(10);
SELECT COUNT(*) FROM t WHERE id = 1;
SELECT invalidations, loads FROM v$sql WHERE sql_text = 'SELECT COUNT(*) FROM t WHERE id = 1';
```

```text
  COUNT(*)
----------
         1

INVALIDATIONS      LOADS
------------- ----------
            0          1

Table altered.

  COUNT(*)
----------
         1

INVALIDATIONS      LOADS
------------- ----------
            1          2
```

DDL на таблице делает зависимые курсоры недействительными: следующий запуск разбирает заново (`invalidations` и `loads` выросли). Массовый DDL и сбор статистики в рабочее время дают всплеск жёстких разборов.

## Справочник

| Представление | Что показывает |
|---|---|
| `V$SQLAREA` | запрос суммарно по всем дочерним курсорам |
| `V$SQL` | каждый дочерний курсор |
| `V$SQL_SHARED_CURSOR` | почему не переиспользован существующий |
| `V$SQL_CS_HISTOGRAM`, `V$SQL_CS_SELECTIVITY` | adaptive cursor sharing |
| `V$MYSTAT` + `V$STATNAME` | `parse count (hard)` сеанса |

| `CURSOR_SHARING` | Поведение |
|---|---|
| `EXACT` (по умолчанию) | только точный текст |
| `FORCE` | литералы заменяются переменными |

| Параметр | Смысл |
|---|---|
| `SESSION_CACHED_CURSORS` | сколько закрытых курсоров сеанс держит для быстрого повторного открытия |
| `OPEN_CURSORS` | предел открытых курсоров сеанса |
| `SHARED_POOL_SIZE` | размер пула (при автоматическом управлении — минимум) |

## Подвохи

### Подвох 1. Пробел меняет курсор

Из базовой теории: три варианта одного запроса — три курсора.

### Подвох 2. Первый вызов определяет план

Bind peeking строит план под значение, случайно пришедшее первым после инвалидации; отсюда «вчера работало быстро».

### Подвох 3. Динамический `IN`-список

`IN (:1, :2, …)` с разной длиной — разные тексты и курсоры. Передавайте коллекцию или округляйте число переменных до нескольких фиксированных размеров.

## Чек-лист code review

- [ ] Значения передаются связанными переменными
- [ ] Текст запроса формируется стабильно
- [ ] Нет генерации неограниченного числа вариантов SQL
- [ ] Длина `IN`-списков ограничена набором размеров
- [ ] DDL и массовый сбор статистики не идут в пик
- [ ] `CURSOR_SHARING=FORCE` не используется как замена исправлению

## Вопросы с собеседований

**1. Что такое жёсткий разбор?**

<details><summary>Ответ</summary>

Полный разбор с оптимизацией, когда подходящего курсора нет.

</details>

**2. Почему литералы вредны?**

<details><summary>Ответ</summary>

Много курсоров, жёсткие разборы, защёлки, инъекции.

</details>

**3. Что такое bind peeking?**

<details><summary>Ответ</summary>

Подсматривание значения переменной при жёстком разборе.

</details>

**4. Что такое adaptive cursor sharing?**

<details><summary>Ответ</summary>

Несколько дочерних курсоров с разными планами под разные диапазоны значений.

</details>

**5. Что такое дочерний курсор?**

<details><summary>Ответ</summary>

Вариант выполнения того же текста: другой план, окружение или типы переменных.

</details>

**6. Подвох: совпадают ли `SELECT 1 FROM t` и `select 1 from t`?**

<details><summary>Ответ</summary>

Нет, это разные курсоры.

</details>

**7. Когда поможет `CURSOR_SHARING=FORCE`?**

<details><summary>Ответ</summary>

Когда чужое приложение шлёт литералы, а изменить его нельзя.

</details>

**8. Что вызывает инвалидацию?**

<details><summary>Ответ</summary>

DDL, изменение статистики или прав у объектов.

</details>

**9. Чем плох `ORA-04031`?**

<details><summary>Ответ</summary>

Не хватает памяти Shared Pool, часто из-за тысяч курсоров с литералами.

</details>

**10. Нужны ли связанные переменные в хранилище данных?**

<details><summary>Ответ</summary>

Для редких тяжёлых запросов литералы допустимы: точный план важнее цены разбора.

</details>

## Шпаргалка

```text
same text (case, spaces) -> same cursor
binds -> one cursor; literals -> hard parse each time
bind peeking: first value shapes the plan
adaptive cursor sharing: several children
DDL invalidates cursors
```

## Связанные материалы

- [Базовая](basics.ru.md)
- [Продвинутая](advanced.ru.md)

## Источники

- [SQL Tuning Guide: Improving Real-World Performance Through Cursor Sharing](https://docs.oracle.com/en/database/oracle/oracle-database/26/tgsql/improving-rwp-cursor-sharing.html)
- [Database Concepts: Memory Architecture (Shared Pool)](https://docs.oracle.com/en/database/oracle/oracle-database/26/cncpt/memory-architecture.html)
- [Database Reference: CURSOR_SHARING](https://docs.oracle.com/en/database/oracle/oracle-database/26/refrn/CURSOR_SHARING.html)
