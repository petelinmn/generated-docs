---
title: "Деревья поиска: базовая теория"
lang: ru
track: algorithms
kind: module
doc: basics
slug: 06-trees
part: 2
tags: [computer-science, data-structures, binary-search-tree, avl-tree, red-black-tree, b-tree, tree-traversal]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Деревья поиска: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [рекурсия](../04-recursion-and-binary-search/basics.ru.md) · **Время:** ~1,5 ч

## Зачем это нужно

Отсортированный массив быстро ищет, но медленно вставляет. Дерево поиска умеет быстро и то и другое.

## Термины

```mermaid
flowchart TD
    A((50)) --> B((30))
    A --> C((70))
    B --> D((20))
    B --> E((40))
```

- **Корень** — верхний узел, **лист** — узел без детей.
- **Высота** — число рёбер на самом длинном пути от корня до листа (здесь 2).
- **Свойство BST:** все ключи левого поддерева меньше ключа узла, правого — больше.

## Обходы

```python
class Node:
    def __init__(self, key, left=None, right=None):
        self.key, self.left, self.right = key, left, right

def walk(node, order):
    if node is None:
        return []
    left, right, me = walk(node.left, order), walk(node.right, order), [node.key]
    return {"pre": me + left + right,
            "in": left + me + right,
            "post": left + right + me}[order]

tree = Node(50, Node(30, Node(20), Node(40)), Node(70))
for order in ("pre", "in", "post"):
    print(order, walk(tree, order))
```

```text
pre [50, 30, 20, 40, 70]
in [20, 30, 40, 50, 70]
post [20, 40, 30, 70, 50]
```

Обход по уровням использует [очередь](../03-stacks-queues-hash-tables/basics.ru.md):

```python
from collections import deque

class Node:
    def __init__(self, key, left=None, right=None):
        self.key, self.left, self.right = key, left, right

queue = deque([Node(50, Node(30, Node(20), Node(40)), Node(70))])
while queue:
    node = queue.popleft()
    print(node.key, end=" ")
    queue.extend(child for child in (node.left, node.right) if child)
```

```text
50 30 70 20 40
```

## Поиск

```python
class Node:
    def __init__(self, key, left=None, right=None):
        self.key, self.left, self.right = key, left, right

def search(node, key):
    path = []
    while node:
        path.append(node.key)
        if key == node.key:
            return True, path
        node = node.left if key < node.key else node.right
    return False, path

tree = Node(50, Node(30, Node(20), Node(40)), Node(70))
print(search(tree, 40))
print(search(tree, 60))
```

```text
(True, [50, 30, 40])
(False, [50, 70])
```

Вставка идёт тем же путём и добавляет лист там, где поиск закончился.

## Ошибки новичка

- ❌ Проверять свойство только между родителем и детьми → ✅ оно касается всего поддерева.
- ❌ Забыть присвоить результат `insert` обратно → ✅ `root = insert(root, key)`.
- ❌ Считать, что поиск всегда `O(log n)` → ✅ только в сбалансированном дереве.

## Связанные материалы

- [Структуры данных Python](../../../python/modules/02-types-and-data-structures/overview.ru.md)
- Дальше: [продвинутая теория](advanced.ru.md)

## Источники

- [MIT 6.006: Introduction to Algorithms](https://ocw.mit.edu/courses/6-006-introduction-to-algorithms-spring-2020/)
