---
title: "Основы репликации: базовая теория"
lang: ru
track: distributed-systems
kind: module
doc: basics
slug: 05-replication-basics
part: 1
tags: [replication, primary-backup, chain-replication, quorum, split-brain, fencing-token, state-machine-replication, read-quorum, write-quorum]
versions: "Python 3.14"
status: draft
updated: 2026-12-24
---

# Основы репликации: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Основы распределённых систем](../01-fundamentals/basics.ru.md), [Обнаружение сбоев](../04-failure-detection/basics.ru.md) · **Время:** ~2 ч

**Репликация** (replication) — хранение копий данных на нескольких узлах. Зачем: пережить отказ узла (**доступность**), читать с ближайшей или менее нагруженной копии (**скорость и масштаб чтения**). Цена: копии нужно **синхронизировать**, а это и есть трудная часть. Модуль разбирает три базовые схемы — primary-backup, цепочечную репликацию и кворумы — и опасность «расщепления мозга». Вывод скопирован из симуляций на Python 3.14. Реальные эксперименты с репликацией PostgreSQL — в [модуле 11 «Устройство баз данных»](../../../databases-internals/modules/11-replication/basics.ru.md).

## О чём этот модуль

Хранить заказы на одном узле опасно: его отказ уничтожит данные и остановит магазин. Репликация держит копии на нескольких узлах: для выживания при отказе, для чтения с ближайшей копии и для распределения нагрузки. Цена — копии должны оставаться согласованными. Модуль показывает схему «ведущий и ведомые» в трёх режимах подтверждения записи, потерю подтверждённых записей при отказе ведущего и устаревшие чтения с отстающей копии; затем кворумы, которые обходятся без выделенного ведущего. Сквозной пример — журнал заказов магазина. Опирается на [модуль 01](../01-fundamentals/basics.ru.md) (подтверждение записи может быть потеряно) и [модуль 04](../04-failure-detection/basics.ru.md) (отказ ведущего замечают с задержкой и с ошибками).

К концу модуля читатель умеет:

- сравнить синхронную, полусинхронную и асинхронную репликацию по потере данных и задержке;
- объяснить устаревшие чтения с копии и способ их избежать;
- вывести условие кворума `W + R > N` и посчитать, сколько отказов оно переживает;
- выбрать режим под требования к потере данных.

## Primary-backup (ведущий и ведомые)

Один узел — **ведущий** (primary, leader) — принимает все записи, пересылает их **ведомым** (backups, followers, replicas). Читать можно с ведущего (всегда свежо) или с ведомых (быстрее и масштабируемо, но возможно устаревшее).

| Режим | Когда ведущий подтверждает запись | Если ведущий упал |
|---|---|---|
| синхронный | после того как её применили ведомые | потери нет, но запись ждёт самого медленного ведомого |
| асинхронный | сразу, пересылка идёт фоном | подтверждённые записи могут пропасть |
| полусинхронный | после подтверждения от части ведомых | потеря исключена при одном отказе |

На реальном PostgreSQL 17.5 асинхронная репликация потеряла 2 из 10 подтверждённых записей, синхронная — ни одной ([модуль 11 «Устройство баз данных»](../../../databases-internals/modules/11-replication/basics.ru.md)).

## Кворумы

Вместо ведущего можно записывать на **часть** реплик и читать с **части**. Пусть реплик `N`; запись подтверждается, когда её приняли `W` реплик; чтение опрашивает `R` реплик и берёт **наиболее новую** версию. Если `W + R > N`, любые множества записи и чтения **пересекаются**, и читатель увидит последнюю подтверждённую запись.

```python
import random
from itertools import combinations

class Replica:
    def __init__(self): self.version, self.value, self.up = 0, None, True

class QuorumStore:
    """N replicas. A write goes to W of the live replicas, a read asks R of the live replicas and takes the newest version."""
    def __init__(self, n, w, r, seed=0):
        self.replicas, self.n, self.w, self.r, self.rng, self.version = [Replica() for _ in range(n)], n, w, r, random.Random(seed), 0

    def live(self): return [x for x in self.replicas if x.up]

    def write(self, value):
        targets = self.rng.sample(self.live(), self.w) if len(self.live()) >= self.w else None
        if targets is None: return False                           # not enough live replicas: the write is refused
        self.version += 1
        for t in targets: t.version, t.value = self.version, value
        return True

    def read(self):
        if len(self.live()) < self.r: return None
        asked = self.rng.sample(self.live(), self.r)
        return max(asked, key=lambda x: x.version)                 # newest version among the answers

def stale_read_rate(n, w, r, trials=20_000, seed=1):
    s, stale = QuorumStore(n, w, r, seed), 0
    for i in range(trials):
        s.write(i)
        got = s.read()
        stale += got.value != i
    return stale / trials
```

