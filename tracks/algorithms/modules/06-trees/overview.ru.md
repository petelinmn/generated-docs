---
title: "Деревья поиска"
lang: ru
track: algorithms
kind: module
doc: overview
slug: 06-trees
part: 2
levels: [1, 2, 3, 4]
tags: [computer-science, data-structures, binary-search-tree, avl-tree, red-black-tree, b-tree, tree-traversal]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Деревья поиска

🌐 **Русский** · [English](overview.en.md)

## Коротко

Двоичное дерево поиска хранит ключи так, что слева от узла — меньшие, справа — большие. Поиск, вставка и удаление идут по одному пути от корня и стоят `O(h)`, где `h` — высота. Балансировка держит высоту `O(log n)`, поэтому дерево даёт то, чего нет у хеш-таблицы: порядок, диапазоны и соседние ключи.

## Ключевые идеи

- Свойство BST относится ко всему поддереву, а не только к детям.
- Симметричный (in-order) обход BST выдаёт ключи по возрастанию.
- Вставка отсортированных ключей без балансировки вырождает дерево в список.
- Повороты меняют форму дерева, сохраняя порядок ключей.
- AVL строже по балансу, красно-чёрное дерево реже перестраивается.
- B-дерево хранит много ключей в узле и подходит для дисков и индексов баз данных.
- В стандартной библиотеке Python сбалансированного дерева нет.

## Минимальный пример

```python
class Node:
    def __init__(self, key):
        self.key, self.left, self.right = key, None, None

def insert(root, key):
    if root is None:
        return Node(key)
    if key < root.key:
        root.left = insert(root.left, key)
    elif key > root.key:
        root.right = insert(root.right, key)
    return root

def in_order(node):
    if node:
        yield from in_order(node.left)
        yield node.key
        yield from in_order(node.right)

root = None
for key in [50, 30, 70, 20, 40]:
    root = insert(root, key)
print(list(in_order(root)))
```

```text
[20, 30, 40, 50, 70]
```

## Когда применять, а когда нет

- ✅ Нужны порядок, диапазоны, «ближайший больший» при частых изменениях.
- ✅ Индексы на диске — B-деревья.
- ❌ Только точный поиск по ключу: хеш-таблица проще и быстрее.
- ❌ Данные не меняются: отсортированный массив с `bisect`.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | термины, обходы, поиск и вставка в BST |
| [2. Продвинутая теория](advanced.ru.md) | удаление, диапазоны, проверка свойства, повороты, AVL |
| [3. Экспертная теория](expert.ru.md) | красно-чёрные и B-деревья, справочник, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn algorithms 06-trees level 5` |
| 6. Тесты | ещё не создан — `/learn algorithms 06-trees level 6` |

## Связанные материалы

- Пререквизиты: [04 · Рекурсия и бинарный поиск](../04-recursion-and-binary-search/overview.ru.md)
- Дальше: [07 · Кучи и очереди с приоритетом](../07-heaps-and-priority-queues/overview.ru.md)
- Применение: [индексы PostgreSQL](../../../postgresql/modules/05-indexes/overview.ru.md), [хранение данных в system design](../../../system-design/modules/04-data-storage/overview.ru.md)
