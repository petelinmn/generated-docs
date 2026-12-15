---
title: "Обнаружение сбоев: базовая теория"
lang: ru
track: distributed-systems
kind: module
doc: basics
slug: 04-failure-detection
part: 1
tags: [failure-detector, heartbeat, phi-accrual, gossip, swim, membership, completeness, accuracy, suspicion]
versions: "Python 3.14"
status: draft
updated: 2026-12-15
---

# Обнаружение сбоев: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Основы распределённых систем](../01-fundamentals/basics.ru.md), [Коммуникация](../03-communication/basics.ru.md) · **Время:** ~2 ч

Чтобы заменить упавший узел, переизбрать лидера или перераспределить данные, система должна **заметить** отказ. Но [в сети без гарантий](../01-fundamentals/basics.ru.md) упавший узел неотличим от медленного. **Детектор сбоев** (failure detector) — компонент, который даёт **подозрения**: «возможно, узел N недоступен». Модуль показывает, как они работают и ошибаются, на симуляциях Python 3.14 (генератор случайных чисел с фиксированным зерном, поэтому числа воспроизводимы). Вывод скопирован из запусков.

## Свойства детектора

Детектор характеризуют двумя свойствами:

- **Полнота** (completeness): настоящий отказ **в конце концов** будет замечен.
- **Точность** (accuracy): живой узел не подозревается ошибочно.

Идеальный детектор в асинхронной сети невозможен: чем быстрее и чувствительнее детектор, тем чаще **ложные срабатывания** (false positives); чем осторожнее — тем **позже** замечает настоящий отказ. Это тот же компромисс таймаута, что в [модуле 01](../01-fundamentals/advanced.ru.md).

## Сердцебиение и таймаут

Простейший детектор: узел раз в период шлёт **сердцебиение** (heartbeat), монитор подозревает узел, если вести нет дольше таймаута. У фиксированного таймаута два недостатка: его нужно подбирать под сеть и он не подстраивается, когда задержки меняются.

## Адаптивный детектор: φ-accrual

**Накопительный детектор** (φ accrual) не выдаёт «жив/мёртв», а вычисляет число φ — насколько **маловероятно**, что молчание ещё нормально, судя по истории интервалов между сердцебиениями: `φ = −log₁₀ P(интервал ещё нормален)`. Приложение само выбирает порог (φ = 8 означает вероятность ошибки 10⁻⁸ в модели). В модели с нормальным распределением порог по φ — это адаптивный таймаут `μ + σ·z`: он растёт в шумной сети и сжимается в спокойной.

```python
import random
from statistics import NormalDist, mean, stdev

def heartbeat_gaps(n, jitter_ms, seed):
    """Intervals between heartbeat arrivals: 100 ms period, normal jitter, 1% of beats delayed by an extra 150 ms."""
    rng = random.Random(seed)
    return [max(1.0, 100 + rng.gauss(0, jitter_ms) + (150 if rng.random() < 0.01 else 0)) for _ in range(n)]

def fixed_threshold(_history, timeout_ms):
    return timeout_ms

def phi_threshold(history, phi):
    """Phi accrual: suspect when P(a gap this long is still normal) < 10**-phi. For a normal model that is a quantile."""
    mu, sigma = mean(history), max(stdev(history), 1.0)
    return NormalDist(mu, sigma).inv_cdf(1 - 10 ** -phi)

def evaluate(gaps, threshold_fn, param, window=100):
    """False alarms while the node is alive; and how long after the last heartbeat a real crash would be noticed."""
    false_alarms, history = 0, list(gaps[:window])
    for gap in gaps[window:]:
        if gap > threshold_fn(history, param):
            false_alarms += 1                                          # the node was alive, the detector gave up on it
        history = (history + [gap])[-window:]
    return false_alarms, threshold_fn(history, param)                  # the second number: time to detect a crash now
```

```python
# (heartbeat_gaps, fixed_threshold, phi_threshold, evaluate from above)
for name, jitter in (("calm network   (jitter 5 ms) ", 5), ("noisy network  (jitter 40 ms)", 40)):
    gaps = heartbeat_gaps(20_000, jitter, seed=11)
    print(name)
    for label, fn, param in (("fixed 250 ms ", fixed_threshold, 250), ("fixed 500 ms ", fixed_threshold, 500),
                             ("phi = 4      ", phi_threshold, 4), ("phi = 8      ", phi_threshold, 8)):
        fa, detect = evaluate(gaps, fn, param)
        print(f"   {label}: false alarms {fa:>4} of {len(gaps)}   crash noticed after about {detect:6.0f} ms")
```

```text
calm network   (jitter 5 ms)
   fixed 250 ms : false alarms  102 of 20000   crash noticed after about    250 ms
   fixed 500 ms : false alarms    0 of 20000   crash noticed after about    500 ms
   phi = 4      : false alarms  211 of 20000   crash noticed after about    160 ms
   phi = 8      : false alarms  193 of 20000   crash noticed after about    190 ms
noisy network  (jitter 40 ms)
   fixed 250 ms : false alarms  103 of 20000   crash noticed after about    250 ms
   fixed 500 ms : false alarms    0 of 20000   crash noticed after about    500 ms
   phi = 4      : false alarms   91 of 20000   crash noticed after about    272 ms
   phi = 8      : false alarms    5 of 20000   crash noticed after about    357 ms
```

Модель: сердцебиение каждые 100 мс, нормальное дрожание, а 1% сердцебиений задержан ещё на 150 мс.

- **Шумная сеть** (дрожание 40 мс): φ = 8 даёт всего 5 ложных тревог из 20 000 и замечает отказ примерно за 357 мс, тогда как фиксированные 250 мс дают 103 ложные тревоги, а безопасные 500 мс — замечают отказ только через 500 мс.
- **Спокойная сеть** (дрожание 5 мс): порог φ = 8 снижается до ~190 мс и отказ замечается быстрее, чем при 250 или 500 мс. Но у детектора здесь **193 ложные тревоги**: 1% задержек по 150 мс — это не нормальное распределение, и модель недооценивает «хвост» (см. [expert](expert.ru.md)).

Урок: адаптивный порог лучше подстраивается под сеть, но его допущения о распределении могут не выполняться.

## Что запомнить

- Детектор сбоев выдаёт подозрения, а не знание.
- Полнота — отказ замечен; точность — нет ложных тревог; обе сразу не получить.
- Фиксированный таймаут — компромисс «скорость против ложных тревог».
- φ-accrual адаптирует порог к наблюдаемым задержкам; допущение о распределении важно.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md), [экспертная](expert.ru.md).

## Источники

- Chandra, Toueg. Unreliable Failure Detectors for Reliable Distributed Systems, JACM 1996
- Hayashibara et al. The φ Accrual Failure Detector, SRDS 2004
- Das, Gupta, Motivala. SWIM: Scalable Weakly-consistent Infection-style Process Group Membership Protocol, DSN 2002
- Demers et al. Epidemic Algorithms for Replicated Database Maintenance, PODC 1987
- Python: statistics.NormalDist
- Martin Kleppmann. Designing Data-Intensive Applications, chapter 8 (O'Reilly)
