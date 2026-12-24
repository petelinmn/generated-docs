---
title: "Консенсус и Raft: базовая теория"
lang: ru
track: distributed-systems
kind: module
doc: basics
slug: 08-consensus-and-raft
part: 2
tags: [consensus, raft, leader-election, log-replication, flp-impossibility, quorum, term, replicated-state-machine, split-vote]
versions: "Python 3.14"
status: draft
updated: 2026-12-24
---

# Консенсус и Raft: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Основы репликации](../05-replication-basics/basics.ru.md), [Обнаружение сбоев](../04-failure-detection/basics.ru.md), [CAP](../07-cap-and-pacelc/basics.ru.md) · **Время:** ~3 ч

**Консенсус** — задача, в которой несколько узлов должны **договориться об одном значении**, даже если часть узлов отказывает, а сообщения теряются. Это основа выбора лидера, согласованного порядка записей в журнале, распределённых блокировок и конфигураций (etcd, ZooKeeper, Consul используют консенсус). Модуль разбирает алгоритм **Raft** (Ongaro, Ousterhout) — понятный вариант консенсуса — и реализует его на Python 3.14 (около 100 строк) на детерминированной симуляции сети. Вывод скопирован из запусков.

## О чём этот модуль

Кластер хранит конфигурацию магазина: кто сейчас ведущий, какие функции включены. Узлы должны договориться об одном значении, даже если часть из них упала, а сообщения потерялись. Это консенсус, основа выбора лидера, согласованного журнала, распределённых блокировок и хранилищ вроде etcd и ZooKeeper. Модуль формулирует требования к консенсусу, предел FLP и показывает, как Raft получает решение через большинство: выбор лидера и репликацию журнала. Сквозной пример — журнал изменений конфигурации на пяти узлах. Опирается на [модуль 05](../05-replication-basics/basics.ru.md) (кворумы и пересечение), [модуль 04](../04-failure-detection/basics.ru.md) (отказ лидера замечают с ошибками, поэтому нужны эпохи и токены) и [модуль 07](../07-cap-and-pacelc/basics.ru.md) (консенсус выбирает C при разрыве).

К концу модуля читатель умеет:

- назвать три свойства консенсуса и объяснить смысл теоремы FLP;
- посчитать большинство и число переживаемых отказов для кластера любого размера;
- объяснить, когда запись журнала считается зафиксированной;
- объяснить, почему новый лидер должен иметь все зафиксированные записи.

## Что нужно от консенсуса

- **Согласие** (agreement): никакие два узла не решают по-разному.
- **Допустимость** (validity): решённое значение предложено кем-то.
- **Завершение** (termination): решение в конце концов принято (при условии работы большинства узлов и «хорошей» сети).

Теорема **FLP** (Фишер, Линч, Патерсон) утверждает: в **асинхронной** сети даже при одном возможном отказе нет детерминированного алгоритма, всегда гарантирующего завершение. Практические алгоритмы (Raft, Paxos) всегда **безопасны** (согласие не нарушается никогда), а **живость** (завершение) обеспечивают при частичной синхронности: таймауты и случайность ([модуль 01](../01-fundamentals/advanced.ru.md)).

## Raft в одной странице

Узел — **follower** (ведомый), **candidate** (кандидат) или **leader** (лидер). Время делится на **сроки** (term) — монотонно растущие номера. В сроке не более одного лидера. Лидер принимает команды клиентов, дописывает их в свой **журнал** и реплицирует на остальных; запись считается **зафиксированной** (committed), когда сохранена на **большинстве** узлов. Каждый узел применяет зафиксированные записи к своему конечному автомату ([репликация конечного автомата](../05-replication-basics/advanced.ru.md)).

Две подзадачи: **выбор лидера** и **репликация журнала**.

## Выбор лидера

Ведомый, не получавший вестей от лидера дольше **случайного** таймаута, становится кандидатом: увеличивает срок, голосует за себя и просит голоса у остальных (`RequestVote`). Получив голоса **большинства**, он становится лидером и рассылает сердцебиения (`AppendEntries`). Каждый узел голосует **один раз за срок**.

