---
title: "Распределённые транзакции: продвинутая теория"
lang: ru
track: distributed-systems
kind: module
doc: advanced
slug: 10-distributed-transactions
part: 2
tags: [distributed-transactions, two-phase-commit, three-phase-commit, saga, outbox, idempotency, blocking, compensation, atomic-commit]
versions: "Python 3.14"
status: draft
updated: 2026-12-15
---

# Распределённые транзакции: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## 3PC и почему он не спасает

**Трёхфазная фиксация** добавляет фазу «предфиксации» (pre-commit), чтобы участники при падении координатора могли решить сами: если кто-то видел pre-commit — фиксировать, иначе — откатывать.

```python
def termination_3pc(states):
    """3PC recovery by a group of participants that cannot reach the coordinator."""
    if "precommitted" in states: return "commit"
    return "abort"                                                          # nobody saw a pre-commit, so nobody could have committed

# the coordinator sent pre-commit to P0 only, then the network split {P0} | {P1, P2}
left, right = termination_3pc(["precommitted"]), termination_3pc(["uncertain", "uncertain"])
print("group {P0}:", left)
print("group {P1, P2}:", right)
print("split-brain:", left != right)
# without a partition (a real crash) every group sees the same or consistent states
print("crash only, everyone sees all states:", termination_3pc(["precommitted", "uncertain", "uncertain"]))
```

```text
group {P0}: commit
group {P1, P2}: abort
split-brain: True
crash only, everyone sees all states: commit
```

При чистом падении правило работает. Но при **разделении сети**, когда pre-commit получил только P0, группа `{P0}` фиксирует, а группа `{P1, P2}` откатывает: **рассогласование**. 3PC не блокируется ценой потери безопасности при разделениях, поэтому на практике почти не применяется. Настоящее решение — **консенсус для решения о фиксации** (Paxos Commit, транзакции Spanner поверх Paxos/Raft; ⚠️ по литературе, [модуль 14](../14-spanner-and-newsql/overview.ru.md)): координатор перестаёт быть единой точкой отказа.

## Компенсации: что считать откатом

- Компенсация должна быть **идемпотентной** (её могут повторить) и **коммутирующей**, насколько возможно.
- Не всё компенсируемо: отправленное письмо не вернуть — такие шаги ставят **последними** («pivot» и после него повторяемые шаги) ⚠️ по литературе.
- Видимость промежуточных состояний требует **семантических блокировок** (флаг «в обработке») и учёта аномалий (грязное чтение между шагами).

## Оркестрация и хореография

| Подход | Как | Плюсы | Минусы |
|---|---|---|---|
| Оркестрация | центральный сервис ведёт сагу | видно всю логику, проще отлаживать | единая точка сложности |
| Хореография | сервисы реагируют на события друг друга | слабая связность | логика размазана, трудно понять сквозной процесс |

## Идемпотентность и дедупликация

Outbox даёт «хотя бы раз», поэтому у потребителя нужен ключ идемпотентности (в модели — `id` заказа) и **хранение обработанных ключей в той же транзакции**, что и эффект. Связь с повторами и таймаутами — [модуль 01](../01-fundamentals/advanced.ru.md) и [модуль 03](../03-communication/advanced.ru.md).

## Альтернатива outbox: захват изменений

Вместо опроса таблицы outbox ретранслятором можно читать журнал БД (change data capture, CDC) ⚠️ по литературе. Гарантия та же: «хотя бы раз», порядок в пределах ключа.

## Чек-лист

- Нужна ли межсервисная транзакция вообще? Часто границы сервисов выбраны неудачно.
- Если нужен 2PC — зачем и с каким таймаутом блокировок; кто восстанавливает «зависшие» подготовленные транзакции.
- Компенсации идемпотентны; необратимые шаги — в конце.
- Публикация событий через outbox, потребители идемпотентны.
- Сагу и outbox тестируют инъекцией сбоев между шагами ([модуль 16](../16-testing-distributed-systems/overview.ru.md)).

## Связанные материалы

- [Базовая теория](basics.ru.md), [экспертная](expert.ru.md).

## Источники

- Gray, Lamport. Consensus on Transaction Commit, TODS 2006
- Skeen. Nonblocking Commit Protocols, SIGMOD 1981
- Garcia-Molina, Salem. Sagas, SIGMOD 1987
- Richardson. Pattern: Transactional outbox, microservices.io
- Kleppmann. Designing Data-Intensive Applications, глава 9 / chapter 9
