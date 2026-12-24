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
updated: 2026-12-24
---

# Распределённые транзакции: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Консенсус и Raft](../08-consensus-and-raft/basics.ru.md), [Основы репликации](../05-replication-basics/basics.ru.md) · **Время:** ~3 ч

Транзакция, затрагивающая **несколько узлов**, должна завершиться везде одинаково: либо все применили изменения, либо никто. Это задача **атомарной фиксации** (atomic commit). Физические механизмы 2PC в СУБД (`PREPARE TRANSACTION`, TrueTime, Calvin) разобраны в [«Устройстве баз данных»](../../../databases-internals/modules/13-distributed-transactions/basics.ru.md); здесь — модели протоколов и подходы уровня сервисов. Вывод скопирован из запусков Python 3.14.

## О чём этот модуль

Оформление заказа затрагивает три сервиса: оплату, склад и доставку, у каждого своя база. Если оплата прошла, а доставка отказала, деньги нельзя оставить списанными. В одной базе это решает транзакция, но между сервисами общей транзакции нет. Модуль показывает атомарную фиксацию на нескольких узлах: двухфазную фиксацию (2PC) и её слабое место, сагу как последовательность локальных транзакций с компенсациями и схему «исходящий ящик» (outbox) для надёжной публикации событий. Сквозной пример — оформление заказа. Опирается на [модуль 08](../08-consensus-and-raft/basics.ru.md) (решение координатора нужно хранить надёжно) и [модуль 03](../03-communication/basics.ru.md) (повторы и идемпотентность); устройство транзакций в базе — в [«Внутреннем устройстве БД»](../../../databases-internals/overview.ru.md).

К концу модуля читатель умеет:

- объяснить задачу атомарной фиксации и когда 2PC блокируется;
- построить сагу с компенсациями и объяснить, чего она не гарантирует;
- применить схему outbox, чтобы запись данных и публикация события не расходились;
- сделать потребителя событий идемпотентным.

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

## Аналогия: организация поездки из нескольких бронирований

Чтобы поехать, нужно забронировать билет, отель и машину в трёх разных компаниях. Двухфазная схема: турагент у всех спрашивает «готовы держать бронь?» и только при трёх «да» подтверждает; пока он молчит, брони заморожены. Сага: бронируете по очереди, а если машины нет — отменяете отель и билет (компенсация). Между бронью и отменой в системе существует промежуточное состояние, которое видно другим. Outbox: вы записываете в свой ежедневник поручение «сообщить о заказе» вместе с самим заказом, а курьер потом разносит поручения; если курьер упал, он разнесёт их снова, и получатель должен уметь игнорировать повтор.

```mermaid
sequenceDiagram
    participant O as Orchestrator
    participant P as payment
    participant S as stock
    participant H as shipping
    O->>P: charge
    O->>S: reserve
    O->>H: ship
    H--xO: fails
    O->>S: release (compensation)
    O->>P: refund (compensation)
```

## Сценарий: сага оформления заказа и outbox

Часть 1: функция `saga` выполняет шаги по порядку, а при отказе одного компенсирует уже сделанные в обратном порядке. Заказ `o-1` проходит, у `o-2` отказывает доставка. Часть 2: `place_order` записывает заказ и событие в одной локальной транзакции, затем процесс «падает» до публикации; `relay` публикует неотправленные события, а имитация сбоя перед пометкой «отправлено» даёт дубликат. Потребитель запоминает идентификаторы обработанных событий. Скрипт `checkout.py` использует только стандартную библиотеку (Python 3.13):

```python
class Service:
    def __init__(self, name, fail_on=None):
        self.name, self.fail_on, self.state = name, fail_on, {}
    def do(self, order):
        if self.fail_on == order:
            raise RuntimeError(f"{self.name} failed for {order}")
        self.state[order] = "done"
    def undo(self, order):
        self.state[order] = "compensated"

def saga(order, steps):
    """Run the steps in order; if one fails, compensate the finished ones in reverse order."""
    done = []
    for s in steps:
        try:
            s.do(order)
            done.append(s)
        except RuntimeError as e:
            for d in reversed(done):
                d.undo(order)
            return f"{order}: aborted ({e}); compensated {[d.name for d in reversed(done)]}"
    return f"{order}: completed"

print("1. saga: the third step fails")
payment, stock, shipping = Service("payment"), Service("stock"), Service("shipping", fail_on="o-2")
for o in ("o-1", "o-2"):
    print(" ", saga(o, [payment, stock, shipping]))
print("  states:", {s.name: s.state for s in (payment, stock, shipping)})

print("2. outbox: the order and the event are written in ONE local transaction")
db = {"orders": [], "outbox": []}
def place_order(order, crash_after_commit=False):
    db["orders"].append(order)
    db["outbox"].append({"id": f"evt-{order}", "type": "OrderPlaced", "sent": False})   # same transaction
    if crash_after_commit:
        raise SystemExit("crash after commit, before publishing")

broker, delivered = [], 0
def relay():
    """Publishes unsent events; a crash between publish and mark-as-sent causes a duplicate (at-least-once)."""
    for e in db["outbox"]:
        if not e["sent"]:
            broker.append(e["id"])
            e["sent"] = True

try:
    place_order("o-3", crash_after_commit=True)
except SystemExit as e:
    print("  ", e)
print("  order stored:", db["orders"], "| event waiting in the outbox:", [e["id"] for e in db["outbox"] if not e["sent"]])
relay()
db["outbox"][0]["sent"] = False                      # simulate: crash before mark-as-sent -> will be sent again
relay()
print("  broker received:", broker)

processed, effects = set(), []
for evt in broker:                                   # an idempotent consumer
    if evt in processed:
        continue
    processed.add(evt)
    effects.append(evt)
print("  consumer applied each event once:", effects)
```

