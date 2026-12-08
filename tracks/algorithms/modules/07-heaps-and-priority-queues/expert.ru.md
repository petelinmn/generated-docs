---
title: "Кучи и очереди с приоритетом: экспертная теория"
lang: ru
track: algorithms
kind: module
doc: expert
slug: 07-heaps-and-priority-queues
part: 2
tags: [computer-science, data-structures, heap, priority-queue]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Кучи и очереди с приоритетом: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

Вставка кладёт элемент в конец и **всплывает** его к корню; удаление минимума переносит последний элемент в корень и **топит** вниз. Обе операции проходят не больше высоты дерева, `log n`.

```python
def sift_down(a, i):
    while (child := 2 * i + 1) < len(a):
        if child + 1 < len(a) and a[child + 1] < a[child]:
            child += 1
        if a[i] <= a[child]:
            return
        a[i], a[child] = a[child], a[i]
        i = child

def build(a):
    for i in reversed(range(len(a) // 2)):
        sift_down(a, i)
    return a

print(build([9, 4, 7, 1, 8, 2]))
```

```text
[1, 4, 2, 9, 8, 7]
```

Почему `heapify` линеен: просеивание вниз начинается с нижних уровней, а там узлов много, но опускаться им почти некуда. Сумма работы сходится к `n`:

```python
def build_cost(height):
    # nodes at depth d can move down at most (height - d) levels
    return sum(2**d * (height - d) for d in range(height + 1))

for h in (10, 20):
    n = 2 ** (h + 1) - 1
    print(n, build_cost(h), round(build_cost(h) / n, 3))
```

```text
2047 2036 0.995
2097151 2097130 1.0
```

## Справочник

| Операция | `heapq` | Сложность |
|---|---|---|
| минимум | `heap[0]` | `O(1)` |
| вставка | `heappush` | `O(log n)` |
| извлечение | `heappop` | `O(log n)` |
| вставить и извлечь | `heappushpop` | `O(log n)` |
| заменить вершину | `heapreplace` | `O(log n)` |
| построить | `heapify` | `O(n)` |
| слить потоки | `merge` | `O(n log k)` |
| поиск произвольного | — | `O(n)` |

`heappushpop` сначала добавляет, потом извлекает; `heapreplace` — наоборот и поэтому может вернуть элемент больше добавленного. Варианты с суффиксом `_max` есть для `heapify`, `heappush`, `heappop`, `heappushpop`, `heapreplace`.

## Подвохи

### Куча может выглядеть отсортированной

```python
import heapq

heap = []
for x in [3, 1, 2, 0]:
    heapq.heappush(heap, x)
print(heap, heap == sorted(heap))
```

```text
[0, 1, 2, 3] True
```

На маленьком примере это совпадение. В общем случае:

```python
import heapq

data = [1, 5, 2, 9, 6, 3]
heapq.heapify(data)
print(data == sorted(data), data[0] == min(data))
```

```text
False True
```

### Равные приоритеты сравнивают значения

```python
import heapq

class Job:
    pass

heap = []
heapq.heappush(heap, (1, Job()))
try:
    heapq.heappush(heap, (1, Job()))
except TypeError:
    print("TypeError: jobs are not comparable")
```

```text
TypeError: jobs are not comparable
```

### Счётчик делает порядок устойчивым

```python
import heapq
from itertools import count

order, heap = count(), []
for name in ("first", "second", "third"):
    heapq.heappush(heap, (1, next(order), {"name": name}))
print([heapq.heappop(heap)[2]["name"] for _ in range(3)])
```

```text
['first', 'second', 'third']
```

### Изменение элемента на месте

```python
import heapq

heap = [[1, "a"], [5, "b"], [9, "c"]]
heap[2][0] = 0                            # changing a priority in place breaks the invariant
print(heapq.heappop(heap))
heap_fixed = [[1, "a"], [5, "b"], [9, "c"]]
heap_fixed[2][0] = 0
heapq.heapify(heap_fixed)
print(heapq.heappop(heap_fixed))
```

```text
[1, 'a']
[0, 'c']
```

## Компромиссы и альтернативы

- **Куча или сортированная структура:** куча проще и компактнее, дерево поиска даёт ещё и поиск и диапазоны.
- **d-арная куча:** меньше высота и лучше локальность, зато дороже выбор минимального ребёнка.
- **Фибоначчиева куча:** амортизированно `O(1)` на уменьшение ключа, но на практике проигрывает из-за констант.

## Вопросы с собеседований

**1. Чем куча отличается от дерева поиска?**

<details><summary>Ответ</summary>

Порядок только между родителем и детьми; левый и правый ребёнок между собой не упорядочены.

</details>

**2. Почему `heapify` за `O(n)`, а `n` вставок за `O(n log n)`?**

<details><summary>Ответ</summary>

Просеивание вниз дёшево для многочисленных нижних узлов; всплытие для них дорого.

</details>

**3. Как найти k наибольших из миллиарда чисел?**

<details><summary>Ответ</summary>

Куча по минимуму размера `k`: `O(n log k)` времени и `O(k)` памяти.

</details>

**4. Где второй по величине элемент в куче по минимуму?**

<details><summary>Ответ</summary>

Среди детей корня: `heap[1]` или `heap[2]`.

</details>

**5. Сколько стоит поиск максимума в куче по минимуму?**

<details><summary>Ответ</summary>

`O(n)`: он где-то среди листьев.

</details>

**6. Пирамидальная сортировка устойчива?**

<details><summary>Ответ</summary>

Нет.

</details>

**7. Как реализовать изменение приоритета?**

<details><summary>Ответ</summary>

Отложенным удалением или хранением позиций элементов и просеиванием.

</details>

**8. Как слить k отсортированных файлов?**

<details><summary>Ответ</summary>

Куча из первых элементов каждого; извлекаем минимум и берём следующий из того же файла.

</details>

**9. Что вернёт `heappop` пустого списка?**

<details><summary>Ответ</summary>

Ничего: будет `IndexError`.

</details>

**10. Почему куча быстрее дерева на практике?**

<details><summary>Ответ</summary>

Непрерывный массив: нет узлов и указателей, лучше кеш.

</details>

## Шпаргалка

| Задача | Приём |
|---|---|
| очередь с приоритетом | `(priority, counter, item)` |
| top-k наибольших | min-куча размера `k` |
| медиана | две кучи |
| слияние | `heapq.merge` |
| смена приоритета | новая запись + пропуск старой |

## Связанные материалы

- [Сортировки](../05-sorting/overview.ru.md)
- [Анализ сложности](../01-complexity-analysis/overview.ru.md)
- [Квиз](quiz.ru.md) и [упражнения](exercises.ru.md)

## Источники

- [Python: heapq](https://docs.python.org/3/library/heapq.html)
- [cp-algorithms: Heap-based Dijkstra](https://cp-algorithms.com/graph/dijkstra_sparse.html)
