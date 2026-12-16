---
title: "Объектные типы и конвейерные функции"
lang: ru
track: plsql
kind: module
doc: overview
slug: 13-object-types-and-pipelined
part: 3
levels: [1, 2, 3, 4]
tags: [plsql, object-type, pipelined-function, table-function, inheritance, no-data-needed]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Объектные типы и конвейерные функции

🌐 **Русский** · [English](overview.en.md)

## Коротко

Объектный тип соединяет атрибуты и методы и хранится в базе: его можно использовать в PL/SQL, в столбцах и в SQL. Коллекцию типа схемы можно читать как таблицу через `TABLE()`. Конвейерная (`PIPELINED`) функция отдаёт строки по одной через `PIPE ROW`, не накапливая весь результат.

## Ключевые идеи

- Тип — данные и методы
- Коллекция читается как таблица
- `PIPE ROW` не копит результат
- `NO_DATA_NEEDED` — не ошибка
- Есть одиночное наследование
- Типы трудно менять

## Минимальный пример

```sql
CREATE OR REPLACE TYPE money_t AS OBJECT (
  amount   NUMBER,
  currency VARCHAR2(3),
  MEMBER FUNCTION show RETURN VARCHAR2,
  MEMBER FUNCTION add_money(p money_t) RETURN money_t,
  MAP MEMBER FUNCTION sort_key RETURN NUMBER
);
/
CREATE OR REPLACE TYPE BODY money_t AS
  MEMBER FUNCTION show RETURN VARCHAR2 IS
  BEGIN
    RETURN amount || ' ' || currency;
  END;
  MEMBER FUNCTION add_money(p money_t) RETURN money_t IS
  BEGIN
    IF p.currency <> SELF.currency THEN
      RAISE_APPLICATION_ERROR(-20030, 'currencies differ');
    END IF;
    RETURN money_t(SELF.amount + p.amount, SELF.currency);
  END;
  MAP MEMBER FUNCTION sort_key RETURN NUMBER IS
  BEGIN
    RETURN amount;
  END;
END;
/
DECLARE
  v_total money_t := money_t(10, 'EUR');
BEGIN
  v_total := v_total.add_money(money_t(5, 'EUR'));
  DBMS_OUTPUT.PUT_LINE(v_total.show);
END;
/
```

```text
Type created.

Type body created.

15 EUR

PL/SQL procedure successfully completed.
```

## Когда это нужно

- **Нужно:** построчное преобразование как источник для SQL, интерфейс из типов.
- **Не нужно:** когда достаточно запроса.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | объектный тип, `TABLE()` |
| [2. Продвинутая](advanced.ru.md) | конвейерные функции |
| [3. Экспертная](expert.ru.md) | наследование, зависимости, параллельность |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- [Предыдущий модуль: производительность](../12-performance/overview.ru.md)
- [Следующий модуль: планировщик и параллельная работа](../14-scheduler-and-concurrency/overview.ru.md)
- [Проектирование ПО](../../../software-design/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
