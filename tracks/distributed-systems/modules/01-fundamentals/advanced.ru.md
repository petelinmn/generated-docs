---
title: "Основы распределённых систем: продвинутая теория"
lang: ru
track: distributed-systems
kind: module
doc: advanced
slug: 01-fundamentals
part: 1
tags: [distributed-systems, failure-models, partial-failure, idempotency, tail-latency, availability, timeout, fallacies-of-distributed-computing]
versions: "Python 3.14"
status: draft
updated: 2026-12-15
---

# Основы распределённых систем: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Таймаут: компромисс между ложной тревогой и скоростью

Единственный способ заподозрить отказ узла — не получить от него вести за разумное время. Но «разумное» — компромисс: короткий таймаут быстро замечает настоящий отказ, но принимает за мёртвый просто медленный узел (пауза сборщика мусора, перегрузка, потеря пакета). Длинный таймаут редко ошибается, но долго не замечает настоящий отказ.

```python
import random

def simulate(timeout_ms, crash_at=None, n=100_000, seed=3):
    """Heartbeats arrive every 100 ms. Network delay ~ exponential(mean 10 ms); 1% of beats are held up ~600 ms (GC pause, queue).
    The monitor suspects the node when the gap since the last beat exceeds the timeout."""
    rng, false_alarms, last_arrival = random.Random(seed), 0, 0.0
    for i in range(1, n + 1):
        delay = rng.expovariate(1 / 10) + (600 if rng.random() < 0.01 else 0)
        arrival = i * 100 + delay
        if arrival - last_arrival > timeout_ms:
            false_alarms += 1                                       # the node was alive, but the monitor gave up on it
        last_arrival = max(last_arrival, arrival)
    return false_alarms / n
```

```python
# (simulate from above)
for t in (150, 300, 800, 2000):
    print(f"timeout {t:>4} ms: false suspicions per heartbeat = {simulate(t):.4f}   crash is noticed after >= {t} ms")
```

```text
timeout  150 ms: false suspicions per heartbeat = 0.0132   crash is noticed after >= 150 ms
timeout  300 ms: false suspicions per heartbeat = 0.0102   crash is noticed after >= 300 ms
timeout  800 ms: false suspicions per heartbeat = 0.0000   crash is noticed after >= 800 ms
timeout 2000 ms: false suspicions per heartbeat = 0.0000   crash is noticed after >= 2000 ms
```

Модель: сердцебиение раз в 100 мс, сетевая задержка в среднем 10 мс, а 1% сообщений задерживается примерно на 600 мс. Таймаут 150 мс даёт 1,3% ложных подозрений на каждое сердцебиение, 300 мс — 1%, а 800 мс и больше — ноль; зато настоящий отказ будет замечен лишь через 800 и 2000 мс соответственно. Полностью надёжного «идеального» детектора нет: [модуль 04](../04-failure-detection/basics.ru.md) показывает, как адаптировать таймаут к наблюдаемым задержкам.

## Модели системы

Рассуждать о корректности можно только в рамках **модели** — набора допущений о сети, процессах и времени.

| Аспект | Варианты | Чем отличаются |
|---|---|---|
| Сеть | надёжные каналы; **потери** (fair-loss); произвольные (могут дублировать и переупорядочивать) | чем слабее допущение, тем сложнее протокол |
| Процессы (отказы) | **crash-stop**: упал и не вернулся; **crash-recovery**: упал и вернулся с диском; **omission**: пропускает сообщения; **Byzantine**: ведёт себя произвольно, в том числе злонамеренно | Byzantine — самая сильная модель ([модуль 15](../15-byzantine-faults/overview.ru.md)) |
| Время | **синхронная** (известны границы задержек); **асинхронная** (границ нет); **частично синхронная** (границы существуют, но неизвестны или действуют после неизвестного момента) | в асинхронной модели нельзя отличить медленный узел от упавшего |

Реальные системы ближе всего к **частично синхронной** модели с отказами crash-recovery. Результаты невозможности (например, FLP в [модуле 08](../08-consensus-and-raft/overview.ru.md)) относятся к асинхронной модели.

## Восемь заблуждений о распределённых вычислениях

Список, составленный в Sun Microsystems (Deutsch, Gosling): ошибочно считать, что

1. сеть надёжна;
2. задержка равна нулю;
3. пропускная способность бесконечна;
4. сеть безопасна;
5. топология не меняется;
6. администратор один;
7. стоимость передачи равна нулю;
8. сеть однородна.

Каждое заблуждение порождает класс ошибок; первые два мы наблюдали выше (потеря ответа, хвостовая задержка).

## Что нельзя получить даром

Любое решение платит за распределённость:

| Свойство | Цена |
|---|---|
| отказоустойчивость | репликация и координация ([модуль 05](../05-replication-basics/overview.ru.md)) |
| согласованность копий | задержки и недоступность при разрыве ([модуль 07](../07-cap-and-pacelc/overview.ru.md)) |
| масштаб | секционирование и распределённые операции ([модуль 12](../12-partitioning-and-hashing/overview.ru.md)) |
| порядок событий | логические часы вместо физических ([модуль 02](../02-time-and-ordering/overview.ru.md)) |

## Чек-лист проектирования

- У каждого сетевого вызова есть таймаут и политика повторов.
- Повторяемые операции идемпотентны (ключ запроса).
- Для вызовов с большим веером учтена хвостовая задержка (хеджирование, лимиты).
- Допущения о независимости отказов проверены: общие причины учтены.
- Явно записано, какую модель отказов система переносит.

## Связанные материалы

- [Базовая теория](basics.ru.md), [экспертная](expert.ru.md).

## Источники

- Deutsch, Gosling. The Eight Fallacies of Distributed Computing (Sun Microsystems, 1994–97)
- Martin Kleppmann. Designing Data-Intensive Applications, chapter 8 (O'Reilly)
- Dean, Barroso. The Tail at Scale, Communications of the ACM, 2013
- Chandra, Toueg. Unreliable Failure Detectors for Reliable Distributed Systems, JACM 1996
- Python: random
- Lamport. Distribution (email, 1987)
