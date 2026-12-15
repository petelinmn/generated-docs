---
title: "Распределённые транзакции: базовая теория"
lang: ru
track: distributed-systems
kind: module
doc: basics
slug: 10-distributed-transactions
part: 2
tags: [distributed-transactions, two-phase-commit, three-phase-commit, saga, outbox, idempotency, blocking, compensation, atomic-commit]
versions: "Python 3.14"
status: draft
updated: 2026-12-15
---

# Распределённые транзакции: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Консенсус и Raft](../08-consensus-and-raft/basics.ru.md), [Основы репликации](../05-replication-basics/basics.ru.md) · **Время:** ~3 ч

Транзакция, затрагивающая **несколько узлов**, должна завершиться везде одинаково: либо все применили изменения, либо никто. Это задача **атомарной фиксации** (atomic commit). Физические механизмы 2PC в СУБД (`PREPARE TRANSACTION`, TrueTime, Calvin) разобраны в [«Устройстве баз данных»](../../../databases-internals/modules/13-distributed-transactions/basics.ru.md); здесь — модели протоколов и подходы уровня сервисов. Вывод скопирован из запусков Python 3.14.

## Двухфазная фиксация (2PC)

Координатор спрашивает всех участников «можешь зафиксировать?» (фаза 1, голосование), и только если **все** ответили «да», рассылает «фиксируй» (фаза 2). Голос «да» — **обещание**: участник больше не может сам откатиться.

```python
class Participant:
    def __init__(self, name, can_commit=True):
        self.name, self.can_commit, self.state = name, can_commit, "init"   # init -> prepared -> committed | aborted
    def prepare(self):
        self.state = "prepared" if self.can_commit else "aborted"           # a "yes" vote is a promise: no way back without the coordinator
        return self.can_commit
    def decide(self, commit):
        self.state = "committed" if commit else "aborted"

def two_pc(parts, crash_before_decision=False):
    votes = [p.prepare() for p in parts]                                    # phase 1: voting
    if crash_before_decision:
        return None                                                         # the coordinator dies holding the decision
    decision = all(votes)
    for p in parts: p.decide(decision)                                      # phase 2: decision
    return "commit" if decision else "abort"
```

```python
class Participant:
    def __init__(self, name, can_commit=True):
        self.name, self.can_commit, self.state = name, can_commit, "init"   # init -> prepared -> committed | aborted
    def prepare(self):
        self.state = "prepared" if self.can_commit else "aborted"           # a "yes" vote is a promise: no way back without the coordinator
        return self.can_commit
    def decide(self, commit):
        self.state = "committed" if commit else "aborted"

def two_pc(parts, crash_before_decision=False):
    votes = [p.prepare() for p in parts]                                    # phase 1: voting
    if crash_before_decision:
        return None                                                         # the coordinator dies holding the decision
    decision = all(votes)
    for p in parts: p.decide(decision)                                      # phase 2: decision
    return "commit" if decision else "abort"

for label, flags in (("all vote yes", [True, True, True]), ("one votes no", [True, False, True])):
    parts = [Participant(f"P{i}", f) for i, f in enumerate(flags)]
    print(f"{label:13} ->", two_pc(parts), [p.state for p in parts])
```

```text
all vote yes  -> commit ['committed', 'committed', 'committed']
one votes no  -> abort ['aborted', 'aborted', 'aborted']
```

Если все голосуют «да» — фиксация везде; один «нет» — откат везде. Атомарность достигнута.

## Слабое место: падение координатора

```python
class Participant:
    def __init__(self, name, can_commit=True):
        self.name, self.can_commit, self.state = name, can_commit, "init"   # init -> prepared -> committed | aborted
    def prepare(self):
        self.state = "prepared" if self.can_commit else "aborted"           # a "yes" vote is a promise: no way back without the coordinator
        return self.can_commit
    def decide(self, commit):
        self.state = "committed" if commit else "aborted"

def two_pc(parts, crash_before_decision=False):
    votes = [p.prepare() for p in parts]                                    # phase 1: voting
    if crash_before_decision:
        return None                                                         # the coordinator dies holding the decision
    decision = all(votes)
    for p in parts: p.decide(decision)                                      # phase 2: decision
    return "commit" if decision else "abort"

parts = [Participant(f"P{i}") for i in range(3)]
print("coordinator crashed before the decision:", two_pc(parts, crash_before_decision=True))
print("states:", [p.state for p in parts])

def ask_peers(me, peers):
    """What a participant can conclude by asking the others (the termination protocol)."""
    states = {p.state for p in peers}
    if "committed" in states: return "commit"
    if "aborted" in states or "init" in states: return "abort"             # someone has not promised anything, or already aborted
    return "BLOCKED"                                                        # everybody is prepared: only the coordinator knows

print("P0 asks peers (all prepared):", ask_peers(parts[0], parts[1:]))
parts2 = [Participant(f"P{i}") for i in range(3)]
parts2[0].prepare(); parts2[1].prepare()                                    # the coordinator died before asking P2
print("P0 asks peers (P2 never voted):", ask_peers(parts2[0], parts2[1:]))
```

```text
coordinator crashed before the decision: None
states: ['prepared', 'prepared', 'prepared']
P0 asks peers (all prepared): BLOCKED
P0 asks peers (P2 never voted): abort
```

