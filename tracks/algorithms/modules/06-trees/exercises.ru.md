---
title: "Упражнения: деревья поиска"
lang: ru
track: algorithms
kind: module
doc: exercises
slug: 06-trees
part: 2
tags: [computer-science, data-structures, binary-search-tree, avl-tree, red-black-tree, b-tree, tree-traversal]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Упражнения: деревья поиска

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Высота дерева

**Задача:** верни высоту дерева в рёбрах; пустое дерево имеет высоту `-1`.

**Ожидаемый результат:**

```text
(1, (2, (4, None, None), None), (3, None, None)) -> 2
```

<details><summary>Подсказка</summary>

Высота узла — один плюс большая из высот детей.

</details>

<details><summary>Решение</summary>

```python
def height(node):            # node = (key, left, right) or None
    if node is None:
        return -1
    return 1 + max(height(node[1]), height(node[2]))

print(height((1, (2, (4, None, None), None), (3, None, None))))
```

```text
2
```

Обход post-order: каждый узел посещается один раз.

</details>

## 2. 🟡 K-й наименьший ключ

**Задача:** верни `k`-й по возрастанию ключ BST, не обходя всё дерево.

**Ожидаемый результат:**

```text
keys 20 30 40 50 70, k=3 -> 40
```

<details><summary>Подсказка</summary>

Ленивый in-order генератор и `itertools.islice`.

</details>

<details><summary>Решение</summary>

```python
from itertools import islice

def in_order(node):          # node = (key, left, right) or None
    if node:
        yield from in_order(node[1])
        yield node[0]
        yield from in_order(node[2])

leaf = lambda k: (k, None, None)
tree = (50, (30, leaf(20), leaf(40)), leaf(70))
print(next(islice(in_order(tree), 2, None)))
```

```text
40
```

Генератор останавливается после нужного ключа: `O(h + k)` посещённых узлов.

</details>

## 3. 🔴 Дерево из отсортированного массива

**Задача:** построй BST минимальной высоты из отсортированного списка и выведи высоту для 1000 элементов.

**Ожидаемый результат:**

```text
1000 keys -> 9
```

<details><summary>Подсказка</summary>

Корнем делай середину.

</details>

<details><summary>Решение</summary>

```python
def build(a, lo, hi):
    if lo >= hi:
        return None
    mid = (lo + hi) // 2
    return (a[mid], build(a, lo, mid), build(a, mid + 1, hi))

def height(node):
    return -1 if node is None else 1 + max(height(node[1]), height(node[2]))

a = list(range(1000))
print(height(build(a, 0, len(a))))
```

```text
9
```

Размеры половин различаются не больше чем на один. Индексы вместо срезов дают `O(n)`.

</details>
