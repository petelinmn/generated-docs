---
title: "Упражнения: архитектура Oracle"
lang: ru
track: oracle
kind: module
doc: exercises
slug: 01-architecture
part: 1
tags: [oracle, instance, sga, pga, multitenant, pluggable-database, tablespace, segment, data-dictionary]
status: draft
updated: 2026-12-16
---

# Упражнения: архитектура Oracle

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Кто я и где

Выведите в одном запросе имя PDB, пользователя и текущую схему.

<details><summary>Подсказка</summary>

`SYS_CONTEXT('USERENV', …)`.

</details>

<details><summary>Решение</summary>

```sql
SELECT SYS_CONTEXT('USERENV', 'CON_NAME') AS container,
       SYS_CONTEXT('USERENV', 'SESSION_USER') AS usr,
       SYS_CONTEXT('USERENV', 'CURRENT_SCHEMA') AS schema_name
FROM dual;
```

</details>

## 2. Размер таблицы

Создайте таблицу, заполните 10 000 строк, посмотрите число блоков, удалите строки и посмотрите снова. Как вернуть место?

<details><summary>Подсказка</summary>

`USER_SEGMENTS`.

</details>

<details><summary>Решение</summary>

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

</details>

## 3. Курсоры

Покажите, что литералы плодят курсоры, а связанная переменная — нет.

<details><summary>Подсказка</summary>

`EXECUTE IMMEDIATE … USING` и `V$SQL`.

</details>

<details><summary>Решение</summary>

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

</details>
