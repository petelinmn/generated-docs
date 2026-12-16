---
title: "Коллекции и записи"
lang: ru
track: plsql
kind: module
doc: overview
slug: 07-collections-and-records
part: 2
levels: [1, 2, 3, 4]
tags: [plsql, collection, associative-array, nested-table, varray, record, multiset]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Коллекции и записи

🌐 **Русский** · [English](overview.en.md)

## Коротко

Запись объединяет поля разных типов, коллекция — множество элементов одного типа. Коллекций три: ассоциативный массив (ключ → значение, только в PL/SQL), nested table (может быть типом схемы и участвовать в SQL) и `VARRAY` с фиксированным пределом. Индексы бывают разреженными, а обращение к отсутствующему элементу — ошибка.

## Ключевые идеи

- Запись — разные поля, коллекция — один тип
- Три вида коллекций
- Индексы могут быть с дырами
- Nested table и `VARRAY` требуют инициализации
- Схемный тип делает коллекцию доступной SQL
- Коллекции занимают PGA

## Минимальный пример

```sql
DECLARE
  TYPE t_stock IS TABLE OF PLS_INTEGER INDEX BY VARCHAR2(20);
  v_stock t_stock;
  v_key   VARCHAR2(20);
BEGIN
  v_stock('pear') := 3;
  v_stock('apple') := 10;
  v_stock('apple') := v_stock('apple') + 1;
  v_key := v_stock.FIRST;
  WHILE v_key IS NOT NULL LOOP
    DBMS_OUTPUT.PUT_LINE(v_key || '=' || v_stock(v_key));
    v_key := v_stock.NEXT(v_key);
  END LOOP;
  DBMS_OUTPUT.PUT_LINE('has plum: ' || CASE WHEN v_stock.EXISTS('plum') THEN 'yes' ELSE 'no' END);
END;
/
```

```text
apple=11
pear=3
has plum: no

PL/SQL procedure successfully completed.
```

## Когда это нужно

- **Нужно:** буферы строк, словари, передача списков.
- **Не нужно:** то, что можно выразить соединением в SQL.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | записи, ассоциативные массивы, nested table |
| [2. Продвинутая](advanced.ru.md) | `VARRAY`, ошибки, коллекции в SQL |
| [3. Экспертная](expert.ru.md) | множества, копирование, итераторы |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- [Предыдущий модуль: пакеты](../06-packages/overview.ru.md)
- [Следующий модуль: массовая обработка](../08-bulk-processing/overview.ru.md)
- [Объектные типы и pipelined-функции](../13-object-types-and-pipelined/overview.ru.md)
- [Oracle: таблицы и типы данных](../../../oracle/modules/02-tables-and-data-types/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
