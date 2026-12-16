---
title: "Тестирование и code review: базовая теория"
lang: ru
track: plsql
kind: module
doc: basics
slug: 15-testing-and-code-review
part: 3
tags: [plsql, unit-testing, code-review, plscope, conditional-compilation, dependency, utplsql]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Тестирование и code review: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Пакеты](../06-packages/basics.ru.md), [Исключения](../04-exceptions/basics.ru.md) · **Время:** ~3 ч

Модуль о тестах и проверке кода. utPLSQL не устанавливается: для примеров написан маленький пакет `assert_pkg`. Вывод скопирован из запуска в SQL\*Plus на Oracle AI Database 26ai Free 23.26 (`SET SERVEROUTPUT ON`) в отдельной пустой схеме. Блоки выполняются по порядку в одной сессии: следующий использует объекты предыдущих.

## Проверяемый код

```sql
CREATE OR REPLACE FUNCTION discount(p_total NUMBER) RETURN NUMBER IS
BEGIN
  IF p_total < 0 THEN
    RAISE_APPLICATION_ERROR(-20050, 'negative total');
  ELSIF p_total > 100 THEN
    RETURN p_total * 0.1;
  END IF;
  RETURN 0;
END;
/
```

```text
Function created.
```

## Пакет проверок

```sql
CREATE OR REPLACE PACKAGE assert_pkg IS
  PROCEDURE equals(p_name VARCHAR2, p_expected NUMBER, p_actual NUMBER);
  PROCEDURE report;
END;
/
CREATE OR REPLACE PACKAGE BODY assert_pkg IS
  g_run    PLS_INTEGER := 0;
  g_failed PLS_INTEGER := 0;

  PROCEDURE equals(p_name VARCHAR2, p_expected NUMBER, p_actual NUMBER) IS
  BEGIN
    g_run := g_run + 1;
    IF p_expected = p_actual OR (p_expected IS NULL AND p_actual IS NULL) THEN
      DBMS_OUTPUT.PUT_LINE('ok   ' || p_name);
    ELSE
      g_failed := g_failed + 1;
      DBMS_OUTPUT.PUT_LINE('FAIL ' || p_name || ': expected ' || NVL(TO_CHAR(p_expected), 'NULL') || ', got ' || NVL(TO_CHAR(p_actual), 'NULL'));
    END IF;
  END;

  PROCEDURE report IS
  BEGIN
    DBMS_OUTPUT.PUT_LINE(g_run || ' tests, ' || g_failed || ' failed');
    g_run := 0;
    g_failed := 0;
  END;
END;
/
```

```text
Package created.

Package body created.
```

## Тесты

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

```text
Package created.

Package body created.

ok   small total
ok   boundary 100
ok   large total
FAIL unknown total: expected NULL, got 0
ok   negative total raises
5 tests, 1 failed

PL/SQL procedure successfully completed.
```

Тест нашёл дефект: для неизвестной суммы функция вернула 0, будто скидки нет, вместо `NULL` или ошибки. Проверяют границы (100), `NULL` и ошибки, а не только обычный случай.

## Что запомнить

- Тесты живут в базе
- Проверяйте границы и `NULL`
- Откатывайте изменения
- Код без `COMMIT` тестируется
- Инструменты базы помогают ревью
- Следите за `INVALID`

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [PL/SQL Language Reference: PL/Scope and Conditional Compilation](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/plsql-language-fundamentals.html)
- [Database Development Guide: PL/Scope](https://docs.oracle.com/en/database/oracle/oracle-database/26/adfns/plscope.html)
- [utPLSQL](https://www.utplsql.org/utPLSQL/latest/)
