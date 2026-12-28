---
title: "Системы без лидера: продвинутая теория"
lang: ru
track: distributed-systems
kind: module
doc: advanced
slug: 13-dynamo-and-leaderless
part: 3
tags: [leaderless, dynamo, quorum, sloppy-quorum, hinted-handoff, read-repair, anti-entropy, merkle-tree, tombstone]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Системы без лидера: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Anti-entropy и деревья Меркла

Ключи, которые никто не читает, read repair не починит. Фоновый процесс сравнивает реплики; чтобы не пересылать все данные, сравнивают **деревья Меркла**: лист — хеш записи, узел — хеш потомков. Если корни равны, реплики совпадают; иначе спускаются только в различающиеся ветви.

```mermaid
flowchart TD
    R["корень ≠"] --> L["ветвь k1–k4 ="]
    R --> P["ветвь k5–k8 ≠"]
    P --> P1["k5–k6 ="]
    P --> P2["k7–k8 ≠"]
    P2 --> K7["k7 ≠"]
    P2 --> K8["k8 ="]
```

Сравниваются корень и по два хеша на каждом уровне, то есть `1 + 2·log₂(n)` при одном расхождении:

| Ключей | Хешей сравнено при одном расхождении |
|---|---|
| 8 | 7 |
| 1024 | 21 |
| 1 048 576 | 41 |


## Удаление и надгробия

Три сценария для ключа со значением `v` версии 1 на двух репликах:

```mermaid
sequenceDiagram
    participant A
    participant B
    participant C as C (долго отсутствовала, хранит v)
    A->>A: удаление: надгробие версии 2
    A->>B: сверка: надгробие новее v
    Note over A,B: обе помнят «удалено»
    Note over A,B: надгробие очищено сборкой мусора
    C->>A: сверка: есть ключ со значением v
    Note over A,C: v воскресло
```

| Способ удаления | После сверки |
|---|---|
| ключ просто стёрт на одной реплике | значение возвращается со второй |
| надгробие (tombstone) | «удалено» побеждает: это более новая версия |
| надгробие уже собрано, возвращается старая реплика | значение воскресает |

Поэтому реплику, отсутствовавшую дольше срока хранения надгробий, не возвращают в строй, а пересоздают (в Cassandra срок задаёт `gc_grace_seconds` ⚠️).


## Конкурентные записи

Одно число версии — упрощение. Конкурентные записи разрешают одним из способов: [LWW по метке времени](../11-crdt/basics.ru.md) (теряет данные), [векторные часы](../02-time-and-ordering/basics.ru.md) с возвратом всех конкурентных версий (siblings) или [CRDT](../11-crdt/overview.ru.md).

## Настройка N, W, R

| N=3 | Свойство |
|---|---|
| W=3, R=1 | быстрое чтение; запись не переживает отказа реплики |
| W=2, R=2 | пересечение кворумов, переживает один отказ |
| W=1, R=1 | минимальная задержка, устаревшие чтения обычны |

## Связанные материалы

- [Базовая](basics.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- DeCandia et al. Dynamo: Amazon's Highly Available Key-value Store, SOSP 2007
- Merkle. A Digital Signature Based on a Conventional Encryption Function, CRYPTO 1987
- Apache Cassandra documentation: Dynamo architecture (cassandra.apache.org/doc/latest/cassandra/architecture/dynamo.html)
- Kleppmann. Designing Data-Intensive Applications, глава 5 / chapter 5
