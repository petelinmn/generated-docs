---
title: "Массивы и связные списки: базовая теория"
lang: ru
track: algorithms
kind: module
doc: basics
slug: 02-arrays-and-linked-lists
part: 1
tags: [computer-science, data-structures, array, linked-list, two-pointers]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Массивы и связные списки: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [анализ сложности](../01-complexity-analysis/basics.ru.md), классы в Python · **Время:** ~1 ч

## Зачем это нужно

Любые последовательные данные — сообщения, пиксели, задачи в очереди — нужно как-то разложить в памяти. От этого зависит, какие операции будут быстрыми.

## Массив

Массив — непрерывный участок памяти из ячеек одинакового размера. Адрес элемента `i` равен «начало + `i` × размер ячейки», поэтому чтение и запись по индексу стоят `O(1)`.

`list` в Python — **динамический массив** ссылок на объекты: когда место кончается, он переезжает в больший участок.

```python
a = [10, 20, 30]
a.append(40)          # end: O(1) amortized
a.insert(0, 5)        # front: everything shifts, O(n)
print(a, a[2])
```

```text
[5, 10, 20, 30, 40] 20
```

## Связный список

Список состоит из узлов; каждый хранит значение и ссылку на следующий.

```mermaid
flowchart LR
    H[head] --> A["1"] --> B["2"] --> C["3"] --> N[None]
```

```python
class Node:
    def __init__(self, value, next=None):
        self.value, self.next = value, next

def to_list(head):
    result = []
    while head:
        result.append(head.value)
        head = head.next
    return result

head = Node(1, Node(2, Node(4)))
second = head.next
second.next = Node(3, second.next)   # insert after a known node: O(1)
print(to_list(head))
```

```text
[1, 2, 3, 4]
```

**Двусвязный** список хранит ещё ссылку на предыдущий узел: из него можно удалить узел за `O(1)`, имея только ссылку на сам узел.

## Стоимость операций

| Операция | Динамический массив | Односвязный список |
|---|---|---|
| доступ по индексу | `O(1)` | `O(n)` |
| поиск значения | `O(n)` | `O(n)` |
| вставка в начало | `O(n)` | `O(1)` |
| вставка в конец | `O(1)` амортизированно | `O(1)` с указателем на хвост |
| удаление последнего | `O(1)` амортизированно | `O(n)` |
| вставка после известного узла или позиции | `O(n)` | `O(1)` |

## Ошибки новичка

- ❌ Использовать `list.insert(0, x)` в цикле → ✅ добавить в конец и развернуть, или взять `deque`.
- ❌ Потерять остаток списка: сначала переписать `node.next`, потом искать старое значение → ✅ сначала сохранить ссылку.
- ❌ Забыть случай пустого списка и удаления головы → ✅ проверять их отдельно или использовать фиктивный узел.

## Связанные материалы

- [Типы и структуры данных Python](../../../python/modules/02-types-and-data-structures/overview.ru.md)
- Дальше: [продвинутая теория](advanced.ru.md)

## Источники

- [Python: More on Lists](https://docs.python.org/3/tutorial/datastructures.html#more-on-lists)
- [Python: Time complexity](https://docs.python.org/3/builtins/time-complexity.html)
