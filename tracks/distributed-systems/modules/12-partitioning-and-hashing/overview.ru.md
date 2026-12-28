---
title: "Секционирование и хеширование"
lang: ru
track: distributed-systems
kind: module
doc: overview
slug: 12-partitioning-and-hashing
part: 3
levels: [1, 2, 3, 4]
tags: [partitioning, sharding, consistent-hashing, rendezvous-hashing, virtual-nodes, rebalancing, hot-key, range-partitioning]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Секционирование и хеширование

🌐 **Русский** · [English](overview.en.md)

## Коротко

Секционирование делит данные между узлами, чтобы масштабировать объём и запись. Способ назначения ключа решает, сколько данных переедет при изменении кластера: при переходе с 4 на 5 узлов `hash mod N` перемещает 80.3% ключей, consistent hashing — 22.0%, rendezvous — 20.6%. Виртуальные узлы выравнивают нагрузку (max/avg 1.02 при 1000), но горячий ключ не лечится ни одним из этих способов.

## Ключевые идеи

- Секция — часть данных; у каждого ключа есть ровно одна секция-владелец.
- `hash mod N` перемещает большинство ключей при изменении N.
- Consistent hashing и rendezvous перемещают только долю нового узла.
- Виртуальные узлы выравнивают нагрузку.
- Диапазоны дают эффективные range-запросы, но создают горячий край.
- Горячий ключ требует отдельного решения: разбить, кешировать, перенаправить чтения.

## Минимальный пример

Переход с 4 на 5 узлов, 10 000 ключей:

| Схема | Переезжает ключей |
|---|---|
| `hash mod N` | 80.3% |
| rendezvous | 20.6% |


## Когда применять, а когда нет

- ✅ Данные или запись не помещаются на один узел.
- ✅ Распределённые кеши и хранилища с меняющимся составом.
- ❌ Пока хватает одного узла с репликами: секционирование усложняет транзакции и запросы.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | mod N, consistent hashing, vnodes, rendezvous |
| [2. Продвинутая](advanced.ru.md) | горячие ключи, диапазоны, перебалансировка, индексы |
| [3. Экспертная](expert.ru.md) | устройство, сравнение схем, подвохи, вопросы |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- [Основы репликации](../05-replication-basics/overview.ru.md)
- [Следующий модуль: системы без лидера](../13-dynamo-and-leaderless/overview.ru.md)
- [System design: репликация и секционирование](../../../system-design/modules/06-replication-and-partitioning/overview.ru.md)
- [Устройство баз данных: секционирование и шардирование](../../../databases-internals/modules/12-partitioning-and-sharding/overview.ru.md)
- [Redis: кластер](../../../redis/modules/10-cluster/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
