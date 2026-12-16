---
title: "Исключения"
lang: ru
track: plsql
kind: module
doc: overview
slug: 04-exceptions
part: 1
levels: [1, 2, 3, 4]
tags: [plsql, exception, raise-application-error, autonomous-transaction, error-handling, code-review]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Исключения

🌐 **Русский** · [English](overview.en.md)

## Коротко

Ошибка в PL/SQL — исключение: выполнение блока прерывается и управление переходит в секцию `EXCEPTION`, а если там нет подходящей ветки — в вызывающий блок. Есть предопределённые исключения, свои и именованные коды Oracle (`PRAGMA EXCEPTION_INIT`). Приложению ошибку сообщают через `RAISE_APPLICATION_ERROR`; обработчик без `RAISE` — главный источник скрытых дефектов.

## Ключевые идеи

- Исключение прерывает блок и поднимается выше
- Коды приложения: −20999…−20000
- Ловите конкретные исключения
- `OTHERS` обязан пробрасывать
- Журнал — автономной транзакцией
- Пойманная ошибка не откатывает прошлые операторы

## Минимальный пример

```sql
CREATE TABLE acc (id NUMBER PRIMARY KEY, balance NUMBER(10,2) NOT NULL CHECK (balance >= 0));
INSERT INTO acc VALUES (1, 100);
INSERT INTO acc VALUES (2, 50);
COMMIT;
```

```sql
DECLARE
  v_balance acc.balance%TYPE;
BEGIN
  SELECT balance INTO v_balance FROM acc WHERE id = 99;
EXCEPTION
  WHEN NO_DATA_FOUND THEN DBMS_OUTPUT.PUT_LINE('no account');
  WHEN TOO_MANY_ROWS THEN DBMS_OUTPUT.PUT_LINE('duplicate account');
END;
/
```

```text
no account

PL/SQL procedure successfully completed.
```

## Когда это нужно

- **Нужно:** любому серверному коду.
- **Не нужно:** обработчик ради обработчика — необработанное исключение безопаснее проглоченного.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | предопределённые и свои, распространение |
| [2. Продвинутая](advanced.ru.md) | секция объявлений, backtrace, журнал, пакетная обработка |
| [3. Экспертная](expert.ru.md) | стек ошибок, область видимости, ревью |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- [Предыдущий модуль: курсоры](../03-cursors/overview.ru.md)
- [Следующий модуль: процедуры и функции](../05-procedures-and-functions/overview.ru.md)
- [Транзакции в PL/SQL](../11-transactions-in-plsql/overview.ru.md)
- [Oracle: транзакции и undo](../../../oracle/modules/03-transactions-and-undo/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
