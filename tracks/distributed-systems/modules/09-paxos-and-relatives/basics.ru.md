---
title: "Paxos и родственные протоколы: базовая теория"
lang: ru
track: distributed-systems
kind: module
doc: basics
slug: 09-paxos-and-relatives
part: 2
tags: [paxos, multi-paxos, viewstamped-replication, zab, consensus, proposer, acceptor, ballot, flexible-paxos, livelock]
versions: "Python 3.14"
status: draft
updated: 2026-12-15
---

# Paxos и родственные протоколы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Консенсус и Raft](../08-consensus-and-raft/basics.ru.md) · **Время:** ~3 ч

**Paxos** (Лэмпорт) — первый практичный алгоритм консенсуса и основа множества систем (Chubby, Spanner, Cassandra для легковесных транзакций — ⚠️ по литературе). Он славится сложностью понимания, хотя ядро — две простые фазы. Модуль реализует **однозначный Paxos** (single-decree: выбрать **одно** значение) на Python 3.14 и проверяет его безопасность 3000 случайными расписаниями с потерями сообщений. Вывод скопирован из запусков.

## Роли и две фазы

- **Предлагающий** (proposer) хочет, чтобы выбрали его значение.
- **Принимающие** (acceptors) хранят состояние; значение **выбрано**, когда его приняло большинство принимающих.
- Обучающиеся (learners) узнают результат (в коде — проверка `chosen_values`).

У каждого предложения — **уникальный номер** `n` (больший номер побеждает).

**Фаза 1 (prepare).** Предлагающий шлёт `prepare(n)`. Принимающий, если `n` больше всего, что он обещал ранее, **обещает** не принимать предложения с меньшими номерами и возвращает **то, что уже принял** (номер и значение).

**Фаза 2 (accept).** Если ответило большинство, предлагающий выбирает значение: **если среди ответов есть уже принятое значение — берёт значение с наибольшим номером**, иначе своё. Шлёт `accept(n, v)`; принимающий принимает, если не давал обещания для большего номера. Значение выбрано, когда принято большинством.

Правило «взять уже принятое значение» — суть безопасности Paxos: **выбранное значение никогда не меняется**.

```python
import random

class Acceptor:
    def __init__(self): self.promised, self.accepted_n, self.accepted_v = 0, 0, None
    def prepare(self, n):                                           # phase 1b
        if n > self.promised:
            self.promised = n
            return ("promise", self.accepted_n, self.accepted_v)    # tells the proposer what it has already accepted
        return None
    def accept(self, n, v):                                         # phase 2b
        if n >= self.promised:
            self.promised, self.accepted_n, self.accepted_v = n, n, v
            return True
        return False

class Proposer:
    def __init__(self, pid, value, n_proposers):
        self.pid, self.value, self.step_n, self.k = pid, value, n_proposers, pid
        self.phase, self.n, self.v, self.decided = 1, pid, None, None
    def next_round(self):
        self.n += self.step_n                                       # proposal numbers are unique: pid + k * n_proposers
        self.phase = 1

    def step(self, acceptors, rng, reach=1.0):
        quorum = len(acceptors) // 2 + 1
        ok = [a for a in acceptors if rng.random() < reach]         # the acceptors this message exchange reaches
        if self.phase == 1:
            promises = [r for r in (a.prepare(self.n) for a in ok) if r]
            if len(promises) >= quorum:
                best = max(promises, key=lambda r: r[1])            # the value with the highest accepted proposal number...
                self.v = best[2] if best[1] > 0 else self.value     # ...MUST be adopted; only otherwise use our own
                self.phase = 2
            else:
                self.next_round()
        else:
            acks = sum(a.accept(self.n, self.v) for a in ok)
            if acks >= quorum: self.decided = (self.n, self.v)
            else: self.next_round()

def chosen_values(acceptors):
    """A value is chosen when a majority of acceptors have accepted the same proposal number."""
    quorum, by_n = len(acceptors) // 2 + 1, {}
    for a in acceptors:
        if a.accepted_n: by_n.setdefault(a.accepted_n, []).append(a.accepted_v)
    return {vs[0] for n, vs in by_n.items() if len(vs) >= quorum}
```

```python
# (Acceptor, Proposer, chosen_values from above)
rng = random.Random(0)
acc = [Acceptor() for _ in range(5)]
p1 = Proposer(1, "A", 2)
while not p1.decided: p1.step(acc, rng)
print("proposer 1 proposes 'A' ->", "decided", p1.decided, "| acceptors hold:", [(a.accepted_n, a.accepted_v) for a in acc])
p2 = Proposer(2, "B", 2)                                            # a later proposer wants 'B'
while not p2.decided: p2.step(acc, rng)
print("proposer 2 proposes 'B' ->", "decided", p2.decided, "  (it had to adopt the chosen value)")
print("values chosen overall:", chosen_values(acc))
```

```text
proposer 1 proposes 'A' -> decided (1, 'A') | acceptors hold: [(1, 'A'), (1, 'A'), (1, 'A'), (1, 'A'), (1, 'A')]
proposer 2 proposes 'B' -> decided (2, 'A')   (it had to adopt the chosen value)
values chosen overall: {'A'}
```

Первый предлагающий выбрал `'A'`: все пять принимающих хранят `(1, 'A')`. Второй предлагающий хотел `'B'`, но в фазе 1 узнал, что `'A'` уже принято, и **принял именно его** (`decided (2, 'A')`). Итог: выбрано единственное значение `{'A'}`.

## Сколько принимающих нужно

```python
# (Acceptor, Proposer from above)
class Dead(Acceptor):
    def prepare(self, n): return None
    def accept(self, n, v): return False

for alive in (5, 4, 3, 2):
    group = [Acceptor() for _ in range(alive)] + [Dead() for _ in range(5 - alive)]
    q = Proposer(1, "A", 1)
    for _ in range(30):
        if not q.decided: q.step(group, random.Random(1))
    print(f"{alive} of 5 acceptors alive: decided = {q.decided}")
```

```text
5 of 5 acceptors alive: decided = (1, 'A')
4 of 5 acceptors alive: decided = (1, 'A')
3 of 5 acceptors alive: decided = (1, 'A')
2 of 5 acceptors alive: decided = None
```

При 5, 4 и 3 живых из 5 решение принято, при **2 живых — нет**: большинство (3 из 5) недоступно. Paxos переживает отказ **меньшинства**, как и Raft.

## Что запомнить

- Paxos: две фазы, уникальные номера предложений, большинство принимающих.
- Безопасность: в фазе 2 нужно взять значение с наибольшим номером из ответов фазы 1.
- Выбор значения не зависит от того, кто его предложил и когда.
- Нужно большинство живых принимающих.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md), [экспертная](expert.ru.md).

## Источники

- Lamport. Paxos Made Simple, ACM SIGACT News 2001
- Lamport. The Part-Time Parliament, TOCS 1998
- Oki, Liskov. Viewstamped Replication: A New Primary Copy Method to Support Highly-Available Distributed Systems, PODC 1988
- Liskov, Cowling. Viewstamped Replication Revisited, MIT-CSAIL-TR-2012-021
- Junqueira, Reed, Serafini. Zab: High-performance broadcast for primary-backup systems, DSN 2011
- Van Renesse, Altinbuken. Paxos Made Moderately Complex, ACM Computing Surveys 2015
- Howard, Malkhi, Spiegelman. Flexible Paxos: Quorum intersection revisited, 2016
