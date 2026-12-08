---
title: "Массивы и связные списки: продвинутая теория"
lang: ru
track: algorithms
kind: module
doc: advanced
slug: 02-arrays-and-linked-lists
part: 1
tags: [computer-science, data-structures, array, linked-list, two-pointers]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Массивы и связные списки: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Два указателя

Два индекса движутся по данным и вместе делают за один проход то, что иначе потребовало бы вложенных циклов.

**Навстречу друг другу** — пара с суммой в отсортированном массиве:

```python
def pair_sorted(a, target):
    i, j = 0, len(a) - 1
    while i < j:
        total = a[i] + a[j]
        if total == target:
            return i, j
        if total < target:
            i += 1
        else:
            j -= 1
    return None

print(pair_sorted([1, 3, 4, 6, 9], 10))
```

```text
(0, 4)
```

**Читающий и пишущий** — удаление дубликатов на месте:

```python
def dedupe_sorted(a):
    write = 0
    for x in a:
        if write == 0 or a[write - 1] != x:
            a[write] = x
            write += 1
    del a[write:]
    return a

print(dedupe_sorted([1, 1, 2, 2, 2, 3]))
```

```text
[1, 2, 3]
```

## Фиктивный узел

Дополнительный узел перед головой убирает особый случай «удаляем первый элемент»:

```python
class Node:
    def __init__(self, value, next=None):
        self.value, self.next = value, next

def remove_all(head, value):
    dummy = Node(None, head)
    node = dummy
    while node.next:
        if node.next.value == value:
            node.next = node.next.next
        else:
            node = node.next
    return dummy.next

head = remove_all(Node(7, Node(1, Node(7, Node(2)))), 7)
print(head.value, head.next.value, head.next.next)
```

```text
1 2 None
```

## Разворот списка

```python
class Node:
    def __init__(self, value, next=None):
        self.value, self.next = value, next

def reverse(head):
    previous = None
    while head:
        head.next, previous, head = previous, head, head.next
    return previous

node = reverse(Node(1, Node(2, Node(3))))
while node:
    print(node.value, end=" ")
    node = node.next
```

```text
3 2 1
```

Время `O(n)`, память `O(1)`.

## Быстрый и медленный указатели

Один шагает на 1 узел, другой на 2 (алгоритм Флойда). Если есть цикл, они встретятся; если нет — быстрый дойдёт до конца. Этим же приёмом находят середину.

```python
class Node:
    def __init__(self, value):
        self.value, self.next = value, None

def has_cycle(head):
    slow = fast = head
    while fast and fast.next:
        slow, fast = slow.next, fast.next.next
        if slow is fast:
            return True
    return False

a, b, c = Node(1), Node(2), Node(3)
a.next, b.next = b, c
print(has_cycle(a))
c.next = b
print(has_cycle(a))
```

```text
False
True
```

## Локальность памяти

Процессор читает память кеш-линиями (обычно 64 байта). Обход массива загружает соседей заранее, а переход по ссылкам списка может промахиваться мимо кеша на каждом узле. Поэтому при одинаковом `O(n)` обход массива на практике обычно намного быстрее. Подробнее — в треке [архитектуры компьютера](../../../computer-architecture/overview.ru.md).

## Лучшие практики

- Начинай с массива; переходи к другой структуре по измерениям или явной асимптотической причине.
- Для списков рисуй ссылки до и после операции.
- Проверяй крайние случаи: пусто, один элемент, голова, хвост.

## Частые ошибки

- ❌ Изменять `list` во время обхода → ✅ строить новый или идти двумя указателями.
- ❌ Применять «навстречу» к неотсортированному массиву → ✅ сначала сортировать или взять множество.
- ❌ Сравнивать узлы по значению при поиске цикла → ✅ сравнивать по идентичности (`is`).

## Сравнение с другими треками

В C# `List<T>` — динамический массив, `LinkedList<T>` — двусвязный список. Для значимых типов `List<T>` хранит сами значения подряд, тогда как `list` в Python хранит ссылки.

## Связанные материалы

- Дальше: [экспертная теория](expert.ru.md)
- [Коллекции C#](../../../csharp/modules/06-collections-and-generics/overview.ru.md)

## Источники

- [Python: collections.deque](https://docs.python.org/3/library/collections.html#collections.deque)
- [.NET: `LinkedList<T>`](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.linkedlist-1)