```python
import random
from collections import defaultdict

class Node:
    """One Raft server: term, vote, log of (term, command), role. Index 1 is the first log entry."""
    def __init__(self, nid, cluster):
        self.id, self.c = nid, cluster
        self.term, self.voted_for, self.log, self.commit = 0, None, [], 0
        self.role, self.up, self.votes, self.next_i, self.match_i = "follower", True, set(), {}, {}
        self.reset_timer()

    def reset_timer(self):
        self.timer = self.c.rng.randint(*self.c.timeout_range)          # randomized election timeout (in ticks)

    def last(self):
        return (len(self.log), self.log[-1][0] if self.log else 0)      # (last index, last term)

    def tick(self):
        if not self.up: return
        if self.role == "leader":
            if self.c.now % 3 == 0: self.broadcast_append()              # heartbeat every 3 ticks
            return
        self.timer -= 1
        if self.timer <= 0:                                              # nobody has spoken for a while: stand for election
            self.term += 1; self.role, self.voted_for, self.votes = "candidate", self.id, {self.id}
            self.reset_timer()
            li, lt = self.last()
            for p in self.c.ids:
                if p != self.id: self.c.send(self.id, p, ("RV", self.term, self.id, li, lt))

    def broadcast_append(self):
        for p in self.c.ids:
            if p == self.id: continue
            prev = self.next_i[p] - 1
            prev_term = self.log[prev - 1][0] if prev > 0 else 0
            self.c.send(self.id, p, ("AE", self.term, self.id, prev, prev_term, self.log[prev:], self.commit))

    def on_message(self, src, m):
        if not self.up: return
        kind, term = m[0], m[1]
        if term > self.term:                                             # a newer term: step down
            self.term, self.voted_for, self.role = term, None, "follower"
        if kind == "RV":
            _, _, cand, li, lt = m
            my_li, my_lt = self.last()
            up_to_date = (lt, li) >= (my_lt, my_li)                      # the candidate's log must be at least as up to date
            grant = term == self.term and self.voted_for in (None, cand) and up_to_date
            if grant: self.voted_for = cand; self.reset_timer()
            self.c.send(self.id, src, ("RVR", self.term, grant))
        elif kind == "RVR":
            if self.role == "candidate" and term == self.term and m[2]:
                self.votes.add(src)
                if len(self.votes) > len(self.c.ids) // 2:               # a majority: become the leader
                    self.role = "leader"
                    self.next_i = {p: len(self.log) + 1 for p in self.c.ids}
                    self.match_i = {p: 0 for p in self.c.ids}
                    self.c.leader_log.append((self.c.now, self.id, self.term))
                    self.broadcast_append()
        elif kind == "AE":
            _, _, leader, prev, prev_term, entries, leader_commit = m
            if term < self.term:
                self.c.send(self.id, src, ("AER", self.term, False, 0)); return
            self.role = "follower"; self.reset_timer()
            if prev > 0 and (len(self.log) < prev or self.log[prev - 1][0] != prev_term):
                self.c.send(self.id, src, ("AER", self.term, False, 0)); return   # the logs do not match at prev: the leader will back up
            for k, e in enumerate(entries):
                idx = prev + 1 + k
                if len(self.log) >= idx and self.log[idx - 1][0] != e[0]:
                    del self.log[idx - 1:]                               # a conflicting suffix is thrown away
                if len(self.log) < idx: self.log.append(e)
            if leader_commit > self.commit:
                self.commit = min(leader_commit, prev + len(entries))
            self.c.send(self.id, src, ("AER", self.term, True, prev + len(entries)))
        elif kind == "AER":
            if self.role != "leader" or term != self.term: return
            if m[2]:
                self.match_i[src] = max(self.match_i[src], m[3]); self.next_i[src] = self.match_i[src] + 1
                for n in range(len(self.log), self.commit, -1):          # commit the highest entry of OUR term stored on a majority
                    if self.log[n - 1][0] == self.term and 1 + sum(v >= n for p, v in self.match_i.items() if p != self.id) > len(self.c.ids) // 2:
                        self.commit = n; break
            else:
                self.next_i[src] = max(1, self.next_i[src] - 1)

class Cluster:
    def __init__(self, n=5, seed=0, timeout_range=(10, 20)):
        self.ids, self.rng, self.timeout_range, self.now = list(range(n)), random.Random(seed), timeout_range, 0
        self.nodes, self.inbox, self.groups, self.leader_log = {i: Node(i, self) for i in self.ids}, defaultdict(list), None, []

    def send(self, src, dst, msg):
        if self.groups and self.groups[src] != self.groups[dst]: return          # the partition drops it
        self.inbox[self.now + 1].append((src, dst, msg))                         # delivery takes 1 tick

    def run(self, ticks):
        for _ in range(ticks):
            self.now += 1
            for src, dst, msg in self.inbox.pop(self.now, []):
                if self.nodes[dst].up: self.nodes[dst].on_message(src, msg)
            for n in self.nodes.values(): n.tick()

    def leader(self):
        ls = [n for n in self.nodes.values() if n.up and n.role == "leader"]
        return max(ls, key=lambda n: n.term) if ls else None

    def submit(self, cmd):
        l = self.leader()
        if l is None: return None
        l.log.append((l.term, cmd)); return len(l.log)

    def partition(self, *groups):
        self.groups = {i: gi for gi, g in enumerate(groups) for i in g}
    def heal(self): self.groups = None
```

