---
title: "Динамический SQL"
lang: ru
track: plsql
kind: module
doc: overview
slug: 10-dynamic-sql
part: 2
levels: [1, 2, 3, 4]
tags: [plsql, dynamic-sql, execute-immediate, dbms-sql, sql-injection, bind-variable, code-review]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Динамический SQL

🌐 **Русский** · [English](overview.en.md)

## Коротко

Динамический SQL — оператор, текст которого собирается во время выполнения: `EXECUTE IMMEDIATE`, `OPEN … FOR` со строкой и пакет `DBMS_SQL`. Он нужен для DDL и переменных имён таблиц. Значения передают только переменными связывания: склейка строк открывает SQL-инъекцию. Имена проверяют `DBMS_ASSERT` и белым списком.

## Ключевые идеи

- Значения только через связывание
- Имена — белый список
- `DBMS_ASSERT` не заменяет проверку прав
- Статический SQL предпочтительнее
- DDL фиксирует транзакцию
- Литералы плодят курсоры

## Минимальный пример

```sql
CREATE TABLE users_t (id NUMBER PRIMARY KEY, login VARCHAR2(30), secret VARCHAR2(30));
INSERT INTO users_t VALUES (1, 'ann', 'alpha');
INSERT INTO users_t VALUES (2, 'bob', 'bravo');
COMMIT;
```

```sql
CREATE OR REPLACE PROCEDURE find_user(p_login VARCHAR2) IS
  v_cur SYS_REFCURSOR;
  v_row users_t%ROWTYPE;
BEGIN
  OPEN v_cur FOR 'SELECT * FROM users_t WHERE login = ''' || p_login || '''';
  LOOP
    FETCH v_cur INTO v_row;
    EXIT WHEN v_cur%NOTFOUND;
    DBMS_OUTPUT.PUT_LINE(v_row.login || ' / ' || v_row.secret);
  END LOOP;
  CLOSE v_cur;
END;
/
EXEC find_user('ann')
PROMPT -- malicious input:
EXEC find_user('x'' OR ''1''=''1')
```

```text
Procedure created.

ann / alpha

PL/SQL procedure successfully completed.

-- malicious input:
ann / alpha
bob / bravo

PL/SQL procedure successfully completed.
```

## Когда это нужно

- **Нужно:** DDL, универсальные утилиты, переменная структура запроса.
- **Не нужно:** когда отличаются только значения.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | `EXECUTE IMMEDIATE`, инъекция и связывание |
| [2. Продвинутая](advanced.ru.md) | имена, `DBMS_ASSERT`, позиции и `NULL` |
| [3. Экспертная](expert.ru.md) | разбор, `DBMS_SQL`, права |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- [Предыдущий модуль: триггеры](../09-triggers/overview.ru.md)
- [Следующий модуль: транзакции](../11-transactions-in-plsql/overview.ru.md)
- [Oracle: курсоры и Shared Pool](../../../oracle/modules/07-cursors-and-shared-pool/overview.ru.md)
- [Безопасность приложений](../../../application-security/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
