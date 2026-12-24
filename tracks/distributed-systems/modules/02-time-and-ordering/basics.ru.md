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
updated: 2026-12-24
---

# Время и порядок событий: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Основы распределённых систем](../01-fundamentals/basics.ru.md) · **Время:** ~2 ч

На одной машине «раньше» и «позже» определяет один счётчик времени. В распределённой системе у каждой машины свои часы, и они расходятся. Как тогда узнать, что случилось раньше? Модуль показывает, почему физическим часам нельзя доверять для порядка событий, и вводит логические часы на Python 3.14. Вывод скопирован из запусков.

## О чём этот модуль

Покупатель добавил книгу в корзину на телефоне и ручку — на ноутбуке, оба устройства были без связи. Когда связь появилась, система должна решить, что в корзине. Если выбрать «последнюю запись по времени», одна из правок потеряется, потому что часы устройств расходятся. Модуль показывает, почему физическим часам нельзя доверять в порядке событий, и вводит порядок по причинности: отношение «произошло до», часы Лампорта и векторные часы, которые умеют обнаруживать одновременные правки. Сквозной пример — корзина заказа на двух устройствах. Опирается на [модуль 01](../01-fundamentals/basics.ru.md): узлы работают независимо, сообщения теряются и задерживаются, поэтому общего «сейчас» нет.

К концу модуля читатель умеет:

- объяснить, почему «последняя запись по времени» теряет данные при смещении часов;
- определить отношение «произошло до» и одновременность событий;
- сравнивать векторные часы и отличать «до», «после» и «одновременно»;
- слить одновременные правки вместо тихой потери одной из них.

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

## Аналогия: письма без дат

Два человека правят общий документ и пересылают друг другу копии по почте. Если сверять правки по штампам на конвертах, ошибёмся: у одного часы спешат. Надёжнее вести счётчик «моя правка № и сколько правок соседа я видел». Если вы видели все правки соседа, ваша копия новее. Если нет ни у кого — правки шли параллельно, и копии нужно сливать, а не выбирать одну. Такой счётчик и есть векторные часы.

```mermaid
flowchart TD
    A["phone: book, clock (1,0)"] --> C{compare clocks}
    B["laptop: pen, clock (0,1)"] --> C
    C -->|"before / after"| N[take the newer cart]
    C -->|concurrent| M[merge: book + pen]
    C -->|"LWW by wall clock"| L[keeps one cart: pen is lost]
```

## Сценарий: корзина на двух устройствах

`Replica` хранит набор товаров и вектор часов: по одному счётчику на реплику, который растёт при каждой локальной правке. `compare` сравнивает два вектора. `sync_lww` выбирает корзину по штампу времени, `sync_vector` — по векторам: новую берёт целиком, одновременные правки объединяет. Часы ноутбука отстают на две секунды, поэтому его более поздняя правка получает меньший штамп. Скрипт `cart.py` использует только стандартную библиотеку (Python 3.13):

```python
def compare(x, y):
    le, ge = all(a <= b for a, b in zip(x, y)), all(a >= b for a, b in zip(x, y))
    return "equal" if le and ge else "before" if le else "after" if ge else "concurrent"

class Replica:
    """A cart replica: items plus a vector clock (one counter per replica)."""
    def __init__(self, idx, n=2):
        self.idx, self.items, self.clock = idx, set(), [0] * n
    def add(self, item):
        self.items.add(item)
        self.clock[self.idx] += 1
    def state(self):
        return set(self.items), tuple(self.clock)

def sync_lww(a_ts, b_ts, a, b):
    """Last-write-wins by wall-clock time: the whole cart of the newer timestamp replaces the other."""
    return a if a_ts > b_ts else b

def sync_vector(a, b):
    """Compare vector clocks: take the newer cart, or merge when the edits are concurrent."""
    (ia, ca), (ib, cb) = a.state(), b.state()
    verdict = compare(ca, cb)
    if verdict in ("equal", "after"):
        return ia, verdict
    if verdict == "before":
        return ib, verdict
    return ia | ib, verdict                      # concurrent: keep both edits

phone, laptop = Replica(0), Replica(1)
phone.add("book")                                # an edit on the phone ...
laptop.add("pen")                                # ... and an edit on the laptop, while offline
print("phone :", phone.state())
print("laptop:", laptop.state())

# the laptop's clock is 2 seconds behind, so its later edit has the smaller timestamp
winner = sync_lww(a_ts=1002.0, b_ts=1000.5, a=phone.state()[0], b=laptop.state()[0])
print("LWW keeps:", sorted(winner), "-> the pen is lost")

merged, verdict = sync_vector(phone, laptop)
print("vector clocks say:", verdict, "-> merged cart:", sorted(merged))

# after the merge both replicas continue from the merged state
joined = [max(a, b) for a, b in zip(phone.clock, laptop.clock)]
for r in (phone, laptop):                        # separate copies: replicas must not share state
    r.items, r.clock = set(merged), list(joined)
laptop.add("ink")
print("later edit:", sync_vector(phone, laptop)[1], "->", sorted(sync_vector(phone, laptop)[0]))
```

