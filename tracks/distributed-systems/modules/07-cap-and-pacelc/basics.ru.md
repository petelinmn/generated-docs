---
title: "CAP и PACELC: базовая теория"
lang: ru
track: distributed-systems
kind: module
doc: basics
slug: 07-cap-and-pacelc
part: 2
tags: [cap-theorem, pacelc, partition-tolerance, availability, linearizability, latency-consistency-tradeoff, network-partition]
versions: "Python 3.14"
status: draft
updated: 2026-12-24
---

# CAP и PACELC: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Модели согласованности](../06-consistency-models/basics.ru.md), [Основы репликации](../05-replication-basics/basics.ru.md) · **Время:** ~1,5 ч

**Теорема CAP** (Брюэр, доказана Гилбертом и Линчем) — самое цитируемое и самое неверно понимаемое утверждение о распределённых системах. Этот модуль формулирует её точно и показывает на симуляции Python 3.14, **что** выбирает система при разрыве сети. Вывод скопирован из запусков.

## О чём этот модуль

В магазине остался один экземпляр товара, а копии остатка лежат в двух регионах. Два покупателя нажали «купить» одновременно, каждый в своём регионе. Можно потребовать согласовать продажу с другим регионом (надёжно, но медленно, а при обрыве связи — отказ) или ответить сразу по локальной копии (быстро и всегда, но экземпляр продадут дважды). Теорема CAP описывает этот выбор при разрыве сети, а PACELC дополняет её: даже без разрыва есть выбор между задержкой и согласованностью. Модуль показывает оба на примере остатка товара. Опирается на [модуль 06](../06-consistency-models/basics.ru.md) (линеаризуемость — это «C» в CAP) и [модуль 05](../05-replication-basics/basics.ru.md) (копии и кворумы).

К концу модуля читатель умеет:

- сформулировать CAP точно, без «выберите два из трёх»;
- объяснить выбор между согласованностью и доступностью при разрыве сети;
- объяснить дополнение PACELC: задержка против согласованности без разрыва;
- классифицировать систему по её поведению (PC/EC, PA/EL) и найти цену выбора.

## Что утверждает теорема

В хранилище с репликацией три свойства:

- **C** (consistency) — здесь это **линеаризуемость** ([модуль 06](../06-consistency-models/basics.ru.md)): чтения видят последнюю запись.
- **A** (availability) — **каждый** запрос к работающему узлу получает ответ (не ошибку и не вечное ожидание).
- **P** (partition tolerance) — система продолжает работать, когда сеть **разделилась** на части, не способные обмениваться сообщениями.

Теорема: при **разрыве сети** нельзя одновременно обеспечить C и A. Рассуждение просто: клиент записал значение в одной части, другой клиент читает из другой. Узел второй части либо **ответит** (возможно, устаревшим значением — нарушена C), либо **откажет или будет ждать** (нарушена A). Третьего нет.

> **Подвох:** «выберите два из трёх» — неудачная формулировка. Разрывы сети **случаются** (P не опция), поэтому выбор — между C и A **во время разрыва**. Пока сеть цела, можно иметь и то, и другое.

## Симуляция: CP и AP

Пять реплик, сеть разделилась на `{A,B,C}` и `{D,E}`. Режим **CP** требует большинства (3 из 5) для записи; режим **AP** принимает запись на любом доступном узле и после восстановления сети выбирает «последнюю запись».

```python
class Cluster:
    """5 replicas of one register. mode="CP": a write needs a majority (3) of the replicas it can reach.
    mode="AP": a write is accepted by any reachable replica; the sides reconcile after the partition heals (last write wins)."""
    def __init__(self, mode, names="ABCDE"):
        self.mode, self.names = mode, list(names)
        self.state = {n: (0, None) for n in names}                     # replica -> (version, value)
        self.clock = 0

    def write(self, reachable, value):
        self.clock += 1
        if self.mode == "CP" and len(reachable) < 3:
            return "REJECTED (only %d of 5 reachable)" % len(reachable)
        for n in reachable:
            self.state[n] = (self.clock, value)
        return "accepted by %s" % "".join(reachable)

    def heal(self):
        latest = max(self.state.values())                              # last write wins by version
        self.state = {n: latest for n in self.names}
        return latest
```

