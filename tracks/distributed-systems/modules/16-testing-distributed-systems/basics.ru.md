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
updated: 2026-12-24
---

# Тестирование распределённых систем: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Модели согласованности](../06-consistency-models/basics.ru.md), [Коммуникация](../03-communication/basics.ru.md) · **Время:** ~3 ч

Юнит-тест на счастливом пути не увидит потерянный ответ, дубликат или неудачное чередование. Для распределённой системы проверяют **инварианты** при **управляемых сбоях**, а историю операций сравнивают с обещанной [моделью согласованности](../06-consistency-models/basics.ru.md). Вывод скопирован из запуска на Python 3.14. Блоки кода выполняются по порядку в одном файле: следующий использует определения предыдущих.

## О чём этот модуль

Тест «записали — прочитали» на исправной сети не заметит потерянный ответ, дубликат или неудачный порядок сообщений. Ошибки в распределённых системах проявляются при редких сочетаниях сбоев и плохо воспроизводятся. Модуль показывает подход, при котором проверяют инварианты под управляемыми сбоями: историю операций сверяют с обещанной моделью (линеаризуемость), а сам прогон делают детерминированным, чтобы любое нарушение можно было повторить и уменьшить до короткого сценария. Сквозной пример — репликация ведущий–ведомые из [модуля 05](../05-replication-basics/basics.ru.md) и инвариант «подтверждённая запись не теряется». Опирается на [модуль 05](../05-replication-basics/basics.ru.md) (режимы подтверждения записи), [модуль 06](../06-consistency-models/basics.ru.md) (линеаризуемость) и [модуль 03](../03-communication/basics.ru.md) (потери и дубликаты); обычные тесты — из [трека Python](../../../python/modules/12-testing-pytest/basics.ru.md).

К концу модуля читатель умеет:

- сформулировать инвариант и проверить его под случайными сбоями;
- сделать прогон воспроизводимым: один источник случайности с зафиксированным числом `seed`;
- уменьшить падающий сценарий до минимального (shrinking);
- объяснить, чем детерминированная симуляция отличается от тестов на живом кластере.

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

## Аналогия: краш-тест автомобиля

Автомобиль не проверяют только на ровной дороге: его бьют о стену в разных режимах и смотрят, выдержала ли конструкция. Каждое испытание записывают и повторяют по записи. Если автомобиль разбился в одном из ста испытаний, инженеры упрощают сценарий, пока не найдут минимальное условие, при котором он ломается. Распределённой системе нужен тот же подход: случайные «удары» (сбои, перезапуски, потери сообщений), запись сценария и сверка с обещанием.

```mermaid
flowchart LR
    G[generator with seed] --> S[schedule: writes, replication, failover]
    S --> R[run the system]
    R --> I{invariant holds?}
    I -->|yes| N[next seed]
    I -->|no| SH[shrink the schedule]
    SH --> M[minimal reproducible scenario]
```

## Сценарий: поиск потери подтверждённой записи

`Cluster` — ведущий и два ведомых: режим `async` отвечает клиенту до репликации, `semi` ждёт одного ведомого. Расписание — строка шагов: `w` — запись, `r` — фоновая репликация, `f` — отказ ведущего с повышением самого полного ведомого. Инвариант: ни одна подтверждённая запись не пропала после отказа. Для 500 значений `seed` генерируется случайное расписание; найденное падающее расписание уменьшает функция `shrink`. Скрипт `nemesis.py` использует только стандартную библиотеку (Python 3.13):

```python
import random

class Cluster:
    """A primary with two backups; 'async' acknowledges before replicating, 'semi' waits for one backup."""
    def __init__(self, mode):
        self.mode, self.primary, self.b1, self.b2, self.acked = mode, [], [], [], []
    def write(self, v):
        self.primary.append(v)
        if self.mode == "semi":
            self.b1.append(v)                        # wait for one backup before acknowledging
        self.acked.append(v)
    def replicate(self):
        for b in (self.b1, self.b2):                 # background catch-up
            if len(b) < len(self.primary):
                b.append(self.primary[len(b)])
    def failover(self):
        self.primary = max((self.b1, self.b2), key=len)   # the most complete backup is promoted
        self.b1, self.b2 = list(self.primary), list(self.primary)

def run(mode, schedule):
    c = Cluster(mode)
    n = 0
    for step in schedule:
        if step == "w":
            n += 1; c.write(n)
        elif step == "r":
            c.replicate()
        elif step == "f":
            c.failover()
    lost = [v for v in c.acked if v not in c.primary]
    return lost

def random_schedule(rng, length=8):
    return [rng.choice("wwwrf") for _ in range(length)]

def shrink(mode, schedule):
    """Remove steps while the failure persists."""
    changed = True
    while changed:
        changed = False
        for i in range(len(schedule)):
            shorter = schedule[:i] + schedule[i + 1:]
            if run(mode, shorter):
                schedule, changed = shorter, True
                break
    return schedule

for mode in ("async", "semi"):
    failing = []
    for seed in range(500):
        sched = random_schedule(random.Random(seed))
        if run(mode, sched):
            failing.append(seed)
    print(f"{mode:5}: {len(failing)} of 500 random schedules lose an acknowledged write")
    if failing:
        seed = failing[0]
        original = random_schedule(random.Random(seed))
        small = shrink(mode, original)
        print(f"  seed {seed}: schedule {''.join(original)} -> shrunk to {''.join(small)}  lost={run(mode, small)}")
        print("  replay gives the same result:", run(mode, original) == run(mode, random_schedule(random.Random(seed))))
```

