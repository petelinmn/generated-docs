---
title: "Упражнения: массивы и связные списки"
lang: ru
track: algorithms
kind: module
doc: exercises
slug: 02-arrays-and-linked-lists
part: 1
tags: [computer-science, data-structures, array, linked-list, two-pointers]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Упражнения: массивы и связные списки

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Нули в конец

**Задача:** перенеси все нули в конец списка на месте, сохранив порядок остальных.

**Ожидаемый результат:**

```text
[0, 1, 0, 3, 12] -> [1, 3, 12, 0, 0]
```

<details><summary>Подсказка</summary>

Читающий и пишущий указатели.

</details>

<details><summary>Решение</summary>

```python
def move_zeros(a):
    write = 0
    for read in range(len(a)):
        if a[read] != 0:
            a[write], a[read] = a[read], a[write]
            write += 1
    return a

print(move_zeros([0, 1, 0, 3, 12]))
```

```text
[1, 3, 12, 0, 0]
```

Всё левее `write` — ненулевые элементы в исходном порядке. Время `O(n)`, память `O(1)`.

</details>

## 2. 🟡 Слияние отсортированных списков

**Задача:** слей два отсортированных связных списка в один, не создавая новых узлов для данных.

**Ожидаемый результат:**

```text
1->4->6 и 2->3->7 -> 1 2 3 4 6 7
```

<details><summary>Подсказка</summary>

Фиктивный узел и указатель на хвост результата.

</details>

<details><summary>Решение</summary>

```python
class Node:
    def __init__(self, value, next=None):
        self.value, self.next = value, next

def merge(a, b):
    dummy = tail = Node(None)
    while a and b:
        if a.value <= b.value:
            tail.next, a = a, a.next
        else:
            tail.next, b = b, b.next
        tail = tail.next
    tail.next = a or b
    return dummy.next

node = merge(Node(1, Node(4, Node(6))), Node(2, Node(3, Node(7))))
while node:
    print(node.value, end=" ")
    node = node.next
```

```text
1 2 3 4 6 7
```

Каждый шаг перецепляет один узел: `O(n + m)`. Остаток присоединяется целиком.

</details>

## 3. 🔴 Начало цикла

**Задача:** верни значение узла, с которого начинается цикл, или `None`.

**Ожидаемый результат:**

```text
1->2->3->4->(back to 2) -> 2
```

<details><summary>Подсказка</summary>

После встречи быстрого и медленного запусти ещё один указатель из головы.

</details>

<details><summary>Решение</summary>

```python
class Node:
    def __init__(self, value):
        self.value, self.next = value, None

def cycle_start(head):
    slow = fast = head
    while fast and fast.next:
        slow, fast = slow.next, fast.next.next
        if slow is fast:
            while head is not slow:
                head, slow = head.next, slow.next
            return head.value
    return None

nodes = [Node(i) for i in (1, 2, 3, 4)]
for left, right in zip(nodes, nodes[1:]):
    left.next = right
nodes[-1].next = nodes[1]
print(cycle_start(nodes[0]))
```

```text
2
```

Расстояние от головы до начала цикла равно расстоянию от точки встречи до него по модулю длины цикла.

</details>
