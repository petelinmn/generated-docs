---
title: "Планирование процессора: базовая теория"
lang: ru
track: operating-systems
kind: module
doc: basics
slug: 03-cpu-scheduling
part: 1
tags: [computer-science, operating-systems, scheduling, round-robin, mlfq, priority-inversion]
versions: "Python 3.15"
status: draft
updated: 2026-12-24
---

# Планирование процессора: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [процессы и потоки](../02-processes-and-threads/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

В [модуле 02](../02-processes-and-threads/basics.ru.md) процесс получил состояние «готов» — он ждёт процессор. Готовых задач почти всегда больше, чем ядер, и кто-то должен выбирать. К концу модуля читатель умеет:

- объяснить задачу планировщика и метрики качества планирования;
- сравнить порядок прихода, «самый короткий первым» и круговой алгоритм;
- оценить цену переключения контекста.

## Модель: очередь к кассе

**Планировщик** (scheduler) — часть ядра, которая выбирает, какая готовая задача получит процессор следующей. Аналогия — очередь к единственной кассе: можно обслуживать по порядку прихода, пропускать вперёд тех, кому нужно «на минуту», или давать каждому по одной минуте и возвращать в конец. Качество оценивают метриками: **время оборота** (turnaround) — от прихода до завершения, **время отклика** (response) — от прихода до первого запуска, пропускная способность. **Квант** (quantum) — отрезок времени, который задача занимает процессор до вытеснения. **Переключение контекста** (context switch) — сохранение состояния одной задачи и загрузка другой; оно занимает время.

```mermaid
flowchart LR
  A["arrival"] --> R["ready queue"]
  R -->|"scheduler picks"| C["CPU"]
  C -->|"quantum over: preempt"| R
  C -->|"finished"| F["done"]
```

## Подготовка

Имитатор — обычный Python; пример запускается в контейнере `python:3.13-slim` или локально (`python app.py`).

## Зачем это нужно

Готовых задач почти всегда больше, чем ядер. От порядка зависит, насколько отзывчивой кажется система.

## Очередь и короткие вперёд

Одна длинная задача впереди заставляет ждать все остальные.

```python
def average_waiting(bursts):
    clock, waits = 0, []
    for burst in bursts:
        waits.append(clock)
        clock += burst
    return sum(waits) / len(waits)

jobs = [24, 3, 3]
print(average_waiting(jobs), average_waiting(sorted(jobs)))      # FCFS vs shortest first
```

```text
17.0 3.0
```

## Round-robin

Каждая задача получает квант и встаёт в конец. Маленький квант улучшает отклик.

```python
from collections import deque

def round_robin(bursts, quantum):
    queue = deque(bursts.items())
    clock, first, done = 0, {}, {}
    while queue:
        name, left = queue.popleft()
        first.setdefault(name, clock)
        run = min(quantum, left)
        clock += run
        if left > run:
            queue.append((name, left - run))
        else:
            done[name] = clock
    avg = lambda d: round(sum(d.values()) / len(d), 2)
    return avg(first), avg(done)              # response time, turnaround time

jobs = {"a": 24, "b": 3, "c": 3}
for q in (1, 4, 100):
    print(q, round_robin(jobs, q))
```

```text
1 (1.0, 15.67)
4 (3.67, 15.67)
100 (17.0, 27.0)
```

## Цена переключений

```python
def efficiency(quantum_ms, switch_ms=0.01):
    return round(quantum_ms / (quantum_ms + switch_ms), 4)

for q in (0.01, 1, 10):
    print(q, efficiency(q))
```

```text
0.01 0.5
1 0.9901
10 0.999
```

## Ошибки новичка

- ❌ Считать, что очень маленький квант всегда лучше → ✅ растут накладные расходы.
- ❌ Смешивать отклик и полное время → ✅ это разные метрики.
- ❌ Ожидать SJF на практике → ✅ длительность заранее неизвестна.

## Сценарий: три политики на одной нагрузке

Четыре задачи приходят в разное время и имеют разную длину. Имитатор прогоняет их через порядок прихода (FCFS), «самый короткий первым» без вытеснения (SJF) и круговой алгоритм с квантом 2 (RR) и печатает диаграмму Ганта: по символу на единицу времени.

`app.py`:

```python
from collections import deque

JOBS = {"A": (0, 7), "B": (1, 3), "C": (2, 1), "D": (3, 4)}   # name: (arrival, burst)

def simulate(policy, quantum=2):
    left = {n: b for n, (a, b) in JOBS.items()}
    arrival = {n: a for n, (a, b) in JOBS.items()}
    clock, line, finish, first = 0, [], {}, {}
    queue, pending = deque(), sorted(JOBS, key=lambda n: arrival[n])
    current, used = None, 0
    while len(finish) < len(JOBS):
        while pending and arrival[pending[0]] <= clock:
            queue.append(pending.pop(0))
        if current is None:
            if not queue:
                clock += 1; line.append("."); continue
            if policy == "sjf":                      # shortest remaining job first
                current = min(queue, key=lambda n: left[n]); queue.remove(current)
            else:
                current = queue.popleft()
            used = 0
        first.setdefault(current, clock)
        left[current] -= 1; used += 1; clock += 1; line.append(current)
        while pending and arrival[pending[0]] <= clock:
            queue.append(pending.pop(0))
        if left[current] == 0:
            finish[current] = clock; current = None
        elif policy == "rr" and used == quantum:
            queue.append(current); current = None
    turnaround = sum(finish[n] - arrival[n] for n in JOBS) / len(JOBS)
    response = sum(first[n] - arrival[n] for n in JOBS) / len(JOBS)
    return "".join(line), round(turnaround, 2), round(response, 2)

for policy in ("fcfs", "sjf", "rr"):
    line, turnaround, response = simulate(policy)
    print(f"{policy:5} {line}  turnaround={turnaround}  response={response}")
```

```text
fcfs  AAAAAAABBBCDDDD  turnaround=9.25  response=5.5
sjf   AAAAAAACBBBDDDD  turnaround=8.75  response=5.0
rr    AABBCAADDBAADDA  turnaround=9.5  response=1.75
```

### Разбор

- В FCFS длинная задача `A` (7 единиц) пришла первой и заняла процессор: `B`, `C` и `D` ждут, поэтому среднее время оборота (от прихода до завершения) равно 9,25, а среднее время отклика (от прихода до первого запуска) — 5,5.
- SJF выбирает из очереди самую короткую: после `A` идёт `C` (1 единица), затем `B` и `D`. Среднее время оборота падает до 8,75 (отклик 5,0), но SJF требует знать длину задачи заранее, чего у ОС обычно нет.
- RR даёт каждой задаче по 2 единицы и ставит в конец очереди: время отклика самое малое (1,75): каждая задача получает процессор вскоре после прихода; платой становится оборот 9,5 — длинные задачи растягиваются из-за переключений.
- Метрики конкурируют: порядок, лучший по обороту (SJF), не лучший по отклику (RR). Выбор зависит от того, чья работа важнее — пакетная или интерактивная.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| пакетные расчёты, важна пропускная способность | FCFS или SJF | RR с малым квантом |
| интерактивная система, важен отклик | круговой алгоритм | FCFS: длинная задача блокирует всех |
| длины задач известны заранее | SJF, минимальное время ожидания | угадывание длины |
| разные приоритеты | приоритеты со «старением» | строгие приоритеты: низкий может не дождаться |
| реальные системы | многоуровневые очереди с обратной связью | один простой алгоритм |

Сравнение с аналогами: Реальные планировщики ([Linux](../../../linux/overview.ru.md), Windows) комбинируют идеи: очереди по приоритетам, кванты, учёт «справедливой» доли времени. Задача выбора порядка встречается и в алгоритмах — как жадные стратегии ([Жадные алгоритмы](../../../algorithms/modules/10-greedy/overview.ru.md)); сравнение метрик похоже на выбор между задержкой и пропускной способностью в [распределённых системах](../../../distributed-systems/overview.ru.md). Планировщик Kubernetes решает похожую задачу размещения подов, но другой природы: выбирает узел, а не отрезок времени.

## Попробуйте сами

1. Как изменится среднее время отклика при переходе от FCFS к RR с квантом 2 в сценарии?
2. Почему SJF трудно применить в настоящей ОС?
3. Что произойдёт с эффективностью, если квант сделать равным времени переключения?

<details>
<summary>Ответы</summary>

1. Упадёт с 5,5 до 1,75: задачи получают процессор вскоре после прихода (сценарий).
2. Длина задачи заранее неизвестна, а оценки по прошлому ошибаются (сценарий).
3. Половина времени уйдёт на переключения: эффективность 0,5 (раздел «Цена переключения»).

</details>

## Итоги

- Планировщик выбирает, какая из готовых задач получит процессор.
- Метрики: время оборота, время отклика, пропускная способность; они конкурируют.
- FCFS прост, но длинная задача задерживает остальных; SJF минимизирует ожидание, но требует знать длину.
- Круговой алгоритм даёт малый отклик ценой переключений.
- Слишком малый квант тратит время на переключения контекста.

**Дальше:** что делать, когда несколько потоков обращаются к общим данным, — в [модуле 04](../04-synchronization/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- [Жадные расписания](../../../algorithms/modules/10-greedy/overview.ru.md)

## Источники

- [OSTEP: Scheduling — Introduction](https://pages.cs.wisc.edu/~remzi/OSTEP/cpu-sched.pdf)
