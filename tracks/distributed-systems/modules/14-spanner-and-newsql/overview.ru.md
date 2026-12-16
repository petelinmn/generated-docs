---
title: "Spanner и NewSQL"
lang: ru
track: distributed-systems
kind: module
doc: overview
slug: 14-spanner-and-newsql
part: 3
levels: [1, 2, 3, 4]
tags: [spanner, newsql, truetime, commit-wait, external-consistency, distributed-sql, snapshot-isolation, two-phase-commit]
versions: "Python 3.14"
status: draft
updated: 2026-12-16
---

# Spanner и NewSQL

🌐 **Русский** · [English](overview.en.md)

## Коротко

NewSQL (distributed SQL) соединяет SQL и транзакции с горизонтальным масштабированием: данные делят на диапазоны, каждый реплицируют консенсусом, между группами применяют 2PC. Spanner добавляет TrueTime — часы с известной погрешностью — и ожидание фиксации: в модели без ожидания порядок меток нарушался в тысячах пар из 10 000, с ожиданием — ни разу, ценой `2ε` задержки.

## Ключевые идеи

- Данные делятся на диапазоны, каждый — отдельная группа консенсуса.
- Транзакция внутри группы дешевле, чем между группами.
- 2PC поверх реплицированных участников не зависает из-за отказа одной машины.
- Метки времени с разных часов без поправки нарушают порядок.
- Commit wait: не сообщать о фиксации, пока метка гарантированно не в прошлом.
- MVCC даёт согласованные чтения снимка без блокировок.

## Минимальный пример

```python
print(commit(1000, +5), commit(1002, -4))
```

```text
1005 998
```

## Когда применять, а когда нет

- ✅ Нужны транзакции и SQL на объёме, не помещающемся в один сервер, или в нескольких регионах.
- ✅ Нужна автоматическая отказоустойчивость без ручного шардирования.
- ❌ Данные помещаются на один PostgreSQL с репликой: он проще и быстрее на запись.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | архитектура, метки времени, TrueTime и commit wait |
| [2. Продвинутая](advanced.ru.md) | чтение снимка, задержки, повтор транзакций, ключи |
| [3. Экспертная](expert.ru.md) | устройство, сравнение систем, подвохи, вопросы |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- [Время и порядок событий](../02-time-and-ordering/overview.ru.md)
- [Модели согласованности](../06-consistency-models/overview.ru.md)
- [CAP и PACELC](../07-cap-and-pacelc/overview.ru.md)
- [Paxos и родственные](../09-paxos-and-relatives/overview.ru.md)
- [Распределённые транзакции](../10-distributed-transactions/overview.ru.md)
- [Следующий модуль: византийские сбои](../15-byzantine-faults/overview.ru.md)
- [Устройство баз данных: распределённые транзакции](../../../databases-internals/modules/13-distributed-transactions/overview.ru.md)
- [Устройство баз данных: MVCC](../../../databases-internals/modules/07-mvcc/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
