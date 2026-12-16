---
title: "Процедуры и функции"
lang: ru
track: plsql
kind: module
doc: overview
slug: 05-procedures-and-functions
part: 1
levels: [1, 2, 3, 4]
tags: [plsql, procedure, function, parameter-modes, authid, deterministic]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Процедуры и функции

🌐 **Русский** · [English](overview.en.md)

## Коротко

Хранимая подпрограмма компилируется один раз и вызывается по имени. Процедура выполняет действие, функция возвращает значение и может участвовать в SQL. Параметры бывают `IN`, `OUT`, `IN OUT`, вызывать можно по позиции и по имени, а права исполнения определяет `AUTHID`.

## Ключевые идеи

- Функция возвращает значение, процедура действует
- `IN`, `OUT`, `IN OUT`
- Именованные аргументы читаемее
- Права по умолчанию — владельца
- Функция в SQL не меняет данные
- `DETERMINISTIC` — обещание

## Минимальный пример

```sql
CREATE TABLE emp (id NUMBER PRIMARY KEY, name VARCHAR2(20), salary NUMBER(8,2));
INSERT INTO emp VALUES (1, 'Ann', 100);
INSERT INTO emp VALUES (2, 'Bob', 90);
COMMIT;
```

```sql
CREATE OR REPLACE FUNCTION yearly(p_salary NUMBER) RETURN NUMBER DETERMINISTIC IS
BEGIN
  RETURN p_salary * 12;
END;
/
SELECT name, yearly(salary) AS per_year FROM emp ORDER BY id;
```

```text
Function created.

NAME                                 PER_YEAR
---------------------------------- ----------
Ann                                      1200
Bob                                      1080
```

## Когда это нужно

- **Нужно:** повторяющаяся серверная логика и API к данным.
- **Осторожно:** функции, вызываемые на каждую строку большого запроса.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | процедуры, функции, параметры |
| [2. Продвинутая](advanced.ru.md) | режимы, `RETURN`, вызов из SQL |
| [3. Экспертная](expert.ru.md) | `AUTHID`, `DETERMINISTIC`, локальные подпрограммы |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- [Предыдущий модуль: исключения](../04-exceptions/overview.ru.md)
- [Следующий модуль: пакеты](../06-packages/overview.ru.md)
- [PostgreSQL: функции (PL/pgSQL)](../../../postgresql/modules/07-views-functions/overview.ru.md)
- [Oracle: безопасность](../../../oracle/modules/14-security/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
