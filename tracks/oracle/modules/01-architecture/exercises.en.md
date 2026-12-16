---
title: "Exercises: oracle architecture"
lang: en
track: oracle
kind: module
doc: exercises
slug: 01-architecture
part: 1
tags: [oracle, instance, sga, pga, multitenant, pluggable-database, tablespace, segment, data-dictionary]
status: draft
updated: 2026-12-16
---

# Exercises: oracle architecture

🌐 [Русский](exercises.ru.md) · **English**

Code solutions are under spoilers; run them yourself.

## 1. Who and where am I

In one query show the PDB name, the user and the current schema.

<details><summary>Hint</summary>

`SYS_CONTEXT('USERENV', …)`.

</details>

<details><summary>Solution</summary>

```sql
SELECT SYS_CONTEXT('USERENV', 'CON_NAME') AS container,
       SYS_CONTEXT('USERENV', 'SESSION_USER') AS usr,
       SYS_CONTEXT('USERENV', 'CURRENT_SCHEMA') AS schema_name
FROM dual;
```

</details>

## 2. Size of a table

Create a table, insert 10,000 rows, look at the number of blocks, delete the rows and look again. How do you get the space back?

<details><summary>Hint</summary>

`USER_SEGMENTS`.

</details>

<details><summary>Solution</summary>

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

## 3. Cursors

Show that literals multiply cursors and a bind variable does not.

<details><summary>Hint</summary>

`EXECUTE IMMEDIATE … USING` and `V$SQL`.

</details>

<details><summary>Solution</summary>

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