```python
# (Cluster from above)
majority, minority = list("ABC"), list("DE")                           # the network is split: {A,B,C} | {D,E}
for mode in ("CP", "AP"):
    c = Cluster(mode)
    print(f"--- {mode} ---")
    print(" client on majority side writes 'x1':", c.write(majority, "x1"))
    print(" client on minority side writes 'y1':", c.write(minority, "y1"))
    print(" states during the partition:", {n: c.state[n] for n in c.names})
    winner = c.heal()
    print(" after healing every replica holds:", winner)
```

```text
--- CP ---
 client on majority side writes 'x1': accepted by ABC
 client on minority side writes 'y1': REJECTED (only 2 of 5 reachable)
 states during the partition: {'A': (1, 'x1'), 'B': (1, 'x1'), 'C': (1, 'x1'), 'D': (0, None), 'E': (0, None)}
 after healing every replica holds: (1, 'x1')
--- AP ---
 client on majority side writes 'x1': accepted by ABC
 client on minority side writes 'y1': accepted by DE
 states during the partition: {'A': (1, 'x1'), 'B': (1, 'x1'), 'C': (1, 'x1'), 'D': (2, 'y1'), 'E': (2, 'y1')}
 after healing every replica holds: (2, 'y1')
```

- **CP**: запись на стороне большинства принята, на стороне меньшинства **отклонена** (`REJECTED`). После восстановления сети все реплики хранят `x1` — согласованно, но клиент меньшинства получил ошибку.
- **AP**: **обе** записи приняты (`x1` на `ABC`, `y1` на `DE`), реплики временно расходятся, а после восстановления «победила» `y1`: запись `x1`, подтверждённая клиенту, **молча потеряна**. Это цена доступности без согласованности.

Доступность по сторонам:

```python
# (Cluster from above)
# during a partition each side receives 50 write requests: how many does it accept?
for mode in ("CP", "AP"):
    c = Cluster(mode)
    on_majority = sum(not c.write(list("ABC"), i).startswith("REJECTED") for i in range(50))
    on_minority = sum(not c.write(list("DE"), i).startswith("REJECTED") for i in range(50))
    print(f"{mode}: accepted on the majority side {on_majority}/50, on the minority side {on_minority}/50")
```

```text
CP: accepted on the majority side 50/50, on the minority side 0/50
AP: accepted on the majority side 50/50, on the minority side 50/50
```

CP: сторона большинства принимает все 50 записей, меньшинство — ни одной. AP: обе стороны принимают все.

## PACELC: и без разрыва есть компромисс

CAP говорит только о разрыве сети. **PACELC** (Абади) добавляет: *если* разрыва нет (Else), всё равно приходится выбирать между **задержкой** (Latency) и **согласованностью** (Consistency). Чтобы запись была согласованной, её нужно подтвердить нескольким репликам — а это время сети:

```python
def write_latency(rtts_ms, w):
    """A write is acknowledged when W replicas confirmed: its latency is the W-th smallest round trip."""
    return sorted(rtts_ms)[w - 1]

def read_latency(rtts_ms, r):
    return sorted(rtts_ms)[r - 1]
```

```python
# (write_latency, read_latency from above)
# replicas in three regions; round trip from the client: local 1 ms, same continent 40 ms, other continent 120 ms
rtts = [1, 40, 120]
print("write latency by W:", {w: write_latency(rtts, w) for w in (1, 2, 3)}, "ms")
print("read  latency by R:", {r: read_latency(rtts, r) for r in (1, 2, 3)}, "ms")
print("W=2,R=2 (consistent):", write_latency(rtts, 2), "+", read_latency(rtts, 2), "ms   W=1,R=1 (fast, may be stale):", write_latency(rtts, 1), "+", read_latency(rtts, 1), "ms")
```

```text
write latency by W: {1: 1, 2: 40, 3: 120} ms
read  latency by R: {1: 1, 2: 40, 3: 120} ms
W=2,R=2 (consistent): 40 + 40 ms   W=1,R=1 (fast, may be stale): 1 + 1 ms
```