```python
# (Cluster, Node from above)
c = Cluster(5, seed=1)
c.run(60)
l = c.leader()
print("leader elected:", f"node {l.id}, term {l.term}", "| elections so far (tick, node, term):", c.leader_log)
old = l.id
l.up = False                                                    # the leader crashes
c.run(60)
l2 = c.leader()
print("after the crash of node", old, "-> new leader: node", l2.id, "term", l2.term, "| elections:", c.leader_log)
print("terms of the live nodes:", {n.id: n.term for n in c.nodes.values() if n.up})
```

```text
leader elected: node 2, term 1 | elections so far (tick, node, term): [(13, 2, 1)]
after the crash of node 2 -> new leader: node 1 term 2 | elections: [(13, 2, 1), (74, 1, 2)]
terms of the live nodes: {0: 2, 1: 2, 3: 2, 4: 2}
```

Кластер из 5 узлов выбрал лидером узел 2 в сроке 1 (на 13-м такте). Когда лидер «упал», остальные не получили сердцебиений, и через некоторое время узел 1 победил в сроке 2. Все живые узлы перешли в срок 2.

**Зачем случайные таймауты?** Если у всех узлов одинаковый таймаут, все становятся кандидатами **одновременно**, каждый голосует за себя, и большинства нет — снова и снова:

```python
# (Cluster, Node from above)
def first_leader_term(timeout_range, seed):
    c = Cluster(5, seed, timeout_range)
    for _ in range(400):
        c.run(1)
        if c.leader(): return c.leader().term
    return None                                                  # no leader within 400 ticks

for label, rng in (("identical timeouts (15, 15)", (15, 15)), ("narrow range      (10, 11)", (10, 11)), ("narrow range      (10, 12)", (10, 12)), ("wide range        (10, 20)", (10, 20))):
    res = [first_leader_term(rng, s) for s in range(200)]
    ok = [r for r in res if r]
    print(f"{label}: leader within 400 ticks in {len(ok)}/200 runs; average term when elected = {sum(ok) / max(1, len(ok)):.2f}, worst = {max(ok, default=0)}")
```

```text
identical timeouts (15, 15): leader within 400 ticks in 0/200 runs; average term when elected = 0.00, worst = 0
narrow range      (10, 11): leader within 400 ticks in 200/200 runs; average term when elected = 1.24, worst = 4
narrow range      (10, 12): leader within 400 ticks in 200/200 runs; average term when elected = 1.06, worst = 2
wide range        (10, 20): leader within 400 ticks in 200/200 runs; average term when elected = 1.00, worst = 1
```

С одинаковыми таймаутами (15, 15) лидер не выбран ни в одном из 200 запусков за 400 тактов. При узком диапазоне (10, 11) иногда случаются **расщеплённые голоса** (split vote): в среднем срок 1,24, в худшем случае 4. При широком (10, 20) — лидер с первой попытки в каждом из 200 запусков.

## Репликация журнала

Лидер дописывает команду в журнал, шлёт её `AppendEntries`; ведомые проверяют, что их журнал совпадает **в предыдущей записи** (индекс и срок), и дописывают. Когда запись хранится на большинстве, лидер увеличивает `commit` и сообщает об этом в следующих сообщениях.

```python
# (Cluster, Node from above)
c = Cluster(5, seed=1)
c.run(60)
for cmd in ("set x=1", "set y=2", "set x=3"):
    c.submit(cmd)
c.run(20)
print("logs and commit index per node:")
for n in c.nodes.values():
    print(f"  node {n.id} ({n.role:9}) commit={n.commit} log={[e[1] for e in n.log]}")
```

```text
logs and commit index per node:
  node 0 (follower ) commit=3 log=['set x=1', 'set y=2', 'set x=3']
  node 1 (follower ) commit=3 log=['set x=1', 'set y=2', 'set x=3']
  node 2 (leader   ) commit=3 log=['set x=1', 'set y=2', 'set x=3']
  node 3 (follower ) commit=3 log=['set x=1', 'set y=2', 'set x=3']
  node 4 (follower ) commit=3 log=['set x=1', 'set y=2', 'set x=3']
```

