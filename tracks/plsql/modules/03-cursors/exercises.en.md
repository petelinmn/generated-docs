---
title: "Exercises: cursors"
lang: en
track: plsql
kind: module
doc: exercises
slug: 03-cursors
part: 1
tags: [plsql, cursor, cursor-for-loop, ref-cursor, for-update, open-cursors, code-review]
status: draft
updated: 2026-12-16
---

# Exercises: cursors

🌐 [Русский](exercises.ru.md) · **English**

Code solutions are under spoilers; run them yourself.

## 1. Summary by department

Print the number of people and the sum of salaries per department.

<details><summary>Hint</summary>

A `FOR` loop over a query with `GROUP BY`.

</details>

<details><summary>Solution</summary>

```sql
BEGIN
  FOR r IN (SELECT dept, COUNT(*) AS n, SUM(salary) AS total FROM emp GROUP BY dept ORDER BY dept) LOOP
    DBMS_OUTPUT.PUT_LINE(r.dept || ': ' || r.n || ' people, ' || r.total);
  END LOOP;
END;
/
```

</details>

## 2. Parameterised cursor

Write an explicit cursor with a department parameter.

<details><summary>Hint</summary>

`CURSOR c(p …) IS`.

</details>

<details><summary>Solution</summary>

```sql
DECLARE
  CURSOR c_emp(p_dept emp.dept%TYPE) IS
    SELECT name, salary FROM emp WHERE dept = p_dept ORDER BY name;
  v_emp c_emp%ROWTYPE;
BEGIN
  OPEN c_emp('dev');
  LOOP
    FETCH c_emp INTO v_emp;
    EXIT WHEN c_emp%NOTFOUND;
    DBMS_OUTPUT.PUT_LINE(c_emp%ROWCOUNT || '. ' || v_emp.name || ' ' || v_emp.salary);
  END LOOP;
  CLOSE c_emp;
END;
/
```

</details>

## 3. Return a result

A function must return the employees of a department.

<details><summary>Hint</summary>

`SYS_REFCURSOR`.

</details>

<details><summary>Solution</summary>

```sql
CREATE OR REPLACE FUNCTION open_dept(p_dept VARCHAR2) RETURN SYS_REFCURSOR IS
  v_rc SYS_REFCURSOR;
BEGIN
  OPEN v_rc FOR SELECT name FROM emp WHERE dept = p_dept ORDER BY name;
  RETURN v_rc;
END;
/
DECLARE
  v_rc SYS_REFCURSOR := open_dept('dev');
  v_name emp.name%TYPE;
BEGIN
  LOOP
    FETCH v_rc INTO v_name;
    EXIT WHEN v_rc%NOTFOUND;
    DBMS_OUTPUT.PUT_LINE(v_name);
  END LOOP;
  CLOSE v_rc;
END;
/
```

</details>