Реплики в трёх регионах: ближняя — 1 мс, соседняя — 40 мс, далёкая — 120 мс. Запись с `W=1` подтверждается за 1 мс, `W=2` — за 40 мс, `W=3` — за 120 мс. Согласованная конфигурация (`W=2, R=2`) стоит 40 + 40 мс против 1 + 1 мс у быстрой, которая может вернуть устаревшее значение.

## Что запомнить

- CAP: при разрыве сети выбирают между линеаризуемостью (C) и доступностью (A).
- P не выбирают: сети разрываются.
- «CP» отказывает меньшинству, «AP» принимает записи с расхождением и риском потери.
- PACELC: даже без разрыва согласованность стоит задержки.

## Аналогия: два кассира с общим складом

Кассиры в двух городах продают последнюю вещь. Если связь работает, кассир может позвонить коллеге и уточнить — продажа корректна, но покупатель ждёт звонка. Если связи нет, у кассира два пути: отказать покупателю («не могу проверить») или продать на свой страх и риск, рискуя продать одну вещь дважды. Звонить даже при исправной связи или нет — отдельный вопрос о том, чем платить: временем покупателя или риском ошибки.

```mermaid
flowchart TD
    Q{partition?} -->|yes| P{choose}
    P -->|C| PC[refuse: consistent, not available]
    P -->|A| PA[answer locally: available, may diverge]
    Q -->|no| E{choose}
    E -->|C| EC[coordinate: consistent, higher latency]
    E -->|L| EL[answer locally: low latency, may diverge]
```

## Сценарий: последний экземпляр в двух регионах

Два региона хранят копии остатка (`stock = 1`); связь между ними занимает 80 мс, локальный ответ — 2 мс. Режим `PC/EC` согласует продажу с другим регионом перед ответом и отказывает при разрыве; режим `PA/EL` отвечает по локальной копии и реплицирует позже. Каждый режим прогоняется без разрыва и с разрывом: два покупателя приходят одновременно. Скрипт `pacelc.py` использует только стандартную библиотеку (Python 3.13):

```python
# Two regions hold copies of the stock of one product. A link delay of 80 ms separates them.
LINK_MS, LOCAL_MS = 80, 2

class Region:
    def __init__(self, name):
        self.name, self.stock = name, 1          # one item left in the whole shop

def buy(mode, region, other, partitioned):
    """Returns (result, latency_ms). mode: 'PC/EC' (consistent) or 'PA/EL' (available, low latency)."""
    if mode == "PC/EC":
        if partitioned:
            return "refused: cannot reach the other region", LOCAL_MS
        if region.stock > 0 and other.stock > 0:  # coordinate with the other region before answering
            region.stock -= 1
            other.stock -= 1
            return "sold", LOCAL_MS + LINK_MS
        return "sold out", LOCAL_MS + LINK_MS
    if region.stock > 0:                          # answer from the local copy, replicate later
        region.stock -= 1
        return "sold", LOCAL_MS
    return "sold out", LOCAL_MS

for mode in ("PC/EC", "PA/EL"):
    for partitioned in (False, True):
        eu, us = Region("EU"), Region("US")
        r1, l1 = buy(mode, eu, us, partitioned)
        r2, l2 = buy(mode, us, eu, partitioned)   # a second customer in the other region, same moment
        sold = [r for r in (r1, r2) if r == "sold"]
        print(f"{mode} partition={str(partitioned):5} EU: {r1} ({l1} ms) | US: {r2} ({l2} ms) | items sold: {len(sold)} of 1")
```

```text
PC/EC partition=False EU: sold (82 ms) | US: sold out (82 ms) | items sold: 1 of 1
PC/EC partition=True  EU: refused: cannot reach the other region (2 ms) | US: refused: cannot reach the other region (2 ms) | items sold: 0 of 1
PA/EL partition=False EU: sold (2 ms) | US: sold (2 ms) | items sold: 2 of 1
PA/EL partition=True  EU: sold (2 ms) | US: sold (2 ms) | items sold: 2 of 1
```

