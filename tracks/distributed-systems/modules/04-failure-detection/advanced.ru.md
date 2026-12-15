---
title: "Обнаружение сбоев: продвинутая теория"
lang: ru
track: distributed-systems
kind: module
doc: advanced
slug: 04-failure-detection
part: 1
tags: [failure-detector, heartbeat, phi-accrual, gossip, swim, membership, completeness, accuracy, suspicion]
versions: "Python 3.14"
status: draft
updated: 2026-12-15
---

# Обнаружение сбоев: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Распространение слухов (gossip)

Центральный монитор — единая точка отказа и узкое место. Альтернатива — **gossip** («эпидемическое» распространение): в каждом раунде каждый узел, знающий новость, сообщает её случайному узлу.

```python
import random

def gossip_rounds(n, fanout=1, seed=0):
    """Push gossip: every informed node tells `fanout` random nodes per round. Returns rounds until everyone knows."""
    rng, informed, rounds = random.Random(seed), {0}, 0
    while len(informed) < n:
        for _ in list(informed):
            for _ in range(fanout):
                informed.add(rng.randrange(n))
        rounds += 1
    return rounds
```

```python
# (gossip_rounds from above)
import math
for n in (10, 100, 1_000, 10_000, 100_000):
    avg = sum(gossip_rounds(n, seed=s) for s in range(5)) / 5
    print(f"nodes {n:>7}: rounds to inform everyone = {avg:5.1f}   (log2 n = {math.log2(n):4.1f})")
```

```text
nodes      10: rounds to inform everyone =   6.0   (log2 n =  3.3)
nodes     100: rounds to inform everyone =  12.4   (log2 n =  6.6)
nodes    1000: rounds to inform everyone =  17.6   (log2 n = 10.0)
nodes   10000: rounds to inform everyone =  24.0   (log2 n = 13.3)
nodes  100000: rounds to inform everyone =  28.6   (log2 n = 16.6)
```

Число раундов растёт **логарифмически** с размером кластера: 10 узлов — 6 раундов, 1000 — 17,6, 100 000 — 28,6. Нагрузка на узел постоянна (одно сообщение за раунд), поэтому gossip масштабируется. Цена — вероятностная доставка и избыточные сообщения (узел может узнать новость несколько раз).

## SWIM: опрос с помощниками

Протокол **SWIM** строит членство на опросе: в каждый период узел выбирает случайного участника и посылает ему `ping`. Если ответа нет, он **не** объявляет узел мёртвым сразу, а просит `k` случайных помощников опросить цель (**косвенный опрос**). Только если и они не получили ответа, цель становится **подозреваемой** (suspect), и лишь после ещё одного таймаута — исключается.

```python
import random

def probe(rng, loss, indirect):
    """One SWIM period: ping the target directly; if no ack, ask `indirect` other members to ping it for us.
    The target is ALIVE; every message (ping, ack, and each hop of an indirect probe) is lost with probability `loss`."""
    def msg(): return rng.random() >= loss
    if msg() and msg():                                                # ping + ack
        return True
    for _ in range(indirect):
        if msg() and msg() and msg() and msg():                        # me -> helper -> target -> helper -> me
            return True
    return False                                                       # no evidence of life: the target becomes "suspect"

def false_suspicion_rate(loss, indirect, trials=200_000, seed=5):
    rng = random.Random(seed)
    return sum(not probe(rng, loss, indirect) for _ in range(trials)) / trials
```

```python
# (probe, false_suspicion_rate from above)
for loss in (0.05, 0.10, 0.20):
    row = "  ".join(f"k={k}: {false_suspicion_rate(loss, k):.4f}" for k in (0, 1, 3, 5))
    print(f"message loss {loss:.0%}:  {row}")
```

```text
message loss 5%:  k=0: 0.0975  k=1: 0.0180  k=3: 0.0007  k=5: 0.0000
message loss 10%:  k=0: 0.1904  k=1: 0.0657  k=3: 0.0078  k=5: 0.0009
message loss 20%:  k=0: 0.3594  k=1: 0.2126  k=3: 0.0740  k=5: 0.0256
```

Цель всегда жива; сообщения теряются с вероятностью `loss`. Таблица показывает долю периодов, в которых живой узел **подозревается ошибочно**:

- при потере 10%: только прямой опрос (`k=0`) даёт 19% ложных подозрений, три помощника (`k=3`) — 0,78%, пять — 0,09%;
- при потере 20%: 36%, 7,4% и 2,6%.

Косвенный опрос различает «сбой на пути между мной и целью» и «цель умерла»: если путь через другого узла работает, цель жива. Подозрение не фатально: узел может **опровергнуть** его, увеличив свой счётчик «инкарнации» (⚠️ по литературе).

## Сравнение подходов

| Подход | Масштабируется | Скорость обнаружения | Ложные срабатывания |
|---|---|---|---|
| центральный монитор | нет | таймаут | зависит от таймаута |
| все со всеми (heartbeat) | плохо, O(n²) | таймаут | зависит от таймаута |
| φ-accrual | да (на пару) | адаптивная | регулируются порогом |
| gossip | да, O(log n) раундов | раунды × период | возможны |
| SWIM | да, нагрузка на узел постоянна | период + таймаут подозрения | снижены косвенным опросом |

## Чек-лист

- Решайте, что делает система при ложной тревоге: исключение здорового узла дорого (перебалансировка, потеря кворума).
- Двухступенчатое решение: сначала «подозреваем», потом «исключаем».
- Порог и таймауты подбирайте по измеренному распределению задержек и перепроверяйте при смене сети.
- Для больших кластеров используйте gossip или SWIM вместо «все со всеми».
- Проверяйте детектор на потерю пакетов и паузы сборщика мусора.

## Связанные материалы

- [Базовая теория](basics.ru.md), [экспертная](expert.ru.md).

## Источники

- Chandra, Toueg. Unreliable Failure Detectors for Reliable Distributed Systems, JACM 1996
- Hayashibara et al. The φ Accrual Failure Detector, SRDS 2004
- Das, Gupta, Motivala. SWIM: Scalable Weakly-consistent Infection-style Process Group Membership Protocol, DSN 2002
- Demers et al. Epidemic Algorithms for Replicated Database Maintenance, PODC 1987
- Python: statistics.NormalDist
- Martin Kleppmann. Designing Data-Intensive Applications, chapter 8 (O'Reilly)
