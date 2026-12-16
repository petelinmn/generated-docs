---
title: "Тестирование распределённых систем: базовая теория"
lang: ru
track: distributed-systems
kind: module
doc: basics
slug: 16-testing-distributed-systems
part: 3
tags: [testing, linearizability, jepsen, deterministic-simulation, fault-injection, model-checking, tla-plus, idempotency]
versions: "Python 3.14"
status: draft
updated: 2026-12-16
---

# Тестирование распределённых систем: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Модели согласованности](../06-consistency-models/basics.ru.md), [Коммуникация](../03-communication/basics.ru.md) · **Время:** ~3 ч

Юнит-тест на счастливом пути не увидит потерянный ответ, дубликат или неудачное чередование. Для распределённой системы проверяют **инварианты** при **управляемых сбоях**, а историю операций сравнивают с обещанной [моделью согласованности](../06-consistency-models/basics.ru.md). Вывод скопирован из запуска на Python 3.14. Блоки кода выполняются по порядку в одном файле: следующий использует определения предыдущих.

## Проверка истории

Клиенты записывают начало, конец и результат каждой операции. История **линеаризуема**, если операции можно выстроить в один порядок, не нарушающий реального времени и семантики регистра.

```python
from itertools import permutations

def linearizable(history, initial=None):
    """history: (start, end, op, value) on one register. Brute force: fine for a handful of operations."""
    for order in permutations(history):
        if any(b[1] < a[0] for i, a in enumerate(order) for b in order[i + 1:]):
            continue                                   # breaks real-time order
        state = initial
        for _, _, op, value in order:
            if op == "w":
                state = value
            elif value != state:
                break
        else:
            return True
    return False

ok = [(0, 10, "w", 1), (2, 4, "r", None), (5, 7, "r", 1)]
stale = [(0, 2, "w", 1), (3, 4, "r", 1), (5, 6, "r", None)]
print("concurrent read during a write:", linearizable(ok))
print("old value after a new one:     ", linearizable(stale))
```

```text
concurrent read during a write: True
old value after a new one:      False
```

Первая история допустима: чтение во время записи вправе увидеть старое значение. Во второй старое значение появилось **после** того, как другое чтение уже увидело новое. Так устроены проверки в Jepsen (анализатор Knossos и его преемники ⚠️).

## Детерминированная симуляция

Клиент повторяет инкремент, пока не получит ответ, а сеть теряет и дублирует. Вся случайность идёт из одного генератора с seed.

```python
import random

def simulate(seed, fixed=False, verbose=False):
    """A client retries an increment until it gets a reply. The network may drop or duplicate."""
    rng = random.Random(seed)                          # the ONLY source of randomness
    counter, seen, trace = 0, set(), []
    for request in range(3):
        while True:
            fate = rng.choices(["ok", "lost_request", "lost_reply", "duplicate"], [7, 1, 1, 1])[0]
            trace.append((request, fate))
            copies = {"ok": 1, "lost_request": 0, "lost_reply": 1, "duplicate": 2}[fate]
            for _ in range(copies):
                if fixed and request in seen:
                    continue
                seen.add(request); counter += 1
            if fate in ("ok", "duplicate"):
                break
    if verbose:
        print("seed", seed, "counter", counter, trace)
    return counter

failing = [s for s in range(1000) if simulate(s) != 3]
print("seeds that break the invariant:", len(failing), "of 1000, first:", failing[:3])
simulate(failing[0], verbose=True)
simulate(failing[0], verbose=True)
print("with deduplication:", sum(simulate(s, fixed=True) != 3 for s in range(1000)), "failures")
```

```text
seeds that break the invariant: 531 of 1000, first: [0, 1, 2]
seed 0 counter 4 [(0, 'lost_reply'), (0, 'lost_request'), (0, 'ok'), (1, 'ok'), (2, 'ok')]
seed 0 counter 4 [(0, 'lost_reply'), (0, 'lost_request'), (0, 'ok'), (1, 'ok'), (2, 'ok')]
with deduplication: 0 failures
```

Инвариант «три запроса — счётчик 3» нарушается, и любой упавший seed воспроизводится точно: два вызова дали одну и ту же трассу. С дедупликацией нарушений нет — см. [идемпотентность](../03-communication/basics.ru.md).

## Что запомнить

- Проверяют свойства: безопасность (плохого не бывает) и живость (хорошее наступит).
- История операций с интервалами позволяет проверить линеаризуемость.
- Один seed управляет всей случайностью — падение воспроизводится.
- Упавшее расписание сокращают до минимального.
- Модельный перебор проверяет все чередования маленькой модели.
- Тестирование показывает наличие ошибок, а не их отсутствие.

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- Herlihy, Wing. Linearizability: A Correctness Condition for Concurrent Objects, ACM TOPLAS 1990
- Jepsen: consistency models and analyses (jepsen.io/consistency)
- Zhou et al. FoundationDB: A Distributed Unbundled Transactional Key Value Store, SIGMOD 2021
- Newcombe et al. How Amazon Web Services Uses Formal Methods, CACM 2015
- Yuan et al. Simple Testing Can Prevent Most Critical Failures, OSDI 2014