### Разбор

- `PC/EC` без разрыва: продан один экземпляр, второй покупатель получил `sold out`, но оба ждали 82 мс — цена согласованности без всякой аварии. Это то самое «E» в PACELC: в обычном режиме выбирают между задержкой (L) и согласованностью (C).
- `PC/EC` при разрыве: оба получили отказ за 2 мс, продано 0 из 1. Данные остались корректными, но сервис недоступен для записи — выбор C вместо A. Для платежей и остатков это часто правильный выбор: отказ неприятен, двойная продажа хуже.
- `PA/EL`: оба покупателя получили «sold» за 2 мс, как с разрывом, так и без него; продано 2 экземпляра при остатке 1. Сервис быстр и всегда доступен, но копии разошлись, и расхождение придётся устранять уже после продажи: возвратом, извинением, компенсацией. Отсюда и вывод: A не бесплатна, её цена — рассогласование.
- Теорема CAP говорит только о случае с разрывом: нельзя одновременно сохранить линеаризуемость и ответ от каждого живого узла. Фраза «выберите два из трёх» вводит в заблуждение: P не выбирают, разрывы случаются сами. Выбирают, что делать во время разрыва, а PACELC добавляет вопрос о нормальном режиме.

## Когда что использовать

| Выбор | Свойства | Когда |
|---|---|---|
| PC/EC | всегда согласовано; отказ при разрыве; задержка | платежи, остатки, уникальные имена |
| PA/EL | всегда отвечает быстро; копии расходятся | ленты, счётчики, корзины с компенсацией |
| PA/EC | доступность при разрыве, согласованность в норме | смешанные системы |
| PC/EL | редкий вариант | — |
| одно хранилище в одном регионе | нет проблемы CAP, есть единая точка отказа | небольшие системы |

Сравнение: в банке перевод проверяется до подтверждения (PC/EC), а лента новостей показывает, что есть (PA/EL). Многие системы дают выбор по операции: чтение — с локальной копии, запись остатка — через согласование (разные уровни согласованности в Cassandra, Cosmos DB, DynamoDB).

## Попробуйте сами

1. Поставьте `LINK_MS = 200`. Что изменится в режиме `PC/EC`?
2. Положите по 2 экземпляра в каждый регион и сделайте три покупки. Что получится в `PC/EC` и `PA/EL`?
3. Какой режим выбрать для счётчика просмотров страницы?

<details>
<summary>Ответы</summary>

1. Задержка станет 202 мс: цена согласованности растёт с расстоянием между регионами, и физический предел скорости света не обойти.
2. `PC/EC`: `sold, sold, sold out`, остаток 0 в обеих копиях. `PA/EL`: три продажи, остаток 0 и 1 — копии расходятся, и третья продажа ушла без проверки.
3. `PA/EL`: небольшая неточность счётчика ничего не стоит, а задержка и доступность заметны каждому посетителю.

</details>

## Итоги

- CAP: при разрыве сети нельзя иметь одновременно линеаризуемость и ответ от каждого живого узла.
- P не выбирают; выбирают C или A во время разрыва.
- PACELC: без разрыва выбирают между задержкой и согласованностью.
- Доступность оплачивается рассогласованием, согласованность — задержкой и отказами.

**Дальше:** чтобы согласовывать значения без единого ведущего и переживать отказы узлов, нужен алгоритм консенсуса. Он описан в модуле [«Консенсус и Raft»](../08-consensus-and-raft/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md), [экспертная](expert.ru.md).

## Источники

- Gilbert, Lynch. Brewer's Conjecture and the Feasibility of Consistent, Available, Partition-Tolerant Web Services, SIGACT News 2002
- Brewer. CAP Twelve Years Later: How the "Rules" Have Changed, IEEE Computer 2012
- Abadi. Consistency Tradeoffs in Modern Distributed Database System Design, IEEE Computer 2012
- Kleppmann. Please stop calling databases CP or AP (martin.kleppmann.com, 2015)
- Martin Kleppmann. Designing Data-Intensive Applications, chapter 9 (O'Reilly)
- Python: sorted
