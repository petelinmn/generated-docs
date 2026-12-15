---
title: "Время и порядок событий: базовая теория"
lang: ru
track: distributed-systems
kind: module
doc: basics
slug: 02-time-and-ordering
part: 1
tags: [logical-clocks, lamport-clock, vector-clock, hybrid-logical-clock, happens-before, clock-skew, last-write-wins, causality, ntp]
versions: "Python 3.14"
status: draft
updated: 2026-12-15
---

# Время и порядок событий: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Основы распределённых систем](../01-fundamentals/basics.ru.md) · **Время:** ~2 ч

На одной машине «раньше» и «позже» определяет один счётчик времени. В распределённой системе у каждой машины свои часы, и они расходятся. Как тогда узнать, что случилось раньше? Модуль показывает, почему физическим часам нельзя доверять для порядка событий, и вводит логические часы на Python 3.14. Вывод скопирован из запусков.

## Физические часы и их смещение

Часы разных машин отличаются (смещение, skew) и «убегают» (дрейф, drift); синхронизация по протоколу [NTP](https://www.rfc-editor.org/rfc/rfc5905) даёт точность порядка миллисекунд, но не нуль и может «отодвинуть» время назад. Если по меткам времени выбирать «последнюю запись» (last-write-wins, LWW), получим потерю данных:

```python
class Node:
    """A node whose clock is off by `skew` milliseconds from true time."""
    def __init__(self, name, skew):
        self.name, self.skew = name, skew
    def now(self, true_time):
        return true_time + self.skew

store = {}                                           # key -> (timestamp, value): last-write-wins by timestamp
def lww_write(key, value, ts):
    if key not in store or ts > store[key][0]:
        store[key] = (ts, value)
```

```python
# (Node, store, lww_write from above)
a, b = Node("A", skew=+50), Node("B", skew=0)        # A's clock runs 50 ms ahead
lww_write("x", "from A (true time 1000)", a.now(1000))
lww_write("x", "from B (true time 1020, later)", b.now(1020))
print("stored:", store["x"])
print("the later write in real time was lost:", store["x"][1].startswith("from A"))
```

```text
stored: (1050, 'from A (true time 1000)')
the later write in real time was lost: True
```

Узел A с часами на 50 мс вперёд записал значение в истинный момент 1000, узел B — **позже**, в момент 1020. Но метка A (1050) больше метки B (1020), и хранилище оставило **более раннюю** запись: поздняя запись потеряна. Физические часы не дают надёжного порядка событий на разных машинах.

## Отношение «произошло до»

Лэмпорт предложил отказаться от физического времени и определить порядок по причинности. Событие *a* **произошло до** *b* (`a → b`), если:

1. *a* и *b* на одном процессе и *a* раньше;
2. *a* — отправка сообщения, *b* — его получение;
3. транзитивность: `a → c` и `c → b` ⇒ `a → b`.

Если ни `a → b`, ни `b → a`, события **конкурентны** (concurrent): они не могли влиять друг на друга. Конкурентность — не «в одно время», а «без причинной связи».

## Часы Лэмпорта

Каждый процесс хранит счётчик: увеличивает его на каждом событии, отправляет с сообщением, а при получении берёт `max(свой, пришедший) + 1`.

```python
class Lamport:
    """Lamport logical clock: tick on every local event; on receive take max(local, message) + 1."""
    def __init__(self): self.t = 0
    def local(self):
        self.t += 1
        return self.t
    def send(self):
        return self.local()                          # the message carries the timestamp of the send event
    def receive(self, msg_t):
        self.t = max(self.t, msg_t) + 1
        return self.t
```

```python
# (Lamport from above)
p, q, r = Lamport(), Lamport(), Lamport()
a1 = p.local()                       # event a on P
m  = p.send()                        # P sends a message to Q
b1 = q.receive(m)                    # Q receives it: a -> b
c1 = r.local(); c2 = r.local(); c3 = r.local(); c4 = r.local()      # R does four unrelated local events
print("a (P) =", a1, " send =", m, " receive on Q =", b1)
print("R's events:", c1, c2, c3, c4)
print("a happened before b, and L(a) < L(b):", a1 < b1)
print("c4 (R) has a larger stamp than b (Q), but they are concurrent:", c4 > b1)
```

```text
a (P) = 1  send = 2  receive on Q = 3
R's events: 1 2 3 4
a happened before b, and L(a) < L(b): True
c4 (R) has a larger stamp than b (Q), but they are concurrent: True
```

Событие `a` на P получило 1, отправка — 2, получение на Q — 3: `a → b` и `L(a) < L(b)`. Но обратное неверно: у события `c4` на R метка 4 больше, чем у `b` (3), хотя они **конкурентны**. Правило: из `a → b` следует `L(a) < L(b)`, но из `L(a) < L(b)` **не** следует `a → b`.

Чтобы получить **полный порядок**, ничьи разрешают номером процесса:

```python
events = [(3, "P"), (3, "Q"), (1, "R"), (2, "P"), (2, "Q")]   # (Lamport stamp, process id)
print(sorted(events))
```

```text
[(1, 'R'), (2, 'P'), (2, 'Q'), (3, 'P'), (3, 'Q')]
```

Такой порядок согласован с причинностью, но произвольно упорядочивает конкурентные события (подробнее — в [модуле 08](../08-consensus-and-raft/overview.ru.md)).

## Векторные часы

Чтобы **распознавать** конкурентность, каждый процесс хранит вектор счётчиков — по одному на процесс:

```python
class VClock:
    """Vector clock: one counter per process. v1 happened-before v2 iff v1 <= v2 componentwise and v1 != v2."""
    def __init__(self, pid, n):
        self.pid, self.v = pid, [0] * n
    def local(self):
        self.v[self.pid] += 1
        return tuple(self.v)
    def receive(self, other):
        self.v = [max(a, b) for a, b in zip(self.v, other)]
        return self.local()

def compare(x, y):
    le, ge = all(a <= b for a, b in zip(x, y)), all(a >= b for a, b in zip(x, y))
    return "equal" if le and ge else "before" if le else "after" if ge else "concurrent"
```

```python
# (VClock, compare from above)
P, Q, R = VClock(0, 3), VClock(1, 3), VClock(2, 3)
a = P.local()                        # (1,0,0)
send = P.local()                     # (2,0,0)  P sends to Q
b = Q.receive(send)                  # (2,1,0)
c = R.local()                        # (0,0,1)  unrelated event on R
print("a    =", a)
print("b    =", b)
print("c    =", c)
print("a vs b:", compare(a, b))
print("b vs c:", compare(b, c))
print("c vs a:", compare(c, a))
```

```text
a    = (1, 0, 0)
b    = (2, 1, 0)
c    = (0, 0, 1)
a vs b: before
b vs c: concurrent
c vs a: concurrent
```

`a = (1,0,0)` и `b = (2,1,0)`: `a ≤ b` покомпонентно, поэтому `a` **до** `b`. А `b = (2,1,0)` и `c = (0,0,1)` несравнимы — события **конкурентны**. Вектор позволяет обнаружить конфликт (две конкурентные записи одного ключа), а не молча выбрать одну.

## Что запомнить

- Физические часы расходятся; LWW по меткам времени может потерять более позднюю запись.
- `a → b` — причинный порядок; конкурентные события не связаны причинно.
- Часы Лэмпорта: `a → b ⇒ L(a) < L(b)`, но не наоборот.
- Векторные часы различают «до», «после» и «конкурентно».

## Связанные материалы

- [Продвинутая теория](advanced.ru.md), [экспертная](expert.ru.md).

## Источники

- Lamport. Time, Clocks, and the Ordering of Events in a Distributed System, CACM 1978
- Fidge. Timestamps in Message-Passing Systems That Preserve the Partial Ordering, 1988
- Mattern. Virtual Time and Global States of Distributed Systems, 1989
- Kulkarni et al. Logical Physical Clocks and Consistent Snapshots in Globally Distributed Databases, 2014
- Martin Kleppmann. Designing Data-Intensive Applications, chapter 8 (O'Reilly)
- RFC 5905: Network Time Protocol Version 4