```text
phone : ({'book'}, (1, 0))
laptop: ({'pen'}, (0, 1))
LWW keeps: ['book'] -> the pen is lost
vector clocks say: concurrent -> merged cart: ['book', 'pen']
later edit: before -> ['book', 'ink', 'pen']
```

### Разбор

- Перед синхронизацией у телефона состояние `({book}, (1, 0))`, у ноутбука `({pen}, (0, 1))`. Каждая реплика увеличила только свой счётчик: они не видели правок друг друга.
- `LWW keeps: ['book']`: ноутбук правил позже по настоящему времени, но его часы отстают, штамп 1000.5 меньше 1002.0, и корзина целиком заменена телефонной. Ручка потеряна без ошибки и без следа. Это не редкий случай: смещения часов в миллисекунды и секунды обычны, и любая политика «побеждает больший штамп» теряет данные.
- Векторы `(1, 0)` и `(0, 1)` несравнимы: ни один не меньше другого покомпонентно, и `compare` возвращает `concurrent`. Это не «ничья по времени», а установленный факт: правки не знали друг о друге. Сервер знает, что есть конфликт, и объединяет наборы: `[book, pen]`.
- После слияния обе реплики получают копии объединённого состояния и объединённого вектора (копии, а не общие объекты: иначе правка одной «исправила» бы другую, и конфликт не определялся бы). Правка `ink` на ноутбуке дала `before` для телефона: теперь телефон просто отстаёт, и берётся состояние ноутбука целиком.
- Часы Лампорта дают меньше: из `a → b` следует `L(a) < L(b)`, но обратное неверно, поэтому по ним нельзя отличить одновременные события от упорядоченных. Векторные часы это умеют, но стоят одного счётчика на участника. Выбор между ними — компромисс между размером метки и точностью.

## Когда что использовать

| Подход | Подходит | Не подходит, лучше |
|---|---|---|
| время по штампу (LWW) | кэши, метрики, где потеря допустима | корзины, документы, платежи |
| часы Лампорта | единый порядок событий, журнал | нужно знать, были ли правки одновременными |
| векторные часы | обнаружение конфликтов правок | тысячи участников: вектор слишком велик |
| единый сервер (одна очередность) | допустима единая точка записи | офлайн-правки и несколько регионов |
| CRDT ([модуль 11](../11-crdt/basics.ru.md)) | автоматическое слияние без конфликтов | операции, которые нельзя сделать коммутативными |

Сравнение: векторные часы — то же, что ветки в Git. Если одна история содержит другую, делается перемотка вперёд; если ветки разошлись, нужно слияние (merge). Часы по штампу — «берём файл с последней датой изменения», что в Git никто не делает именно из-за потери правок. Реализация в базах: [Dynamo и безлидерная репликация](../13-dynamo-and-leaderless/basics.ru.md).

## Попробуйте сами

1. Вызовите `sync_vector` для двух свежих реплик без правок. Что вернётся?
2. Добавьте товар только на первую реплику и сравните `sync_vector(a, b)` и `sync_vector(b, a)`.
3. Удалите «book» на телефоне (уберите из набора и увеличьте счётчик), а на ноутбуке добавьте «pen», и синхронизируйте. Что будет в корзине?

<details>
<summary>Ответы</summary>

1. `(set(), 'equal')`: векторы равны, различий нет.
2. `after` и `before`: результат зависит от порядка аргументов, и в обоих случаях берётся правка с большим вектором.
3. `{book, pen}` с вердиктом `concurrent`: объединение возвращает удалённый товар. Для удалений нужны метки удаления или CRDT ([модуль 11](../11-crdt/basics.ru.md)).

</details>

## Итоги

- Физические часы расходятся; выбор по штампу теряет более позднюю правку.
- Порядок задаётся причинностью: `a → b`; события без причинной связи одновременны.
- Часы Лампорта дают согласованный порядок, но не различают одновременность.
- Векторные часы обнаруживают конфликт; конфликт нужно слить, а не выбрать победителя.

**Дальше:** вектор позволяет узнать, что узел отстал, но как узнать, что узел вообще не работает? Это тема модуля [«Обнаружение отказов»](../04-failure-detection/basics.ru.md). А как узлы обмениваются сообщениями — в модуле [«Связь»](../03-communication/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md), [экспертная](expert.ru.md).

## Источники

- Lamport. Time, Clocks, and the Ordering of Events in a Distributed System, CACM 1978
- Fidge. Timestamps in Message-Passing Systems That Preserve the Partial Ordering, 1988
- Mattern. Virtual Time and Global States of Distributed Systems, 1989
- Kulkarni et al. Logical Physical Clocks and Consistent Snapshots in Globally Distributed Databases, 2014
- Martin Kleppmann. Designing Data-Intensive Applications, chapter 8 (O'Reilly)
- RFC 5905: Network Time Protocol Version 4
