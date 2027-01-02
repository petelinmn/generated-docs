---
title: "Планы запросов"
lang: ru
track: mongodb
kind: module
doc: overview
slug: 07-query-plans
part: 2
levels: [1, 2, 3, 4]
tags: [mongodb, explain, query-optimizer, profiler]
versions: "MongoDB 8.3"
status: draft
updated: 2027-01-02
---

# Планы запросов

🌐 **Русский** · [English](overview.en.md)

## Коротко

`explain` показывает, как сервер выполнит запрос. Главные признаки: стадии плана и соотношение **прочитанных ключей и документов к возвращённым**. Медленные операции ловят профилировщиком и логом.

## Ключевые идеи

- Смотрите соотношения
- Составной лучше двух
- Префикс regex
- Профилируйте кратко
- Проверяйте на реальных объёмах

## Минимальный пример

```javascript
const e = db.orders.find({ user: 5, city: "c5" }).explain("executionStats");
print(stages(e.queryPlanner.winningPlan));
print("rejected:", e.queryPlanner.rejectedPlans.length);
const s = e.executionStats;
printjson({ returned: s.nReturned, keys: s.totalKeysExamined, docs: s.totalDocsExamined })
```

```text
FETCH <- IXSCAN(user_1_city_1)
rejected: 2
{
  returned: 10,
  keys: 10,
  docs: 10
}
```

## Когда это нужно

- **Нужно:** медленный запрос или новый индекс.
- **Не нужно:** тюнинг без измерений.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | explain и составной индекс |
| [2. Продвинутая](advanced.ru.md) | regex, профилировщик, статистика |
| [3. Экспертная](expert.ru.md) | выбор плана и кэш |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| [Практикум](practice.ru.md) | все команды подряд: от пустого терминала до очистки |

## Связанные материалы

- [Aggregation pipeline](../06-aggregation/overview.ru.md)
- [Следующий модуль: транзакции](../08-transactions-and-consistency/overview.ru.md)
- [PostgreSQL: EXPLAIN](../../../postgresql/overview.ru.md)
- [Observability](../../../observability/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
