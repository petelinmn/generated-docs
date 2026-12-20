---
title: "Кучи и очереди с приоритетом"
lang: ru
track: algorithms
kind: module
doc: overview
slug: 07-heaps-and-priority-queues
part: 2
levels: [1, 2, 3, 4]
tags: [computer-science, data-structures, heap, priority-queue]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Кучи и очереди с приоритетом

🌐 **Русский** · [English](overview.en.md)

## Коротко

Куча (heap) всегда отдаёт минимальный (или максимальный) элемент за `O(1)` и позволяет добавить или убрать элемент за `O(log n)`. Это стандартная реализация очереди с приоритетом: планировщики, поиск кратчайших путей, «топ-k» из потока.

## Ключевые идеи

- Двоичная куча — полное двоичное дерево, уложенное в массив.
- Инвариант: родитель не больше детей. Это не сортировка.
- Построить кучу из `n` элементов можно за `O(n)`.
- Для топ-k хватает кучи размера `k`.
- Две кучи дают медиану потока.
- Изменить приоритет проще добавлением новой записи и пропуском устаревших.

## Минимальный пример

```python
import heapq

tasks = []
for priority, name in [(3, "docs"), (1, "outage"), (2, "review")]:
    heapq.heappush(tasks, (priority, name))

print(tasks[0])
print([heapq.heappop(tasks)[1] for _ in range(len(tasks))])
```

```text
(1, 'outage')
['outage', 'review', 'docs']
```

## Когда применять, а когда нет

- ✅ Нужно многократно брать «самый срочный» из меняющегося набора.
- ✅ Топ-k из большого потока при малой памяти.
- ❌ Нужен поиск произвольного элемента или обход по порядку: берите [деревья поиска](../06-trees/overview.ru.md) или сортировку.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | устройство кучи, `heapq`, очередь с приоритетом |
| [2. Продвинутая теория](advanced.ru.md) | top-k, слияние, медиана потока, отложенное удаление |
| [3. Экспертная теория](expert.ru.md) | просеивание, оценка heapify, подвохи, собеседования |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn algorithms 07-heaps-and-priority-queues level 5` |
| 6. Тесты | ещё не создан — `/learn algorithms 07-heaps-and-priority-queues level 6` |

## Связанные материалы

- Пререквизиты: [06 · Деревья поиска](../06-trees/overview.ru.md)
- Дальше: [08 · Графы и обходы](../08-graphs/overview.ru.md)
- Применение: [планирование процессора](../../../operating-systems/overview.ru.md)
- 4-арная куча `PriorityQueue` в .NET: [справочник коллекций .NET](../../../csharp/modules/06a-collections-catalog/expert.ru.md)
