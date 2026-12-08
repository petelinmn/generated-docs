---
title: "Квиз: деревья поиска"
lang: ru
track: algorithms
kind: module
doc: quiz
slug: 06-trees
part: 2
tags: [computer-science, data-structures, binary-search-tree, avl-tree, red-black-tree, b-tree, tree-traversal]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Квиз: деревья поиска

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Где в BST лежат ключи меньше ключа узла?

- A) только в левом ребёнке
- B) во всём левом поддереве
- C) в правом поддереве
- D) в листьях

<details><summary>Ответ</summary>

**B.** Свойство распространяется на всё поддерево.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Какой обход выведет ключи по возрастанию?

- A) pre-order
- B) in-order
- C) post-order
- D) по уровням

<details><summary>Ответ</summary>

**B.** Сначала меньшие, затем узел, затем большие.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 От чего зависит стоимость поиска в BST?

<details><summary>Ответ</summary>

От высоты `h`: идём по одному пути от корня. В сбалансированном дереве `h = O(log n)`, в вырожденном `O(n)`.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что выведет код?

```python
from collections import deque

tree = {1: [2, 3], 2: [4], 3: [], 4: []}
queue = deque([1])
while queue:
    node = queue.popleft()
    print(node, end="")
    queue.extend(tree[node])
```

<details><summary>Ответ</summary>

```text
1234
```

Очередь даёт обход по уровням.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Чем заменяют удаляемый узел с двумя детьми?

- A) любым листом
- B) преемником или предшественником по порядку
- C) левым ребёнком
- D) корнем

<details><summary>Ответ</summary>

**B.** Только они сохраняют свойство BST на этом месте.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Отметь все верные утверждения о поворотах

- [ ] A) сохраняют порядок in-order обхода
- [ ] B) выполняются за `O(1)`
- [ ] C) всегда уменьшают высоту дерева
- [ ] D) требуют переставить все узлы поддерева

<details><summary>Ответ</summary>

**A, B.** Меняется несколько ссылок. Неудачный поворот может увеличить высоту.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Найди ошибку

```python
class Node:
    def __init__(self, key):
        self.key, self.left, self.right = key, None, None

def insert(root, key):
    if root is None:
        return Node(key)
    if key < root.key:
        insert(root.left, key)
    else:
        insert(root.right, key)
    return root

root = insert(insert(None, 5), 3)
print(root.left)
```

<details><summary>Ответ</summary>

Результат рекурсивного вызова отбрасывается, поэтому новый узел не присоединяется. Нужно `root.left = insert(root.left, key)` и аналогично справа.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Что требует AVL-дерево?

- A) все листья на одной глубине
- B) высоты поддеревьев каждого узла различаются не больше чем на 1
- C) в узле несколько ключей
- D) красные и чёрные узлы

<details><summary>Ответ</summary>

**B.** A и C — признаки B-дерева, D — красно-чёрного.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Почему B-дерево удобно для диска?

<details><summary>Ответ</summary>

Узел размером со страницу содержит много ключей, высота мала, и поиск требует нескольких чтений.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Открытый вопрос

Как выбрать между хеш-таблицей и деревом поиска для хранилища «ключ — значение»?

<details><summary>Ключевые пункты ответа</summary>

- Нужны ли диапазоны, порядок, соседи.
- Средняя `O(1)` против гарантированной `O(log n)`.
- Хранение на диске: B-дерево или LSM.
- Недоверенные ключи и коллизии.

</details>
