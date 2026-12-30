---
title: "Массивы и связные списки"
lang: ru
track: algorithms
kind: module
doc: overview
slug: 02-arrays-and-linked-lists
part: 1
levels: [1, 2, 3, 4]
tags: [computer-science, data-structures, array, linked-list, two-pointers]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Массивы и связные списки

🌐 **Русский** · [English](overview.en.md)

## Коротко

Массив хранит элементы подряд и мгновенно даёт любой по индексу, но вставка в начало сдвигает всё. Связный список хранит узлы, соединённые ссылками: вставка рядом с известным узлом стоит `O(1)`, зато до узла нужно дойти. На этих двух идеях построены почти все остальные структуры.

## Ключевые идеи

- Адрес элемента массива вычисляется по индексу, поэтому доступ стоит `O(1)`.
- Динамический массив (`list` в Python) растёт с запасом: добавление в конец амортизированно `O(1)`.
- Вставка и удаление в середине массива стоят `O(n)` из-за сдвига.
- Связный список меняет ссылки вместо сдвига, но не умеет прыгать по индексу.
- Непрерывная память дружит с кешем процессора, разбросанные узлы — нет.
- Приём двух указателей решает многие задачи за один проход без дополнительной памяти.

## Минимальный пример

```python
class Node:
    def __init__(self, value, next=None):
        self.value, self.next = value, next

head = Node(1, Node(2, Node(3)))
head = Node(0, head)            # insert at the front: O(1)

node = head
while node:
    print(node.value, end=" ")
    node = node.next
```

```text
0 1 2 3
```

## Когда применять, а когда нет

- ✅ Массив — по умолчанию: доступ по индексу, обход, добавление в конец.
- ✅ Связный список — когда есть ссылка на узел и нужно часто вырезать и переставлять (кеш LRU).
- ❌ Связный список ради частых вставок «по номеру»: поиск места всё равно `O(n)`.
- ❌ `list.pop(0)` в очереди: используйте `collections.deque`.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | устройство массива и списка, стоимость операций |
| [2. Продвинутая теория](advanced.ru.md) | два указателя, фиктивный узел, разворот, поиск цикла, локальность |
| [3. Экспертная теория](expert.ru.md) | устройство `list` и `array`, справочник, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn algorithms 02-arrays-and-linked-lists level 5` |
| 6. Тесты | ещё не создан — `/learn algorithms 02-arrays-and-linked-lists level 6` |

## Связанные материалы

- [Два указателя и скользящее окно](../04a-two-pointers/overview.ru.md)
- Пререквизиты: [01 · Анализ сложности](../01-complexity-analysis/overview.ru.md)
- Дальше: [03 · Стеки, очереди и хеш-таблицы](../03-stacks-queues-hash-tables/overview.ru.md)
- То же в других треках: [коллекции C#](../../../csharp/modules/06-collections-and-generics/overview.ru.md), [коллекции Rust](../../../rust/modules/04-collections-and-strings/overview.ru.md), [срезы в Go](../../../golang/modules/02-slices-maps-strings/overview.ru.md)
- почему массивы быстрее списков: кеши: [Иерархия памяти и кеши](../../../computer-architecture/modules/05-memory-hierarchy/overview.ru.md)
