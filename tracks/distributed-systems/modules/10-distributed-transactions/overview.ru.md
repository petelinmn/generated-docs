---
title: "Распределённые транзакции"
lang: ru
track: distributed-systems
kind: module
doc: overview
slug: 10-distributed-transactions
part: 2
levels: [1, 2, 3, 4]
tags: [distributed-transactions, two-phase-commit, three-phase-commit, saga, outbox, idempotency, blocking, compensation, atomic-commit]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Распределённые транзакции

🌐 **Русский** · [English](overview.en.md)

## Коротко

2PC даёт атомарную фиксацию, но блокируется при падении координатора (пример: три участника застряли в prepared); 3PC при разделении сети расходится (commit против abort). Сага заменяет блокировки компенсациями в обратном порядке, но без изоляции. Outbox + идемпотентный потребитель: 19 дубликатов на шине, 0 потерь, 200 из 200 обработано.

## Ключевые идеи

- Атомарная фиксация: либо все применили, либо никто.
- 2PC: голосование и решение; голос «да» — обещание.
- Падение координатора оставляет участников в prepared — блокировка.
- 3PC не блокируется, но при разделении сети теряет согласие.
- Сага: локальные транзакции и компенсации в обратном порядке; изоляции нет.
- Outbox: событие в той же транзакции, доставка «хотя бы раз».
- Потребитель идемпотентен: дедупликация по ключу.

## Минимальный пример

Один голос «нет» откатывает всех:

```mermaid
sequenceDiagram
    participant C as Координатор
    participant P0
    participant P1
    participant P2
    C->>P0: prepare
    P0-->>C: да
    C->>P1: prepare
    P1-->>C: нет
    C->>P2: prepare
    P2-->>C: да
    C->>P0: abort
    C->>P2: abort
```


## Когда применять, а когда нет

- ✅ Когда нужно согласованное изменение в нескольких хранилищах или сервисах.
- ✅ Саги и outbox — для микросервисов без общей БД.
- ❌ Когда границу можно провести так, чтобы транзакция осталась локальной.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | 2PC, блокировка при падении координатора, сага, outbox |
| [2. Продвинутая](advanced.ru.md) | 3PC и разделение сети, компенсации, оркестрация и хореография, идемпотентность, CDC |
| [3. Экспертная](expert.ru.md) | Paxos Commit, ограничения саг, TCC, межсистемная доставка, код-ревью, вопросы с собеседований |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- [Предыдущий модуль: Paxos и родственные](../09-paxos-and-relatives/overview.ru.md)
- [Следующий модуль: CRDT](../11-crdt/overview.ru.md)
- [Консенсус и Raft](../08-consensus-and-raft/overview.ru.md)
- [Связь, повторы и идемпотентность](../03-communication/overview.ru.md)
- [Spanner и NewSQL](../14-spanner-and-newsql/overview.ru.md)
- [Распределённые транзакции в СУБД (PREPARE TRANSACTION, Calvin)](../../../databases-internals/modules/13-distributed-transactions/overview.ru.md)
- [Kafka](../../../kafka/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
