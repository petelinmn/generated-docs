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
updated: 2026-12-15
---

# CAP и PACELC: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Модели согласованности](../06-consistency-models/basics.ru.md), [Основы репликации](../05-replication-basics/basics.ru.md) · **Время:** ~1,5 ч

**Теорема CAP** (Брюэр, доказана Гилбертом и Линчем) — самое цитируемое и самое неверно понимаемое утверждение о распределённых системах. Этот модуль формулирует её точно и показывает на симуляции Python 3.14, **что** выбирает система при разрыве сети. Вывод скопирован из запусков.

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

## Связанные материалы

- [Продвинутая теория](advanced.ru.md), [экспертная](expert.ru.md).

## Источники

- Gilbert, Lynch. Brewer's Conjecture and the Feasibility of Consistent, Available, Partition-Tolerant Web Services, SIGACT News 2002
- Brewer. CAP Twelve Years Later: How the "Rules" Have Changed, IEEE Computer 2012
- Abadi. Consistency Tradeoffs in Modern Distributed Database System Design, IEEE Computer 2012
- Kleppmann. Please stop calling databases CP or AP (martin.kleppmann.com, 2015)
- Martin Kleppmann. Designing Data-Intensive Applications, chapter 9 (O'Reilly)
- Python: sorted