```text
async: 344 of 500 random schedules lose an acknowledged write
  seed 0: schedule rrwwfrrw -> shrunk to wf  lost=[1]
  replay gives the same result: True
semi : 0 of 500 random schedules lose an acknowledged write
```

### Разбор

- Режим `async`: 344 из 500 случайных расписаний теряют подтверждённую запись. Такую вероятность вручную не получить: в нужном порядке должны совпасть запись и отказ без репликации между ними. Режим `semi` не теряет ничего ни в одном из 500 расписаний — инвариант выполняется, пока отказов не больше одного. Случайный поиск не доказывает отсутствие ошибок, но чем больше расписаний, тем меньше вероятность их пропустить.
- Для `seed 0` расписание `rrwwfrrw` сжалось до `wf`: запись и сразу отказ. Причина потери видна без разбора восьми шагов: ответ дан до копирования. Сжатие — простой цикл «убери шаг, проверь, что ошибка осталась»; реальные инструменты (QuickCheck, Hypothesis) делают то же с умными стратегиями.
- Повторный запуск того же `seed` даёт то же расписание и тот же результат (`replay gives the same result: True`). Это условие всей методики: единственный источник случайности и отсутствие часов и потоков внутри симуляции. Если ошибка не воспроизводится, её нельзя ни исправить, ни проверить, что исправление помогло.
- Две ступени проверки дополняют друг друга. Детерминированная симуляция (как здесь, а в промышленности FoundationDB, TigerBeetle) быстро перебирает огромное число сценариев в одном процессе. Проверка на живом кластере с внесением сбоев (Jepsen) находит ошибки реализации, окружения и конфигурации, но воспроизводится хуже. Историю операций из живого прогона сверяют с моделью проверкой линеаризуемости (раздел ниже).

## Когда что использовать

| Подход | Что находит | Ограничение |
|---|---|---|
| модульные тесты | ошибки логики | не видят сбои сети и порядки сообщений |
| детерминированная симуляция | редкие гонки, воспроизводимо | модель может отличаться от реальной системы |
| тесты на живом кластере с внесением сбоев (Jepsen) | ошибки реализации и настройки | долго, плохо воспроизводятся |
| тесты на свойствах (property-based) | инварианты на случайных входах | нужен хороший генератор |
| формальная верификация (TLA+) | ошибки в проекте алгоритма | не проверяет код |

Сравнение: симуляция с фиксированным `seed` — это фаззинг с воспроизводимостью; сжатие сценария — аналог `git bisect`, который сводит поиск ошибки к минимальному изменению. Общая практика тестирования — в [треке Python](../../../python/modules/12-testing-pytest/basics.ru.md) (pytest) и [наблюдаемости](../../../observability/overview.ru.md) для проверки живых систем.

## Попробуйте сами

1. Вызовите `run("async", "wrf")`. Потеряется ли запись?
2. Вызовите `run("async", "wwrf")` и `run("async", "wwrrf")`. Чем отличаются результаты?
3. Почему в симуляции нельзя брать время из `time.time()` и потоки?

<details>
<summary>Ответы</summary>

1. Нет, `[]`: фоновая репликация успела скопировать запись до отказа.
2. `[2]` и `[]`: одна репликация копирует только первую запись, вторая запись теряется; ещё одна репликация догоняет вторую. Ошибка зависит от точного порядка шагов, поэтому её ищут перебором расписаний.
3. Они вносят неуправляемую недетерминированность: тот же `seed` перестанет давать тот же результат, и найденную ошибку нельзя будет повторить. Время и порядок выполнения становятся частью модели и задаются генератором.

</details>

## Итоги

- Проверяют инварианты под управляемыми сбоями, а не только счастливый путь.
- Один источник случайности и `seed` делают любой прогон воспроизводимым.
- Падающее расписание сжимают до минимального, чтобы увидеть причину.
- Симуляция и тесты на живом кластере дополняют друг друга; историю операций сверяют с моделью согласованности.

**Дальше:** это последний модуль основ распределённых систем. Дальше — продвинутые уровни модулей и связанные треки: [системный дизайн](../../../system-design/overview.ru.md), [микросервисы](../../../microservices/overview.ru.md) и [внутреннее устройство баз данных](../../../databases-internals/overview.ru.md).

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- Herlihy, Wing. Linearizability: A Correctness Condition for Concurrent Objects, ACM TOPLAS 1990
- Jepsen: consistency models and analyses (jepsen.io/consistency)
- Zhou et al. FoundationDB: A Distributed Unbundled Transactional Key Value Store, SIGMOD 2021
- Newcombe et al. How Amazon Web Services Uses Formal Methods, CACM 2015
- Yuan et al. Simple Testing Can Prevent Most Critical Failures, OSDI 2014
