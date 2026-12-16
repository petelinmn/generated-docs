---
title: "Системы без лидера: базовая теория"
lang: ru
track: distributed-systems
kind: module
doc: basics
slug: 13-dynamo-and-leaderless
part: 3
tags: [leaderless, dynamo, quorum, sloppy-quorum, hinted-handoff, read-repair, anti-entropy, merkle-tree, tombstone]
versions: "Python 3.14"
status: draft
updated: 2026-12-16
---

# Системы без лидера: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Основы репликации](../05-replication-basics/basics.ru.md), [Секционирование и хеширование](../12-partitioning-and-hashing/basics.ru.md) · **Время:** ~3 ч

**Репликация без лидера** (leaderless replication) не выбирает главную реплику: запись идёт на `N` узлов и считается успешной после `W` подтверждений, чтение опрашивает `R`. Нет переключения лидера — нет простоя при его отказе, но конфликты и расхождения приходится лечить самим. Название «стиль Dynamo» — по статье Amazon; сервис DynamoDB устроен иначе. Вывод скопирован из запуска на Python 3.14. Блоки кода выполняются по порядку в одном файле: следующий использует определения предыдущих.

## Sloppy quorum и подсказки

У ключа есть список «своих» узлов (preference list), здесь `A`, `B`, `C`. **Строгий кворум** принимает запись только на них. **Sloppy quorum** вместо недоступного узла пишет на запасной и оставляет ему **подсказку** (hint): для кого эта запись.

```python
import hashlib

class Node:
    def __init__(self, name):
        self.name, self.up, self.data, self.hints = name, True, {}, []
    def store(self, key, ver, value):
        if ver > self.data.get(key, (0, None))[0]:
            self.data[key] = (ver, value)

nodes = {n: Node(n) for n in "ABCDE"}
HOME = ["A", "B", "C"]                      # preference list of the key, N = 3

def write(key, ver, value, w=2, sloppy=False):
    acks, spare = 0, [n for n in "DE" if nodes[n].up]
    for name in HOME:
        if nodes[name].up:
            nodes[name].store(key, ver, value); acks += 1
        elif sloppy and spare:
            s = nodes[spare.pop(0)]
            s.hints.append((name, key, ver, value)); acks += 1     # keeps the write for the absent owner
    return acks >= w

def read(key, names, r=2):
    seen = [nodes[n].data.get(key, (0, None)) for n in names if nodes[n].up][:r]
    return max(seen, key=lambda x: x[0]) if len(seen) == r else "unavailable"

nodes["B"].up = nodes["C"].up = False
print("strict quorum write:", write("k", 1, "v1"))
print("sloppy quorum write:", write("k", 2, "v2", sloppy=True))
print("hints:", {n: [h[0] for h in nodes[n].hints] for n in "DE"})
nodes["B"].up = nodes["C"].up = True
nodes["A"].up = False
print("read from the home nodes before handoff:", read("k", ["B", "C"]))
```

```text
strict quorum write: False
sloppy quorum write: True
hints: {'D': ['B'], 'E': ['C']}
read from the home nodes before handoff: (0, None)
```

Запись принята, но чтение с домашних узлов не видит ничего: подтверждения `W=2` получены от узлов, не входящих в список. Условие `W + R > N` здесь ничего не гарантирует.

## Hinted handoff

Когда владельцы вернулись, запасные узлы отдают им записи.

```python
def handoff():
    moved = 0
    for n in nodes.values():
        keep = []
        for owner, key, ver, value in n.hints:
            if nodes[owner].up:
                nodes[owner].store(key, ver, value); moved += 1
            else:
                keep.append((owner, key, ver, value))
        n.hints = keep
    return moved

print("hints delivered:", handoff())
print("read from the home nodes after handoff:", read("k", ["B", "C"]))
nodes["A"].up = True
```

```text
hints delivered: 2
read from the home nodes after handoff: (2, 'v2')
```

Подсказки — оптимизация, а не гарантия: если запасной узел потеряет диск до передачи, запись может остаться в меньшинстве копий или пропасть.

## Read repair

Читая из нескольких реплик, координатор замечает отставших и дописывает им новую версию.

```python
def read_repair(key, names):
    replies = {n: nodes[n].data.get(key, (0, None)) for n in names}
    newest = max(replies.values(), key=lambda x: x[0])
    stale = [n for n, v in replies.items() if v[0] < newest[0]]
    for n in stale:
        nodes[n].store(key, *newest)
    return newest, stale

nodes["C"].up = False
write("k", 3, "v3")
nodes["C"].up = True
print(read_repair("k", ["B", "C"]))
print(read_repair("k", ["B", "C"]))
```

```text
((3, 'v3'), ['C'])
((3, 'v3'), [])
```

Первое чтение нашло отставшую реплику `C` и починило её, второе расхождений уже не увидело.

## Что запомнить

- `W + R > N` даёт пересечение кворумов, но не линеаризуемость.
- Sloppy quorum пишет на запасные узлы ради доступности и ломает пересечение.
- Hinted handoff возвращает записи владельцам.
- Read repair чинит то, что читают; anti-entropy — всё остальное.
- Деревья Меркла находят расхождения, сравнивая малую часть хешей.
- Удаление — это запись надгробия.

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- DeCandia et al. Dynamo: Amazon's Highly Available Key-value Store, SOSP 2007
- Merkle. A Digital Signature Based on a Conventional Encryption Function, CRYPTO 1987
- Apache Cassandra documentation: Dynamo architecture (cassandra.apache.org/doc/latest/cassandra/architecture/dynamo.html)
- Kleppmann. Designing Data-Intensive Applications, глава 5 / chapter 5