Три команды реплицированы на все пять узлов, и на каждом `commit = 3`.

## Что запомнить

- Консенсус: согласие, допустимость, завершение; FLP — при асинхронности завершение не гарантируется.
- Raft: срок, один голос на срок, лидер при большинстве, случайные таймауты.
- Запись зафиксирована, когда лежит на большинстве узлов.
- Журнал ведомого проверяется по предыдущей записи (`prev_index`, `prev_term`).

## Аналогия: собрание, где решение принимает большинство

На собрании пять человек. Председатель предлагает запись в протокол, и она считается принятой, когда её записали минимум трое: любые двое из оставшихся не смогут принять противоположное решение, потому что любые две тройки пересекаются хотя бы одним человеком. Если председатель пропал, новым становится тот, у кого протокол не короче, чем у большинства: иначе принятые решения исчезли бы. Номер созыва (term) не даёт старому председателю вернуться и командовать как ни в чём не бывало.

```mermaid
sequenceDiagram
    participant L as Leader A
    participant F as Followers B..E
    L->>L: append entry to own log
    L->>F: AppendEntries(entry)
    F-->>L: ack (from a majority)
    L->>L: commit: majority stores the entry
    L->>F: commit index advances
```

## Сценарий: запись считается зафиксированной по большинству

Часть 1 считает большинство для кластеров разного размера. Часть 2 моделирует репликацию журнала: лидер `A` добавляет запись у себя, отправляет достижимым ведомым и считает запись зафиксированной (committed), когда она сохранена на большинстве (3 из 5). Три записи идут при ухудшающейся связи: сначала доступны все, потом два ведомых, потом один. Часть 3 «роняет» лидера и показывает, какие кандидаты вправе стать новым лидером. Это упрощённая модель одного механизма Raft: выбор лидера, терминов и откатов журнала в ней нет, они описаны в разделах ниже. Скрипт `commit.py` использует только стандартную библиотеку (Python 3.13):

```python
def majority(n):
    return n // 2 + 1

print("1. cluster size and failures tolerated")
for n in (1, 2, 3, 4, 5, 7):
    print(f"  {n} nodes: majority {majority(n)}, survives {n - majority(n)} failure(s)")

class Node:
    def __init__(self, name):
        self.name, self.log, self.up = name, [], True

def replicate(leader, followers, entry, reachable):
    """The leader appends, sends to reachable followers, and commits once a majority stores the entry."""
    leader.log.append(entry)
    stored = 1
    for f in followers:
        if f.name in reachable and f.up:
            f.log.append(entry)
            stored += 1
    committed = stored >= majority(len(followers) + 1)
    return committed, stored

nodes = [Node(c) for c in "ABCDE"]
leader, followers = nodes[0], nodes[1:]

print("2. replication with a majority")
for entry, reachable in [("set x=1", "BCDE"), ("set x=2", "BC"), ("set x=3", "B")]:
    ok, stored = replicate(leader, followers, entry, reachable)
    print(f"  {entry}: stored on {stored}/5 -> {'COMMITTED' if ok else 'not committed'}")

print("3. the leader crashes; a new leader must come from a node holding every committed entry")
leader.up = False
for cand in followers:
    has_all = cand.log[:2] == ["set x=1", "set x=2"]
    print(f"  candidate {cand.name}: log {cand.log} -> can win the election: {has_all}")
```

```text
1. cluster size and failures tolerated
  1 nodes: majority 1, survives 0 failure(s)
  2 nodes: majority 2, survives 0 failure(s)
  3 nodes: majority 2, survives 1 failure(s)
  4 nodes: majority 3, survives 1 failure(s)
  5 nodes: majority 3, survives 2 failure(s)
  7 nodes: majority 4, survives 3 failure(s)
2. replication with a majority
  set x=1: stored on 5/5 -> COMMITTED
  set x=2: stored on 3/5 -> COMMITTED
  set x=3: stored on 2/5 -> not committed
3. the leader crashes; a new leader must come from a node holding every committed entry
  candidate B: log ['set x=1', 'set x=2', 'set x=3'] -> can win the election: True
  candidate C: log ['set x=1', 'set x=2'] -> can win the election: True
  candidate D: log ['set x=1'] -> can win the election: False
  candidate E: log ['set x=1'] -> can win the election: False
```

### Разбор

