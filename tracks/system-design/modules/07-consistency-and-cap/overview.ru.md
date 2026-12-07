---
title: "Согласованность и CAP"
lang: ru
track: system-design
kind: module
doc: overview
slug: 07-consistency-and-cap
part: 2
levels: [1, 2, 3, 4, 5, 6]
tags: [system-design, consistency, cap-theorem, isolation-levels, mvcc, write-skew, crdt]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-04
---

# Согласованность и CAP

🌐 **Русский** · [English](overview.en.md)

## Коротко

Когда данные читают и пишут одновременно и из нескольких копий, нужно решить, что именно видит каждый. Модели согласованности и уровни изоляции — это набор обещаний разной силы и цены.

## Ключевые идеи

- Согласованность копий и изоляция транзакций — разные вопросы.
- Во время сетевого разделения приходится выбирать: отказать или разойтись.
- Без разделения остаётся выбор между задержкой и согласованностью (PACELC).
- Snapshot isolation не равна serializable: возможен write skew.
- Оптимистичная конкурентность требует повторять транзакцию.
- Сессионные гарантии часто достаточны и дешевле строгих.
- CRDT сходятся без координации, но подходят не для всех правил.

## Минимальный пример

```csharp
public static bool HasQuorum(int reachable, int n) => reachable > n / 2;
```

## Когда применять, а когда нет

- ✅ Деньги, остатки, уникальность: нужны сильные гарантии.
- ✅ Выбор базы и уровня изоляции.
- ❌ Требовать строгую согласованность для счётчика просмотров.
- ❌ Полагаться на уровень изоляции, не проверив, что он значит в вашей СУБД.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | модели согласованности, CAP, аномалии |
| [2. Продвинутая теория](advanced.ru.md) | уровни изоляции, write skew, PACELC, сессионные гарантии |
| [3. Экспертная теория](expert.ru.md) | справочник, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| [5. Запускаемые примеры](code/Examples/) | MVCC, разделение сети, сессии |
| [6. Тесты](code/Tests/) | `dotnet test` в папке `code/` |

## Связанные материалы

- Пререквизиты: [репликация и партиционирование](../06-replication-and-partitioning/overview.ru.md)
- Дальше: [сообщения и события](../08-messaging-and-events/overview.ru.md)
- В других треках: [EF Core: конкурентность и транзакции](../../../csharp/modules/15-ef-core/overview.ru.md), [многопоточность в C#](../../../csharp/modules/18-concurrency/overview.ru.md)
- [Распределённые транзакции](../10-distributed-transactions/overview.ru.md)
- [Консенсус и координация](../12-consensus-and-coordination/overview.ru.md)
- [Event sourcing и CQRS](../13-event-sourcing-and-cqrs/overview.ru.md)
- [Несколько регионов и восстановление](../16-multi-region-and-dr/overview.ru.md)
- [Транзакции в PostgreSQL](../../../postgresql/modules/06-transactions/overview.ru.md)
- [Рецепт: бронирование билетов](../../recipes/ticket-booking/overview.ru.md)
- [Облака: базы данных](../../../cloud/modules/06-databases/overview.ru.md)
