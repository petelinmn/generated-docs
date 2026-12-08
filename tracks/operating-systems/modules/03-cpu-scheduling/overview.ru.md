---
title: "Планирование процессора"
lang: ru
track: operating-systems
kind: module
doc: overview
slug: 03-cpu-scheduling
part: 1
levels: [1, 2, 3, 4]
tags: [computer-science, operating-systems, scheduling, round-robin, mlfq, priority-inversion]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Планирование процессора

🌐 **Русский** · [English](overview.en.md)

## Коротко

Планировщик решает, какая задача получит процессор и на сколько. Нельзя одновременно минимизировать время отклика, время выполнения и накладные расходы и при этом быть справедливым, поэтому разные алгоритмы выбирают разное. Современные планировщики общего назначения делят время пропорционально весам и учитывают поведение задач.

## Ключевые идеи

- Метрики: ожидание, отклик, полное время, пропускная способность.
- FCFS страдает от «эффекта конвоя».
- Короткие задачи вперёд минимизируют среднее ожидание.
- Round-robin даёт отзывчивость ценой переключений.
- MLFQ угадывает характер задачи по поведению.
- Приоритеты требуют защиты от голодания и инверсии.

## Минимальный пример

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

## Когда применять, а когда нет

- ✅ Объяснить задержки под нагрузкой и настроить приоритеты.
- ✅ Те же идеи в очередях задач и балансировщиках.
- ❌ Менять приоритеты реального времени без понимания опасно.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | метрики, FCFS, SJF, round-robin |
| [2. Продвинутая теория](advanced.ru.md) | вытеснение, MLFQ, справедливое деление |
| [3. Экспертная теория](expert.ru.md) | Linux, инверсия приоритетов, подвохи |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn operating-systems 03-cpu-scheduling level 5` |
| 6. Тесты | ещё не создан — `/learn operating-systems 03-cpu-scheduling level 6` |

## Связанные материалы

- Пререквизиты: [02 · Процессы и потоки](../02-processes-and-threads/overview.ru.md)
- Дальше: [04 · Синхронизация](../04-synchronization/overview.ru.md)
- Структура данных: [кучи](../../../algorithms/modules/07-heaps-and-priority-queues/overview.ru.md)
