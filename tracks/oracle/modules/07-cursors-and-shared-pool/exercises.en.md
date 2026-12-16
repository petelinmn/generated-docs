---
title: "Exercises: cursors and the Shared Pool"
lang: en
track: oracle
kind: module
doc: exercises
slug: 07-cursors-and-shared-pool
part: 2
tags: [oracle, shared-pool, parsing, bind-variable, adaptive-cursor-sharing, cursor-sharing]
status: draft
updated: 2026-12-16
---

# Exercises: cursors and the Shared Pool

🌐 [Русский](exercises.ru.md) · **English**

Code solutions are under spoilers; run them yourself.

## 1. Three cursors

Show that case and spaces give different cursors.

<details><summary>Hint</summary>

`V$SQL`.

</details>

<details><summary>Solution</summary>

```sql
SELECT COUNT(*) FROM t WHERE id = 1;
select count(*) from t where id = 1;
SELECT COUNT(*)  FROM t WHERE id = 1;
SELECT sql_text, executions FROM v$sql
WHERE UPPER(sql_text) LIKE 'SELECT COUNT(*)%FROM T WHERE ID = 1' AND parsing_schema_name = 'LEARN'
ORDER BY sql_text;
```

</details>

## 2. The price of literals

Compare hard parses for 1000 literals and a variable.

<details><summary>Hint</summary>

`parse count (hard)`.

</details>

<details><summary>Solution</summary>

```sql
DECLARE
  v_n NUMBER;
  FUNCTION hard_parses RETURN NUMBER IS
    v NUMBER;
  BEGIN
    SELECT s.value INTO v FROM v$mystat s JOIN v$statname n ON n.statistic# = s.statistic#
    WHERE n.name = 'parse count (hard)';
    RETURN v;
  END;
BEGIN
  v_n := hard_parses;
  FOR i IN 1..1000 LOOP
    EXECUTE IMMEDIATE 'SELECT /* a */ id FROM t WHERE id = ' || i;
  END LOOP;
  DBMS_OUTPUT.PUT_LINE('literals: hard parses ' || CASE WHEN hard_parses - v_n >= 1000 THEN '>= 1000' ELSE '< 1000' END);
  v_n := hard_parses;
  FOR i IN 1..1000 LOOP
    EXECUTE IMMEDIATE 'SELECT /* b */ id FROM t WHERE id = :id' USING i;
  END LOOP;
  DBMS_OUTPUT.PUT_LINE('binds: hard parses ' || CASE WHEN hard_parses - v_n < 20 THEN '< 20' ELSE '>= 20' END);
END;
/
```

</details>

## 3. Two plans

Get different plans for one query with a variable.

<details><summary>Hint</summary>

Skew, a histogram, several executions.

</details>

<details><summary>Solution</summary>

```sql
SELECT COUNT(pad) FROM t WHERE status = :s;
SELECT COUNT(pad) FROM t WHERE status = :s;
EXEC :s := 'error'
SELECT COUNT(pad) FROM t WHERE status = :s;
SELECT child_number, executions, is_bind_aware, is_shareable, plan_hash_value
FROM v$sql WHERE sql_text = 'SELECT COUNT(pad) FROM t WHERE status = :s' ORDER BY child_number;
```

</details>