```python
# (QuorumStore, stale_read_rate from above)
for n, w, r in ((3, 1, 1), (3, 2, 1), (3, 1, 2), (3, 2, 2), (5, 3, 3), (5, 2, 2)):
    print(f"N={n} W={w} R={r}   W+R>N: {str(w + r > n):5}   share of stale reads: {stale_read_rate(n, w, r):.3f}")
```

```text
N=3 W=1 R=1   W+R>N: False   share of stale reads: 0.669
N=3 W=2 R=1   W+R>N: False   share of stale reads: 0.335
N=3 W=1 R=2   W+R>N: False   share of stale reads: 0.334
N=3 W=2 R=2   W+R>N: True    share of stale reads: 0.000
N=5 W=3 R=3   W+R>N: True    share of stale reads: 0.000
N=5 W=2 R=2   W+R>N: False   share of stale reads: 0.292
```

Доля устаревших чтений (после каждой записи сразу читаем):

- `N=3, W=1, R=1`: 67% устаревших;
- `W=2, R=1` и `W=1, R=2` (`W+R = N`): по 33%;
- `W=2, R=2` (`W+R = 4 > 3`): **0**;
- `N=5, W=3, R=3`: 0; `N=5, W=2, R=2` (`W+R = N−1`): 29%.

Условие `W + R > N` — это не вероятностная оценка, а гарантия пересечения. Проверим перебором всех подмножеств:

```python
# (combinations from above)
def always_overlap(n, w, r):
    return all(set(a) & set(b) for a in combinations(range(n), w) for b in combinations(range(n), r))
print(" N  W  R | overlap guaranteed | writes survive failures of | reads survive failures of")
for w, r in ((1, 5), (2, 4), (3, 3), (4, 2), (5, 1), (2, 2), (3, 2)):
    print(f" 5  {w}  {r} | {str(always_overlap(5, w, r)):18} | {5 - w:>26} | {5 - r:>25}")
```

```text
 N  W  R | overlap guaranteed | writes survive failures of | reads survive failures of
 5  1  5 | True               |                          4 |                         0
 5  2  4 | True               |                          3 |                         1
 5  3  3 | True               |                          2 |                         2
 5  4  2 | True               |                          1 |                         3
 5  5  1 | True               |                          0 |                         4
 5  2  2 | False              |                          3 |                         3
 5  3  2 | False              |                          2 |                         3
```

При `N=5` все пары с `W + R = 6` гарантируют пересечение; `W=2, R=2` и `W=3, R=2` — нет. Видна и цена: чем больше `W`, тем меньше отказов переживает **запись** (`N − W`), чем больше `R` — тем меньше переживает **чтение**. Популярная конфигурация — `W = R = ⌊N/2⌋ + 1` (большинство), она переживает `⌊(N−1)/2⌋` отказов и записи, и чтения:

```python
# (QuorumStore from above)
s = QuorumStore(5, 3, 3, seed=2)
for i in range(1000):
    s.write(i)
    s.replicas[i % 5].up = False                                   # two replicas are down at any moment...
    s.replicas[(i + 1) % 5].up = False
    got = s.read()
    assert got is not None and got.value == i, i
    for x in s.replicas: x.up = True
print("1000 writes and reads with 2 of 5 replicas down each time: always the latest value")
s.replicas[0].up = s.replicas[1].up = s.replicas[2].up = False     # three down: only 2 live < W = 3
print("write with 3 of 5 down accepted:", s.write("x"))
```

```text
1000 writes and reads with 2 of 5 replicas down each time: always the latest value
write with 3 of 5 down accepted: False
```

При `N=5, W=R=3` и двух недоступных репликах каждый раз (разных) чтение вернуло последнюю запись 1000 раз из 1000. Когда недоступны три реплики, запись **отклоняется** (`False`): живых меньше `W`.

