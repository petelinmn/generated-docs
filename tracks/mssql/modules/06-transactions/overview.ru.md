---
title: "Транзакции и блокировки"
lang: ru
track: mssql
kind: module
doc: overview
slug: 06-transactions
part: 2
levels: [1, 2, 3, 4]
tags: [mssql,transaction,isolation-level,locking,deadlock,rcsi]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2027-01-02
---

# Транзакции и блокировки

🌐 **Русский** · [English](overview.en.md)

## Коротко

Транзакции дают атомарность, уровни изоляции и блокировки определяют, что видят и чего ждут параллельные сессии.

## Ключевые идеи

- Ошибка сама по себе не всегда откатывает транзакцию.
- По умолчанию `READ COMMITTED` на блокировках; RCSI читает версии.
- Вложенных транзакций по сути нет.
- Взаимные блокировки неизбежны — повторяйте.
- Транзакции должны быть короткими.

## Минимальный пример

```sql
SET XACT_ABORT ON;
BEGIN TRAN;
UPDATE acc SET bal = bal - 10 WHERE id = 1;
UPDATE acc SET bal = bal + 10 WHERE id = 2;
COMMIT;
```

## Когда применять, а когда нет

- ✅ Связанные изменения, которые должны выполниться вместе.
- ❌ Долгие операции с внешними вызовами внутри транзакции.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | атомарность, `XACT_ABORT`, блокировки |
| [2. Продвинутая теория](advanced.ru.md) | изоляция, RCSI, подсказки, deadlock |
| [3. Экспертная теория](expert.ru.md) | режимы блокировок, эскалация, подвохи |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5–6. Код и тесты | `/learn mssql 06 level 6` |
| [Практикум](practice.ru.md) | все команды подряд: от пустого терминала до очистки |

## Связанные материалы

- Пререквизиты: [моделирование](../03-data-modeling-ddl/overview.ru.md), [индексы](../05-indexes/overview.ru.md)
- Дальше: [программирование](../07-programmability/overview.ru.md)
- Аналог: [PostgreSQL: транзакции](../../../postgresql/modules/06-transactions/overview.ru.md)
