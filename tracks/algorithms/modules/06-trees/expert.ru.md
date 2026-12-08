---
title: "Деревья поиска: экспертная теория"
lang: ru
track: algorithms
kind: module
doc: expert
slug: 06-trees
part: 2
tags: [computer-science, data-structures, binary-search-tree, avl-tree, red-black-tree, b-tree, tree-traversal]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Деревья поиска: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

### Красно-чёрное дерево

Правила:

1. Каждый узел красный или чёрный.
2. Корень чёрный.
3. Пустые ссылки считаются чёрными листьями.
4. У красного узла нет красных детей.
5. Все пути от узла до пустых листьев содержат одинаковое число чёрных узлов.

Из правил 4 и 5 следует, что самый длинный путь не более чем вдвое длиннее самого короткого, а высота не превышает `2·log₂(n + 1)`.

### B-дерево

Узел содержит много отсортированных ключей и ссылок. Все листья на одной глубине. При переполнении узел делится, а средний ключ уходит вверх: дерево растёт в корне.

Узел делают размером со страницу диска: одно чтение даёт сотни ключей, поэтому даже миллионы записей находятся за несколько обращений. В B+-дереве значения лежат только в листьях, а листья связаны для обхода диапазонов.

```python
import math

for fanout in (2, 100, 500):
    print(fanout, math.ceil(math.log(10**9, fanout)))
```

```text
2 30
100 5
500 4
```

## Справочник

| Структура | Поиск | Вставка | Особенность |
|---|---|---|---|
| BST без балансировки | `O(h)`, до `O(n)` | `O(h)` | простая |
| AVL | `O(log n)` | `O(log n)` | высота около `1,44·log₂ n` в худшем случае |
| красно-чёрное | `O(log n)` | `O(log n)` | не более 2 поворотов при вставке |
| B-дерево, B+-дерево | `O(log n)` | `O(log n)` | мало обращений к диску |
| декартово дерево (treap) | `O(log n)` в среднем | то же | баланс за счёт случайных приоритетов |
| splay-дерево | `O(log n)` амортизированно | то же | недавние ключи у корня |
| список с пропусками | `O(log n)` в среднем | то же | не дерево, но те же операции |

| Обход | Порядок | Применение |
|---|---|---|
| pre-order | узел, левое, правое | копирование, сериализация |
| in-order | левое, узел, правое | ключи по возрастанию |
| post-order | левое, правое, узел | удаление, подсчёт размеров |
| по уровням | слой за слоем | кратчайшая глубина |

## Подвохи

### Локальной проверки недостаточно

```python
class Node:
    def __init__(self, key, left=None, right=None):
        self.key, self.left, self.right = key, left, right

def local_check(n):
    if n is None:
        return True
    return ((not n.left or n.left.key < n.key) and (not n.right or n.right.key > n.key)
            and local_check(n.left) and local_check(n.right))

def full_check(n, lo=float("-inf"), hi=float("inf")):
    if n is None:
        return True
    return lo < n.key < hi and full_check(n.left, lo, n.key) and full_check(n.right, n.key, hi)

bad = Node(10, Node(5, None, Node(15)), Node(20))
print(local_check(bad), full_check(bad))
```

```text
True False
```

15 лежит в левом поддереве узла 10.

### Рекурсия на вырожденном дереве

```python
class Node:
    def __init__(self, left=None):
        self.left = left

def size(node):
    return 1 + size(node.left) if node else 0

root = None
for _ in range(10_000):
    root = Node(root)
try:
    size(root)
except RecursionError:
    print("RecursionError")
```

```text
RecursionError
```

### Обходы не задают дерево однозначно

```python
class Node:
    def __init__(self, key, left=None, right=None):
        self.key, self.left, self.right = key, left, right

def pre(n):
    return [n.key] + pre(n.left) + pre(n.right) if n else []

print(pre(Node(1, left=Node(2))) == pre(Node(1, right=Node(2))))
```

```text
True
```

Для восстановления нужны два обхода (например, pre-order и in-order при уникальных ключах) или маркеры пустых ссылок.

## Компромиссы и альтернативы

- **AVL или красно-чёрное:** первое ниже и быстрее ищет, второе дешевле изменяет.
- **Дерево или хеш-таблица:** порядок против средней `O(1)`.
- **B-дерево или LSM-дерево:** чтение против скорости записи, см. [хранение данных](../../../system-design/modules/04-data-storage/overview.ru.md).
- **Дерево или отсортированный массив:** массив компактнее и дружит с кешем, но вставка `O(n)`.

## Вопросы с собеседований

**1. Какой обход BST даёт отсортированную последовательность?**

<details><summary>Ответ</summary>

In-order.

</details>

**2. Когда BST вырождается?**

<details><summary>Ответ</summary>

При вставке уже упорядоченных ключей без балансировки.

</details>

**3. Как проверить, что дерево — BST?**

<details><summary>Ответ</summary>

Передавать вниз допустимый интервал ключей или проверить, что in-order строго возрастает.

</details>

**4. Как найти наименьшего общего предка в BST?**

<details><summary>Ответ</summary>

Спускаться от корня, пока оба ключа по одну сторону; первый узел, где они расходятся, — ответ.

</details>

**5. Что делает поворот?**

<details><summary>Ответ</summary>

Меняет родителя и ребёнка местами, перевешивая одно поддерево; порядок ключей сохраняется.

</details>

**6. Почему базы данных используют B-деревья, а не двоичные?**

<details><summary>Ответ</summary>

Читается страница целиком; широкий узел резко уменьшает число обращений к диску.

</details>

**7. Как получить `k`-й по порядку ключ за `O(h)`?**

<details><summary>Ответ</summary>

Хранить в узле размер поддерева и спускаться, сравнивая `k` с размером левой части.

</details>

**8. Какова высота дерева из миллиона узлов в лучшем случае?**

<details><summary>Ответ</summary>

19: `⌊log₂ 10⁶⌋`.

</details>

**9. Можно ли восстановить двоичное дерево по in-order обходу?**

<details><summary>Ответ</summary>

Нет: один и тот же обход дают разные формы.

</details>

**10. Чем B+-дерево удобнее для диапазонов?**

<details><summary>Ответ</summary>

Все значения в листьях, а листья связаны: после первого поиска идём по ссылкам.

</details>

## Шпаргалка

| Нужно | Приём |
|---|---|
| ключи по порядку | in-order |
| глубина, ближайший лист | обход по уровням |
| проверить BST | интервал вниз |
| агрегаты поддерева | post-order |

## Связанные материалы

- [Индексы PostgreSQL](../../../postgresql/modules/05-indexes/overview.ru.md)
- [Теория графов](../../../theory-of-computation/overview.ru.md)
- [Квиз](quiz.ru.md) и [упражнения](exercises.ru.md)

## Источники

- [PostgreSQL: B-Tree Indexes](https://www.postgresql.org/docs/current/btree.html)
- [MIT 6.006: Introduction to Algorithms](https://ocw.mit.edu/courses/6-006-introduction-to-algorithms-spring-2020/)
- [.NET: `SortedDictionary<TKey, TValue>`](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.sorteddictionary-2)
