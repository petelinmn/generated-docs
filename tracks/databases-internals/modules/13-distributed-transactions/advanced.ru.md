---
title: "Распределённые транзакции: продвинутая теория"
lang: ru
track: databases-internals
kind: module
doc: advanced
slug: 13-distributed-transactions
part: 3
tags: [distributed-transactions, two-phase-commit, saga, prepared-transactions, outbox-pattern, truetime, commit-wait, calvin, idempotency, atomic-commit]
versions: "PostgreSQL 17.5, Python 3.14, SQLite 3.50.4"
status: draft
updated: 2026-12-15
---

# Распределённые транзакции: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Альтернатива: сага

2PC дорог: он блокирует, требует, чтобы все участники поддерживали подготовку, и долго держит блокировки. **Сага** (saga) обходится без общей атомарной фиксации: длинная операция разбивается на **локальные транзакции**, и для каждой есть **компенсирующее действие**, отменяющее её смысл. Если шаг не удался, выполненные шаги компенсируются в обратном порядке:

```python
def saga(steps, fail_at=None):
    """Each step is (name, action, compensation). On a failure, completed steps are undone in reverse order."""
    done, log = [], []
    for i, (name, action, compensate) in enumerate(steps):
        if i == fail_at:
            log.append(f"{name}: FAILED")
            for done_name, comp in reversed(done):
                comp(); log.append(f"compensate {done_name}")
            return "rolled back", log
        action(); log.append(f"{name}: ok"); done.append((name, compensate))
    return "completed", log
```

```python
# (saga from above)
state = {"stock": 5, "paid": 0, "shipped": 0}
steps = [
    ("reserve stock", lambda: state.update(stock=state["stock"] - 1), lambda: state.update(stock=state["stock"] + 1)),
    ("charge card",   lambda: state.update(paid=state["paid"] + 1),   lambda: state.update(paid=state["paid"] - 1)),
    ("ship parcel",   lambda: state.update(shipped=1),                lambda: state.update(shipped=0)),
]
print(saga(steps, fail_at=None), state)
state.update(stock=5, paid=0, shipped=0)
result, log = saga(steps, fail_at=2)                   # shipping fails
print(result); print(*log, sep="\n"); print("state after compensation:", state)
```

```text
('completed', ['reserve stock: ok', 'charge card: ok', 'ship parcel: ok']) {'stock': 4, 'paid': 1, 'shipped': 1}
rolled back
reserve stock: ok
charge card: ok
ship parcel: FAILED
compensate charge card
compensate reserve stock
state after compensation: {'stock': 5, 'paid': 0, 'shipped': 0}
```

В успешном случае все три шага выполнены. Когда отправка посылки не удалась (`ship parcel: FAILED`), выполнены компенсации списания (`compensate charge card`) и резерва (`compensate reserve stock`), и состояние вернулось к исходному. Но между шагами **промежуточное состояние видно** другим (деньги уже списаны, товар зарезервирован), то есть сага не изолирована: изоляцию приходится обеспечивать самому (например, блокировками уровня приложения или статусами «в процессе»). Компенсация должна быть возможна и идемпотентна.

## Согласованная доставка событий: паттерн outbox

Часто нужно изменить базу и отправить сообщение в другую систему (очередь, [Kafka](../../../kafka/overview.ru.md)). «Сохранить и отправить» двумя действиями ненадёжно: сбой между ними теряет или дублирует событие. **Outbox**: событие записывается **в ту же локальную транзакцию**, что и данные, а отдельный процесс доставляет его потребителю и помечает отправленным. Доставка выполняется «хотя бы один раз» (at-least-once), а потребитель делает обработку **идемпотентной** (по ключу):

