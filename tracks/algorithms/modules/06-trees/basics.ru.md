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
updated: 2026-12-24
---

# Деревья поиска: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [рекурсия](../04-recursion-and-binary-search/basics.ru.md) · **Время:** ~1,5 ч

## О чём этот модуль

Отсортированный массив ([модуль 05](../05-sorting/basics.ru.md)) быстро ищет, но медленно вставляет: элементы сдвигаются. Связный список вставляет быстро, но ищет медленно. Дерево поиска старается дать обе операции быстро. Рекурсия из [модуля 04](../04-recursion-and-binary-search/basics.ru.md) здесь основной инструмент. К концу модуля читатель умеет:

- называть части дерева: корень, лист, высота, поддерево;
- обходить дерево в прямом, симметричном, обратном и по уровням порядке;
- искать в бинарном дереве поиска (BST) и объяснять свойство BST;
- объяснять, почему высота дерева определяет скорость и зачем нужна балансировка.

## Модель: бинарные вопросы да/нет

**Дерево** — набор узлов, где у каждого узла (кроме **корня**) один родитель; у бинарного дерева не более двух детей. Узел без детей — **лист**; **высота** — длина самого длинного пути от корня до листа. **Дерево поиска (BST)** хранит ключи так, что в левом поддереве все ключи меньше, в правом — больше. Поэтому на каждом шаге отбрасывается целая половина дерева — как в игре «угадай число». Поиск стоит столько, какова высота: `O(log n)` для сбалансированного дерева и `O(n)` для вырожденного. Три способа обойти дерево рекурсивно отличаются позицией корня: до детей (прямой), между (симметричный) и после (обратный).

```mermaid
flowchart TD
  A((50)) --> B((30))
  A --> C((70))
  B --> D((20))
  B --> E((40))
```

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

## Сценарий: порядок вставки определяет форму дерева

Дерево поиска не гарантирует быстроты само по себе: поиск стоит `O(высота)`. Один и тот же набор из 1000 ключей вставляется в двух порядках: в случайном и в уже отсортированном.

```python
import random

class Node:
    def __init__(self, key):
        self.key, self.left, self.right = key, None, None

def insert(root, key):
    """Iterative BST insertion; returns the root and the number of nodes visited."""
    if root is None:
        return Node(key), 1
    node, steps = root, 1
    while True:
        steps += 1
        side = "left" if key < node.key else "right"
        child = getattr(node, side)
        if child is None:
            setattr(node, side, Node(key))
            return root, steps
        node = child

def height(root):
    best, stack = 0, [(root, 1)] if root else []
    while stack:
        node, level = stack.pop()
        best = max(best, level)
        stack.extend((c, level + 1) for c in (node.left, node.right) if c)
    return best

def build(keys):
    root, total = None, 0
    for key in keys:
        root, steps = insert(root, key)
        total += steps
    return root, total

n = 1000
random.seed(7)
shuffled = random.sample(range(n), n)
for name, keys in (("shuffled", shuffled), ("already sorted", sorted(shuffled))):
    root, total = build(keys)
    print(f"{name:>15}: height {height(root):>4}, total steps to insert {n} keys: {total:,}")
```

```text
       shuffled: height   20, total steps to insert 1000 keys: 11,419
 already sorted: height 1000, total steps to insert 1000 keys: 500,500
```

### Разбор

- При случайном порядке высота небольшая (порядка `2·log₂ n`): ключи делятся примерно пополам на каждом уровне, и суммарно вставка 1000 ключей занимает порядка десяти тысяч шагов.
- Отсортированный вход превращает дерево в «связный список»: каждый новый ключ больше всех, уходит вправо, высота равна `n`, а суммарное число шагов `n(n+1)/2 = 500 500`. Поиск в таком дереве — `O(n)`.
- Поэтому на практике используют **самобалансирующиеся** деревья (AVL, красно-чёрные, B-деревья в базах данных): они перестраиваются при вставке, удерживая высоту `O(log n)` при любом порядке.
- Обход в порядке «лево — корень — право» (`in`) на дереве поиска выдаёт ключи по возрастанию: так получают отсортированный вывод без отдельной сортировки.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| хранить данные, быстро искать, вставлять и держать порядок | сбалансированное дерево поиска (`sortedcontainers`, деревья БД) | отсортированный массив при частых вставках |
| только поиск по точному ключу | `dict` ([модуль 03](../03-stacks-queues-hash-tables/basics.ru.md)) | дерево (медленнее в среднем) |
| диапазонные запросы, соседи, порядок по ключу | дерево поиска | хеш-таблица |
| иерархия данных (папки, оргструктура, разбор выражения) | дерево и рекурсивный обход | плоский список |
| данные поступают уже отсортированными | самобалансирующееся дерево или массив с бинарным поиском | простое BST (вырождается) |

Сравнение с аналогами: Хеш-таблица ищет быстрее по точному ключу, но не хранит порядок; дерево поиска хранит порядок и поддерживает диапазоны и ближайшие значения за `O(log n)`. Индексы реляционных баз данных — B-деревья: они широкие (сотни детей в узле), поэтому высота мала и число чтений с диска невелико ([индексы в PostgreSQL](../../../postgresql/modules/05-indexes/overview.ru.md)). Подробнее — в [продвинутой теории](advanced.ru.md).

## Попробуйте сами

1. Какой порядок обхода BST выдаёт ключи по возрастанию?
2. Какова высота дерева, если вставить в пустое BST ключи 1, 2, 3, 4, 5 по порядку?
3. Почему поиск в сбалансированном дереве из миллиона ключей занимает порядка 20 шагов?

<details>
<summary>Ответы</summary>

1. Симметричный (in-order): левое поддерево, корень, правое поддерево.
2. 5: каждый новый ключ больше предыдущих и уходит вправо, дерево превращается в цепочку.
3. Высота сбалансированного дерева около `log₂ 1 000 000 ≈ 20`: на каждом шаге отбрасывается половина оставшихся ключей.

</details>

## Ошибки новичка

- ❌ Проверять свойство только между родителем и детьми → ✅ оно касается всего поддерева.
- ❌ Забыть присвоить результат `insert` обратно → ✅ `root = insert(root, key)`.
- ❌ Считать, что поиск всегда `O(log n)` → ✅ только в сбалансированном дереве.

## Итоги

- Дерево — узлы с родителями; бинарное — до двух детей; корень, лист и высота — основные понятия.
- BST хранит меньшие ключи слева, большие справа; поиск идёт вниз по одной ветви за `O(высота)`.
- Обходы: прямой, симметричный (даёт отсортированный порядок), обратный и по уровням (очередь).
- Высота зависит от порядка вставки: случайный даёт `O(log n)`, отсортированный — `O(n)`.
- Самобалансирующиеся деревья (AVL, красно-чёрные, B-деревья) удерживают высоту `O(log n)`.

**Дальше:** как быстро получать наименьший (или наибольший) элемент, не сортируя всё, — куча — в [модуле 07](../07-heaps-and-priority-queues/basics.ru.md).

## Связанные материалы

- [Структуры данных Python](../../../python/modules/02-types-and-data-structures/overview.ru.md)
- Дальше: [продвинутая теория](advanced.ru.md)

## Источники

- [MIT 6.006: Introduction to Algorithms](https://ocw.mit.edu/courses/6-006-introduction-to-algorithms-spring-2020/)
