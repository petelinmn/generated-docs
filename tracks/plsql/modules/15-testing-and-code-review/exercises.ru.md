---
title: "Упражнения: тестирование и code review"
lang: ru
track: plsql
kind: module
doc: exercises
slug: 15-testing-and-code-review
part: 3
tags: [plsql, unit-testing, code-review, plscope, conditional-compilation, dependency, utplsql]
status: draft
updated: 2026-12-16
---

# Упражнения: тестирование и code review

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Тесты функции

Проверьте границу, `NULL` и ошибку.

<details><summary>Подсказка</summary>

`SQLCODE`.

</details>

<details><summary>Решение</summary>

```sql
CREATE OR REPLACE PACKAGE test_discount IS
  PROCEDURE run;
END;
/
CREATE OR REPLACE PACKAGE BODY test_discount IS
  PROCEDURE negative_total_is_rejected IS
    v NUMBER;
  BEGIN
    v := discount(-1);
    assert_pkg.equals('negative total raises', 1, 0);
  EXCEPTION
    WHEN OTHERS THEN
      assert_pkg.equals('negative total raises', -20050, SQLCODE);
  END;

  PROCEDURE run IS
  BEGIN
    assert_pkg.equals('small total', 0, discount(50));
    assert_pkg.equals('boundary 100', 0, discount(100));
    assert_pkg.equals('large total', 20, discount(200));
    assert_pkg.equals('unknown total', NULL, discount(NULL));
    negative_total_is_rejected;
    assert_pkg.report;
  END;
END;
/
EXEC test_discount.run
```

</details>

## 2. Изоляция

Проверьте вставку и не оставьте данных.

<details><summary>Подсказка</summary>

`SAVEPOINT`.

</details>

<details><summary>Решение</summary>

```sql
CREATE TABLE orders_t (id NUMBER PRIMARY KEY, total NUMBER);
CREATE OR REPLACE PROCEDURE add_order(p_id NUMBER, p_total NUMBER) IS
BEGIN
  INSERT INTO orders_t VALUES (p_id, p_total - discount(p_total));
END;
/
DECLARE
  v NUMBER;
BEGIN
  SAVEPOINT test_start;
  add_order(1, 200);
  SELECT total INTO v FROM orders_t WHERE id = 1;
  assert_pkg.equals('order stores the discounted total', 180, v);
  ROLLBACK TO test_start;
  SELECT COUNT(*) INTO v FROM orders_t;
  assert_pkg.equals('the test left no data', 0, v);
  assert_pkg.report;
END;
/
```

</details>

## 3. Мёртвые переменные

Найдите объявленные и неиспользуемые.

<details><summary>Подсказка</summary>

PL/Scope.

</details>

<details><summary>Решение</summary>

```sql
ALTER SESSION SET plscope_settings = 'IDENTIFIERS:ALL, STATEMENTS:ALL';
CREATE OR REPLACE PROCEDURE add_order(p_id NUMBER, p_total NUMBER) IS
  v_unused NUMBER;
BEGIN
  INSERT INTO orders_t VALUES (p_id, p_total - discount(p_total));
END;
/
SELECT d.name, d.line
FROM user_identifiers d
WHERE d.object_name = 'ADD_ORDER' AND d.type = 'VARIABLE' AND d.usage = 'DECLARATION'
  AND NOT EXISTS (SELECT 1 FROM user_identifiers u
                  WHERE u.signature = d.signature AND u.usage IN ('REFERENCE', 'ASSIGNMENT'));
SELECT type, line, full_text FROM user_statements WHERE object_name = 'ADD_ORDER';
```

</details>
