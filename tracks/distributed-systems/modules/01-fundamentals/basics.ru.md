---
title: "Основы распределённых систем: базовая теория"
lang: ru
track: distributed-systems
kind: module
doc: basics
slug: 01-fundamentals
part: 1
tags: [distributed-systems, failure-models, partial-failure, idempotency, tail-latency, availability, timeout, fallacies-of-distributed-computing]
versions: "Python 3.14"
status: draft
updated: 2026-12-15
---

# Основы распределённых систем: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Сети](../../../networks/overview.ru.md) (общее представление) · **Время:** ~2 ч

Программа на одной машине либо работает, либо падает целиком. Распределённая система — набор машин, общающихся по сети, — ведёт себя иначе: часть узлов может работать, часть — нет, сообщения теряются, задерживаются и дублируются, а определить, что случилось, часто **невозможно**. Этот модуль объясняет, почему это трудно, на симуляциях Python 3.14 (с фиксированным начальным значением генератора, поэтому числа воспроизводимы). Вывод скопирован из запусков.

## Частичный отказ

На одной машине отказ — «всё или ничего». В распределённой системе возможен **частичный отказ** (partial failure): один узел упал, другой медленный, сеть между третьим и четвёртым разорвана, а остальное работает. Хуже того, отказы **недетерминированы**: один и тот же запрос то проходит, то нет.

Главная трудность: клиент отправил запрос и не получил ответа. Что случилось?

1. запрос потерян — работа не выполнена;
2. сервер выполнил работу, но ответ потерян — работа **выполнена**;
3. сервер ещё работает или завис — ответ придёт позже;
4. сервер упал.

С точки зрения клиента все четыре случая выглядят одинаково: **таймаут**. Проверим на симуляции сети, теряющей 10% сообщений в каждую сторону:

```python
import random

class Server:
    def __init__(self):
        self.balance, self.executed, self.seen = 1000, 0, {}

    def withdraw(self, amount, request_id=None):
        if request_id is not None and request_id in self.seen:      # idempotent: a repeated request is answered, not executed again
            return self.seen[request_id]
        self.balance -= amount
        self.executed += 1
        if request_id is not None:
            self.seen[request_id] = "ok"
        return "ok"

def call(server, amount, rng, loss=0.1, request_id=None):
    """The network may lose the request or the response. The client only sees "ok" or "timeout"."""
    if rng.random() < loss:
        return "timeout"                                            # the request was lost: nothing happened
    server.withdraw(amount, request_id)
    if rng.random() < loss:
        return "timeout"                                            # the response was lost: the work WAS done
    return "ok"
```

```python
# (Server, call from above)
rng = random.Random(7)
server, outcomes = Server(), {"ok": 0, "timeout": 0}
for _ in range(1000):
    outcomes[call(server, 1, rng)] += 1
timeouts_but_done = server.executed - outcomes["ok"]
print("calls: 1000   ok:", outcomes["ok"], "  timeouts:", outcomes["timeout"])
print("withdrawals actually executed:", server.executed)
print("timeouts where the work WAS done:", timeouts_but_done, "of", outcomes["timeout"])
```

```text
calls: 1000   ok: 800   timeouts: 200
withdrawals actually executed: 896
timeouts where the work WAS done: 96 of 200
```

Из 1000 вызовов 200 завершились таймаутом, но сервер выполнил 896 списаний, а успешных ответов клиент получил 800. Значит, в **96 из 200** таймаутов работа была выполнена: клиент не знает, выполнена она или нет.

## Повтор опасен без идемпотентности

Самое простое решение — повторять запрос, пока не придёт «ok». Но повтор после потери **ответа** выполнит работу дважды:

```python
# (Server, call from above)
def pay_with_retries(request_id=None, n=1000, seed=7):
    rng, server = random.Random(seed), Server()
    for i in range(n):
        while call(server, 1, rng, request_id=None if request_id is None else i) != "ok":
            pass                                                    # retry until we see "ok"
    return server

naive = pay_with_retries()
safe = pay_with_retries(request_id=True)
print("naive retries : 1000 payments requested, withdrawn =", naive.executed, " balance =", naive.balance)
print("with request id: 1000 payments requested, withdrawn =", safe.executed, " balance =", safe.balance)
```