## Что запомнить

- Репликация даёт доступность и масштаб чтения ценой синхронизации копий.
- Синхронная репликация не теряет данные, но медленнее; асинхронная быстрее, но может потерять.
- Кворумы: `W + R > N` гарантирует пересечение записи и чтения.
- Большинство `W = R = ⌊N/2⌋ + 1` переживает отказ меньшинства.

## Аналогия: журнал, переписываемый в несколько тетрадей

Секретарь записывает заказы в главную тетрадь и переписывает их в две запасные. Он может сказать клиенту «принято» сразу после записи в главную (быстро, но если главную украдут, последние записи пропадут), после первой запасной (почти надёжно) или после обеих (надёжно, но клиент ждёт самого медленного переписчика). А кто-то, читающий запасную тетрадь, может не увидеть то, что секретарь только что записал в главную.

```mermaid
flowchart LR
    C[client] -->|write| P[primary]
    P -->|replicate| B1[backup 1]
    P -->|replicate| B2[backup 2]
    P -.->|ack after: 0 = async, 1 = semi, 2 = sync| C
    R[reader] -->|may be stale| B2
```

## Сценарий: отказ ведущего при трёх режимах подтверждения

`Cluster` содержит ведущего `P` и двух ведомых; запись добавляется в журнал ведущего, а доставка на ведомых ставится в очередь. Режим определяет, сколько доставок клиент дожидается до ответа «ок»: `sync` — две, `semi` — одну, `async` — ни одной. Фоновая репликация медленнее записи: за каждую запись успевает одна доставка. Затем ведущий «умирает», новым ведущим становится ведомый с самым длинным журналом, и считается, какие подтверждённые записи пропали. Скрипт `pb.py` использует только стандартную библиотеку (Python 3.13):

```python
class Node:
    def __init__(self, name):
        self.name, self.log = name, []

class Cluster:
    """A primary and two backups. mode: 'sync' (all backups), 'semi' (one backup), 'async' (none)."""
    def __init__(self, mode):
        self.mode = mode
        self.primary, self.backups = Node("P"), [Node("B1"), Node("B2")]
        self.pending = []                            # (backup, value) deliveries still in flight
        self.acked = []                              # writes the client was told are done

    def write(self, value, background=True):
        self.primary.log.append(value)
        mine = [(b, value) for b in self.backups]
        self.pending += mine
        need = {"sync": 2, "semi": 1, "async": 0}[self.mode]
        for item in mine[:need]:                     # the client waits only for this many deliveries
            self.pending.remove(item)
            item[0].log.append(value)
        self.acked.append(value)                     # now the client gets "ok"
        if background:
            self.background()

    def background(self):
        """Replication in the background is slower than the writes: one delivery per write."""
        if self.pending:
            b, v = self.pending.pop(0)
            b.log.append(v)

    def crash_primary(self):
        """The primary dies; the backup with the longest log becomes the new primary."""
        self.pending.clear()                         # in-flight messages from the dead primary are lost
        return max(self.backups, key=lambda b: len(b.log))

for mode in ("async", "semi", "sync"):
    c = Cluster(mode)
    for i in range(1, 6):
        c.write(f"order-{i}")
    new_primary = c.crash_primary()
    lost = [w for w in c.acked if w not in new_primary.log]
    print(f"{mode:5}: acknowledged {len(c.acked)}, new primary {new_primary.name} has {len(new_primary.log)}, lost {lost}")

# reads from a lagging backup: read-your-writes
c = Cluster("async")
c.write("cart: book", background=False)
stale = c.backups[0].log[-1:] or ["(nothing yet)"]
print("read from backup right after the write:", stale)
c.background()
print("read from backup after replication:", c.backups[0].log[-1:])
```

```text
async: acknowledged 5, new primary B1 has 3, lost ['order-4', 'order-5']
semi : acknowledged 5, new primary B1 has 5, lost []
sync : acknowledged 5, new primary B1 has 5, lost []
read from backup right after the write: ['(nothing yet)']
read from backup after replication: ['cart: book']
```

### Разбор

