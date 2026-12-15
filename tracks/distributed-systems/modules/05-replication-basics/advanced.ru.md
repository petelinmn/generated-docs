---
title: "Основы репликации: продвинутая теория"
lang: ru
track: distributed-systems
kind: module
doc: advanced
slug: 05-replication-basics
part: 1
tags: [replication, primary-backup, chain-replication, quorum, split-brain, fencing-token, state-machine-replication, read-quorum, write-quorum]
versions: "Python 3.14"
status: draft
updated: 2026-12-15
---

# Основы репликации: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Цепочечная репликация

В **цепочечной репликации** (chain replication) реплики выстроены в цепь: запись входит в **голову** (head), проходит по цепи и подтверждается **хвостом** (tail); читают с хвоста. Хвост видит только записи, принятые всеми, поэтому чтение с него **сильно согласовано**; нагрузка записи распределена по цепи, а ведущий не рассылает данные всем.

```python
class ChainNode:
    def __init__(self, name): self.name, self.log = name, []

class Chain:
    """Chain replication: writes enter at the head and flow to the tail; the tail acknowledges; reads go to the tail."""
    def __init__(self, names): self.nodes = [ChainNode(n) for n in names]

    def write(self, value):
        for node in self.nodes:                                    # head -> ... -> tail
            node.log.append(value)
        return "ack from " + self.nodes[-1].name

    def read(self):
        return self.nodes[-1].log[-1] if self.nodes[-1].log else None

    def fail(self, name):
        i = [n.name for n in self.nodes].index(name)
        removed = self.nodes.pop(i)                                # the chain is re-linked around the failed node
        return removed.name
```

```python
# (Chain from above)
c = Chain(["head", "mid", "tail"])
print(c.write("a"), "|", c.write("b"), "| read:", c.read())
print("failed:", c.fail("mid"), "| chain is now", [n.name for n in c.nodes], "| read:", c.read())
print(c.write("c"), "| read:", c.read())
c.fail("tail")
print("tail failed; new tail =", c.nodes[-1].name, "| read:", c.read(), "| log:", c.nodes[-1].log)
```

```text
ack from tail | ack from tail | read: b
failed: mid | chain is now ['head', 'tail'] | read: b
ack from tail | read: c
tail failed; new tail = head | read: c | log: ['a', 'b', 'c']
```

После отказа среднего узла цепь замкнулась вокруг него (`head → tail`), записи `a`, `b` не потеряны, чтение вернуло `b`. После отказа хвоста новым хвостом стал голова, у которого полный журнал `['a', 'b', 'c']`. Модель упрощена: в настоящей цепочке запись находится «в полёте» между узлами, и при отказе звена соседи досылают недостающее; координатор (отдельная служба) решает, кто в цепи. ⚠️ по литературе (van Renesse, Schneider, 2004).

## Расщепление мозга и токены ограждения

Если [детектор](../04-failure-detection/basics.ru.md) ошибся или узел «заснул» (пауза), могут появиться **два ведущих**, оба принимающие записи: **расщепление мозга** (split brain). Защита — **эпоха** (epoch, term, fencing token): каждый новый ведущий получает большее число, а хранилище отвергает записи со старой эпохой.

```python
class Storage:
    """A storage that remembers the highest epoch (fencing token) it has seen and rejects writes from older epochs."""
    def __init__(self, fencing): self.data, self.max_epoch, self.fencing = [], 0, fencing
    def write(self, epoch, value):
        if self.fencing and epoch < self.max_epoch:
            return "REJECTED (stale epoch %d < %d)" % (epoch, self.max_epoch)
        self.max_epoch = max(self.max_epoch, epoch)
        self.data.append((epoch, value))
        return "ok"
```

```python
# (Storage from above)
for fencing in (False, True):
    s = Storage(fencing)
    print("fencing" if fencing else "no fencing", "->",
          s.write(1, "old primary, before its pause"),
          "|", s.write(2, "new primary elected"),
          "|", s.write(1, "old primary wakes up, still thinks it leads"))
    print("   stored:", s.data)
```

```text
no fencing -> ok | ok | ok
   stored: [(1, 'old primary, before its pause'), (2, 'new primary elected'), (1, 'old primary wakes up, still thinks it leads')]
fencing -> ok | ok | REJECTED (stale epoch 1 < 2)
   stored: [(1, 'old primary, before its pause'), (2, 'new primary elected')]
```

Без ограждения запись «проснувшегося» старого ведущего **принята** и смешалась с данными нового. С ограждением она отклонена: `REJECTED (stale epoch 1 < 2)`. Эпоха — основа выбора лидера в [Raft](../08-consensus-and-raft/overview.ru.md) (там она называется term).

## Сравнение схем

| Схема | Чтение | Запись | Отказ | Согласованность |
|---|---|---|---|---|
| primary-backup (синхр.) | ведущий или ведомые | через ведущего | переизбрание ведущего | сильная при чтении с ведущего |
| primary-backup (асинхр.) | возможно устаревшее | через ведущего | возможна потеря записей | итоговая |
| цепочка | с хвоста | через голову | перестройка цепи | сильная |
| кворум W/R | R реплик | W реплик | до `N − max(W,R)` отказов | сильная при `W + R > N` (с оговорками) |

## Репликация конечного автомата

Общая идея: реплики — детерминированные **конечные автоматы** (state machine), которым подаётся **одинаковая последовательность команд**; тогда их состояния совпадают. Задача сводится к согласованию **порядка команд** — это консенсус ([модуль 08](../08-consensus-and-raft/overview.ru.md)). Это тот же принцип, что у Calvin и [WAL-репликации](../../../databases-internals/modules/11-replication/advanced.ru.md).

## Чек-лист

- Решите, что важнее: не потерять запись (синхронно) или задержка (асинхронно).
- Для кворумов `W + R > N` и `W`, `R` выбираются под отказоустойчивость; нечётное `N`.
- Любой ведущий защищён эпохой: хранилище отвергает старые эпохи.
- Не читайте «свою» запись с асинхронной реплики без гарантий (read-your-writes).
- Мониторьте отставание реплик и размер очереди пересылки.

## Связанные материалы

- [Базовая теория](basics.ru.md), [экспертная](expert.ru.md).

## Источники

- van Renesse, Schneider. Chain Replication for Supporting High Throughput and Availability, OSDI 2004
- Gifford. Weighted Voting for Replicated Data, SOSP 1979
- Schneider. Implementing Fault-Tolerant Services Using the State Machine Approach, ACM Computing Surveys 1990
- DeCandia et al. Dynamo: Amazon's Highly Available Key-value Store, SOSP 2007
- Martin Kleppmann. Designing Data-Intensive Applications, chapters 5 and 8 (O'Reilly)
- Python: itertools.combinations