```text
naive retries : 1000 payments requested, withdrawn = 1107  balance = -107
with request id: 1000 payments requested, withdrawn = 1000  balance = 0
```

Наивные повторы списали 1107 раз вместо 1000, и баланс ушёл в минус (−107). Если у запроса есть уникальный **идентификатор**, а сервер запоминает уже обработанные, повтор безвреден: 1000 списаний, баланс 0. Это свойство называется **идемпотентностью** (idempotency): повторное выполнение даёт тот же результат, что одно. Подробнее — в [модуле 03](../03-communication/basics.ru.md).

## Хвостовая задержка и веер запросов

Пользовательский запрос часто обращается к десяткам сервисов. Если каждый вызов медленный с вероятностью 1%, то запрос с веером в 100 вызовов окажется медленным почти всегда:

```python
import random
rng = random.Random(1)
P_SLOW = 0.01                                    # each backend call is slow (>1 s) with probability 1%
def request(fanout):
    return any(rng.random() < P_SLOW for _ in range(fanout))
for fanout in (1, 10, 100):
    slow = sum(request(fanout) for _ in range(20_000)) / 20_000
    print(f"fan-out {fanout:>3}: share of slow user requests = {slow:6.3f}   (theory {1 - (1 - P_SLOW) ** fanout:.3f})")
```

```text
fan-out   1: share of slow user requests =  0.011   (theory 0.010)
fan-out  10: share of slow user requests =  0.095   (theory 0.096)
fan-out 100: share of slow user requests =  0.631   (theory 0.634)
```

При веере 1 медленных запросов около 1%, при веере 10 — около 9,5%, при веере 100 — **63%** (теория: 1 − 0,99ⁿ). Поэтому в распределённых системах важна не средняя, а **хвостовая задержка** (tail latency): редкие медленные вызовы доминируют, когда их много.

## Доступность: цепочка и резервирование

```python
def serial(*a):                                  # all components must work
    r = 1.0
    for x in a: r *= x
    return r
def parallel(*a):                                # it is enough that one works
    r = 1.0
    for x in a: r *= (1 - x)
    return 1 - r
print("3 services in a chain, each 99.9%       :", f"{serial(.999, .999, .999):.5f}")
print("one 99% server                          :", f"{.99:.5f}")
print("three independent 99% replicas (any one) :", f"{parallel(.99, .99, .99):.6f}")
minutes = lambda a: (1 - a) * 365 * 24 * 60
print("downtime per year, 99.9% chain of 3      :", round(minutes(serial(.999, .999, .999))), "min")
print("downtime per year, 3 replicas of 99%     :", round(minutes(parallel(.99, .99, .99)), 1), "min")
```

```text
3 services in a chain, each 99.9%       : 0.99700
one 99% server                          : 0.99000
three independent 99% replicas (any one) : 0.999999
downtime per year, 99.9% chain of 3      : 1575 min
downtime per year, 3 replicas of 99%     : 0.5 min
```

Три последовательных сервиса по 99,9% дают всего 99,7% (около 1575 минут простоя в год): надёжность цепочки **ниже** любого звена. Три независимые реплики по 99% дают 99,9999% (около 0,5 минуты в год): резервирование повышает доступность. Но «независимые» — сильное допущение: общие причины (одна стойка, одно обновление, один баг) делают отказы зависимыми.

## Что запомнить

- Распределённую систему отличают частичные отказы и ненадёжная сеть.
- Таймаут не говорит, выполнена ли работа; решение — идемпотентные запросы.
- Хвостовая задержка нарастает с веером запросов.
- Цепочка зависимостей снижает доступность, независимые реплики повышают её.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md), [экспертная](expert.ru.md).

## Источники

- Deutsch, Gosling. The Eight Fallacies of Distributed Computing (Sun Microsystems, 1994–97)
- Martin Kleppmann. Designing Data-Intensive Applications, chapter 8 (O'Reilly)
- Dean, Barroso. The Tail at Scale, Communications of the ACM, 2013
- Chandra, Toueg. Unreliable Failure Detectors for Reliable Distributed Systems, JACM 1996
- Python: random
- Lamport. Distribution (email, 1987)
