---
title: "Деревья поиска: продвинутая теория"
lang: ru
track: algorithms
kind: module
doc: advanced
slug: 06-trees
part: 2
tags: [computer-science, data-structures, binary-search-tree, avl-tree, red-black-tree, b-tree, tree-traversal]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Деревья поиска: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Удаление

Три случая: у узла нет детей, один ребёнок или два. В последнем случае берут преемника — минимум правого поддерева.

```python
class Node:
    def __init__(self, key):
        self.key, self.left, self.right = key, None, None

def insert(root, key):
    if root is None:
        return Node(key)
    side = "left" if key < root.key else "right"
    setattr(root, side, insert(getattr(root, side), key))
    return root

def delete(root, key):
    if root is None:
        return None
    if key < root.key:
        root.left = delete(root.left, key)
    elif key > root.key:
        root.right = delete(root.right, key)
    else:
        if root.left is None:
            return root.right
        if root.right is None:
            return root.left
        successor = root.right
        while successor.left:
            successor = successor.left
        root.key = successor.key
        root.right = delete(root.right, successor.key)
    return root

def keys(node):
    return keys(node.left) + [node.key] + keys(node.right) if node else []

root = None
for key in [50, 30, 70, 20, 40, 60, 80]:
    root = insert(root, key)
root = delete(root, 50)
print(root.key, keys(root))
```

```text
60 [20, 30, 40, 60, 70, 80]
```

## Диапазоны

Ветви, где ответа быть не может, пропускаются: `O(h + k)` для `k` найденных ключей.

```python
class Node:
    def __init__(self, key, left=None, right=None):
        self.key, self.left, self.right = key, left, right

def in_range(node, lo, hi):
    if node is None:
        return
    if lo < node.key:
        yield from in_range(node.left, lo, hi)
    if lo <= node.key <= hi:
        yield node.key
    if node.key < hi:
        yield from in_range(node.right, lo, hi)

tree = Node(50, Node(30, Node(20), Node(40)), Node(70))
print(list(in_range(tree, 25, 55)))
```

```text
[30, 40, 50]
```

## Вырождение

```python
class Node:
    def __init__(self, key):
        self.key, self.left, self.right = key, None, None

def height(keys):
    root, best = None, -1
    for key in keys:
        node, parent, depth = root, None, 0
        while node:
            parent, depth = node, depth + 1
            node = node.left if key < node.key else node.right
        child = Node(key)
        if parent is None:
            root = child
        elif key < parent.key:
            parent.left = child
        else:
            parent.right = child
        best = max(best, depth)
    return best

import random
keys = list(range(1000))
print(height(keys))
random.seed(1)
random.shuffle(keys)
print(height(keys) < 30)
```

```text
999
True
```

## Повороты и AVL

Поворот переподвешивает три ссылки и сохраняет порядок обхода. AVL требует, чтобы высоты поддеревьев каждого узла различались не больше чем на 1.

```python
class Node:
    def __init__(self, key):
        self.key, self.left, self.right, self.height = key, None, None, 0

def h(node):
    return node.height if node else -1

def update(node):
    node.height = 1 + max(h(node.left), h(node.right))
    return node

def rotate_right(node):
    top = node.left
    node.left, top.right = top.right, node
    update(node)
    return update(top)

def rotate_left(node):
    top = node.right
    node.right, top.left = top.left, node
    update(node)
    return update(top)

def insert(node, key):
    if node is None:
        return Node(key)
    if key < node.key:
        node.left = insert(node.left, key)
    else:
        node.right = insert(node.right, key)
    update(node)
    balance = h(node.left) - h(node.right)
    if balance > 1:
        if key >= node.left.key:                 # left-right case
            node.left = rotate_left(node.left)
        return rotate_right(node)
    if balance < -1:
        if key < node.right.key:                 # right-left case
            node.right = rotate_right(node.right)
        return rotate_left(node)
    return node

root = None
for key in range(1000):
    root = insert(root, key)
print(root.height)
```

```text
9
```

Те же 1000 отсортированных ключей дают высоту 9 вместо 999.

## Лучшие практики

- В прикладном коде используй готовую структуру, а не пиши балансировку.
- Для редких изменений достаточно отсортированного списка и `bisect`.
- Для глубоких деревьев обходи с явным стеком.

## Частые ошибки

- ❌ Изменить ключ узла на месте → ✅ удалить и вставить заново.
- ❌ Забыть обновить высоты после поворота → ✅ сначала нижний узел, потом верхний.
- ❌ Не решить, что делать с дубликатами → ✅ счётчик в узле или запрет.

## Сравнение с другими треками

В .NET `SortedDictionary<TKey, TValue>` — двоичное дерево поиска с операциями за `O(log n)`, а `SortedList<TKey, TValue>` — отсортированные массивы.

## Связанные материалы

- Дальше: [экспертная теория](expert.ru.md)
- [Коллекции C#](../../../csharp/modules/06-collections-and-generics/overview.ru.md)

## Источники

- [.NET: `SortedDictionary<TKey, TValue>`](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.sorteddictionary-2)
- [Python: bisect](https://docs.python.org/3/library/bisect.html)