- Часть 1: большинство равно `n // 2 + 1`. Кластер из 3 узлов переживает один отказ, из 5 — два, из 7 — три. Четыре узла переживают столько же, сколько три (один), поэтому чётные размеры бессмысленны: лишний узел увеличивает затраты, но не устойчивость. Двух узлов хватает для большинства только при условии, что работают оба, то есть отказоустойчивости нет.
- Часть 2: запись `x=1` сохранена на всех пяти и зафиксирована; `x=2` — на трёх из пяти и тоже зафиксирована; `x=3` — на двух из пяти и **не** зафиксирована. Клиенту отвечают «успех» только для зафиксированных записей, потому что только они переживут отказ лидера: любое большинство пересекается с любым другим большинством.
- Часть 3: лидер упал. Узлы `D` и `E` знают только `x=1`; если бы кто-то из них стал лидером, зафиксированная запись `x=2` пропала бы. Поэтому в Raft кандидат получает голоса только от узлов, чей журнал не новее его собственного, и узлы с отстающим журналом выбраны быть не могут. Кандидаты `B` и `C` допустимы: у `B` есть ещё незафиксированный `x=3`, и новый лидер может его довести до фиксации, но может и затереть — клиент без ответа об успехе не должен считать его выполненным.
- FLP не мешает практике: Raft гарантирует безопасность (согласие) всегда, а живость (решение будет принято) — когда сеть и узлы достаточно долго работают нормально. Случайные тайм-ауты выборов снижают шанс, что два кандидата будут соревноваться бесконечно.

## Когда что использовать

| Подход | Подходит | Не подходит, лучше |
|---|---|---|
| консенсус (Raft, Paxos) | конфигурация, выбор лидера, блокировки, мета-данные | большой поток данных: консенсус замедляет |
| одна машина | малые системы | нужна отказоустойчивость |
| репликация без консенсуса (Dynamo) | высокая доступность, слияние допустимо | нужен единый порядок |
| базы со встроенным Raft (etcd, CockroachDB) | готовое решение | свой алгоритм писать не нужно |
| 5 узлов | переживать два отказа | 3 узлов хватает, дешевле |

Сравнение: консенсус — «распределённая блокировка с проверкой большинством», тот же принцип, что кворумы из [модуля 05](../05-replication-basics/basics.ru.md), но с порядком и эпохами. Реальные реализации — etcd (Raft) для Kubernetes ([control plane](../../../kubernetes/overview.ru.md)), ZooKeeper (Zab), а общий вариант Paxos разобран в [модуле 09](../09-paxos-and-relatives/basics.ru.md).

## Попробуйте сами

1. Сколько отказов переживает кластер из 6 узлов?
2. Отправьте `x=2` только на `B` и `C`, а `x=3` на `B`. Зафиксирована ли `x=2`?
3. Почему нельзя ответить клиенту «успех» сразу после записи у лидера?

<details>
<summary>Ответы</summary>

1. Два: большинство 4, как у кластера из 5 — шестой узел устойчивости не добавляет.
2. Да, `x=2` на трёх узлах (`A`, `B`, `C`) — большинство; `x=3` на двух — нет.
3. Запись есть только на лидере: если он упадёт, новый лидер её не знает, и подтверждённая клиенту запись пропадёт. «Успех» даётся после фиксации большинством.

</details>

## Итоги

- Консенсус: согласие, допустимость значения и завершение; FLP не позволяет гарантировать завершение в асинхронной сети.
- Решение принимает большинство; `2f + 1` узлов переживают `f` отказов.
- Запись зафиксирована, когда сохранена на большинстве; только такие записи сообщают клиенту как выполненные.
- Новый лидер обязан знать все зафиксированные записи; эпохи не дают старому лидеру вернуться.

**Дальше:** Raft — не единственный способ достичь консенсуса. Исторически первым и самым общим был Paxos; его устройство и родственники разобраны в модуле [«Paxos и родственные»](../09-paxos-and-relatives/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md), [экспертная](expert.ru.md).

## Источники

- Ongaro, Ousterhout. In Search of an Understandable Consensus Algorithm (Extended Version), USENIX ATC 2014 (raft.github.io/raft.pdf)
- Ongaro. Consensus: Bridging Theory and Practice (PhD thesis, Stanford 2014)
- Fischer, Lynch, Paterson. Impossibility of Distributed Consensus with One Faulty Process, JACM 1985
- Lamport. Paxos Made Simple, 2001
- Raft visualization and TLA+ specification (raft.github.io)
- Martin Kleppmann. Designing Data-Intensive Applications, chapter 9 (O'Reilly)