```python
import sqlite3
db = sqlite3.connect(":memory:")
db.executescript("""
CREATE TABLE orders (id INTEGER PRIMARY KEY, item TEXT);
CREATE TABLE outbox (id INTEGER PRIMARY KEY AUTOINCREMENT, key TEXT UNIQUE, payload TEXT, sent INTEGER DEFAULT 0);
""")
with db:                                                   # ONE local transaction: the order and the event commit together
    db.execute("INSERT INTO orders VALUES (1, 'book')")
    db.execute("INSERT INTO outbox (key, payload) VALUES ('order-1-created', 'order 1 created')")

received, calls = [], 0                                    # the consumer (another system)
def deliver(key, payload):
    global calls
    calls += 1
    if key not in {k for k, _ in received}:                # idempotent consumer: duplicates are ignored
        received.append((key, payload))

def relay(crash_after_send=False):
    for oid, key, payload in db.execute("SELECT id, key, payload FROM outbox WHERE sent = 0").fetchall():
        deliver(key, payload)
        if crash_after_send:
            return                                         # crash before marking as sent -> the event will be sent again
        with db:
            db.execute("UPDATE outbox SET sent = 1 WHERE id = ?", (oid,))

relay(crash_after_send=True)                               # first attempt: delivered, but not marked
relay()                                                    # retry: delivered again (at-least-once)
print("outbox rows:", db.execute("SELECT key, sent FROM outbox").fetchall())
print("deliver() calls:", calls, " events the consumer kept:", len(received))
```

```text
outbox rows: [('order-1-created', 1)]
deliver() calls: 2  events the consumer kept: 1
```

Первая попытка доставки «упала» после отправки, до пометки; вторая отправила то же событие ещё раз (`deliver() calls: 2`), но потребитель по ключу сохранил его один раз. Гарантия «ровно один раз» на практике — это «хотя бы один раз» плюс идемпотентность.

## Время и порядок: Spanner

Если транзакции на разных серверах нужно упорядочить по времени, возникает проблема часов: они расходятся. Google Spanner использует **TrueTime** — API времени, который возвращает не одно значение, а **интервал** `[earliest, latest]` с гарантией, что настоящее время внутри. Метка фиксации выбирается как `latest`, а затем сервер **ждёт** (commit wait), пока эта метка не окажется заведомо в прошлом:

```python
EPS = 7                                   # clock uncertainty, ms

class Node:
    def __init__(self, skew):
        self.skew = skew                  # the node's clock error, |skew| <= EPS
    def now(self, real):
        c = real + self.skew
        return (c - EPS, c + EPS)         # TrueTime-style interval [earliest, latest]

def commit(node, real, wait):
    """Pick the commit timestamp s = latest; with commit wait, hold the acknowledgement until s is surely in the past."""
    s = node.now(real)[1]
    if wait:
        while node.now(real)[0] <= s:     # TT.after(s) is false
            real += 1
    return s, real                        # (timestamp, real time of the acknowledgement)
```

```python
# (EPS, Node, commit from above)
a, b = Node(skew=+EPS), Node(skew=-EPS)             # the worst case: A runs fast, B runs slow
for wait in (False, True):
    s1, ack = commit(a, real=1000, wait=wait)         # T1 commits on A
    s2, _ = commit(b, real=ack + 1, wait=wait)        # T2 starts on B after T1 was acknowledged
    print(f"commit wait={wait!s:5}: ts1={s1}, ts2={s2}, T1 acknowledged at {ack}, T2 ordered after T1: {s2 > s1}")
```

```text
commit wait=False: ts1=1014, ts2=1001, T1 acknowledged at 1000, T2 ordered after T1: False
commit wait=True : ts1=1014, ts2=1016, T1 acknowledged at 1015, T2 ordered after T1: True
```

Худший случай: часы узла A спешат на ε, узла B отстают на ε. Без ожидания транзакция T2, начавшаяся **после** подтверждения T1, получила метку 1001 — **меньше**, чем у T1 (1014): порядок нарушен. С ожиданием T1 подтверждается позже (в момент 1015, то есть через ≈ 2ε), и метка T2 (1016) гарантированно больше. Цена — задержка коммита порядка 2ε; выигрыш — **внешняя согласованность** (external consistency): порядок по меткам совпадает с порядком по реальному времени. Точность часов (GPS и атомные часы) уменьшает ε, поэтому задержка невелика.

## Детерминированные транзакции: Calvin

