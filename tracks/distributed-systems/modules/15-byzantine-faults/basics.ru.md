---
title: "Византийские сбои: базовая теория"
lang: ru
track: distributed-systems
kind: module
doc: basics
slug: 15-byzantine-faults
part: 3
tags: [byzantine-faults, bft, pbft, quorum, consensus, blockchain, proof-of-work, message-authentication]
versions: "Python 3.14"
status: draft
updated: 2026-12-16
---

# Византийские сбои: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Консенсус и Raft](../08-consensus-and-raft/basics.ru.md), [Основы распределённых систем](../01-fundamentals/basics.ru.md) · **Время:** ~3 ч

Raft и Paxos предполагают, что узел либо следует протоколу, либо молчит. **Византийский сбой** (Byzantine fault) — это произвольное поведение: баг, повреждение памяти, взлом. **BFT** (Byzantine fault tolerance) — протоколы, остающиеся корректными, пока таких узлов не больше `f`. Вывод скопирован из запуска на Python 3.14. Блоки кода выполняются по порядку в одном файле: следующий использует определения предыдущих.

## Почему большинства мало

Три узла, узел `C` — предатель. Честные `A` и `B` хотят принять общее решение большинством.

```python
from collections import Counter

def majority(votes):
    value, n = Counter(votes).most_common(1)[0]
    return value if n > len(votes) // 2 else None

# 3 nodes, node C is a traitor: it tells A "attack" and tells B "retreat"
a_view = ["attack", "retreat", "attack"]     # own vote of A, vote of B, what C told A
b_view = ["attack", "retreat", "retreat"]    # vote of A, own vote of B, what C told B
print("A decides:", majority(a_view))
print("B decides:", majority(b_view))
```

```text
A decides: attack
B decides: retreat
```

`C` сказал каждому то, что склоняет его в свою сторону, и честные разошлись. Простое большинство из `2f+1` узлов, достаточное при падениях, здесь не работает.

## Почему 3f+1

Узел не может ждать ответа всех: `f` из них могут молчать. Значит, он действует по `n - f` ответам. Два таких набора должны пересекаться так, чтобы в пересечении был **честный** узел, который не подтвердит оба противоречивых решения.

```python
from itertools import combinations

def min_honest_overlap(n, f, q):
    """Worst case over all pairs of quorums of size q: honest nodes in the intersection."""
    return min(len(set(x) & set(y)) for x in combinations(range(n), q) for y in combinations(range(n), q)) - f

for n, f, q in ((3, 1, 2), (4, 1, 3), (6, 1, 4), (7, 2, 5)):
    print(f"n={n} f={f} q={q}: honest overlap >= {max(min_honest_overlap(n, f, q), 0)}, "
          f"progress with {f} silent: {n - f >= q}")
```

```text
n=3 f=1 q=2: honest overlap >= 0, progress with 1 silent: True
n=4 f=1 q=3: honest overlap >= 1, progress with 1 silent: True
n=6 f=1 q=4: honest overlap >= 1, progress with 1 silent: True
n=7 f=2 q=5: honest overlap >= 1, progress with 2 silent: True
```

При `n=3` честного пересечения нет. При `n=4` и кворуме 3 оно есть, и прогресс возможен при одном молчащем узле.

## Что запомнить

- Византийский узел может говорить разным узлам разное (equivocation).
- Для `f` таких узлов нужно не менее `3f+1`.
- Кворум `2f+1`: два кворума пересекаются минимум по одному честному.
- Подписи не дают подделать чужое сообщение, но не мешают лгать от своего имени.
- PBFT: pre-prepare, prepare, commit; смена лидера при его неисправности.
- Открытое членство требует защиты от Sybil-атаки: работа или доля.

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- Lamport, Shostak, Pease. The Byzantine Generals Problem, ACM TOPLAS 1982
- Castro, Liskov. Practical Byzantine Fault Tolerance, OSDI 1999
- Yin et al. HotStuff: BFT Consensus with Linearity and Responsiveness, PODC 2019
- Nakamoto. Bitcoin: A Peer-to-Peer Electronic Cash System, 2008
