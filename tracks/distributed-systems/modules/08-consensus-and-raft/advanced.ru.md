---
title: "Консенсус и Raft: продвинутая теория"
lang: ru
track: distributed-systems
kind: module
doc: advanced
slug: 08-consensus-and-raft
part: 2
tags: [consensus, raft, leader-election, log-replication, flp-impossibility, quorum, term, replicated-state-machine, split-vote]
versions: "Python 3.14"
status: draft
updated: 2026-12-15
---

# Консенсус и Raft: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Нет большинства — нет фиксации

Лидер может принять команду в журнал, но **зафиксировать** её может только при большинстве. Проверим: сначала падают два ведомых (остаются 3 из 5 — большинство), затем и остальные:

```python
# (Cluster, Node from above)
c = Cluster(5, seed=1)
c.run(60)
lead = c.leader().id
down = [i for i in c.ids if i != lead][:2]                      # two followers go down: 3 of 5 remain (a majority)
for i in down: c.nodes[i].up = False
c.submit("A"); c.run(15)
print("two followers down:   commit index on the leader =", c.nodes[lead].commit)
for i in c.ids:
    if i not in (lead,):
        if i not in down: c.nodes[i].up = False                  # now kill the others: only the leader remains
c.submit("B"); c.run(15)
print("only the leader left: commit index on the leader =", c.nodes[lead].commit, "(entry B is in its log:", len(c.nodes[lead].log) == 2, ")")
for i in c.ids: c.nodes[i].up = True                             # everybody comes back
c.run(60)
print("after recovery: leader", c.leader().id, "| commit indexes:", {n.id: n.commit for n in c.nodes.values()}, "| log lengths:", {n.id: len(n.log) for n in c.nodes.values()})
```

```text
two followers down:   commit index on the leader = 1
only the leader left: commit index on the leader = 1 (entry B is in its log: True )
after recovery: leader 2 | commit indexes: {0: 2, 1: 2, 2: 2, 3: 2, 4: 2} | log lengths: {0: 2, 1: 2, 2: 2, 3: 2, 4: 2}
```

При трёх живых узлах запись `A` зафиксирована (`commit = 1`). Когда остался только лидер, запись `B` легла в его журнал (длина журнала 2), но `commit` остался 1: **один узел — не большинство**. После возвращения узлов лидер реплицировал `B`, и у всех `commit = 2`, журналы совпали. Подтверждать клиенту можно только зафиксированные записи.

## Разрыв сети: лидер в меньшинстве

Самый поучительный сценарий: старый лидер оказался в меньшинстве и принимает записи, не зная, что большинство выбрало нового.

```python
# (Cluster, Node from above)
c = Cluster(5, seed=1)
c.run(60)
old = c.leader().id
others = [i for i in c.ids if i != old]
minority, majority = [old, others[0]], others[1:]               # the old leader is cut off together with one follower
c.partition(minority, majority)
c.submit("lost-write")                                          # the old leader accepts it but cannot reach a majority
c.run(80)
print("old leader", old, "commit =", c.nodes[old].commit, "| its log:", [e[1] for e in c.nodes[old].log])
new = max((n for n in c.nodes.values() if n.id in majority and n.role == "leader"), key=lambda n: n.term)
print("majority side elected node", new.id, "in term", new.term)
c.submit("kept-write")                                          # goes to the highest-term leader
c.run(30)
c.heal(); c.run(60)
print("after healing: leader node", c.leader().id, "term", c.leader().term, "| old leader role:", c.nodes[old].role)
for n in c.nodes.values():
    print(f"  node {n.id} commit={n.commit} log={[e[1] for e in n.log]}")
```

```text
old leader 2 commit = 0 | its log: ['lost-write']
majority side elected node 1 in term 2
after healing: leader node 1 term 2 | old leader role: follower
  node 0 commit=1 log=['kept-write']
  node 1 commit=1 log=['kept-write']
  node 2 commit=1 log=['kept-write']
  node 3 commit=1 log=['kept-write']
  node 4 commit=1 log=['kept-write']
```

- Старый лидер (узел 2) принял `lost-write`, но не смог зафиксировать её (`commit = 0`): до большинства не достучаться.
- Большинство выбрало нового лидера (узел 1) в **более высоком сроке** 2 и зафиксировало `kept-write`.
- После восстановления сети старый лидер увидел больший срок, **превратился в ведомого**, а его **незафиксированная запись `lost-write` была перезаписана**: у всех пяти узлов журнал `['kept-write']`.

Это допустимо, потому что `lost-write` **не была подтверждена клиенту** (не зафиксирована). Это главная гарантия Raft: **зафиксированные записи не пропадают**, незафиксированные могут быть отброшены.

## Почему безопасно

Raft поддерживает инварианты (⚠️ формулировки по статье Ongaro и Ousterhout):

| Свойство | Смысл |
|---|---|
| Election Safety | в одном сроке не более одного лидера |
| Leader Append-Only | лидер только дописывает свой журнал |
| Log Matching | если в двух журналах запись с одним индексом и сроком, то журналы совпадают до неё |
| Leader Completeness | лидер срока T содержит все записи, зафиксированные в сроках до T |
| State Machine Safety | на одном индексе никогда не применяются разные команды |

Ключевая деталь голосования в реализации: кандидат получает голос, **только если его журнал не менее актуален** (сравнивается срок последней записи, затем длина): `(lt, li) >= (my_lt, my_li)`. Поэтому узел с отставшим журналом лидером стать не может, и зафиксированные записи не теряются.

## Что не показано в модели

- **Сохранение на диск** `term`, `voted_for` и журнала до ответа (в модели узлы не перезагружаются с потерей памяти) — иначе узел мог бы проголосовать дважды за срок.
- **Правило фиксации**: лидер фиксирует только записи **своего срока** (так делает код: `log[n-1][0] == self.term`); записи прошлых сроков фиксируются косвенно. ⚠️ по статье (рисунок 8), не демонстрировалось.
- **Изменение состава кластера**, **снимки** (snapshot) журнала, сжатие, идемпотентность клиентов, чтение без потери линеаризуемости.

## Чек-лист

- Размер кластера нечётный: 3 (переживает 1 отказ), 5 (2 отказа).
- Подтверждайте клиенту только зафиксированные записи.
- Таймауты выборов выбирайте больше типичной задержки и со случайным разбросом.
- `term`, `voted_for` и журнал сохраняйте на диск (`fsync`, [модуль 15 «Устройство баз данных»](../../../databases-internals/modules/15-toy-database/basics.ru.md)) до ответа.
- Не размещайте большинство узлов в одной зоне отказа.
- Мониторьте смену лидера: частые выборы — признак проблем сети или перегрузки.

## Связанные материалы

- [Базовая теория](basics.ru.md), [экспертная](expert.ru.md).

## Источники

- Ongaro, Ousterhout. In Search of an Understandable Consensus Algorithm (Extended Version), USENIX ATC 2014 (raft.github.io/raft.pdf)
- Ongaro. Consensus: Bridging Theory and Practice (PhD thesis, Stanford 2014)
- Fischer, Lynch, Paterson. Impossibility of Distributed Consensus with One Faulty Process, JACM 1985
- Lamport. Paxos Made Simple, 2001
- Raft visualization and TLA+ specification (raft.github.io)
- Martin Kleppmann. Designing Data-Intensive Applications, chapter 9 (O'Reilly)