- `async`: клиенту сказали «принято» пять раз, но новый ведущий знает только три записи: `order-4` и `order-5` потеряны, хотя были подтверждены. Это цена скорости: ответ дан до того, как запись хотя бы раз скопирована. Для журнала заказов такая потеря недопустима, для ленты новостей — допустима.
- `semi`: достаточно дождаться одного ведомого, и потерь нет при одном отказе: у какого-то ведомого есть все подтверждённые записи, и его выберут новым ведущим (при условии, что выбирают самый полный журнал). `sync` не теряет ничего, но запись ждёт самого медленного ведомого, а недоступность одного из них останавливает запись целиком. Поэтому на практике часто берут полусинхронный режим.
- Последние строки — чтение с ведомого. Сразу после записи ведомый ещё пуст (`(nothing yet)`), а после репликации видит запись. Пользователь, который только что положил товар в корзину и сразу перезагрузил страницу, может «потерять» его, если чтение ушло на отстающую копию. Это нарушение «чтения собственных записей» (read-your-writes); лечат чтением с ведущего для недавних записей или привязкой клиента к метке версии.
- Кворумы (существующий ниже раздел) обходятся без ведущего: при `N` репликах запись идёт на `W`, чтение — с `R`, и при `W + R > N` любые два набора пересекаются, поэтому чтение видит последнюю запись. Чем больше `W`, тем меньше отказов переживает запись (`N − W`), чем больше `R` — тем меньше переживает чтение.

## Когда что использовать

| Режим | Потеря при отказе ведущего | Задержка записи | Когда |
|---|---|---|---|
| асинхронный | возможна | минимальная | ленты, метрики, реплики для аналитики |
| полусинхронный | нет при одном отказе | средняя | основной вариант для заказов |
| синхронный | нет | максимальная, зависит от самого медленного | жёсткие требования, близкие реплики |
| кворум `W+R>N` | нет при нужных `W`, `R` | зависит от `W` | нет единого ведущего, много регионов |
| одна копия | полная при отказе | минимальная | кэш, данные можно восстановить |

Сравнение: в реляционных базах эти режимы включаются настройкой (например, синхронная репликация в PostgreSQL: [репликация в «Внутреннем устройстве БД»](../../../databases-internals/modules/11-replication/basics.ru.md)), а безлидерные хранилища типа Dynamo используют кворумы ([модуль 13](../13-dynamo-and-leaderless/basics.ru.md)). Выбор определяется ценой потери последней секунды данных.

## Попробуйте сами

1. Запишите три записи в режиме `async` без фоновой доставки (`background=False`) и вызовите `crash_primary()`. Что получит новый ведущий?
2. Сделайте восемь записей в режиме `async` с фоновой доставкой. Сколько записей потеряется?
3. Сколько доставок ждёт клиент в режимах `sync`, `semi`, `async`?

<details>
<summary>Ответы</summary>

1. Пустой журнал `[]`: ни одна запись не была скопирована. Скорость без репликации — это одна копия.
2. Четыре: ведомый получил четыре записи из восьми. Отставание растёт, пока фоновая репликация медленнее записи.
3. Две, одну и ноль: именно число ожидаемых доставок определяет и надёжность, и задержку записи.

</details>

## Итоги

- Репликация даёт доступность и масштаб чтения ценой согласованности копий.
- Асинхронный режим может потерять подтверждённые записи; синхронный не теряет, но медленнее.
- Чтение с отстающей копии может не увидеть собственную запись.
- Кворум `W + R > N` гарантирует пересечение записи и чтения; большинство переживает отказ меньшинства.

**Дальше:** копии могут расходиться, и «последнее значение» зависит от того, кого спросить. Какие гарантии вообще можно дать читателю и сколько они стоят — в модуле [«Модели согласованности»](../06-consistency-models/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md), [экспертная](expert.ru.md).

## Источники

- van Renesse, Schneider. Chain Replication for Supporting High Throughput and Availability, OSDI 2004
- Gifford. Weighted Voting for Replicated Data, SOSP 1979
- Schneider. Implementing Fault-Tolerant Services Using the State Machine Approach, ACM Computing Surveys 1990
- DeCandia et al. Dynamo: Amazon's Highly Available Key-value Store, SOSP 2007
- Martin Kleppmann. Designing Data-Intensive Applications, chapters 5 and 8 (O'Reilly)
- Python: itertools.combinations
