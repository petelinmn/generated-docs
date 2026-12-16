---
title: "CRDT и разрешение конфликтов: продвинутая теория"
lang: ru
track: distributed-systems
kind: module
doc: advanced
slug: 11-crdt
part: 2
tags: [crdt, conflict-resolution, last-write-wins, or-set, g-counter, operational-transformation, eventual-consistency, replication]
versions: "Python 3.14"
status: draft
updated: 2026-12-16
---

# CRDT и разрешение конфликтов: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Три закона слияния

Состояния CRDT образуют **полурешётку** (join-semilattice): слияние берёт наименьшую верхнюю границу. Достаточно трёх свойств — тогда порядок, повторы и группировка сообщений не влияют на результат.

```python
import random

def merge(x, y):
    return {k: max(x.get(k, 0), y.get(k, 0)) for k in x.keys() | y.keys()}

def add_merge(x, y):             # looks reasonable, is NOT a CRDT merge
    return {k: x.get(k, 0) + y.get(k, 0) for k in x.keys() | y.keys()}

def laws(m, trials=1000, seed=1):
    rng = random.Random(seed)
    def state():
        return {k: rng.randint(1, 9) for k in rng.sample("abc", rng.randint(1, 3))}
    bad = {"commutative": 0, "associative": 0, "idempotent": 0}
    for _ in range(trials):
        x, y, z = state(), state(), state()
        bad["commutative"] += m(x, y) != m(y, x)
        bad["associative"] += m(m(x, y), z) != m(x, m(y, z))
        bad["idempotent"] += m(x, x) != x
    return bad

print("max:", laws(merge))
print("sum:", laws(add_merge))
```

```text
max: {'commutative': 0, 'associative': 0, 'idempotent': 0}
sum: {'commutative': 0, 'associative': 0, 'idempotent': 1000}
```

Сложение коммутативно и ассоциативно, но не идемпотентно: повторная доставка меняет состояние. Что это значит на практике:

```python
def deliver(m, updates, seed):
    rng = random.Random(seed)
    msgs = updates + rng.sample(updates, 3)          # duplicates
    rng.shuffle(msgs)                                # reordering
    state = {}
    for u in msgs:
        state = m(state, u)
    return state

updates = [{"a": 1}, {"a": 2}, {"b": 1}, {"c": 5}, {"b": 3}]
for name, m in (("max", merge), ("sum", add_merge)):
    results = {tuple(sorted(deliver(m, updates, s).items())) for s in range(200)}
    print(name, "distinct final states:", len(results))
```

```text
max distinct final states: 1
sum distinct final states: 10
```

200 случайных порядков с дубликатами: `max` даёт одно состояние, сложение — 10.

## State-based и operation-based

| Подход | Что передаётся | Требование к доставке | Цена |
|---|---|---|---|
| State-based (CvRDT) | всё состояние | хоть как-нибудь и хоть когда-нибудь | большие сообщения |
| Operation-based (CmRDT) | операция | каждая ровно один раз по эффекту и в причинном порядке | нужна надёжная рассылка |
| Delta-state | изменённая часть состояния | как у state-based (с учётом причинности для некоторых типов) | сложнее реализация |

Конкурентные операции в operation-based CRDT обязаны коммутировать.

## PN-Counter и инварианты

```python
class PNCounter:
    def __init__(self, me):
        self.p, self.n = GCounter(me), GCounter(me)
    def inc(self): self.p.inc()
    def dec(self): self.n.inc()
    def merge(self, o):
        self.p.merge(o.p); self.n.merge(o.n)
    def value(self): return self.p.value() - self.n.value()

a, b = PNCounter("a"), PNCounter("b")
a.inc(); b.merge(a)              # stock is 1 on both replicas
a.dec(); b.dec()                 # both sell the last item while partitioned
a.merge(b); b.merge(a)
print("stock:", a.value(), b.value())
```

```text
stock: -1 -1
```

Обе реплики сошлись — на `-1`. Каждая проверяла остаток локально и была права. CRDT гарантирует **одинаковый** результат, а не **допустимый**. Инвариант между репликами требует координации: [консенсуса](../08-consensus-and-raft/basics.ru.md), транзакции или заранее разделённой квоты (escrow).

## Операционные преобразования

Для совместного редактирования текста исторически применяют **операционные преобразования** (operational transformation, OT): конкурентную операцию сдвигают с учётом уже применённой (если кто-то вставил символ левее, позиция удаления увеличивается на 1). Sequence CRDT (RGA, Yjs, Automerge) вместо этого дают каждому символу постоянный идентификатор. ⚠️ по литературе; запуском не проверялось.

## Как выбрать стратегию конфликтов

| Стратегия | Теряет данные | Когда подходит |
|---|---|---|
| LWW | да | кеш, «последнее увиденное», повторно вычисляемые значения |
| Siblings (вернуть все версии) | нет | приложение умеет слить само |
| CRDT | нет (в рамках семантики типа) | счётчики, множества, присутствие, совместное редактирование |
| Запретить конфликт (один лидер, консенсус) | нет | деньги, уникальность, остатки |

## Связанные материалы

- [Базовая](basics.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- Shapiro, Preguiça, Baquero, Zawirski. Conflict-free Replicated Data Types, SSS 2011
- Shapiro et al. A comprehensive study of Convergent and Commutative Replicated Data Types, INRIA RR-7506, 2011
- Ellis, Gibbs. Concurrency control in groupware systems, SIGMOD 1989
- Kleppmann. Designing Data-Intensive Applications, глава 5 / chapter 5