Другая идея: не согласовывать результат, а согласовать **порядок**. **Секвенсор** (sequencer) один раз упорядочивает транзакции в журнал; каждая реплика применяет журнал одинаково, а транзакции **детерминированы** (результат зависит только от состояния и самой транзакции), поэтому все копии приходят к одному результату без 2PC:

```python
def apply(state, txn):
    """Deterministic transaction: the outcome depends only on the state and the transaction itself."""
    src, dst, amount = txn
    if state[src] >= amount:
        state[src] -= amount; state[dst] += amount
        return "commit"
    return "abort"

def run_replica(ordered_log):
    state = {"a": 100, "b": 50, "c": 0}
    outcomes = [apply(state, t) for t in ordered_log]
    return state, outcomes
```

```python
# (apply and run_replica from above)
log = [("a", "b", 70), ("a", "c", 50), ("b", "c", 100)]          # the order is fixed once, by the sequencer
results = [run_replica(log) for _ in range(3)]                    # three replicas apply the same log
for i, (state, outcomes) in enumerate(results):
    print(f"replica {i}: {state}  {outcomes}")
print("all replicas identical:", all(r == results[0] for r in results))
swapped = run_replica([log[1], log[0], log[2]])
print("another order gives:    ", swapped)
```

```text
replica 0: {'a': 30, 'b': 20, 'c': 100}  ['commit', 'abort', 'commit']
replica 1: {'a': 30, 'b': 20, 'c': 100}  ['commit', 'abort', 'commit']
replica 2: {'a': 30, 'b': 20, 'c': 100}  ['commit', 'abort', 'commit']
all replicas identical: True
another order gives:     ({'a': 50, 'b': 50, 'c': 50}, ['commit', 'abort', 'abort'])
```

Три реплики применили один журнал и получили одинаковое состояние; решения «зафиксировать/отменить» (перевод `a→c` на 50 отменён, так как у `a` осталось 30) тоже совпали. Другой порядок даёт другой результат (`{'a': 50, 'b': 50, 'c': 50}`): значит, порядок — это и есть то, о чём нужно договориться. Цена: транзакция должна быть известна заранее целиком (без интерактивных диалогов).

## Сравнение подходов

| Подход | Атомарность | Изоляция | Цена |
|---|---|---|---|
| 2PC | да | да (блокировки) | блокировка при сбое координатора, задержка |
| Сага | через компенсации | нет (видны промежуточные состояния) | сложность: компенсации и идемпотентность |
| Outbox + идемпотентность | событие и данные согласованы | локальная | доставка «хотя бы один раз» |
| Spanner (TrueTime + Paxos + 2PC) | да | внешняя согласованность | ожидание ≈ 2ε, специальные часы |
| Calvin | да | сериализуемость по журналу | детерминированные транзакции |

## Чек-лист эксплуатации

- Если возможно, избегайте распределённых транзакций: храните связанные данные на одном шарде.
- Для долгих процессов используйте сагу с идемпотентными компенсациями; для событий — outbox.
- Мониторьте `pg_prepared_xacts`: забытые подготовленные транзакции держат блокировки и мешают очистке.
- Все повторяемые операции делайте идемпотентными (ключ запроса).
- Для внешних вызовов (платёж, письмо) не используйте 2PC: их нельзя откатить.

## Связанные материалы

- [Базовая теория](basics.ru.md), [экспертная](expert.ru.md).

## Источники

- [PostgreSQL 17: PREPARE TRANSACTION](https://www.postgresql.org/docs/17/sql-prepare-transaction.html)
- [PostgreSQL 17: COMMIT PREPARED](https://www.postgresql.org/docs/17/sql-commit-prepared.html)
- [PostgreSQL 17: pg_prepared_xacts](https://www.postgresql.org/docs/17/view-pg-prepared-xacts.html)
- Corbett et al. Spanner: Google's Globally-Distributed Database, OSDI 2012
- Thomson et al. Calvin: Fast Distributed Transactions for Partitioned Database Systems, SIGMOD 2012
- Garcia-Molina, Salem. Sagas, SIGMOD 1987
- Gray, Lamport. Consensus on Transaction Commit, ACM TODS 2006
- Martin Kleppmann. Designing Data-Intensive Applications, chapter 9 (O'Reilly)