```text
1. saga: the third step fails
  o-1: completed
  o-2: aborted (shipping failed for o-2); compensated ['stock', 'payment']
  states: {'payment': {'o-1': 'done', 'o-2': 'compensated'}, 'stock': {'o-1': 'done', 'o-2': 'compensated'}, 'shipping': {'o-1': 'done'}}
2. outbox: the order and the event are written in ONE local transaction
   crash after commit, before publishing
  order stored: ['o-3'] | event waiting in the outbox: ['evt-o-3']
  broker received: ['evt-o-3', 'evt-o-3']
  consumer applied each event once: ['evt-o-3']
```

### Разбор

- Сага: заказ `o-1` выполнен всеми тремя шагами. У `o-2` отказала доставка, и сага отменила склад и оплату в обратном порядке (`compensated ['stock', 'payment']`). Итоговые состояния показывают `compensated` у `o-2` в оплате и складе, а в доставке записи нет. Нет общей блокировки: пока шла сага, другой запрос мог увидеть «оплачено, но не доставлено». Этот промежуточный результат — цена саги против 2PC, где всё заморожено до решения.
- Компенсация — не откат: возврат денег — новая операция, которая сама может отказать, поэтому её делают идемпотентной и повторяют до успеха. Некоторые действия компенсировать нельзя (отправленное письмо), и их ставят в конец саги.
- Outbox: заказ и событие записаны одной локальной транзакцией, поэтому они не могут разойтись. Процесс упал до публикации, но событие осталось в «ящике» (`event waiting in the outbox`) и будет опубликовано после перезапуска. Без этой схемы заказ мог бы сохраниться без события или событие — без заказа.
- Публикация даёт «не менее одного раза»: в брокер событие пришло дважды. Потребитель с таблицей обработанных идентификаторов применил его один раз. Так эффект «ровно один раз» складывается из повторов и идемпотентности (см. [модуль 03](../03-communication/basics.ru.md)).

## Когда что использовать

| Подход | Подходит | Не подходит, лучше |
|---|---|---|
| одна транзакция в одной базе | данные в одном хранилище | данные в разных сервисах |
| 2PC | один владелец и короткие транзакции, нужна строгая атомарность | долгие операции, ненадёжный координатор |
| сага | длинные бизнес-процессы между сервисами | нельзя терпеть промежуточное состояние |
| outbox | запись данных и публикация события вместе | события не нужны |
| одна база на сервисы | связанные данные неразделимы | независимость команд важнее |

Сравнение: 2PC — «все или никто, пока координатор жив», сага — «все или откат, но с промежуточными состояниями». В микросервисах чаще выбирают сагу ([модуль о сагах](../../../microservices/modules/07-sagas-and-consistency/basics.ru.md)), а 2PC остаётся внутри баз данных и между близкими системами ([распределённые транзакции в системном дизайне](../../../system-design/modules/10-distributed-transactions/basics.ru.md)).

## Попробуйте сами

1. Сделайте так, чтобы отказывала оплата (первый шаг). Что компенсируется?
2. Уберите проверку `processed` у потребителя. Сколько эффектов получится?
3. Почему нельзя просто публиковать событие внутри обработчика, после записи в базу?

<details>
<summary>Ответы</summary>

1. Ничего: список выполненных шагов пуст, `compensated []`. Отказ первого шага не требует отката.
2. Два одинаковых эффекта: повторная доставка событий применяется дважды (например, два письма клиенту).
3. Процесс может упасть между записью и публикацией: заказ сохранён, события нет, и никто о нём не узнает. Запись события в той же транзакции убирает этот разрыв.

</details>

## Итоги

- Атомарная фиксация на нескольких узлах — 2PC: просто, но блокируется при отказе координатора.
- Сага — цепочка локальных транзакций с компенсациями; промежуточные состояния видны другим.
- Outbox записывает событие вместе с данными, а публикует отдельно, при этом возможны повторы.
- Потребитель идемпотентен: запоминает обработанные идентификаторы.

**Дальше:** транзакции работают над данными, которые находятся на нескольких узлах. Как разделить данные между узлами так, чтобы нагрузка была равномерной, — в модуле [«CRDT»](../11-crdt/basics.ru.md) о слиянии без координации, а затем в модуле [«Разделение и хеширование»](../12-partitioning-and-hashing/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md), [экспертная](expert.ru.md).

## Источники

- Gray, Lamport. Consensus on Transaction Commit, TODS 2006
- Skeen. Nonblocking Commit Protocols, SIGMOD 1981
- Garcia-Molina, Salem. Sagas, SIGMOD 1987
- Richardson. Pattern: Transactional outbox, microservices.io
- Kleppmann. Designing Data-Intensive Applications, глава 9 / chapter 9