Координатор упал между голосованием и решением: все три участника в состоянии `prepared`. Спросив друг друга, участник P0 **не может решить**: решение знал только координатор. Участник **заблокирован** — удерживает блокировки, пока координатор не вернётся. Но если кто-то ещё не голосовал (P2), решение возможно — откат. 2PC поэтому называют **блокирующим** протоколом.

## Саги: транзакции без блокировок

В микросервисах длинные блокировки через сервисы неприемлемы. **Сага** — цепочка локальных транзакций, у каждой есть **компенсация** (отмена по смыслу). При ошибке выполняются компенсации выполненных шагов **в обратном порядке**.

```python
def run_saga(steps, fail_at=None):
    """steps: list of (name, action, compensation). Compensations run in reverse order on failure."""
    log, done = [], []
    for i, (name, action, comp) in enumerate(steps):
        if i == fail_at:
            log.append(f"{name}: FAILED")
            for n, c in reversed(done):
                log.append(f"compensate {n}")
                c()
            return "rolled back", log
        action(); log.append(f"{name}: ok"); done.append((name, comp))
    return "completed", log
```

```python
def run_saga(steps, fail_at=None):
    """steps: list of (name, action, compensation). Compensations run in reverse order on failure."""
    log, done = [], []
    for i, (name, action, comp) in enumerate(steps):
        if i == fail_at:
            log.append(f"{name}: FAILED")
            for n, c in reversed(done):
                log.append(f"compensate {n}")
                c()
            return "rolled back", log
        action(); log.append(f"{name}: ok"); done.append((name, comp))
    return "completed", log

state = {"stock": 10, "paid": 0, "shipped": 0}
steps = [
    ("reserve stock", lambda: state.update(stock=state["stock"] - 1), lambda: state.update(stock=state["stock"] + 1)),
    ("charge card",   lambda: state.update(paid=state["paid"] + 50),  lambda: state.update(paid=state["paid"] - 50)),
    ("ship",          lambda: state.update(shipped=1),                lambda: state.update(shipped=0)),
]
for fail_at in (None, 2):
    state.update(stock=10, paid=0, shipped=0)
    result, log = run_saga(steps, fail_at)
    print(result, "|", "; ".join(log))
    print("   state:", state)
```

```text
completed | reserve stock: ok; charge card: ok; ship: ok
   state: {'stock': 9, 'paid': 50, 'shipped': 1}
rolled back | reserve stock: ok; charge card: ok; ship: FAILED; compensate charge card; compensate reserve stock
   state: {'stock': 10, 'paid': 0, 'shipped': 0}
```

Сага при сбое на шаге `ship` отменила оплату и резерв: состояние вернулось к исходному. Но между шагами **промежуточные состояния видны** (нет изоляции), а компенсация — не откат: списанные деньги возвращаются новой операцией.

## Outbox: надёжная публикация событий

Как атомарно записать заказ **и** отправить событие? Запись в БД и в брокер — две системы, общей транзакции нет. Шаблон **transactional outbox**: событие пишется в таблицу той же БД в **одной локальной транзакции** с заказом, а отдельный «ретранслятор» публикует его в брокер и помечает отправленным.

```python
import random
def run(crash_prob, seed, orders=200):
    rng = random.Random(seed)
    db_orders, outbox, bus = [], [], []
    for oid in range(orders):                                               # one local transaction writes the order AND the event
        db_orders.append(oid); outbox.append({"id": oid, "sent": False})
    restarts = 0
    while not all(r["sent"] for r in outbox):                              # the relay may crash and start over
        restarts += 1
        for row in outbox:
            if row["sent"]: continue
            bus.append(row["id"])                                           # publish...
            if rng.random() < crash_prob: break                             # ...crash BEFORE marking as sent
            row["sent"] = True
    processed, seen = [], set()
    for oid in bus:                                                         # an idempotent consumer
        if oid in seen: continue
        seen.add(oid); processed.append(oid)
    return len(db_orders), len(bus), len(processed), len(set(processed)), restarts

orders, delivered, processed, distinct, restarts = run(0.05, 1)
print("relay runs (restarts included):", restarts)
print(f"orders {orders}, messages on the bus {delivered}, processed after dedup {processed}, distinct {distinct}")
print("duplicates on the bus:", delivered - orders)
print("lost orders:", orders - distinct)
```

```text
relay runs (restarts included): 20
orders 200, messages on the bus 219, processed after dedup 200, distinct 200
duplicates on the bus: 19
lost orders: 0
```

Ретранслятор падал и перезапускался 20 раз: на шину попали 19 дубликатов, но **ни один заказ не потерян**, а после дедупликации потребителем (идемпотентность) обработано ровно 200. Гарантия — «хотя бы раз» + идемпотентный потребитель, а не «ровно один раз».

## Что запомнить

- 2PC: голосование и решение; блокируется при падении координатора.
- Сага: локальные транзакции + компенсации в обратном порядке; изоляции нет.
- Outbox: событие в той же транзакции, публикация «хотя бы раз», потребитель идемпотентен.
- Выбор: нужна строгая атомарность → 2PC/консенсус; нужна доступность и независимость сервисов → саги.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md), [экспертная](expert.ru.md).

## Источники

- Gray, Lamport. Consensus on Transaction Commit, TODS 2006
- Skeen. Nonblocking Commit Protocols, SIGMOD 1981
- Garcia-Molina, Salem. Sagas, SIGMOD 1987
- Richardson. Pattern: Transactional outbox, microservices.io
- Kleppmann. Designing Data-Intensive Applications, глава 9 / chapter 9
