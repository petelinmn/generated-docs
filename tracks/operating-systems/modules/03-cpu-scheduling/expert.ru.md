---
title: "Планирование процессора: экспертная теория"
lang: ru
track: operating-systems
kind: module
doc: expert
slug: 03-cpu-scheduling
part: 1
tags: [computer-science, operating-systems, scheduling, round-robin, mlfq, priority-inversion]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Планирование процессора: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

**Linux.** Обычные задачи долгие годы обслуживал CFS; начиная с ядра 6.6 справедливый класс использует EEVDF: среди задач, которым положено время, выбирается та, у которой самый ранний виртуальный дедлайн.

**Многоядерность:** у каждого ядра своя очередь, задачи периодически перераспределяются; перенос на другое ядро теряет прогретый кеш.

```python
import os

count = os.cpu_count()
usable = os.process_cpu_count()
print(count >= usable >= 1)
```

```text
True
```

## Справочник

| Алгоритм | Вытесняющий | Сильная сторона | Слабая |
|---|---|---|---|
| FCFS | нет | прост | конвой |
| SJF | нет | малое ожидание | нужна длительность, голодание |
| SRTF | да | ещё меньше ожидание | то же |
| round-robin | да | отклик | большое полное время |
| приоритеты | обе формы | важное вперёд | голодание, инверсия |
| MLFQ | да | адаптивность | настройка, обман |
| пропорциональные доли | да | справедливость | не гарантирует дедлайны |

| Политика Linux | Для чего |
|---|---|
| `SCHED_OTHER` | обычные задачи |
| `SCHED_BATCH`, `SCHED_IDLE` | фоновая работа |
| `SCHED_FIFO`, `SCHED_RR` | реальное время по приоритетам |
| `SCHED_DEADLINE` | бюджет, период и дедлайн |

## Подвохи

### Инверсия приоритетов

```python
def timeline(inheritance):
    low_left, medium_left, clock = 3, 10, 0        # low holds a lock that high needs
    while low_left:
        if medium_left and not inheritance:
            medium_left -= 1                       # medium preempts the lock holder
        else:
            low_left -= 1
        clock += 1
    return clock                                   # when high can finally run

print(timeline(False), timeline(True))
```

```text
13 3
```

Высокоприоритетная задача ждёт замок низкоприоритетной, а ту вытесняет средняя. Лечится наследованием приоритета; известный случай — марсоход Pathfinder.

### Голодание и старение

```python
def run(aging):
    low = {"priority": 1, "waited": 0}
    for tick in range(100):
        effective = low["priority"] + (low["waited"] // 10 if aging else 0)
        if effective > 5:                      # a stream of priority-5 jobs never stops
            return tick
        low["waited"] += 1
    return "starved"

print(run(False), run(True))
```

```text
starved 50
```

### Load average — не загрузка CPU

В Linux он учитывает и задачи в непрерываемом ожидании, обычно дисковом.

### `sleep` — не точный таймер

Задача станет готовой не раньше срока, а получит процессор, когда решит планировщик.

## Компромиссы и альтернативы

- **Отклик или пропускная способность:** частые переключения против локальности.
- **Справедливость или приоритет:** гарантии важным задачам ущемляют остальные.
- **Миграция или привязка:** баланс против тёплого кеша.

## Вопросы с собеседований

**1. Что такое квант?**

<details><summary>Ответ</summary>

Отрезок времени, на который задаче дают процессор.

</details>

**2. Чем отклик отличается от полного времени?**

<details><summary>Ответ</summary>

До первого запуска против до завершения.

</details>

**3. Что такое эффект конвоя?**

<details><summary>Ответ</summary>

Короткие задачи ждут за длинной.

</details>

**4. Почему SJF оптимален по ожиданию?**

<details><summary>Ответ</summary>

Обмен: перестановка короткой вперёд уменьшает сумму ожиданий.

</details>

**5. Как оценить длительность?**

<details><summary>Ответ</summary>

Экспоненциальным средним прошлых всплесков.

</details>

**6. Что даёт MLFQ?**

<details><summary>Ответ</summary>

Отзывчивость интерактивных задач без знания длительности.

</details>

**7. Как обмануть наивный MLFQ?**

<details><summary>Ответ</summary>

Отдавать процессор перед концом кванта, чтобы не понижаться.

</details>

**8. Что такое наследование приоритета?**

<details><summary>Ответ</summary>

Владелец замка временно получает приоритет ждущего.

</details>

**9. Что делает `nice`?**

<details><summary>Ответ</summary>

Меняет вес задачи в справедливом классе.

</details>

**10. Когда нужен планировщик реального времени?**

<details><summary>Ответ</summary>

Когда важно уложиться в срок, а не среднее.

</details>

## Шпаргалка

| Цель | Подход |
|---|---|
| минимум ожидания | короткие вперёд |
| отзывчивость | вытеснение, малый квант |
| доли между группами | веса |
| жёсткие сроки | реальное время |

## Связанные материалы

- [Синхронизация](../04-synchronization/overview.ru.md)
- [Квиз](quiz.ru.md) и [упражнения](exercises.ru.md)

## Источники

- [Linux kernel: EEVDF Scheduler](https://docs.kernel.org/scheduler/sched-eevdf.html)
- [Linux man-pages: sched(7)](https://man7.org/linux/man-pages/man7/sched.7.html)
- [Linux kernel: CFS Scheduler](https://docs.kernel.org/scheduler/sched-design-CFS.html)
